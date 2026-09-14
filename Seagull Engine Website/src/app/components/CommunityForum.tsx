import { useState, useRef } from "react";
import {
  Plus, Megaphone, MessageSquare, Users, Trash2, Edit2, Send, X,
  PauseCircle, PlayCircle, XCircle, ChevronDown, ChevronRight,
  Paperclip, Globe, Lock, LogOut, CheckCircle, AlertTriangle,
  Pin, UserCheck, Settings, EyeOff,
} from "lucide-react";

// ── TYPES ──────────────────────────────────────────────────────────────────────

type ForumStatus = "active" | "paused" | "closed" | "deleted";

interface Forum {
  id: string;
  name: string;
  description: string;
  status: ForumStatus;
  createdBy: string;
  createdAt: string;
  memberIds: string[];
}

interface Announcement {
  id: string;
  forumId: string;
  content: string;
  authorId: string;
  authorName: string;
  createdAt: string;
  updatedAt?: string;
  attachment?: string;
}

interface Reply {
  id: string;
  postId: string;
  content: string;
  authorId: string;
  authorName: string;
  authorRole: "owner" | "customer";
  createdAt: string;
  updatedAt?: string;
}

interface Post {
  id: string;
  forumId: string;
  content: string;
  authorId: string;
  authorName: string;
  authorRole: "owner" | "customer";
  createdAt: string;
  updatedAt?: string;
  attachment?: string;
  replies: Reply[];
  pinned?: boolean;
}

interface CommunityForumProps {
  currentUserId: string;
  currentUserName: string;
  userRole: "owner" | "customer";
}

// ── SEED DATA ─────────────────────────────────────────────────────────────────

const OWNER_ID = "owner-1";
const C1 = "1";
const C2 = "2";

const SEED_FORUMS: Forum[] = [
  {
    id: "forum-1",
    name: "Engine Maintenance Club",
    description: "Share maintenance tips, ask questions, and stay updated on best practices for marine engine care.",
    status: "active",
    createdBy: OWNER_ID,
    createdAt: "2026-03-01T08:00:00Z",
    memberIds: [OWNER_ID, C1, C2],
  },
  {
    id: "forum-2",
    name: "Monthly Service Updates",
    description: "Seasonal schedules, special offers, and workshop news directly from Seagull Engine.",
    status: "active",
    createdBy: OWNER_ID,
    createdAt: "2026-03-15T09:00:00Z",
    memberIds: [OWNER_ID, C2],
  },
  {
    id: "forum-3",
    name: "Emergency Response Network",
    description: "Exclusive forum for clients on our 24/7 emergency support programme.",
    status: "paused",
    createdBy: OWNER_ID,
    createdAt: "2026-02-10T10:00:00Z",
    memberIds: [OWNER_ID, C1],
  },
  {
    id: "forum-4",
    name: "VIP Dry Dock Programme",
    description: "Private forum for VIP dry dock service clients.",
    status: "closed",
    createdBy: OWNER_ID,
    createdAt: "2026-01-20T11:00:00Z",
    memberIds: [OWNER_ID],
  },
];

const SEED_ANNOUNCEMENTS: Announcement[] = [
  {
    id: "ann-1",
    forumId: "forum-1",
    content: "April Promotion: All registered members receive 15% off scheduled maintenance throughout April 2026. Book via the client portal or call us directly.",
    authorId: OWNER_ID,
    authorName: "Seagull Engine",
    createdAt: "2026-04-01T08:00:00Z",
  },
  {
    id: "ann-2",
    forumId: "forum-1",
    content: "New workshop hours effective 1 May 2026: Monday–Friday 07:00–18:00, Saturday 08:00–14:00. Emergency line remains 24/7.",
    authorId: OWNER_ID,
    authorName: "Seagull Engine",
    createdAt: "2026-04-20T10:00:00Z",
  },
  {
    id: "ann-3",
    forumId: "forum-2",
    content: "May 2026 Service Schedule is now live. Limited slots for comprehensive overhauls — book in advance to secure your preferred date.",
    authorId: OWNER_ID,
    authorName: "Seagull Engine",
    createdAt: "2026-04-22T09:00:00Z",
  },
];

const SEED_POSTS: Post[] = [
  {
    id: "post-1",
    forumId: "forum-1",
    content: "Has anyone experienced the Volvo Penta D4 running hot at higher RPMs? Mine spikes to 195°F under load. Normal or should I inspect the impeller?",
    authorId: C1,
    authorName: "Captain James Morgan",
    authorRole: "customer",
    createdAt: "2026-04-10T14:30:00Z",
    pinned: true,
    replies: [
      {
        id: "r-1",
        postId: "post-1",
        content: "James, 195°F under load is borderline for the D4. Check the raw water impeller first — they deteriorate faster in SA harbour temperatures. Also inspect the heat exchanger for scale. Bring it in for a full cooling system diagnosis.",
        authorId: OWNER_ID,
        authorName: "Seagull Engine",
        authorRole: "owner",
        createdAt: "2026-04-10T15:45:00Z",
      },
      {
        id: "r-2",
        postId: "post-1",
        content: "Same issue on my Hatteras last summer — partial blockage in the thermostat housing. Relatively easy fix once diagnosed.",
        authorId: C2,
        authorName: "Sandra Botha",
        authorRole: "customer",
        createdAt: "2026-04-11T09:00:00Z",
      },
    ],
  },
  {
    id: "post-2",
    forumId: "forum-1",
    content: "Just completed the annual service. Highly recommend the full inspection before winter — they caught a fuel line issue I had no idea about. Great work!",
    authorId: C2,
    authorName: "Sandra Botha",
    authorRole: "customer",
    createdAt: "2026-04-18T11:00:00Z",
    replies: [
      {
        id: "r-3",
        postId: "post-2",
        content: "Thank you Sandra! Pre-winter inspections always pay off — we see a surge in emergency callouts from boats that skipped their annual check.",
        authorId: OWNER_ID,
        authorName: "Seagull Engine",
        authorRole: "owner",
        createdAt: "2026-04-18T11:30:00Z",
      },
    ],
  },
  {
    id: "post-3",
    forumId: "forum-1",
    content: "Tech tip: after long inactivity, idle your Mercruiser for 10–15 minutes before applying load. Helps oil circulation and prevents cold-start wear.",
    authorId: OWNER_ID,
    authorName: "Seagull Engine",
    authorRole: "owner",
    createdAt: "2026-04-22T08:00:00Z",
    replies: [],
  },
];

// ── HELPERS ───────────────────────────────────────────────────────────────────

function fmtDate(iso: string) {
  const d = new Date(iso);
  return d.toLocaleDateString("en-ZA", { day: "numeric", month: "short", year: "numeric" }) +
    " · " + d.toLocaleTimeString("en-ZA", { hour: "2-digit", minute: "2-digit" });
}

const STATUS_CFG: Record<ForumStatus, { label: string; dot: string; text: string; bg: string; border: string }> = {
  active: { label: "Active", dot: "#10B981", text: "#10B981", bg: "rgba(16,185,129,0.08)", border: "rgba(16,185,129,0.25)" },
  paused: { label: "Paused", dot: "#F59E0B", text: "#F59E0B", bg: "rgba(245,158,11,0.08)", border: "rgba(245,158,11,0.25)" },
  closed: { label: "Closed", dot: "#EF4444", text: "#EF4444", bg: "rgba(239,68,68,0.08)", border: "rgba(239,68,68,0.25)" },
  deleted: { label: "Deleted", dot: "#9CA3AF", text: "#9CA3AF", bg: "rgba(156,163,175,0.08)", border: "rgba(156,163,175,0.25)" },
};

function StatusPill({ status }: { status: ForumStatus }) {
  const c = STATUS_CFG[status];
  return (
    <span className="inline-flex items-center gap-1.5 text-xs px-2.5 py-1 rounded-full font-medium"
      style={{ color: c.text, backgroundColor: c.bg, border: `1px solid ${c.border}` }}>
      <span className="w-1.5 h-1.5 rounded-full" style={{ backgroundColor: c.dot }} />
      {c.label}
    </span>
  );
}

