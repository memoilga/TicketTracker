const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

export const minPasswordLength = 8;

export function isValidEmail(value: string): boolean {
  return emailPattern.test(value.trim());
}
