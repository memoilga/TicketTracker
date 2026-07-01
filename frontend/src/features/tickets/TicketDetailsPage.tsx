import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { useNavigate, useParams, useSearchParams } from "react-router";
import { ApiError } from "../../shared/apiClient";
import { Button } from "../../shared/components/Button";
import { ErrorState, LoadingState } from "../../shared/components/Feedback";
import { Modal } from "../../shared/components/Modal";
import { TextField } from "../../shared/components/TextField";
import { formatDateTime } from "../../shared/format";
import type { TicketState, TicketType } from "../../shared/types";
import { TICKET_STATES, TICKET_TYPES } from "../../shared/types";
import { epicsQueryKey, listEpics } from "../epics/epicsApi";
import { listTeams, teamsQueryKey } from "../teams/teamsApi";
import { CommentForm } from "./components/CommentForm";
import { CommentList } from "./components/CommentList";
import {
  addComment,
  commentsQueryKey,
  createTicket,
  deleteTicket,
  getTicket,
  listComments,
  ticketQueryKey,
  updateTicket
} from "./ticketsApi";
import styles from "./details.module.css";

export function TicketDetailsPage() {
  const params = useParams();
  const ticketId = params.ticketId;
  const isEditMode = ticketId !== undefined;
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [searchParams] = useSearchParams();

  const [teamId, setTeamId] = useState(searchParams.get("teamId") ?? "");
  const [type, setType] = useState<TicketType>("bug");
  const [state, setState] = useState<TicketState>("new");
  const [epicId, setEpicId] = useState("");
  const [title, setTitle] = useState("");
  const [body, setBody] = useState("");
  const [actionError, setActionError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);
  const [confirmingDelete, setConfirmingDelete] = useState(false);

  const teamsQuery = useQuery({ queryKey: teamsQueryKey, queryFn: listTeams });

  const ticketQuery = useQuery({
    queryKey: ticketQueryKey(ticketId ?? ""),
    queryFn: () => getTicket(ticketId ?? ""),
    enabled: isEditMode
  });

  useEffect(() => {
    const ticket = ticketQuery.data;
    if (ticket) {
      setTeamId(ticket.teamId);
      setType(ticket.type);
      setState(ticket.state);
      setEpicId(ticket.epicId ?? "");
      setTitle(ticket.title);
      setBody(ticket.body);
    }
  }, [ticketQuery.data]);

  useEffect(() => {
    if (!isEditMode && teamId === "" && teamsQuery.data && teamsQuery.data.length > 0) {
      setTeamId(teamsQuery.data[0].id);
    }
  }, [isEditMode, teamId, teamsQuery.data]);

  const epicsQuery = useQuery({
    queryKey: epicsQueryKey(teamId),
    queryFn: () => listEpics(teamId),
    enabled: teamId !== ""
  });

  const commentsQuery = useQuery({
    queryKey: commentsQueryKey(ticketId ?? ""),
    queryFn: () => listComments(ticketId ?? ""),
    enabled: isEditMode
  });

  const invalidateTicketData = async () => {
    await Promise.all([
      queryClient.invalidateQueries({ queryKey: ["tickets"] }),
      queryClient.invalidateQueries({ queryKey: ["teams"] }),
      queryClient.invalidateQueries({ queryKey: ["epics"] })
    ]);
  };

  const saveMutation = useMutation({
    mutationFn: () => {
      const normalizedEpicId = epicId === "" ? null : epicId;
      if (isEditMode && ticketId !== undefined) {
        return updateTicket(ticketId, { teamId, epicId: normalizedEpicId, type, state, title: title.trim(), body });
      }

      return createTicket(teamId, { type, epicId: normalizedEpicId, title: title.trim(), body });
    },
    onSuccess: async (saved) => {
      setActionError(null);
      await invalidateTicketData();
      if (isEditMode && ticketId !== undefined) {
        await queryClient.invalidateQueries({ queryKey: ticketQueryKey(ticketId) });
        setNotice("Changes saved.");
        return;
      }

      navigate(`/tickets/${saved.id}`);
    },
    onError: (error: unknown) => setActionError(messageFor(error, "Could not save the ticket."))
  });

  const deleteMutation = useMutation({
    mutationFn: () => deleteTicket(ticketId ?? ""),
    onSuccess: async () => {
      setConfirmingDelete(false);
      await invalidateTicketData();
      navigate(`/board?teamId=${teamId}`);
    },
    onError: (error: unknown) => {
      setConfirmingDelete(false);
      setActionError(messageFor(error, "Could not delete the ticket."));
    }
  });

  const commentMutation = useMutation({
    mutationFn: (commentBody: string) => addComment(ticketId ?? "", commentBody),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: commentsQueryKey(ticketId ?? "") });
    }
  });

  const handleTeamChange = (newTeamId: string) => {
    setTeamId(newTeamId);
    setEpicId("");
  };

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setNotice(null);
    if (teamId === "") {
      setActionError("Select a team.");
      return;
    }

    if (title.trim().length === 0) {
      setActionError("Title must not be empty.");
      return;
    }

    if (body.trim().length === 0) {
      setActionError("Body must not be empty.");
      return;
    }

    saveMutation.mutate();
  };

  if (isEditMode && ticketQuery.isLoading) {
    return <LoadingState label="Loading ticket…" />;
  }

  if (isEditMode && ticketQuery.isError) {
    return <ErrorState message="Could not load the ticket." onRetry={() => ticketQuery.refetch()} />;
  }

  const ticket = ticketQuery.data;

  return (
    <div className={styles.page}>
      <div className={styles.topBar}>
        <h1>{isEditMode ? "Ticket" : "New ticket"}</h1>
        <div className={styles.actions}>
          <Button variant="secondary" onClick={() => navigate(`/board?teamId=${teamId}`)}>
            Back to board
          </Button>
          {isEditMode ? (
            <Button variant="danger" onClick={() => setConfirmingDelete(true)}>
              Delete
            </Button>
          ) : null}
        </div>
      </div>

      {isEditMode && ticket ? (
        <div className={styles.metaRow}>
          <span>ID: {ticket.id}</span>
          <span>Created by: {ticket.createdBy.email}</span>
          <span>Created: {formatDateTime(ticket.createdAtUtc)}</span>
          <span>Modified: {formatDateTime(ticket.modifiedAtUtc)}</span>
        </div>
      ) : null}

      {actionError ? <p className={styles.actionError}>{actionError}</p> : null}
      {notice ? <p className={styles.notice}>{notice}</p> : null}

      <div className={styles.layout}>
        <div className={styles.panel}>
          <form onSubmit={handleSubmit} noValidate>
            <label className={styles.fieldLabel} htmlFor="ticketTeam">
              Team
            </label>
            <select
              id="ticketTeam"
              className={styles.select}
              value={teamId}
              onChange={(event) => handleTeamChange(event.target.value)}
            >
              <option value="">Select a team</option>
              {teamsQuery.data?.map((team) => (
                <option key={team.id} value={team.id}>
                  {team.name}
                </option>
              ))}
            </select>

            <label className={styles.fieldLabel} htmlFor="ticketType">
              Type
            </label>
            <select
              id="ticketType"
              className={styles.select}
              value={type}
              onChange={(event) => setType(event.target.value as TicketType)}
            >
              {TICKET_TYPES.map((option) => (
                <option key={option.value} value={option.value}>
                  {option.label}
                </option>
              ))}
            </select>

            {isEditMode ? (
              <>
                <label className={styles.fieldLabel} htmlFor="ticketState">
                  State
                </label>
                <select
                  id="ticketState"
                  className={styles.select}
                  value={state}
                  onChange={(event) => setState(event.target.value as TicketState)}
                >
                  {TICKET_STATES.map((option) => (
                    <option key={option.value} value={option.value}>
                      {option.label}
                    </option>
                  ))}
                </select>
              </>
            ) : null}

            <label className={styles.fieldLabel} htmlFor="ticketEpic">
              Epic
            </label>
            <select
              id="ticketEpic"
              className={styles.select}
              value={epicId}
              onChange={(event) => setEpicId(event.target.value)}
            >
              <option value="">No epic</option>
              {epicsQuery.data?.map((epic) => (
                <option key={epic.id} value={epic.id}>
                  {epic.title}
                </option>
              ))}
            </select>

            <TextField
              label="Title"
              name="ticketTitle"
              value={title}
              onChange={(event) => setTitle(event.target.value)}
            />

            <label className={styles.fieldLabel} htmlFor="ticketBody">
              Body
            </label>
            <textarea
              id="ticketBody"
              className={styles.textarea}
              value={body}
              onChange={(event) => setBody(event.target.value)}
            />

            <div className={styles.actions}>
              <Button type="submit" disabled={saveMutation.isPending}>
                {isEditMode ? "Save changes" : "Create ticket"}
              </Button>
            </div>
          </form>
        </div>

        {isEditMode ? (
          <div className={styles.panel}>
            <div className={styles.commentsTitle}>
              <h2>Comments</h2>
              {commentsQuery.isSuccess ? <span className={styles.commentCount}>{commentsQuery.data.length}</span> : null}
            </div>
            {commentsQuery.isLoading ? <LoadingState label="Loading comments…" /> : null}
            {commentsQuery.isError ? (
              <ErrorState message="Could not load comments." onRetry={() => commentsQuery.refetch()} />
            ) : null}
            {commentsQuery.isSuccess ? <CommentList comments={commentsQuery.data} /> : null}
            <CommentForm onSubmit={(value) => commentMutation.mutate(value)} isSubmitting={commentMutation.isPending} />
          </div>
        ) : null}
      </div>

      {confirmingDelete ? (
        <Modal title="Delete ticket" onClose={() => setConfirmingDelete(false)}>
          <p>Delete this ticket and its comments? This action cannot be undone.</p>
          <div className={styles.actions}>
            <Button variant="secondary" onClick={() => setConfirmingDelete(false)}>
              Cancel
            </Button>
            <Button variant="danger" onClick={() => deleteMutation.mutate()} disabled={deleteMutation.isPending}>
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
