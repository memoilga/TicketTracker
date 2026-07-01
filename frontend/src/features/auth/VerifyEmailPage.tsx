import { useMutation } from "@tanstack/react-query";
import { useEffect, useRef, useState } from "react";
import type { FormEvent } from "react";
import { Link, useSearchParams } from "react-router";
import { ApiError } from "../../shared/apiClient";
import { Button } from "../../shared/components/Button";
import { TextField } from "../../shared/components/TextField";
import { resendVerification, verifyEmail } from "./authApi";
import styles from "./auth.module.css";

export function VerifyEmailPage() {
  const [searchParams] = useSearchParams();
  const token = searchParams.get("token");
  const hasRequested = useRef(false);
  const [resendEmail, setResendEmail] = useState("");
  const [resendNotice, setResendNotice] = useState<string | null>(null);

  const verifyMutation = useMutation({ mutationFn: verifyEmail });
  const resendMutation = useMutation({
    mutationFn: () => resendVerification(resendEmail),
    onSuccess: () => {
      setResendNotice("If the account exists, a new verification email has been sent.");
    }
  });

  useEffect(() => {
    if (!token || hasRequested.current) {
      return;
    }

    hasRequested.current = true;
    verifyMutation.mutate(token);
  }, [token, verifyMutation]);

  const handleResend = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setResendNotice(null);
    resendMutation.mutate();
  };

  if (token && verifyMutation.isPending) {
    return (
      <div className={styles.page}>
        <div className={styles.card}>
          <h1 className={styles.title}>Verifying…</h1>
          <p className={styles.footer}>Please wait while we confirm your email address.</p>
        </div>
      </div>
    );
  }

  if (verifyMutation.isSuccess) {
    return (
      <div className={styles.page}>
        <div className={styles.card}>
          <div className={styles.checkCircle}>&#10003;</div>
          <h1 className={`${styles.title} ${styles.centered}`}>Email verified</h1>
          <p className={`${styles.subtitle} ${styles.centered}`}>Your account is ready to use.</p>
          <p className={styles.footer}>
            <Link to="/login">Continue to login</Link>
          </p>
        </div>
      </div>
    );
  }

  const errorMessage = resolveErrorMessage(token, verifyMutation.error);

  return (
    <div className={styles.page}>
      <div className={styles.card}>
        <h1 className={styles.title}>Verification failed</h1>
        <p className={styles.formError}>{errorMessage}</p>
        {resendNotice ? <p className={styles.notice}>{resendNotice}</p> : null}
        <form onSubmit={handleResend} noValidate>
          <TextField
            label="Email"
            name="resendEmail"
            type="email"
            value={resendEmail}
            onChange={(event) => setResendEmail(event.target.value)}
            autoComplete="email"
          />
          <div className={styles.actions}>
            <Button type="submit" disabled={resendMutation.isPending}>
              {resendMutation.isPending ? "Sending…" : "Resend verification email"}
            </Button>
          </div>
        </form>
        <p className={styles.footer}>
          <Link to="/login">Back to login</Link>
        </p>
      </div>
    </div>
  );
}

function resolveErrorMessage(token: string | null, error: unknown): string {
  if (!token) {
    return "This verification link is missing its token.";
  }

  if (error instanceof ApiError && error.status === 410) {
    return "This verification link has expired. Request a new one below.";
  }

  return "This verification link is invalid or has already been used. Request a new one below.";
}
