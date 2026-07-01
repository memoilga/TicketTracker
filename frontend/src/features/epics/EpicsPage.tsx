import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { ApiError } from "../../shared/apiClient";
import { Button } from "../../shared/components/Button";
import { EmptyState, ErrorState, LoadingState } from "../../shared/components/Feedback";
import { TextField } from "../../shared/components/TextField";
import type { Epic } from "../../shared/types";
import { listTeams, teamsQueryKey } from "../teams/teamsApi";
import { createEpic, deleteEpic, epicsQueryKey, listEpics, updateEpic } from "./epicsApi";
import styles from "./epics.module.css";

export function EpicsPage() {
  const queryClient = useQueryClient();
  const teamsQuery = useQuery({ queryKey: teamsQueryKey, queryFn: listTeams });

  const [selectedTeamId, setSelectedTeamId] = useState("");
  const [editingId, setEditingId] = useState<string | null>(null);
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [actionError, setActionError] = useState<string | null>(null);

  useEffect(() => {
    if (selectedTeamId === "" && teamsQuery.data && teamsQuery.data.length > 0) {
      setSelectedTeamId(teamsQuery.data[0].id);
    }
  }, [selectedTeamId, teamsQuery.data]);

  const epicsQuery = useQuery({
    queryKey: epicsQueryKey(selectedTeamId),
    queryFn: () => listEpics(selectedTeamId),
    enabled: selectedTeamId !== ""
  });

  const resetForm = () => {
    setEditingId(null);
    setTitle("");
    setDescription("");
    setActionError(null);
  };

  const invalidate = () => queryClient.invalidateQueries({ queryKey: epicsQueryKey(selectedTeamId) });

  const saveMutation = useMutation({
    mutationFn: () => {
      const input = { title: title.trim(), description: description.trim().length > 0 ? description.trim() : null };
      return editingId ? updateEpic(editingId, input) : createEpic(selectedTeamId, input);
    },
    onSuccess: async () => {
      resetForm();
      await invalidate();
    },
    onError: (error: unknown) => setActionError(messageFor(error, "Could not save the epic."))
  });

  const deleteMutation = useMutation({
    mutationFn: deleteEpic,
    onSuccess: async () => {
      resetForm();
      await invalidate();
    },
    onError: (error: unknown) => setActionError(messageFor(error, "Could not delete the epic."))
  });

  const handleTeamChange = (teamId: string) => {
    setSelectedTeamId(teamId);
    resetForm();
  };

  const startEditing = (epic: Epic) => {
    setEditingId(epic.id);
    setTitle(epic.title);
    setDescription(epic.description ?? "");
    setActionError(null);
  };

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (title.trim().length === 0) {
      setActionError("Epic title must not be empty.");
      return;
    }

    saveMutation.mutate();
  };

  return (
    <div className={styles.page}>
      <div className={styles.header}>
        <h1>Epics</h1>
        <select
          className={styles.teamSelect}
          value={selectedTeamId}
          onChange={(event) => handleTeamChange(event.target.value)}
          aria-label="Team"
        >
          <option value="">Select a team</option>
          {teamsQuery.data?.map((team) => (
            <option key={team.id} value={team.id}>
              {team.name}
            </option>
          ))}
        </select>
        <Button variant="secondary" onClick={resetForm} disabled={selectedTeamId === ""}>
          New epic
        </Button>
      </div>

      {actionError ? <p className={styles.actionError}>{actionError}</p> : null}

      {selectedTeamId === "" ? (
        <EmptyState message="Select a team to manage its epics." />
      ) : (
        <div className={styles.layout}>
          <div className={styles.list}>
            {epicsQuery.isLoading ? <LoadingState label="Loading epics…" /> : null}
            {epicsQuery.isError ? (
              <ErrorState message="Could not load epics." onRetry={() => epicsQuery.refetch()} />
            ) : null}
            {epicsQuery.isSuccess && epicsQuery.data.length === 0 ? (
              <EmptyState message="No epics yet for this team." />
            ) : null}
            {epicsQuery.data?.map((epic) => (
              <div
                key={epic.id}
                className={editingId === epic.id ? `${styles.epicCard} ${styles.epicCardSelected}` : styles.epicCard}
              >
                <div className={styles.epicTitle}>{epic.title}</div>
                <div className={styles.epicMeta}>{epic.ticketCount} ticket(s)</div>
                <div className={styles.cardActions}>
                  <Button variant="secondary" onClick={() => startEditing(epic)}>
                    Edit
                  </Button>
                  <Button
                    variant="danger"
                    onClick={() => deleteMutation.mutate(epic.id)}
                    disabled={epic.ticketCount > 0 || deleteMutation.isPending}
                  >
                    Delete
                  </Button>
                </div>
                {epic.ticketCount > 0 ? (
                  <span className={styles.note}>Reassign its tickets before deleting.</span>
                ) : null}
              </div>
            ))}
          </div>

          <div className={styles.panel}>
            <h2>{editingId ? "Edit epic" : "Create epic"}</h2>
            <form onSubmit={handleSubmit} noValidate>
              <TextField
                label="Title"
                name="epicTitle"
                value={title}
                onChange={(event) => setTitle(event.target.value)}
              />
              <label className={styles.fieldLabel} htmlFor="epicDescription">
                Description
              </label>
              <textarea
                id="epicDescription"
                name="epicDescription"
                className={styles.textarea}
                value={description}
                onChange={(event) => setDescription(event.target.value)}
              />
              <div className={styles.panelActions}>
                <Button type="submit" disabled={saveMutation.isPending}>
                  {editingId ? "Save changes" : "Create epic"}
                </Button>
                {editingId ? (
                  <Button variant="secondary" onClick={resetForm}>
                    Cancel
                  </Button>
                ) : null}
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}

function messageFor(error: unknown, fallback: string): string {
  if (error instanceof ApiError) {
    return error.detail;
  }

  return fallback;
}
