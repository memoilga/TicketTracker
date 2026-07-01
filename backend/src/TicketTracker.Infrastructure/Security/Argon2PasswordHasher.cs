using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;
using TicketTracker.Application.Abstractions;

namespace TicketTracker.Infrastructure.Security;

public sealed class Argon2PasswordHasher : IPasswordHasher
{
    private const int MemorySizeKib = 19456;
    private const int Iterations = 2;
    private const int DegreeOfParallelism = 1;
    private const int SaltLength = 16;
    private const int HashLength = 32;
    private const int Version = 19;

    public string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltLength);
        byte[] hash = ComputeHash(password, salt, MemorySizeKib, Iterations, DegreeOfParallelism, HashLength);
        return Encode(salt, hash);
    }

    public bool Verify(string password, string passwordHash)
    {
        if (!TryDecode(passwordHash, out DecodedHash decoded))
        {
            return false;
        }

        byte[] computed = ComputeHash(password, decoded.Salt, decoded.MemorySizeKib, decoded.Iterations, decoded.DegreeOfParallelism, decoded.Hash.Length);
        return CryptographicOperations.FixedTimeEquals(computed, decoded.Hash);
    }

    private static byte[] ComputeHash(string password, byte[] salt, int memorySizeKib, int iterations, int degreeOfParallelism, int length)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            MemorySize = memorySizeKib,
            Iterations = iterations,
            DegreeOfParallelism = degreeOfParallelism
        };

        return argon2.GetBytes(length);
    }

    private static string Encode(byte[] salt, byte[] hash)
    {
        string saltSegment = Convert.ToBase64String(salt).TrimEnd('=');
        string hashSegment = Convert.ToBase64String(hash).TrimEnd('=');
        return string.Create(
            CultureInfo.InvariantCulture,
            $"$argon2id$v={Version}$m={MemorySizeKib},t={Iterations},p={DegreeOfParallelism}${saltSegment}${hashSegment}");
    }

    private static bool TryDecode(string encoded, out DecodedHash decoded)
    {
        decoded = default;
        if (string.IsNullOrEmpty(encoded))
        {
            return false;
        }

        string[] parts = encoded.Split('$');
        if (parts.Length != 6 || parts[0].Length != 0 || parts[1] != "argon2id")
        {
            return false;
        }

        if (!parts[2].StartsWith("v=", StringComparison.Ordinal)
            || !int.TryParse(parts[2].AsSpan(2), NumberStyles.Integer, CultureInfo.InvariantCulture, out int version)
            || version != Version)
        {
            return false;
        }

        if (!TryParseParameters(parts[3], out int memorySizeKib, out int iterations, out int degreeOfParallelism))
        {
            return false;
        }

        if (!TryDecodeBase64(parts[4], out byte[]? salt) || !TryDecodeBase64(parts[5], out byte[]? hash))
        {
            return false;
        }

        decoded = new DecodedHash(salt, hash, memorySizeKib, iterations, degreeOfParallelism);
        return true;
    }

    private static bool TryParseParameters(string segment, out int memorySizeKib, out int iterations, out int degreeOfParallelism)
    {
        memorySizeKib = 0;
        iterations = 0;
        degreeOfParallelism = 0;

        bool hasMemory = false;
        bool hasIterations = false;
        bool hasParallelism = false;

        foreach (string pair in segment.Split(','))
        {
            int separatorIndex = pair.IndexOf('=', StringComparison.Ordinal);
            if (separatorIndex <= 0)
            {
                return false;
            }

            string key = pair[..separatorIndex];
            ReadOnlySpan<char> rawValue = pair.AsSpan(separatorIndex + 1);
            if (!int.TryParse(rawValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            {
                return false;
            }

            switch (key)
            {
                case "m":
                    memorySizeKib = value;
                    hasMemory = true;
                    break;
                case "t":
                    iterations = value;
                    hasIterations = true;
                    break;
                case "p":
                    degreeOfParallelism = value;
                    hasParallelism = true;
                    break;
                default:
                    return false;
            }
        }

        return hasMemory && hasIterations && hasParallelism;
    }

    private static bool TryDecodeBase64(string value, out byte[] result)
    {
        string padded = (value.Length % 4) switch
        {
            2 => value + "==",
            3 => value + "=",
            _ => value
        };

        try
        {
            result = Convert.FromBase64String(padded);
            return true;
        }
        catch (FormatException)
        {
            result = [];
            return false;
        }
    }

    private readonly record struct DecodedHash(byte[] Salt, byte[] Hash, int MemorySizeKib, int Iterations, int DegreeOfParallelism);
}
