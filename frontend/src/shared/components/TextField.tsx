import type { InputHTMLAttributes } from "react";
import styles from "./TextField.module.css";

interface TextFieldProps extends InputHTMLAttributes<HTMLInputElement> {
  label: string;
  error?: string;
}

export function TextField({ label, error, id, name, className, ...rest }: TextFieldProps) {
  const inputId = id ?? name;
  const inputClassNames = [styles.input, error ? styles.inputError : "", className].filter(Boolean).join(" ");

  return (
    <div className={styles.field}>
      <label className={styles.label} htmlFor={inputId}>
        {label}
      </label>
      <input id={inputId} name={name} className={inputClassNames} {...rest} />
      {error ? <span className={styles.error}>{error}</span> : null}
    </div>
  );
}