function Avatar({ name, role, size = 34 }: { name: string; role: "owner" | "customer"; size?: number }) {
  const initials = name.split(" ").map(w => w[0]).join("").slice(0, 2).toUpperCase();
  return (
    <div className="rounded-full flex items-center justify-center shrink-0 font-semibold"
      style={{
        width: size, height: size,
        backgroundColor: role === "owner" ? "#06B6D4" : "#1F3042",
        color: "#ffffff", fontSize: "0.65rem", border: `2px solid ${role === "owner" ? "#06B6D4" : "#5881A6"}22`,
      }}>
      {initials}
    </div>
  );
}

// ── CREATE / EDIT FORUM MODAL ──────────────────────────────────────────────────

interface ForumFormModalProps {
  initial?: { name: string; description: string };
  onSave: (name: string, description: string) => void;
  onClose: () => void;
  title: string;
}

function ForumFormModal({ initial, onSave, onClose, title }: ForumFormModalProps) {
  const [name, setName] = useState(initial?.name ?? "");
  const [desc, setDesc] = useState(initial?.description ?? "");
  const valid = name.trim().length >= 3;

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center p-4"
      style={{ backgroundColor: "rgba(0,0,0,0.55)", backdropFilter: "blur(4px)" }}>
      <div className="w-full max-w-lg rounded-2xl shadow-2xl" style={{ backgroundColor: "#ffffff" }}>
        <div className="flex items-center justify-between px-6 py-5"
          style={{ borderBottom: "1px solid #E5E7EB" }}>
          <h2 className="text-lg font-semibold" style={{ color: "#1F3042" }}>{title}</h2>
          <button onClick={onClose} className="p-1.5 rounded-lg hover:bg-gray-100 transition-colors">
            <X className="w-4 h-4" style={{ color: "#6B7280" }} />
          </button>
        </div>
        <div className="px-6 py-5 flex flex-col gap-4">
          <div className="flex flex-col gap-1.5">
            <label className="text-sm font-medium" style={{ color: "#374151" }}>Forum Name *</label>
            <input
              value={name}
              onChange={e => setName(e.target.value)}
              placeholder="Enter forum name…"
              className="px-3 py-2.5 rounded-lg text-sm outline-none transition-all"
              style={{ backgroundColor: "#ffffff", border: "1.5px solid #D1D5DB", color: "#000" }}
              onFocus={e => (e.target.style.borderColor = "#06B6D4")}
              onBlur={e => (e.target.style.borderColor = "#D1D5DB")}
            />
          </div>
          <div className="flex flex-col gap-1.5">
            <label className="text-sm font-medium" style={{ color: "#374151" }}>Description</label>
            <textarea
              value={desc}
              onChange={e => setDesc(e.target.value)}
              placeholder="Describe the purpose of this forum…"
              rows={3}
              className="px-3 py-2.5 rounded-lg text-sm outline-none resize-none transition-all"
              style={{ backgroundColor: "#ffffff", border: "1.5px solid #D1D5DB", color: "#000" }}
              onFocus={e => (e.target.style.borderColor = "#06B6D4")}
              onBlur={e => (e.target.style.borderColor = "#D1D5DB")}
            />
          </div>
        </div>
        <div className="flex gap-3 px-6 pb-5 justify-end">
          <button onClick={onClose}
            className="px-4 py-2 rounded-lg text-sm font-medium transition-colors"
            style={{ color: "#6B7280", border: "1px solid #D1D5DB" }}>
            Cancel
          </button>
          <button onClick={() => valid && onSave(name.trim(), desc.trim())} disabled={!valid}
            className="px-5 py-2 rounded-lg text-sm font-semibold transition-all"
            style={{ backgroundColor: valid ? "#06B6D4" : "#D1D5DB", color: valid ? "#fff" : "#9CA3AF", cursor: valid ? "pointer" : "not-allowed" }}>
            {initial ? "Save Changes" : "Create Forum"}
          </button>
        </div>
      </div>
    </div>
  );
}

// ── CONFIRM DIALOG ─────────────────────────────────────────────────────────────

function ConfirmDialog({ message, confirmLabel, danger, onConfirm, onCancel }: {
  message: string; confirmLabel: string; danger?: boolean;
  onConfirm: () => void; onCancel: () => void;
}) {
  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center p-4"
      style={{ backgroundColor: "rgba(0,0,0,0.55)", backdropFilter: "blur(4px)" }}>
      <div className="w-full max-w-sm rounded-2xl shadow-2xl p-6" style={{ backgroundColor: "#ffffff" }}>
        <div className="flex items-start gap-3 mb-5">
          <AlertTriangle className="w-5 h-5 mt-0.5 shrink-0" style={{ color: danger ? "#EF4444" : "#F59E0B" }} />
          <p className="text-sm leading-relaxed" style={{ color: "#374151" }}>{message}</p>
        </div>
        <div className="flex gap-3 justify-end">
          <button onClick={onCancel} className="px-4 py-2 rounded-lg text-sm font-medium"
            style={{ color: "#6B7280", border: "1px solid #D1D5DB" }}>Cancel</button>
          <button onClick={onConfirm}
            className="px-4 py-2 rounded-lg text-sm font-semibold"
            style={{ backgroundColor: danger ? "#EF4444" : "#F59E0B", color: "#fff" }}>
            {confirmLabel}
          </button>
        </div>
      </div>
    </div>
  );
}

// ── REPLY CARD ─────────────────────────────────────────────────────────────────

interface ReplyCardProps {
  reply: Reply;
  canEdit: boolean;
  canDelete: boolean;
  onEdit: (id: string, content: string) => void;
  onDelete: (id: string) => void;
}

function ReplyCard({ reply, canEdit, canDelete, onEdit, onDelete }: ReplyCardProps) {
  const [editing, setEditing] = useState(false);
  const [editVal, setEditVal] = useState(reply.content);
  const [confirmDel, setConfirmDel] = useState(false);

  return (
    <>
      {confirmDel && (
        <ConfirmDialog
          message="Delete this reply? This cannot be undone."
          confirmLabel="Delete Reply" danger
          onConfirm={() => { onDelete(reply.id); setConfirmDel(false); }}
          onCancel={() => setConfirmDel(false)}
        />
      )}
      <div className="flex gap-3 py-3" style={{ borderTop: "1px solid #F3F4F6" }}>
        <Avatar name={reply.authorName} role={reply.authorRole} size={28} />
        <div className="flex-1 min-w-0">
          <div className="flex items-center gap-2 mb-1">
            <span className="text-xs font-semibold" style={{ color: "#1F3042" }}>{reply.authorName}</span>
            {reply.authorRole === "owner" && (
              <span className="text-xs px-1.5 py-0.5 rounded font-medium"
                style={{ backgroundColor: "#E0F2FE", color: "#06B6D4", fontSize: "0.6rem" }}>
                TEAM
              </span>
            )}
            <span className="text-xs" style={{ color: "#9CA3AF" }}>{fmtDate(reply.createdAt)}</span>
            {reply.updatedAt && <span className="text-xs italic" style={{ color: "#9CA3AF" }}>edited</span>}
          </div>
          {editing ? (
            <div className="flex gap-2 mt-1">
              <textarea value={editVal} onChange={e => setEditVal(e.target.value)} rows={2}
                className="flex-1 px-2 py-1.5 rounded text-xs resize-none outline-none"
                style={{ backgroundColor: "#ffffff", border: "1.5px solid #06B6D4", color: "#000" }} />
              <div className="flex flex-col gap-1">
                <button onClick={() => { onEdit(reply.id, editVal); setEditing(false); }}
                  className="p-1.5 rounded text-xs"
                  style={{ backgroundColor: "#06B6D4", color: "#fff" }}>
                  <CheckCircle className="w-3 h-3" />
                </button>
                <button onClick={() => { setEditVal(reply.content); setEditing(false); }}
                  className="p-1.5 rounded" style={{ border: "1px solid #D1D5DB" }}>
                  <X className="w-3 h-3" style={{ color: "#6B7280" }} />
                </button>
              </div>
            </div>
          ) : (
            <p className="text-sm leading-relaxed" style={{ color: "#374151" }}>{reply.content}</p>
          )}
          {!editing && (canEdit || canDelete) && (
            <div className="flex gap-3 mt-1.5">
              {canEdit && (
                <button onClick={() => { setEditVal(reply.content); setEditing(true); }}
                  className="flex items-center gap-1 text-xs transition-colors"
                  style={{ color: "#9CA3AF" }}
                  onMouseEnter={e => (e.currentTarget.style.color = "#06B6D4")}
                  onMouseLeave={e => (e.currentTarget.style.color = "#9CA3AF")}>
                  <Edit2 className="w-3 h-3" /> Edit
                </button>
              )}
              {canDelete && (
                <button onClick={() => setConfirmDel(true)}
                  className="flex items-center gap-1 text-xs transition-colors"
                  style={{ color: "#9CA3AF" }}
                  onMouseEnter={e => (e.currentTarget.style.color = "#EF4444")}
                  onMouseLeave={e => (e.currentTarget.style.color = "#9CA3AF")}>
                  <Trash2 className="w-3 h-3" /> Delete
                </button>
              )}
            </div>
          )}
        </div>
      </div>
    </>
  );
}

