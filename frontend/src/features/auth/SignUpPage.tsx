import { useMutation } from "@tanstack/react-query";
import { useState } from "react";
import type { FormEvent } from "react";
import { Link } from "react-router";
import { ApiError } from "../../shared/apiClient";
import { Button } from "../../shared/components/Button";
import { TextField } from "../../shared/components/TextField";
import { isValidEmail, minPasswordLength } from "../../shared/validation";
import { signUp } from "./authApi";
import styles from "./auth.module.css";

interface FieldErrors {
  email?: string;
  password?: string;
  confirmPassword?: string;
}

export function SignUpPage() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({});
  const [formError, setFormError] = useState<string | null>(null);

  const signUpMutation = useMutation({
    mutationFn: signUp,
    onError: (error: unknown) => {
      if (error instanceof ApiError && error.status === 409) {
        setFormError("An account with this email already exists.");
        return;
      }

      setFormError("Sign-up failed. Please check your details and try again.");
    }
  });

  const validate = (): boolean => {
    const errors: FieldErrors = {};
    if (!isValidEmail(email)) {
      errors.email = "Enter a valid email address.";
    }

    if (password.length < minPasswordLength) {
      errors.password = `Password must be at least ${minPasswordLength} characters.`;
    }

    if (confirmPassword !== password) {
      errors.confirmPassword = "Passwords do not match.";
    }

    setFieldErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setFormError(null);
    if (!validate()) {
      return;
    }

    signUpMutation.mutate({ email: email.trim(), password });
  };

  if (signUpMutation.isSuccess) {
    return (
      <div className={styles.page}>
        <div className={styles.card}>
          <h1 className={styles.title}>Check your email</h1>
          <p className={styles.notice}>
            We sent a verification link to {email.trim()}. Open it to activate your account.
          </p>
          <p className={styles.footer}>
            Already verified? <Link to="/login">Log in</Link>
          </p>
        </div>
      </div>
    );
  }

  return (
    <div className={styles.page}>
      <div className={styles.card}>
        <h1 className={styles.title}>Sign up</h1>
        <p className={styles.subtitle}>Email verification is required before you can log in.</p>
        {formError ? <p className={styles.formError}>{formError}</p> : null}
        <form onSubmit={handleSubmit} noValidate>
          <TextField
            label="Email"
            name="email"
            type="email"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            error={fieldErrors.email}
            autoComplete="email"
          />
          <TextField
            label="Password"
            name="password"
            type="password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            error={fieldErrors.password}
            autoComplete="new-password"
          />
          <TextField
            label="Confirm password"
            name="confirmPassword"
            type="password"
            value={confirmPassword}
            onChange={(event) => setConfirmPassword(event.target.value)}
            error={fieldErrors.confirmPassword}
            autoComplete="new-password"
          />
          <div className={styles.actions}>
            <Button type="submit" disabled={signUpMutation.isPending}>
              {signUpMutation.isPending ? "Creating account…" : "Sign up"}
            </Button>
          </div>
        </form>
        <p className={styles.footer}>
          Already have an account? <Link to="/login">Log in</Link>
        </p>
      </div>
    </div>
  );
}
