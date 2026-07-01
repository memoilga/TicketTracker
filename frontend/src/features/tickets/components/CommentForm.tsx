import { useState } from "react";
import type { FormEvent } from "react";
import { Button } from "../../../shared/components/Button";
import styles from "./comments.module.css";

interface CommentFormProps {
  onSubmit: (body: string) => void;
  isSubmitting: boolean;
}

export function CommentForm({ onSubmit, isSubmitting }: CommentFormProps) {
  const [body, setBody] = useState("");

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const trimmed = body.trim();
    if (trimmed.length === 0) {
      return;
    }

    onSubmit(trimmed);
    setBody("");
  };

  return (
    <form className={styles.form} onSubmit={handleSubmit}>
      <textarea
        className={styles.textarea}
        value={body}
        onChange={(event) => setBody(event.target.value)}
        placeholder="Add a comment"
        aria-label="Comment"
      />
      <div className={styles.formActions}>
        <Button type="submit" disabled={isSubmitting || body.trim().length === 0}>
          Post comment
        </Button>
      </div>
    </form>
  );
}
