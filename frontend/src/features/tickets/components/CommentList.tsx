import { formatRelativeTime } from "../../../shared/format";
import type { Comment } from "../../../shared/types";
import styles from "./comments.module.css";

interface CommentListProps {
  comments: Comment[];
}

export function CommentList({ comments }: CommentListProps) {
  if (comments.length === 0) {
    return <p className={styles.empty}>No comments yet.</p>;
  }

  return (
    <ul className={styles.list}>
      {comments.map((comment) => (
        <li key={comment.id} className={styles.item}>
          <div className={styles.meta}>
            <span className={styles.author}>{comment.author.email}</span>
            <span className={styles.time}>{formatRelativeTime(comment.createdAtUtc)}</span>
          </div>
          <div className={styles.body}>{comment.body}</div>
        </li>
      ))}
    </ul>
  );
}