// ── POST CARD ─────────────────────────────────────────────────────────────────

interface PostCardProps {
  post: Post;
  currentUserId: string;
  userRole: "owner" | "customer";
  canPost: boolean;
  onUpdatePost: (postId: string, content: string) => void;
  onDeletePost: (postId: string) => void;
  onAddReply: (postId: string, content: string) => void;
  onUpdateReply: (postId: string, replyId: string, content: string) => void;
  onDeleteReply: (postId: string, replyId: string) => void;
  onTogglePin: (postId: string) => void;
}

function PostCard({ post, currentUserId, userRole, canPost, onUpdatePost, onDeletePost,
  onAddReply, onUpdateReply, onDeleteReply, onTogglePin }: PostCardProps) {
  const [showReplies, setShowReplies] = useState(post.pinned || false);
  const [replying, setReplying] = useState(false);
  const [replyVal, setReplyVal] = useState("");
  const [editing, setEditing] = useState(false);
  const [editVal, setEditVal] = useState(post.content);
  const [confirmDel, setConfirmDel] = useState(false);
  const fileRef = useRef<HTMLInputElement>(null);
  const [attachment, setAttachment] = useState<string | null>(post.attachment ?? null);
  const [pendingFile, setPendingFile] = useState<string | null>(null);

  const isAuthor = post.authorId === currentUserId;
  const isOwner = userRole === "owner";

  return (
    <>
      {confirmDel && (
        <ConfirmDialog
          message="Delete this post and all its replies? This cannot be undone."
          confirmLabel="Delete Post" danger
          onConfirm={() => { onDeletePost(post.id); setConfirmDel(false); }}
          onCancel={() => setConfirmDel(false)}
        />
      )}
      <div className="rounded-xl p-4 transition-all"
        style={{ backgroundColor: "#ffffff", border: post.pinned ? "1.5px solid #06B6D420" : "1px solid #E5E7EB",
          boxShadow: post.pinned ? "0 0 0 3px rgba(6,182,212,0.05)" : "none" }}>
        {/* Post header */}
        <div className="flex items-start justify-between gap-3 mb-3">
          <div className="flex items-center gap-2.5">
            <Avatar name={post.authorName} role={post.authorRole} />
            <div>
              <div className="flex items-center gap-2">
                <span className="text-sm font-semibold" style={{ color: "#1F3042" }}>{post.authorName}</span>
                {post.authorRole === "owner" && (
                  <span className="text-xs px-1.5 py-0.5 rounded font-medium"
                    style={{ backgroundColor: "#E0F2FE", color: "#06B6D4", fontSize: "0.6rem" }}>
                    TEAM
                  </span>
                )}
                {post.pinned && (
                  <span className="flex items-center gap-1 text-xs"
                    style={{ color: "#06B6D4" }}>
                    <Pin className="w-3 h-3" /> Pinned
                  </span>
                )}
              </div>
              <span className="text-xs" style={{ color: "#9CA3AF" }}>
                {fmtDate(post.createdAt)}
                {post.updatedAt && " · edited"}
              </span>
            </div>
          </div>
          <div className="flex items-center gap-1">
            {isOwner && (
              <button onClick={() => onTogglePin(post.id)}
                title={post.pinned ? "Unpin" : "Pin"}
                className="p-1.5 rounded-lg transition-colors"
                style={{ color: post.pinned ? "#06B6D4" : "#9CA3AF" }}
                onMouseEnter={e => (e.currentTarget.style.color = "#06B6D4")}
                onMouseLeave={e => (e.currentTarget.style.color = post.pinned ? "#06B6D4" : "#9CA3AF")}>
                <Pin className="w-3.5 h-3.5" />
              </button>
            )}
            {(isAuthor || isOwner) && (
              <>
                {isAuthor && (
                  <button onClick={() => { setEditVal(post.content); setEditing(true); }}
                    className="p-1.5 rounded-lg transition-colors"
                    style={{ color: "#9CA3AF" }}
                    onMouseEnter={e => (e.currentTarget.style.color = "#06B6D4")}
                    onMouseLeave={e => (e.currentTarget.style.color = "#9CA3AF")}>
                    <Edit2 className="w-3.5 h-3.5" />
                  </button>
                )}
                <button onClick={() => setConfirmDel(true)}
                  className="p-1.5 rounded-lg transition-colors"
                  style={{ color: "#9CA3AF" }}
                  onMouseEnter={e => (e.currentTarget.style.color = "#EF4444")}
                  onMouseLeave={e => (e.currentTarget.style.color = "#9CA3AF")}>
                  <Trash2 className="w-3.5 h-3.5" />
                </button>
              </>
            )}
          </div>
        </div>

        {/* Post body */}
        {editing ? (
          <div className="flex flex-col gap-2">
            <textarea value={editVal} onChange={e => setEditVal(e.target.value)} rows={3}
              className="w-full px-3 py-2 rounded-lg text-sm resize-none outline-none"
              style={{ backgroundColor: "#ffffff", border: "1.5px solid #06B6D4", color: "#000" }} />
            <div className="flex gap-2 justify-end">
              <button onClick={() => { setEditVal(post.content); setEditing(false); }}
                className="px-3 py-1.5 rounded text-xs font-medium" style={{ border: "1px solid #D1D5DB", color: "#6B7280" }}>
                Cancel
              </button>
              <button onClick={() => { onUpdatePost(post.id, editVal); setEditing(false); }}
                className="px-3 py-1.5 rounded text-xs font-semibold"
                style={{ backgroundColor: "#06B6D4", color: "#fff" }}>
                Save
              </button>
            </div>
          </div>
        ) : (
          <>
            <p className="text-sm leading-relaxed mb-2" style={{ color: "#374151" }}>{post.content}</p>
            {attachment && (
              <div className="flex items-center gap-2 px-3 py-2 rounded-lg mb-2 text-xs"
                style={{ backgroundColor: "#F0F9FF", border: "1px solid #BAE6FD", color: "#0284C7" }}>
                <Paperclip className="w-3.5 h-3.5" />
                {attachment}
              </div>
            )}
          </>
        )}

        {/* Reply toggle + action row */}
        <div className="flex items-center gap-4 mt-3 pt-3" style={{ borderTop: "1px solid #F3F4F6" }}>
          {post.replies.length > 0 && (
            <button onClick={() => setShowReplies(v => !v)}
              className="flex items-center gap-1.5 text-xs transition-colors"
              style={{ color: "#5881A6" }}
              onMouseEnter={e => (e.currentTarget.style.color = "#06B6D4")}
              onMouseLeave={e => (e.currentTarget.style.color = "#5881A6")}>
              {showReplies ? <ChevronDown className="w-3.5 h-3.5" /> : <ChevronRight className="w-3.5 h-3.5" />}
              {post.replies.length} {post.replies.length === 1 ? "reply" : "replies"}
            </button>
          )}
          {canPost && (
            <button onClick={() => setReplying(v => !v)}
              className="flex items-center gap-1.5 text-xs transition-colors ml-auto"
              style={{ color: "#5881A6" }}
              onMouseEnter={e => (e.currentTarget.style.color = "#06B6D4")}
              onMouseLeave={e => (e.currentTarget.style.color = "#5881A6")}>
              <MessageSquare className="w-3.5 h-3.5" />
              Reply
            </button>
          )}
        </div>

        {/* Reply input */}
        {replying && (
          <div className="mt-3 flex gap-2">
            <textarea value={replyVal} onChange={e => setReplyVal(e.target.value)}
              placeholder="Write a reply…" rows={2}
              className="flex-1 px-3 py-2 rounded-lg text-sm resize-none outline-none"
              style={{ backgroundColor: "#ffffff", border: "1.5px solid #D1D5DB", color: "#000" }}
              onFocus={e => (e.target.style.borderColor = "#06B6D4")}
              onBlur={e => (e.target.style.borderColor = "#D1D5DB")} />
            <div className="flex flex-col gap-1">
              <button onClick={() => { if (replyVal.trim()) { onAddReply(post.id, replyVal.trim()); setReplyVal(""); setReplying(false); setShowReplies(true); } }}
                className="p-2 rounded-lg transition-colors"
                style={{ backgroundColor: "#06B6D4", color: "#fff" }}>
                <Send className="w-3.5 h-3.5" />
              </button>
              <button onClick={() => { setReplyVal(""); setReplying(false); }}
                className="p-2 rounded-lg" style={{ border: "1px solid #D1D5DB" }}>
                <X className="w-3.5 h-3.5" style={{ color: "#6B7280" }} />
              </button>
            </div>
          </div>
        )}

        {/* Replies list */}
        {showReplies && post.replies.length > 0 && (
          <div className="mt-2 pl-4" style={{ borderLeft: "2px solid #E5E7EB" }}>
            {post.replies.map(reply => (
              <ReplyCard key={reply.id} reply={reply}
                canEdit={reply.authorId === currentUserId}
                canDelete={reply.authorId === currentUserId || isOwner}
                onEdit={(rId, content) => onUpdateReply(post.id, rId, content)}
                onDelete={rId => onDeleteReply(post.id, rId)}
              />
            ))}
          </div>
        )}
      </div>
    </>
  );
}

