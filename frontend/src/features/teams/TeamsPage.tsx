import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useState } from "react";
import type { FormEvent } from "react";
import { ApiError } from "../../shared/apiClient";
import { Button } from "../../shared/components/Button";
import { EmptyState, ErrorState, LoadingState } from "../../shared/components/Feedback";
import { Modal } from "../../shared/components/Modal";
import { TextField } from "../../shared/components/TextField";
import { formatDateTime } from "../../shared/format";
import type { Team } from "../../shared/types";
import { createTeam, deleteTeam, listTeams, renameTeam, teamsQueryKey } from "./teamsApi";
import styles from "./teams.module.css";

export function TeamsPage() {
  const queryClient = useQueryClient();
  const teamsQuery = useQuery({ queryKey: teamsQueryKey, queryFn: listTeams });

  const [newName, setNewName] = useState("");
  const [editingId, setEditingId] = useState<string | null>(null);
  const [editingName, setEditingName] = useState("");
  const [deleteTarget, setDeleteTarget] = useState<Team | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);

  const invalidate = () => queryClient.invalidateQueries({ queryKey: teamsQueryKey });

  const createMutation = useMutation({
    mutationFn: createTeam,
    onSuccess: async () => {
      setNewName("");
      setActionError(null);
      await invalidate();
    },
    onError: (error: unknown) => setActionError(messageFor(error, "Could not create the team."))
  });

  const renameMutation = useMutation({
    mutationFn: (input: { id: string; name: string }) => renameTeam(input.id, input.name),
    onSuccess: async () => {
      setEditingId(null);
      setActionError(null);
      await invalidate();
    },
    onError: (error: unknown) => setActionError(messageFor(error, "Could not rename the team."))
  });

  const deleteMutation = useMutation({
    mutationFn: deleteTeam,
    onSuccess: async () => {
      setDeleteTarget(null);
      setActionError(null);
      await invalidate();
    },
    onError: (error: unknown) => {
      setDeleteTarget(null);
      setActionError(messageFor(error, "Could not delete the team."));
    }
  });

  const handleCreate = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (newName.trim().length === 0) {
      setActionError("Team name must not be empty.");
      return;
    }

    createMutation.mutate(newName.trim());
  };

  const startEditing = (team: Team) => {
    setEditingId(team.id);
    setEditingName(team.name);
    setActionError(null);
  };

  const submitRename = (id: string) => {
    if (editingName.trim().length === 0) {
      setActionError("Team name must not be empty.");
      return;
    }

    renameMutation.mutate({ id, name: editingName.trim() });
  };

  return (
    <div className={styles.page}>
      <div className={styles.header}>
        <div className={styles.titleBlock}>
          <h1>Teams</h1>
          <p className={styles.subtitle}>All verified users can view and manage all teams.</p>
        </div>
        <form className={styles.createForm} onSubmit={handleCreate}>
          <div className={styles.createField}>
            <TextField
              label="New team name"
              name="newTeamName"
              value={newName}
              onChange={(event) => setNewName(event.target.value)}
            />
          </div>
          <Button type="submit" disabled={createMutation.isPending}>
            Create team
          </Button>
        </form>
      </div>

      {actionError ? <p className={styles.actionError}>{actionError}</p> : null}

      {teamsQuery.isLoading ? <LoadingState label="Loading teams…" /> : null}
      {teamsQuery.isError ? (
        <ErrorState message="Could not load teams." onRetry={() => teamsQuery.refetch()} />
      ) : null}

      {teamsQuery.isSuccess && teamsQuery.data.length === 0 ? (
        <EmptyState message="No teams yet — create one to get started." />
      ) : null}

      {teamsQuery.isSuccess && teamsQuery.data.length > 0 ? (
        <table className={styles.table}>
          <thead>
            <tr>
              <th>Name</th>
              <th>Tickets</th>
              <th>Epics</th>
              <th>Last modified</th>
              <th />
            </tr>
          </thead>
          <tbody>
            {teamsQuery.data.map((team) => {
              const hasChildren = team.ticketCount > 0 || team.epicCount > 0;
              const isEditing = editingId === team.id;

              return (
                <tr key={team.id}>
                  <td>
                    {isEditing ? (
                      <div className={styles.editRow}>
                        <TextField
                          label="Team name"
                          name={`team-${team.id}`}
                          value={editingName}
                          onChange={(event) => setEditingName(event.target.value)}
                        />
                      </div>
                    ) : (
                      team.name
                    )}
                  </td>
                  <td>{team.ticketCount}</td>
                  <td>{team.epicCount}</td>
                  <td>{formatDateTime(team.modifiedAtUtc)}</td>
                  <td>
                    <div className={styles.rowActions}>
                      {isEditing ? (
                        <>
                          <Button onClick={() => submitRename(team.id)} disabled={renameMutation.isPending}>
                            Save
                          </Button>
                          <Button variant="secondary" onClick={() => setEditingId(null)}>
                            Cancel
                          </Button>
                        </>
                      ) : (
                        <>
                          <Button variant="secondary" onClick={() => startEditing(team)}>
                            Rename
                          </Button>
                          <Button
                            variant="danger"
                            onClick={() => setDeleteTarget(team)}
                            disabled={hasChildren}
                          >
                            Delete
                          </Button>
                        </>
                      )}
                    </div>
                    {hasChildren && !isEditing ? (
                      <span className={styles.note}>Remove its tickets and epics before deleting.</span>
                    ) : null}
                  </td>
                </tr>
              );
            })}
          </tbody>
        </table>
      ) : null}

      {deleteTarget ? (
        <Modal title="Delete team" onClose={() => setDeleteTarget(null)}>
          <p>
            Delete the team <strong>{deleteTarget.name}</strong>? This action cannot be undone.
          </p>
          <div className={styles.rowActions}>
            <Button variant="secondary" onClick={() => setDeleteTarget(null)}>
              Cancel
            </Button>
            <Button
              variant="danger"
              onClick={() => deleteMutation.mutate(deleteTarget.id)}
              disabled={deleteMutation.isPending}
            >
              Delete
            </Button>
          </div>
        </Modal>
      ) : null}
    </div>
  );
}

function messageFor(error: unknown, fallback: string): string {
  if (error instanceof ApiError) {
    return error.detail;
  }

  return fallback;
}
