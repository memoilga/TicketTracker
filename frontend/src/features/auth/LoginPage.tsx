import { useMutation } from "@tanstack/react-query";
import { useState } from "react";
import type { FormEvent } from "react";
import { Link, useNavigate } from "react-router";
import { ApiError } from "../../shared/apiClient";
import { Button } from "../../shared/components/Button";
import { TextField } from "../../shared/components/TextField";
import type { AuthUser } from "../../shared/types";
import { useAuth } from "./useAuth";
import { login, resendVerification } from "./authApi";
import styles from "./auth.module.css";

export function LoginPage() {
  const navigate = useNavigate();
  const { setUser } = useAuth();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [formError, setFormError] = useState<string | null>(null);
  const [canResend, setCanResend] = useState(false);
  const [resendNotice, setResendNotice] = useState<string | null>(null);

  const loginMutation = useMutation({
    mutationFn: login,
    onSuccess: (user: AuthUser) => {
      setUser(user);
      navigate("/board");
    },
    onError: (error: unknown) => {
      setResendNotice(null);
      if (error instanceof ApiError && error.code === "EMAIL_NOT_VERIFIED") {
        setFormError("Your account is not verified yet.");
        setCanResend(true);
        return;
      }

      setFormError("Invalid email or password.");
      setCanResend(false);
    }
  });

  const resendMutation = useMutation({
    mutationFn: () => resendVerification(email),
    onSuccess: () => {
      setResendNotice("If the account exists, a new verification email has been sent.");
    }
  });

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setFormError(null);
    setResendNotice(null);

    if (email.trim().length === 0 || password.length === 0) {
      setFormError("Email and password are required.");
      return;
    }

    loginMutation.mutate({ email: email.trim(), password });
  };

  return (
    <div className={styles.page}>
      <div className={styles.card}>
        <h1 className={styles.title}>Log in</h1>
        <p className={styles.subtitle}>Use your verified account.</p>
        {formError ? <p className={styles.formError}>{formError}</p> : null}
        {resendNotice ? <p className={styles.notice}>{resendNotice}</p> : null}
        <form onSubmit={handleSubmit} noValidate>
          <TextField
            label="Email"
            name="email"
            type="email"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            autoComplete="email"
          />
          <TextField
            label="Password"
            name="password"
            type="password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            autoComplete="current-password"
          />
          <div className={styles.actions}>
            <Button type="submit" disabled={loginMutation.isPending}>
              {loginMutation.isPending ? "Logging in…" : "Log in"}
            </Button>
            {canResend ? (
              <Button
                variant="secondary"
                onClick={() => resendMutation.mutate()}
                disabled={resendMutation.isPending}
              >
                Resend verification email
              </Button>
            ) : null}
          </div>
        </form>
        <p className={styles.footer}>
          Need an account? <Link to="/signup">Sign up</Link>
        </p>
      </div>
    </div>
  );
}