// ── ANNOUNCEMENT CARD ─────────────────────────────────────────────────────────

interface AnnouncementCardProps {
  ann: Announcement;
  isOwner: boolean;
  onEdit: (id: string, content: string) => void;
  onDelete: (id: string) => void;
}

function AnnouncementCard({ ann, isOwner, onEdit, onDelete }: AnnouncementCardProps) {
  const [editing, setEditing] = useState(false);
  const [editVal, setEditVal] = useState(ann.content);
  const [confirmDel, setConfirmDel] = useState(false);

  return (
    <>
      {confirmDel && (
        <ConfirmDialog
          message="Delete this announcement? This cannot be undone."
          confirmLabel="Delete" danger
          onConfirm={() => { onDelete(ann.id); setConfirmDel(false); }}
          onCancel={() => setConfirmDel(false)}
        />
      )}
      <div className="rounded-xl p-4"
        style={{ backgroundColor: "#F0F9FF", border: "1px solid #BAE6FD" }}>
        <div className="flex items-start justify-between gap-3 mb-2">
          <div className="flex items-center gap-2">
            <div className="w-7 h-7 rounded-full flex items-center justify-center shrink-0"
              style={{ backgroundColor: "#06B6D4" }}>
              <Megaphone className="w-3.5 h-3.5 text-white" />
            </div>
            <div>
              <span className="text-xs font-semibold" style={{ color: "#0284C7" }}>
                {ann.authorName}
              </span>
              <span className="text-xs ml-2" style={{ color: "#7DD3FC" }}>{fmtDate(ann.createdAt)}</span>
              {ann.updatedAt && <span className="text-xs italic ml-1" style={{ color: "#7DD3FC" }}>edited</span>}
            </div>
          </div>
          {isOwner && (
            <div className="flex gap-1">
              <button onClick={() => { setEditVal(ann.content); setEditing(true); }}
                className="p-1.5 rounded transition-colors"
                onMouseEnter={e => (e.currentTarget.style.backgroundColor = "#DBEAFE")}
                onMouseLeave={e => (e.currentTarget.style.backgroundColor = "transparent")}>
                <Edit2 className="w-3.5 h-3.5" style={{ color: "#0284C7" }} />
              </button>
              <button onClick={() => setConfirmDel(true)}
                className="p-1.5 rounded transition-colors"
                onMouseEnter={e => (e.currentTarget.style.backgroundColor = "#FEE2E2")}
                onMouseLeave={e => (e.currentTarget.style.backgroundColor = "transparent")}>
                <Trash2 className="w-3.5 h-3.5" style={{ color: "#EF4444" }} />
              </button>
            </div>
          )}
        </div>
        {editing ? (
          <div className="flex flex-col gap-2">
            <textarea value={editVal} onChange={e => setEditVal(e.target.value)} rows={3}
              className="w-full px-3 py-2 rounded-lg text-sm resize-none outline-none"
              style={{ backgroundColor: "#ffffff", border: "1.5px solid #06B6D4", color: "#000" }} />
            <div className="flex gap-2 justify-end">
              <button onClick={() => { setEditVal(ann.content); setEditing(false); }}
                className="px-3 py-1.5 rounded text-xs font-medium" style={{ border: "1px solid #7DD3FC", color: "#0284C7" }}>
                Cancel
              </button>
              <button onClick={() => { onEdit(ann.id, editVal); setEditing(false); }}
                className="px-3 py-1.5 rounded text-xs font-semibold"
                style={{ backgroundColor: "#06B6D4", color: "#fff" }}>
                Save
              </button>
            </div>
          </div>
        ) : (
          <p className="text-sm leading-relaxed" style={{ color: "#0C4A6E" }}>{ann.content}</p>
        )}
        {ann.attachment && (
          <div className="flex items-center gap-2 mt-2 px-3 py-1.5 rounded text-xs"
            style={{ backgroundColor: "#E0F2FE", color: "#0284C7" }}>
            <Paperclip className="w-3.5 h-3.5" /> {ann.attachment}
          </div>
        )}
      </div>
    </>
  );
}

// ── MAIN COMPONENT ────────────────────────────────────────────────────────────

export function CommunityForum({ currentUserId, currentUserName, userRole }: CommunityForumProps) {
  const [forums, setForums] = useState<Forum[]>(SEED_FORUMS);
  const [announcements, setAnnouncements] = useState<Announcement[]>(SEED_ANNOUNCEMENTS);
  const [posts, setPosts] = useState<Post[]>(SEED_POSTS);

  const [selectedId, setSelectedId] = useState<string | null>("forum-1");
  const [activeTab, setActiveTab] = useState<"announcements" | "community" | "members">("announcements");

  // modals
  const [showCreate, setShowCreate] = useState(false);
  const [editingForum, setEditingForum] = useState<Forum | null>(null);
  const [confirmForumAction, setConfirmForumAction] = useState<{ action: string; forumId: string } | null>(null);

  // new post/announcement input
  const [newPost, setNewPost] = useState("");
  const [postFile, setPostFile] = useState<string | null>(null);
  const [newAnn, setNewAnn] = useState("");
  const [annFile, setAnnFile] = useState<string | null>(null);
  const postFileRef = useRef<HTMLInputElement>(null);
  const annFileRef = useRef<HTMLInputElement>(null);

  const isOwner = userRole === "owner";

  // derived
  const visibleForums = forums.filter(f => {
    if (f.status === "deleted") return false;
    if (!isOwner && f.status === "closed") return false;
    return true;
  });

  const myForums = isOwner
    ? visibleForums
    : visibleForums.filter(f => f.memberIds.includes(currentUserId));

  const joinableForums = isOwner
    ? []
    : visibleForums.filter(f => f.status === "active" && !f.memberIds.includes(currentUserId));

  const selectedForum = forums.find(f => f.id === selectedId) ?? null;

  const forumAnnouncements = announcements.filter(a => a.forumId === selectedId);
  const forumPosts = posts.filter(p => p.forumId === selectedId);
  const forumMembers = selectedForum?.memberIds ?? [];

  const isMember = selectedForum ? selectedForum.memberIds.includes(currentUserId) : false;
  const canPost = selectedForum?.status === "active" && isMember;

  // ── FORUM ACTIONS ──────────────────────────────────────────────────────────

  function createForum(name: string, description: string) {
    const f: Forum = {
      id: `forum-${Date.now()}`,
      name, description,
      status: "active",
      createdBy: currentUserId,
      createdAt: new Date().toISOString(),
      memberIds: [currentUserId],
    };
    setForums(prev => [...prev, f]);
    setSelectedId(f.id);
    setShowCreate(false);
  }

  function updateForum(name: string, description: string) {
    if (!editingForum) return;
    setForums(prev => prev.map(f => f.id === editingForum.id ? { ...f, name, description } : f));
    setEditingForum(null);
  }

  function setForumStatus(id: string, status: ForumStatus) {
    setForums(prev => prev.map(f => f.id === id ? { ...f, status } : f));
    if (status === "deleted" && selectedId === id) setSelectedId(null);
    setConfirmForumAction(null);
  }

  function joinForum(forumId: string) {
    setForums(prev => prev.map(f =>
      f.id === forumId ? { ...f, memberIds: [...f.memberIds, currentUserId] } : f
    ));
    setSelectedId(forumId);
  }

  function leaveForum(forumId: string) {
    setForums(prev => prev.map(f =>
      f.id === forumId ? { ...f, memberIds: f.memberIds.filter(id => id !== currentUserId) } : f
    ));
    setSelectedId(null);
  }

  // ── ANNOUNCEMENT ACTIONS ───────────────────────────────────────────────────

  function postAnnouncement() {
    if (!newAnn.trim() || !selectedId) return;
    const a: Announcement = {
      id: `ann-${Date.now()}`,
      forumId: selectedId,
      content: newAnn.trim(),
      authorId: currentUserId,
      authorName: currentUserName,
      createdAt: new Date().toISOString(),
      attachment: annFile ?? undefined,
    };
    setAnnouncements(prev => [...prev, a]);
    setNewAnn("");
    setAnnFile(null);
  }

  function editAnnouncement(id: string, content: string) {
    setAnnouncements(prev => prev.map(a =>
      a.id === id ? { ...a, content, updatedAt: new Date().toISOString() } : a
    ));
  }

  function deleteAnnouncement(id: string) {
    setAnnouncements(prev => prev.filter(a => a.id !== id));
  }

  // ── POST ACTIONS ───────────────────────────────────────────────────────────

  function submitPost() {
    if (!newPost.trim() || !selectedId) return;
    const p: Post = {
      id: `post-${Date.now()}`,
      forumId: selectedId,
      content: newPost.trim(),
      authorId: currentUserId,
      authorName: currentUserName,
      authorRole: userRole,
      createdAt: new Date().toISOString(),
      attachment: postFile ?? undefined,
      replies: [],
    };
    setPosts(prev => [...prev, p]);
    setNewPost("");
    setPostFile(null);
  }

  function updatePost(postId: string, content: string) {
    setPosts(prev => prev.map(p => p.id === postId ? { ...p, content, updatedAt: new Date().toISOString() } : p));
  }

  function deletePost(postId: string) {
    setPosts(prev => prev.filter(p => p.id !== postId));
  }

  function togglePin(postId: string) {
    setPosts(prev => prev.map(p => p.id === postId ? { ...p, pinned: !p.pinned } : p));
  }

  function addReply(postId: string, content: string) {
    const r: Reply = {
      id: `r-${Date.now()}`,
      postId,
      content,
      authorId: currentUserId,
      authorName: currentUserName,
      authorRole: userRole,
      createdAt: new Date().toISOString(),
    };
    setPosts(prev => prev.map(p => p.id === postId ? { ...p, replies: [...p.replies, r] } : p));
  }

  function updateReply(postId: string, replyId: string, content: string) {
    setPosts(prev => prev.map(p =>
      p.id === postId
        ? { ...p, replies: p.replies.map(r => r.id === replyId ? { ...r, content, updatedAt: new Date().toISOString() } : r) }
        : p
    ));
  }

  function deleteReply(postId: string, replyId: string) {
    setPosts(prev => prev.map(p =>
      p.id === postId ? { ...p, replies: p.replies.filter(r => r.id !== replyId) } : p
    ));
  }

  // ── CONFIRM ACTION MESSAGES ────────────────────────────────────────────────

  const ACTION_MESSAGES: Record<string, { msg: string; label: string; danger: boolean; newStatus?: ForumStatus }> = {
    pause: { msg: "Pause this forum? Members will be able to view content but cannot post new messages.", label: "Pause Forum", danger: false, newStatus: "paused" },
    resume: { msg: "Reactivate this forum? Members will be able to post again.", label: "Reactivate Forum", danger: false, newStatus: "active" },
    close: { msg: "Close this forum? It will be hidden from all customers immediately.", label: "Close Forum", danger: true, newStatus: "closed" },
    reopen: { msg: "Reopen this forum? It will become visible and active for members.", label: "Reopen Forum", danger: false, newStatus: "active" },
    delete: { msg: "Permanently delete this forum? All posts and announcements will be lost. This cannot be undone.", label: "Delete Forum", danger: true, newStatus: "deleted" },
  };

  // ── SIDEBAR ────────────────────────────────────────────────────────────────

  function ForumListItem({ forum }: { forum: Forum }) {
    const forumPosts = posts.filter(p => p.forumId === forum.id);
    const forumAnns = announcements.filter(a => a.forumId === forum.id);
    const selected = selectedId === forum.id;
    return (
      <button onClick={() => { setSelectedId(forum.id); setActiveTab("announcements"); }}
        className="w-full text-left px-3 py-3 rounded-xl transition-all"
        style={{
          backgroundColor: selected ? "#1F3042" : "transparent",
          border: selected ? "1px solid rgba(6,182,212,0.3)" : "1px solid transparent",
        }}
        onMouseEnter={e => { if (!selected) e.currentTarget.style.backgroundColor = "rgba(255,255,255,0.04)"; }}
        onMouseLeave={e => { if (!selected) e.currentTarget.style.backgroundColor = "transparent"; }}>
        <div className="flex items-start justify-between gap-2 mb-1">
          <span className="text-sm font-medium leading-snug" style={{ color: selected ? "#ffffff" : "#CBD5E1" }}>
            {forum.name}
          </span>
          <StatusPill status={forum.status} />
        </div>
        <div className="flex items-center gap-3 text-xs" style={{ color: "#64748B" }}>
          <span className="flex items-center gap-1"><Users className="w-3 h-3" />{forum.memberIds.length}</span>
          <span className="flex items-center gap-1"><MessageSquare className="w-3 h-3" />{forumPosts.length}</span>
          <span className="flex items-center gap-1"><Megaphone className="w-3 h-3" />{forumAnns.length}</span>
        </div>
      </button>
    );
  }

  // ── RENDER ─────────────────────────────────────────────────────────────────

  return (
    <>
      {/* Modals */}
      {showCreate && (
        <ForumFormModal title="Create New Forum" onSave={createForum} onClose={() => setShowCreate(false)} />
      )}
      {editingForum && (
        <ForumFormModal title="Edit Forum" initial={editingForum} onSave={updateForum} onClose={() => setEditingForum(null)} />
      )}
      {confirmForumAction && (() => {
        const cfg = ACTION_MESSAGES[confirmForumAction.action];
        return (
          <ConfirmDialog
            message={cfg.msg} confirmLabel={cfg.label} danger={cfg.danger}
            onConfirm={() => { if (cfg.newStatus) setForumStatus(confirmForumAction.forumId, cfg.newStatus); }}
            onCancel={() => setConfirmForumAction(null)}
          />
        );
      })()}

      <div className="flex rounded-2xl overflow-hidden shadow-sm min-h-[680px]"
        style={{ backgroundColor: "#F0F4F8", border: "1px solid #D4C4B0" }}>

        {/* ── LEFT SIDEBAR ──────────────────────────────────────────────── */}
        <div className="w-72 shrink-0 flex flex-col" style={{ backgroundColor: "#0F2235", borderRight: "1px solid rgba(255,255,255,0.06)" }}>
          <div className="px-4 py-5" style={{ borderBottom: "1px solid rgba(255,255,255,0.06)" }}>
            <div className="flex items-center gap-2 mb-1">
              <MessageSquare className="w-4 h-4" style={{ color: "#06B6D4" }} />
              <h2 className="font-semibold text-sm" style={{ color: "#ffffff" }}>Community Hub</h2>
            </div>
            <p className="text-xs" style={{ color: "#475569" }}>
              {isOwner ? `${forums.filter(f => f.status !== "deleted").length} forums managed` : `${myForums.length} forums joined`}
            </p>
          </div>

          {isOwner && (
            <div className="px-3 pt-3">
              <button onClick={() => setShowCreate(true)}
                className="w-full flex items-center justify-center gap-2 py-2.5 rounded-xl text-sm font-semibold transition-all"
                style={{ backgroundColor: "#06B6D4", color: "#0F2235" }}
                onMouseEnter={e => (e.currentTarget.style.backgroundColor = "#0891B2")}
                onMouseLeave={e => (e.currentTarget.style.backgroundColor = "#06B6D4")}>
                <Plus className="w-4 h-4" /> Create Forum
              </button>
            </div>
          )}

          <div className="flex-1 overflow-y-auto px-3 py-3 flex flex-col gap-1">
            {myForums.length > 0 ? (
              <>
                <p className="text-xs px-1 mb-1 font-medium" style={{ color: "#334155", letterSpacing: "0.06em", textTransform: "uppercase" }}>
                  {isOwner ? "Your Forums" : "Joined Forums"}
                </p>
                {myForums.map(f => <ForumListItem key={f.id} forum={f} />)}
              </>
            ) : (
              <div className="text-center py-8">
                <Globe className="w-8 h-8 mx-auto mb-2" style={{ color: "#334155" }} />
                <p className="text-xs" style={{ color: "#475569" }}>No forums yet</p>
              </div>
            )}

            {/* Joinable forums for customers */}
            {!isOwner && joinableForums.length > 0 && (
              <div className="mt-4">
                <p className="text-xs px-1 mb-1 font-medium" style={{ color: "#334155", letterSpacing: "0.06em", textTransform: "uppercase" }}>
                  Available to Join
                </p>
                {joinableForums.map(f => (
                  <button key={f.id}
                    onClick={() => setSelectedId(f.id)}
                    className="w-full text-left px-3 py-2.5 rounded-xl mb-1 transition-all"
                    style={{
                      backgroundColor: selectedId === f.id ? "#1F3042" : "transparent",
                      border: "1px dashed rgba(255,255,255,0.1)",
                      opacity: 0.75,
                    }}
                    onMouseEnter={e => (e.currentTarget.style.opacity = "1")}
                    onMouseLeave={e => { if (selectedId !== f.id) e.currentTarget.style.opacity = "0.75"; }}>
                    <div className="flex items-center gap-2">
                      <UserCheck className="w-3.5 h-3.5 shrink-0" style={{ color: "#06B6D4" }} />
                      <span className="text-xs font-medium" style={{ color: "#94A3B8" }}>{f.name}</span>
                    </div>
                  </button>
                ))}
              </div>
            )}
          </div>
        </div>

        {/* ── MAIN CONTENT ──────────────────────────────────────────────── */}
        <div className="flex-1 flex flex-col min-w-0">
          {!selectedForum ? (
            /* Empty state */
            <div className="flex-1 flex items-center justify-center flex-col gap-4 p-8">
              <div className="w-16 h-16 rounded-full flex items-center justify-center"
                style={{ backgroundColor: "#E0F2FE", border: "2px solid #BAE6FD" }}>
                <MessageSquare className="w-8 h-8" style={{ color: "#06B6D4" }} />
              </div>
              <div className="text-center">
                <h3 className="font-semibold mb-1" style={{ color: "#1F3042" }}>Community Hub</h3>
                <p className="text-sm" style={{ color: "#64748B" }}>
                  {isOwner ? "Select a forum or create a new one to get started." : "Select a forum to view discussions."}
                </p>
              </div>
              {isOwner && (
                <button onClick={() => setShowCreate(true)}
                  className="flex items-center gap-2 px-5 py-2.5 rounded-xl text-sm font-semibold transition-all"
                  style={{ backgroundColor: "#06B6D4", color: "#ffffff" }}>
                  <Plus className="w-4 h-4" /> Create Your First Forum
                </button>
              )}
            </div>
          ) : (() => {
            // ── Forum join screen (customer not yet member) ──
            const notMember = !isOwner && !isMember && selectedForum.status === "active";
            if (notMember) {
              return (
                <div className="flex-1 flex items-center justify-center flex-col gap-6 p-8">
                  <div className="max-w-sm text-center">
                    <div className="w-14 h-14 rounded-full flex items-center justify-center mx-auto mb-4"
                      style={{ backgroundColor: "#E0F2FE", border: "2px solid #BAE6FD" }}>
                      <Globe className="w-7 h-7" style={{ color: "#06B6D4" }} />
                    </div>
                    <h3 className="font-semibold text-lg mb-1" style={{ color: "#1F3042" }}>{selectedForum.name}</h3>
                    <p className="text-sm mb-1" style={{ color: "#64748B" }}>{selectedForum.description}</p>
                    <p className="text-xs mb-5" style={{ color: "#94A3B8" }}>
                      {selectedForum.memberIds.length} members
                    </p>
                    <button onClick={() => joinForum(selectedForum.id)}
                      className="flex items-center gap-2 mx-auto px-6 py-2.5 rounded-xl text-sm font-semibold transition-all"
                      style={{ backgroundColor: "#06B6D4", color: "#ffffff" }}>
                      <UserCheck className="w-4 h-4" /> Join Forum
                    </button>
                  </div>
                </div>
              );
            }

            // ── Forum header ──
            const tabs = ["announcements", "community", ...(isOwner ? ["members"] : [])] as const;

            return (
              <div className="flex-1 flex flex-col min-h-0">
                {/* Forum header */}
                <div className="px-6 py-4 bg-white" style={{ borderBottom: "1px solid #E5E7EB" }}>
                  <div className="flex items-start justify-between gap-4">
                    <div className="min-w-0">
                      <div className="flex items-center gap-2 flex-wrap">
                        <h3 className="font-semibold text-base" style={{ color: "#1F3042" }}>{selectedForum.name}</h3>
                        <StatusPill status={selectedForum.status} />
                      </div>
                      <p className="text-xs mt-0.5 line-clamp-1" style={{ color: "#64748B" }}>{selectedForum.description}</p>
                      <div className="flex items-center gap-4 mt-1 text-xs" style={{ color: "#94A3B8" }}>
                        <span className="flex items-center gap-1"><Users className="w-3 h-3" />{selectedForum.memberIds.length} members</span>
                        <span className="flex items-center gap-1"><Megaphone className="w-3 h-3" />{forumAnnouncements.length} announcements</span>
                        <span className="flex items-center gap-1"><MessageSquare className="w-3 h-3" />{forumPosts.length} posts</span>
                      </div>
                    </div>

                    {/* Owner controls */}
                    {isOwner && (
                      <div className="flex items-center gap-1.5 shrink-0 flex-wrap justify-end">
                        <button onClick={() => setEditingForum(selectedForum)}
                          className="flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg text-xs font-medium transition-all"
                          style={{ border: "1px solid #D1D5DB", color: "#374151" }}
                          onMouseEnter={e => (e.currentTarget.style.borderColor = "#06B6D4")}
                          onMouseLeave={e => (e.currentTarget.style.borderColor = "#D1D5DB")}>
                          <Edit2 className="w-3 h-3" /> Edit
                        </button>

                        {selectedForum.status === "active" && (
                          <button onClick={() => setConfirmForumAction({ action: "pause", forumId: selectedForum.id })}
                            className="flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg text-xs font-medium transition-all"
                            style={{ border: "1px solid #F59E0B22", backgroundColor: "#FFF9F0", color: "#D97706" }}
                            onMouseEnter={e => (e.currentTarget.style.backgroundColor = "#FEF3C7")}
                            onMouseLeave={e => (e.currentTarget.style.backgroundColor = "#FFF9F0")}>
                            <PauseCircle className="w-3 h-3" /> Pause
                          </button>
                        )}

                        {selectedForum.status === "paused" && (
                          <button onClick={() => setConfirmForumAction({ action: "resume", forumId: selectedForum.id })}
                            className="flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg text-xs font-medium transition-all"
                            style={{ border: "1px solid #10B98122", backgroundColor: "#F0FDF4", color: "#059669" }}>
                            <PlayCircle className="w-3 h-3" /> Resume
                          </button>
                        )}

                        {selectedForum.status === "closed" && (
                          <button onClick={() => setConfirmForumAction({ action: "reopen", forumId: selectedForum.id })}
                            className="flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg text-xs font-medium"
                            style={{ border: "1px solid #10B98122", backgroundColor: "#F0FDF4", color: "#059669" }}>
                            <PlayCircle className="w-3 h-3" /> Reopen
                          </button>
                        )}

                        {(selectedForum.status === "active" || selectedForum.status === "paused") && (
                          <button onClick={() => setConfirmForumAction({ action: "close", forumId: selectedForum.id })}
                            className="flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg text-xs font-medium transition-all"
                            style={{ border: "1px solid #EF444422", backgroundColor: "#FFF5F5", color: "#EF4444" }}
                            onMouseEnter={e => (e.currentTarget.style.backgroundColor = "#FEE2E2")}
                            onMouseLeave={e => (e.currentTarget.style.backgroundColor = "#FFF5F5")}>
                            <EyeOff className="w-3 h-3" /> Close
                          </button>
                        )}

                        <button onClick={() => setConfirmForumAction({ action: "delete", forumId: selectedForum.id })}
                          className="flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg text-xs font-medium transition-all"
                          style={{ border: "1px solid #EF444440", backgroundColor: "#FFF5F5", color: "#EF4444" }}
                          onMouseEnter={e => (e.currentTarget.style.backgroundColor = "#FEE2E2")}
                          onMouseLeave={e => (e.currentTarget.style.backgroundColor = "#FFF5F5")}>
                          <Trash2 className="w-3 h-3" /> Delete
                        </button>
                      </div>
                    )}

                    {/* Customer: leave button */}
                    {!isOwner && isMember && (
                      <button onClick={() => { if (window.confirm("Leave this forum?")) leaveForum(selectedForum.id); }}
                        className="flex items-center gap-1.5 px-3 py-1.5 rounded-lg text-xs font-medium transition-all shrink-0"
                        style={{ border: "1px solid #D1D5DB", color: "#6B7280" }}
                        onMouseEnter={e => { e.currentTarget.style.borderColor = "#EF4444"; e.currentTarget.style.color = "#EF4444"; }}
                        onMouseLeave={e => { e.currentTarget.style.borderColor = "#D1D5DB"; e.currentTarget.style.color = "#6B7280"; }}>
                        <LogOut className="w-3 h-3" /> Leave Forum
                      </button>
                    )}
                  </div>

                  {/* Paused / Closed banner for customers */}
                  {!isOwner && selectedForum.status === "paused" && (
                    <div className="mt-3 flex items-center gap-2 px-3 py-2 rounded-lg text-xs"
                      style={{ backgroundColor: "#FFF9F0", border: "1px solid #FDE68A", color: "#92400E" }}>
                      <PauseCircle className="w-3.5 h-3.5 shrink-0" />
                      This forum is currently paused. You can view posts but cannot create new content.
                    </div>
                  )}

                  {/* Tabs */}
                  <div className="flex gap-0 mt-4" style={{ borderBottom: "1px solid #E5E7EB", marginBottom: "-1px" }}>
                    {tabs.map(tab => (
                      <button key={tab} onClick={() => setActiveTab(tab)}
                        className="px-4 py-2 text-sm font-medium capitalize transition-colors relative"
                        style={{
                          color: activeTab === tab ? "#06B6D4" : "#9CA3AF",
                          borderBottom: activeTab === tab ? "2px solid #06B6D4" : "2px solid transparent",
                        }}>
                        {tab === "announcements" && <span className="flex items-center gap-1.5"><Megaphone className="w-3.5 h-3.5" />Announcements</span>}
                        {tab === "community" && <span className="flex items-center gap-1.5"><MessageSquare className="w-3.5 h-3.5" />Community</span>}
                        {tab === "members" && <span className="flex items-center gap-1.5"><Users className="w-3.5 h-3.5" />Members</span>}
                      </button>
                    ))}
                  </div>
                </div>

                {/* ── TAB CONTENT ─────────────────────────────────────────── */}
                <div className="flex-1 overflow-y-auto p-5">

                  {/* ANNOUNCEMENTS TAB */}
                  {activeTab === "announcements" && (
                    <div className="flex flex-col gap-4 max-w-3xl">
                      {isOwner && (
                        <div className="rounded-xl p-4 bg-white" style={{ border: "1px solid #E5E7EB" }}>
                          <p className="text-xs font-medium mb-2" style={{ color: "#374151" }}>Post Announcement</p>
                          <textarea value={newAnn} onChange={e => setNewAnn(e.target.value)}
                            placeholder="Write an announcement for this forum…" rows={3}
                            className="w-full px-3 py-2 rounded-lg text-sm resize-none outline-none mb-2"
                            style={{ backgroundColor: "#ffffff", border: "1.5px solid #D1D5DB", color: "#000" }}
                            onFocus={e => (e.target.style.borderColor = "#06B6D4")}
                            onBlur={e => (e.target.style.borderColor = "#D1D5DB")} />
                          {annFile && (
                            <div className="flex items-center gap-2 mb-2 px-2 py-1 rounded text-xs"
                              style={{ backgroundColor: "#F0F9FF", border: "1px solid #BAE6FD", color: "#0284C7" }}>
                              <Paperclip className="w-3 h-3" /> {annFile}
                              <button onClick={() => setAnnFile(null)}><X className="w-3 h-3" /></button>
                            </div>
                          )}
                          <div className="flex items-center justify-between">
                            <div className="flex gap-2">
                              <input ref={annFileRef} type="file" className="hidden"
                                onChange={e => { const f = e.target.files?.[0]; if (f) setAnnFile(f.name); }} />
                              <button onClick={() => annFileRef.current?.click()}
                                className="flex items-center gap-1 text-xs px-2 py-1.5 rounded transition-colors"
                                style={{ color: "#6B7280", border: "1px solid #D1D5DB" }}
                                onMouseEnter={e => (e.currentTarget.style.borderColor = "#06B6D4")}
                                onMouseLeave={e => (e.currentTarget.style.borderColor = "#D1D5DB")}>
                                <Paperclip className="w-3 h-3" /> Attach
                              </button>
                            </div>
                            <button onClick={postAnnouncement} disabled={!newAnn.trim()}
                              className="flex items-center gap-2 px-4 py-2 rounded-lg text-sm font-semibold transition-all"
                              style={{ backgroundColor: newAnn.trim() ? "#06B6D4" : "#D1D5DB", color: newAnn.trim() ? "#fff" : "#9CA3AF", cursor: newAnn.trim() ? "pointer" : "not-allowed" }}>
                              <Megaphone className="w-3.5 h-3.5" /> Post Announcement
                            </button>
                          </div>
                        </div>
                      )}

                      {forumAnnouncements.length === 0 ? (
                        <div className="text-center py-12">
                          <Megaphone className="w-10 h-10 mx-auto mb-3" style={{ color: "#D1D5DB" }} />
                          <p className="text-sm" style={{ color: "#9CA3AF" }}>No announcements yet.</p>
                          {isOwner && <p className="text-xs mt-1" style={{ color: "#9CA3AF" }}>Post your first announcement above.</p>}
                        </div>
                      ) : (
                        [...forumAnnouncements].reverse().map(ann => (
                          <AnnouncementCard key={ann.id} ann={ann} isOwner={isOwner}
                            onEdit={editAnnouncement} onDelete={deleteAnnouncement} />
                        ))
                      )}
                    </div>
                  )}

                  {/* COMMUNITY TAB */}
                  {activeTab === "community" && (
                    <div className="flex flex-col gap-4 max-w-3xl">
                      {canPost && (
                        <div className="rounded-xl p-4 bg-white" style={{ border: "1px solid #E5E7EB" }}>
                          <div className="flex gap-3">
                            <Avatar name={currentUserName} role={userRole} />
                            <div className="flex-1">
                              <textarea value={newPost} onChange={e => setNewPost(e.target.value)}
                                placeholder="Share a tip, ask a question, or start a discussion…" rows={3}
                                className="w-full px-3 py-2 rounded-lg text-sm resize-none outline-none mb-2"
                                style={{ backgroundColor: "#ffffff", border: "1.5px solid #D1D5DB", color: "#000" }}
                                onFocus={e => (e.target.style.borderColor = "#06B6D4")}
                                onBlur={e => (e.target.style.borderColor = "#D1D5DB")} />
                              {postFile && (
                                <div className="flex items-center gap-2 mb-2 px-2 py-1 rounded text-xs"
                                  style={{ backgroundColor: "#F0F9FF", border: "1px solid #BAE6FD", color: "#0284C7" }}>
                                  <Paperclip className="w-3 h-3" /> {postFile}
                                  <button onClick={() => setPostFile(null)}><X className="w-3 h-3" /></button>
                                </div>
                              )}
                              <div className="flex items-center justify-between">
                                <div>
                                  <input ref={postFileRef} type="file" className="hidden"
                                    onChange={e => { const f = e.target.files?.[0]; if (f) setPostFile(f.name); }} />
                                  <button onClick={() => postFileRef.current?.click()}
                                    className="flex items-center gap-1 text-xs px-2 py-1.5 rounded transition-colors"
                                    style={{ color: "#6B7280", border: "1px solid #D1D5DB" }}
                                    onMouseEnter={e => (e.currentTarget.style.borderColor = "#06B6D4")}
                                    onMouseLeave={e => (e.currentTarget.style.borderColor = "#D1D5DB")}>
                                    <Paperclip className="w-3 h-3" /> Attach file
                                  </button>
                                </div>
                                <button onClick={submitPost} disabled={!newPost.trim()}
                                  className="flex items-center gap-2 px-4 py-2 rounded-lg text-sm font-semibold transition-all"
                                  style={{ backgroundColor: newPost.trim() ? "#06B6D4" : "#D1D5DB", color: newPost.trim() ? "#fff" : "#9CA3AF", cursor: newPost.trim() ? "pointer" : "not-allowed" }}>
                                  <Send className="w-3.5 h-3.5" /> Post
                                </button>
                              </div>
                            </div>
                          </div>
                        </div>
                      )}

                      {/* Pinned posts first, then rest */}
                      {(() => {
                        const pinned = forumPosts.filter(p => p.pinned);
                        const rest = [...forumPosts.filter(p => !p.pinned)].reverse();
                        const ordered = [...pinned, ...rest];
                        return ordered.length === 0 ? (
                          <div className="text-center py-12">
                            <MessageSquare className="w-10 h-10 mx-auto mb-3" style={{ color: "#D1D5DB" }} />
                            <p className="text-sm" style={{ color: "#9CA3AF" }}>No posts yet.</p>
                            {canPost && <p className="text-xs mt-1" style={{ color: "#9CA3AF" }}>Be the first to start a discussion.</p>}
                          </div>
                        ) : (
                          ordered.map(post => (
                            <PostCard key={post.id} post={post}
                              currentUserId={currentUserId} userRole={userRole} canPost={canPost}
                              onUpdatePost={updatePost} onDeletePost={deletePost}
                              onAddReply={addReply} onUpdateReply={updateReply} onDeleteReply={deleteReply}
                              onTogglePin={togglePin}
                            />
                          ))
                        );
                      })()}
                    </div>
                  )}

                  {/* MEMBERS TAB (owner only) */}
                  {activeTab === "members" && isOwner && (
                    <div className="max-w-2xl">
                      <div className="rounded-xl bg-white overflow-hidden" style={{ border: "1px solid #E5E7EB" }}>
                        <div className="px-4 py-3" style={{ borderBottom: "1px solid #F3F4F6" }}>
                          <h4 className="text-sm font-semibold" style={{ color: "#1F3042" }}>
                            Forum Members ({selectedForum.memberIds.length})
                          </h4>
                        </div>
                        {selectedForum.memberIds.map((memberId, i) => {
                          const isMe = memberId === currentUserId;
                          const isOwnerId = memberId === OWNER_ID;
                          const displayName = isOwnerId ? "Seagull Engine (Owner)" :
                            memberId === C1 ? "Captain James Morgan" :
                            memberId === C2 ? "Sandra Botha" : `Member ${memberId}`;
                          return (
                            <div key={memberId}
                              className="flex items-center justify-between px-4 py-3"
                              style={{ borderTop: i > 0 ? "1px solid #F3F4F6" : "none" }}>
                              <div className="flex items-center gap-3">
                                <Avatar name={displayName} role={isOwnerId ? "owner" : "customer"} size={32} />
                                <div>
                                  <div className="text-sm font-medium" style={{ color: "#1F3042" }}>
                                    {displayName}
                                    {isMe && <span className="text-xs ml-2" style={{ color: "#9CA3AF" }}>(you)</span>}
                                  </div>
                                  <div className="text-xs" style={{ color: "#9CA3AF" }}>
                                    {isOwnerId ? "Workshop Owner" : "Customer"}
                                  </div>
                                </div>
                              </div>
                              {!isOwnerId && (
                                <button
                                  onClick={() => {
                                    if (window.confirm(`Remove ${displayName} from this forum?`)) {
                                      setForums(prev => prev.map(f =>
                                        f.id === selectedForum.id
                                          ? { ...f, memberIds: f.memberIds.filter(id => id !== memberId) }
                                          : f
                                      ));
                                    }
                                  }}
                                  className="flex items-center gap-1 text-xs px-2.5 py-1.5 rounded-lg transition-colors"
                                  style={{ border: "1px solid #D1D5DB", color: "#6B7280" }}
                                  onMouseEnter={e => { e.currentTarget.style.borderColor = "#EF4444"; e.currentTarget.style.color = "#EF4444"; }}
                                  onMouseLeave={e => { e.currentTarget.style.borderColor = "#D1D5DB"; e.currentTarget.style.color = "#6B7280"; }}>
                                  <LogOut className="w-3 h-3" /> Remove
                                </button>
                              )}
                            </div>
                          );
                        })}
                      </div>
                    </div>
                  )}
                </div>
              </div>
            );
          })()}
        </div>
      </div>
    </>
  );
}
