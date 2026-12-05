import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { useApiQuery } from "../../hooks/useApiQuery";
import { Search, Plus, Pencil, Trash2, Eye, EyeOff, User, Loader2, Users, ImagePlus, X, RefreshCw } from "lucide-react";
import { useAdminAuth } from "../context/AdminAuthContext";
import {
  listTeamMembers, createTeamMember, updateTeamMember, setTeamMemberStatus, deleteTeamMember,
} from "../api/teamMembers";
import { PageHeader, Card, Button, Alert, FormField, Select, TextInput, TextArea, friendlyError } from "../components/AdminUI";
import ConfirmDialog from "../components/ConfirmDialog";
import { resolveTeamPhotoUrl } from "../../config/teamMedia";
import {
  DEFAULT_LIMITS, PHOTO_ACCEPT, validateTeamMemberForm, validatePhotoFile, nextDisplayOrder, filterTeamMembers,
} from "../lib/teamMemberForm";

// Admin > Team Management: the leadership members shown on the public Our Team page (/our-team).
// Changes are live on the website immediately (the public list is cached for at most a minute) -- no deploy needed.
// Server-side permission: ManageTeam. Every change is audited by the API.

function formatDate(iso) {
  if (!iso) return "—";
  return new Date(iso).toLocaleString("en-IN", { day: "numeric", month: "short", year: "numeric", hour: "2-digit", minute: "2-digit" });
}

function Thumb({ photoUrl, name, size = "h-10 w-10" }) {
  const [failed, setFailed] = useState(false);
  const src = failed ? null : resolveTeamPhotoUrl(photoUrl);
  return (
    <span className={`flex ${size} shrink-0 items-center justify-center overflow-hidden rounded-full bg-primary-50 text-primary-400`}>
      {src ? (
        <img src={src} alt={`${name} photo`} loading="lazy" onError={() => setFailed(true)} className="h-full w-full object-cover" />
      ) : (
        <User className="h-5 w-5" strokeWidth={2} aria-label="No photo" />
      )}
    </span>
  );
}

function ActiveBadge({ active }) {
  return (
    <span className={`rounded-full px-2.5 py-1 text-xs font-semibold ${active ? "bg-mint-50 text-mint-500" : "bg-ink-400/10 text-ink-600"}`}>
      {active ? "Active" : "Inactive"}
    </span>
  );
}

function FieldError({ id, children }) {
  if (!children) return null;
  return <p id={id} role="alert" className="mt-1 text-xs font-medium text-red-600">{children}</p>;
}

function toFormValues(member, items) {
  if (!member) {
    return { fullName: "", designation: "", biography: "", message: "", linkedInUrl: "", displayOrder: String(nextDisplayOrder(items)), isActive: true };
  }
  return {
    fullName: member.fullName,
    designation: member.designation,
    biography: member.biography ?? "",
    message: member.message ?? "",
    linkedInUrl: member.linkedInUrl ?? "",
    displayOrder: String(member.displayOrder),
    isActive: member.isActive,
  };
}

// Add / edit dialog. The photo is optional and previewed before it is uploaded; a failed save keeps the dialog open
// (and the previous details and photo on the server).
function MemberFormDialog({ member, items, limits, onClose, onSaved }) {
  const { token } = useAdminAuth();
  const editing = Boolean(member);
  const [values, setValues] = useState(() => toFormValues(member, items));
  const [photo, setPhoto] = useState(null);
  const [previewUrl, setPreviewUrl] = useState(null);
  const [removePhoto, setRemovePhoto] = useState(false);
  const [errors, setErrors] = useState({});
  const [serverError, setServerError] = useState(null);
  const [saving, setSaving] = useState(false);
  const firstRef = useRef(null);
  const fileRef = useRef(null);

  useEffect(() => { firstRef.current?.focus(); }, []);

  useEffect(() => {
    const onKey = (e) => { if (e.key === "Escape" && !saving) onClose(); };
    window.addEventListener("keydown", onKey);
    return () => window.removeEventListener("keydown", onKey);
  }, [saving, onClose]);

  // The preview is an object URL created when a file is chosen; it is revoked when replaced and when the dialog closes.
  const previewRef = useRef(null);
  useEffect(() => () => { if (previewRef.current) URL.revokeObjectURL(previewRef.current); }, []);
  function setChosenPhoto(file) {
    if (previewRef.current) URL.revokeObjectURL(previewRef.current);
    previewRef.current = file ? URL.createObjectURL(file) : null;
    setPhoto(file);
    setPreviewUrl(previewRef.current);
  }

  function setField(key, value) {
    setValues((v) => ({ ...v, [key]: value }));
    setErrors((e) => (e[key] ? { ...e, [key]: undefined } : e));
  }

  function pickPhoto(file) {
    if (!file) return;
    const error = validatePhotoFile(file, limits);
    if (error) {
      setErrors((e) => ({ ...e, photo: error }));
      if (fileRef.current) fileRef.current.value = "";
      return;
    }
    setErrors((e) => ({ ...e, photo: undefined }));
    setChosenPhoto(file);
    setRemovePhoto(false);
  }

  function clearChosenPhoto() {
    setChosenPhoto(null);
    setErrors((e) => ({ ...e, photo: undefined }));
    if (fileRef.current) fileRef.current.value = "";
  }

  async function submit(event) {
    event.preventDefault();
    if (saving) return;
    const found = validateTeamMemberForm(values, photo, limits);
    if (Object.keys(found).length > 0) {
      setErrors(found);
      document.getElementById(`team-field-${Object.keys(found)[0]}`)?.focus();
      return;
    }
    setSaving(true);
    setServerError(null);
    const payload = { ...values, displayOrder: Number(values.displayOrder) };
    try {
      const saved = editing
        ? await updateTeamMember(token, member.id, payload, { photo, removePhoto })
        : await createTeamMember(token, payload, { photo });
      onSaved(saved, editing);
    } catch (err) {
      setServerError(friendlyError(err));
      setSaving(false);
    }
  }

  const currentPhoto = !removePhoto && !photo ? member?.photoUrl : null;
  const showsPhoto = Boolean(previewUrl || (currentPhoto && resolveTeamPhotoUrl(currentPhoto)));
  const bioCount = values.biography.length;

  return (
    <div className="fixed inset-0 z-50 flex items-start justify-center overflow-y-auto p-4 sm:items-center" role="dialog" aria-modal="true" aria-labelledby="team-form-title">
      <button type="button" className="fixed inset-0 bg-black/50" aria-label="Close" onClick={() => !saving && onClose()} tabIndex={-1} />
      <form onSubmit={submit} noValidate className="relative my-4 w-full max-w-2xl rounded-xl2 bg-white p-5 shadow-xl sm:p-6">
        <div className="flex items-start justify-between gap-3">
          <h2 id="team-form-title" className="text-base font-extrabold text-ink-900">{editing ? "Edit team member" : "Add team member"}</h2>
          <button type="button" onClick={onClose} disabled={saving} aria-label="Close" className="rounded-lg p-1 text-ink-400 hover:bg-primary-50 hover:text-ink-600">
            <X className="h-5 w-5" strokeWidth={2.25} />
          </button>
        </div>

        {serverError && <div className="mt-4"><Alert>{serverError}</Alert></div>}

        <div className="mt-4 grid gap-4 sm:grid-cols-2">
          <div>
            <FormField label="Full name *">
              <TextInput id="team-field-fullName" ref={firstRef} value={values.fullName} maxLength={limits.fullName} onChange={(e) => setField("fullName", e.target.value)}
                aria-invalid={Boolean(errors.fullName)} aria-describedby={errors.fullName ? "err-fullName" : undefined} autoComplete="off" />
            </FormField>
            <FieldError id="err-fullName">{errors.fullName}</FieldError>
          </div>
          <div>
            <FormField label="Designation *">
              <TextInput id="team-field-designation" value={values.designation} maxLength={limits.designation} onChange={(e) => setField("designation", e.target.value)}
                aria-invalid={Boolean(errors.designation)} aria-describedby={errors.designation ? "err-designation" : undefined} autoComplete="off" />
            </FormField>
            <FieldError id="err-designation">{errors.designation}</FieldError>
          </div>
          <div>
            <FormField label="Display order *" hint="Lower numbers appear first on the public page.">
              <TextInput id="team-field-displayOrder" type="number" inputMode="numeric" min={limits.minDisplayOrder} max={limits.maxDisplayOrder} step={1}
                value={values.displayOrder} onChange={(e) => setField("displayOrder", e.target.value)}
                aria-invalid={Boolean(errors.displayOrder)} aria-describedby={errors.displayOrder ? "err-displayOrder" : undefined} />
            </FormField>
            <FieldError id="err-displayOrder">{errors.displayOrder}</FieldError>
          </div>
          <div>
            <FormField label="Status *" hint="Inactive members are hidden from the public page.">
              <Select id="team-field-isActive" value={values.isActive ? "active" : "inactive"} onChange={(e) => setField("isActive", e.target.value === "active")}>
                <option value="active">Active</option>
                <option value="inactive">Inactive</option>
              </Select>
            </FormField>
          </div>
          <div className="sm:col-span-2">
            <FormField label="LinkedIn URL" hint="Optional. Example: https://www.linkedin.com/in/your-name">
              <TextInput id="team-field-linkedInUrl" type="text" inputMode="url" value={values.linkedInUrl} maxLength={limits.linkedInUrl}
                onChange={(e) => setField("linkedInUrl", e.target.value)} placeholder="https://www.linkedin.com/in/…"
                aria-invalid={Boolean(errors.linkedInUrl)} aria-describedby={errors.linkedInUrl ? "err-linkedInUrl" : undefined} autoComplete="off" />
            </FormField>
            <FieldError id="err-linkedInUrl">{errors.linkedInUrl}</FieldError>
          </div>
          <div className="sm:col-span-2">
            <FormField label="Short biography" hint={`Optional. ${bioCount}/${limits.biography} characters. Plain text only.`}>
              <TextArea id="team-field-biography" rows={4} value={values.biography} maxLength={limits.biography}
                onChange={(e) => setField("biography", e.target.value)}
                aria-invalid={Boolean(errors.biography)} aria-describedby={errors.biography ? "err-biography" : undefined} />
            </FormField>
            <FieldError id="err-biography">{errors.biography}</FieldError>
          </div>
          <div className="sm:col-span-2">
            <FormField label="Personal message" hint={`Optional. A one-line message shown in the "Our Vision" section of the public page. ${values.message.length}/${limits.message} characters.`}>
              <TextArea id="team-field-message" rows={2} value={values.message} maxLength={limits.message}
                onChange={(e) => setField("message", e.target.value)}
                aria-invalid={Boolean(errors.message)} aria-describedby={errors.message ? "err-message" : undefined} />
            </FormField>
            <FieldError id="err-message">{errors.message}</FieldError>
          </div>

          <div className="sm:col-span-2">
            <span className="mb-1 block text-xs font-semibold text-ink-600">Profile photo</span>
            <div className="flex flex-wrap items-center gap-4">
              <span className="flex h-24 w-20 shrink-0 items-center justify-center overflow-hidden rounded-xl2 bg-primary-50 text-primary-100 ring-1 ring-primary-100">
                {showsPhoto ? (
                  <img src={previewUrl || resolveTeamPhotoUrl(currentPhoto)} alt={previewUrl ? "Selected photo preview" : "Current photo"} className="h-full w-full object-cover" />
                ) : (
                  <User className="h-10 w-10" strokeWidth={1.5} aria-hidden="true" />
                )}
              </span>
              <div className="min-w-0 flex-1 space-y-2">
                <label className="flex w-fit cursor-pointer items-center gap-2 rounded-xl2 border border-dashed border-primary-100 bg-white px-3.5 py-2.5 text-sm text-ink-600 hover:border-secondary-500 focus-within:border-secondary-500">
                  <ImagePlus className="h-4 w-4 text-ink-400" strokeWidth={2} />
                  <span className="truncate">{photo ? photo.name : showsPhoto ? "Replace photo" : "Choose a photo"}</span>
                  <input id="team-field-photo" ref={fileRef} type="file" accept={PHOTO_ACCEPT} className="sr-only" onChange={(e) => pickPhoto(e.target.files?.[0] || null)} />
                </label>
                <p className="text-xs text-ink-400">Optional. JPG, JPEG, PNG or WebP, up to {Math.round(limits.maxPhotoBytes / (1024 * 1024))} MB. Without one, a neutral avatar is shown.</p>
                {photo && (
                  <button type="button" onClick={clearChosenPhoto} className="text-xs font-semibold text-secondary-600 hover:underline">Discard selected photo</button>
                )}
                {editing && member.photoUrl && !photo && (
                  <label className="flex items-center gap-2 text-xs text-ink-600">
                    <input type="checkbox" checked={removePhoto} onChange={(e) => setRemovePhoto(e.target.checked)} />
                    Remove the current photo
                  </label>
                )}
              </div>
            </div>
            <FieldError id="err-photo">{errors.photo}</FieldError>
          </div>
        </div>

        <div className="mt-6 flex justify-end gap-2">
          <button type="button" onClick={onClose} disabled={saving} className="rounded-xl2 px-4 py-2.5 text-sm font-semibold text-ink-600 hover:bg-primary-50 disabled:opacity-60">
            Cancel
          </button>
          <Button type="submit" isLoading={saving}>{saving ? "Saving…" : editing ? "Save changes" : "Add member"}</Button>
        </div>
      </form>
    </div>
  );
}

function RowActionButton({ label, onClick, disabled, danger, children }) {
  return (
    <button
      type="button"
      onClick={onClick}
      disabled={disabled}
      aria-label={label}
      title={label}
      className={`rounded-lg p-2 transition-colors disabled:opacity-50 ${danger ? "text-red-600 hover:bg-red-50" : "text-ink-600 hover:bg-primary-50"}`}
    >
      {children}
    </button>
  );
}

export default function TeamManagement() {
  const { token } = useAdminAuth();

  // { items, total, activeCount, inactiveCount, limits }. useApiQuery keeps the previous list on screen while it
  // refetches after an add / edit / delete and ignores out-of-date responses.
  const query = useApiQuery((signal) => listTeamMembers(token, { signal }), [token]);
  const data = query.data;
  const loading = query.loading;
  const error = query.error ? friendlyError(query.error) : null;
  const reload = query.reload;

  const [search, setSearch] = useState("");
  const [status, setStatus] = useState("all");
  const [sort, setSort] = useState("order-asc");

  const [notice, setNotice] = useState(null);
  const [busyId, setBusyId] = useState(null);
  const [form, setForm] = useState(null); // { member } -- member null = add
  const [confirmDelete, setConfirmDelete] = useState(null);

  const items = useMemo(() => data?.items ?? [], [data]);
  const limits = { ...DEFAULT_LIMITS, ...(data?.limits ?? {}) };
  const rows = useMemo(() => filterTeamMembers([...items], { search, status, sort }), [items, search, status, sort]);
  const hasFilters = search.trim() !== "" || status !== "all";

  async function toggleStatus(member) {
    setBusyId(member.id);
    setNotice(null);
    try {
      await setTeamMemberStatus(token, member.id, !member.isActive);
      setNotice({ type: "success", message: `${member.fullName} is now ${member.isActive ? "inactive and hidden from" : "active and shown on"} the public page.` });
      reload();
    } catch (err) {
      setNotice({ type: "error", message: friendlyError(err) });
    } finally {
      setBusyId(null);
    }
  }

  async function confirmRemove() {
    const member = confirmDelete;
    await deleteTeamMember(token, member.id); // a failure is shown inside the dialog, which stays open
    setNotice({ type: "success", message: `${member.fullName} was deleted.` });
    setConfirmDelete(null);
    reload();
  }

  function handleSaved(saved, wasEditing) {
    setForm(null);
    setNotice({ type: "success", message: `${saved?.fullName ?? "Team member"} was ${wasEditing ? "updated" : "added"}.` });
    reload();
  }

  const closeForm = useCallback(() => setForm(null), []);

  return (
    <div>
      <PageHeader
        title="Team Management"
        subtitle="Leadership members shown on the public Our Team page. Changes go live without a code change."
        action={<Button onClick={() => { setNotice(null); setForm({ member: null }); }} disabled={loading && !data}><Plus className="h-4 w-4" strokeWidth={2.5} />Add member</Button>}
      />

      <div className="space-y-4 p-6">
        {notice && <Alert type={notice.type}>{notice.message}</Alert>}

        {data && (
          <p className="text-xs text-ink-400">
            {data.total} member{data.total === 1 ? "" : "s"} · <span className="font-semibold text-ink-600">{data.activeCount} active</span> · {data.inactiveCount} inactive
          </p>
        )}

        <Card>
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-3">
            <label className="relative block">
              <span className="sr-only">Search by name or designation</span>
              <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-ink-400" strokeWidth={2} />
              <TextInput value={search} onChange={(e) => setSearch(e.target.value)} placeholder="Search name or designation" className="pl-9" />
            </label>
            <Select aria-label="Filter by status" value={status} onChange={(e) => setStatus(e.target.value)}>
              <option value="all">All statuses</option>
              <option value="active">Active</option>
              <option value="inactive">Inactive</option>
            </Select>
            <Select aria-label="Sort" value={sort} onChange={(e) => setSort(e.target.value)}>
              <option value="order-asc">Display order: first to last</option>
              <option value="order-desc">Display order: last to first</option>
            </Select>
          </div>
        </Card>

        {error && !data ? (
          <Card>
            <div className="flex flex-col items-center gap-3 py-8 text-center">
              <Alert>{error}</Alert>
              <Button variant="secondary" onClick={reload}><RefreshCw className="h-4 w-4" strokeWidth={2.25} />Try again</Button>
            </div>
          </Card>
        ) : (
          <Card className="!p-0 overflow-hidden">
            {error && <div className="p-4"><Alert>{error}</Alert></div>}
            <div className="overflow-x-auto">
              <table className="w-full min-w-[760px] text-left text-sm">
                <thead className="border-b border-primary-100 bg-primary-50/60 text-xs font-semibold uppercase tracking-wide text-ink-400">
                  <tr>
                    <th scope="col" className="px-4 py-3">Photo</th>
                    <th scope="col" className="px-4 py-3">Full name</th>
                    <th scope="col" className="px-4 py-3">Designation</th>
                    <th scope="col" className="px-4 py-3">Order</th>
                    <th scope="col" className="px-4 py-3">Status</th>
                    <th scope="col" className="px-4 py-3">Last updated</th>
                    <th scope="col" className="px-4 py-3 text-right">Actions</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-primary-100">
                  {loading && !data && Array.from({ length: 4 }, (_, i) => (
                    <tr key={i} aria-hidden="true">
                      {Array.from({ length: 7 }, (_, c) => (
                        <td key={c} className="px-4 py-4"><div className="h-4 animate-pulse rounded bg-primary-50" /></td>
                      ))}
                    </tr>
                  ))}
                  {rows.map((m) => (
                    <tr key={m.id} className={m.isActive ? "" : "bg-surface/60"}>
                      <td className="px-4 py-3"><Thumb photoUrl={m.photoUrl} name={m.fullName} /></td>
                      <td className="px-4 py-3 font-semibold text-ink-900">{m.fullName}</td>
                      <td className="px-4 py-3 text-ink-600">{m.designation}</td>
                      <td className="px-4 py-3 tabular-nums text-ink-600">{m.displayOrder}</td>
                      <td className="px-4 py-3"><ActiveBadge active={m.isActive} /></td>
                      <td className="whitespace-nowrap px-4 py-3 text-xs text-ink-400">{formatDate(m.updatedAt)}</td>
                      <td className="px-4 py-3">
                        <div className="flex items-center justify-end gap-0.5">
                          <RowActionButton label={`Edit ${m.fullName}`} onClick={() => { setNotice(null); setForm({ member: m }); }} disabled={busyId === m.id}>
                            <Pencil className="h-4 w-4" strokeWidth={2.25} />
                          </RowActionButton>
                          <RowActionButton label={m.isActive ? `Deactivate ${m.fullName}` : `Activate ${m.fullName}`} onClick={() => toggleStatus(m)} disabled={busyId === m.id}>
                            {busyId === m.id ? <Loader2 className="h-4 w-4 animate-spin" strokeWidth={2.25} /> : m.isActive ? <EyeOff className="h-4 w-4" strokeWidth={2.25} /> : <Eye className="h-4 w-4" strokeWidth={2.25} />}
                          </RowActionButton>
                          <RowActionButton label={`Delete ${m.fullName}`} danger onClick={() => { setNotice(null); setConfirmDelete(m); }} disabled={busyId === m.id}>
                            <Trash2 className="h-4 w-4" strokeWidth={2.25} />
                          </RowActionButton>
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>

            {data && rows.length === 0 && (
              <div className="flex flex-col items-center gap-2 px-4 py-12 text-center">
                <Users className="h-8 w-8 text-ink-400" strokeWidth={1.75} aria-hidden="true" />
                {hasFilters ? (
                  <>
                    <p className="text-sm font-semibold text-ink-900">No team members match your filters.</p>
                    <Button variant="secondary" onClick={() => { setSearch(""); setStatus("all"); }}>Clear filters</Button>
                  </>
                ) : (
                  <>
                    <p className="text-sm font-semibold text-ink-900">No team members yet.</p>
                    <p className="text-xs text-ink-400">Add the first member to show them on the Our Team page.</p>
                  </>
                )}
              </div>
            )}
          </Card>
        )}
      </div>

      {form && (
        <MemberFormDialog member={form.member} items={items} limits={limits} onClose={closeForm} onSaved={handleSaved} />
      )}

      <ConfirmDialog
        open={Boolean(confirmDelete)}
        danger
        title="Delete team member?"
        message={confirmDelete && (
          <>
            <strong>{confirmDelete.fullName}</strong> will be removed from the Our Team page and their uploaded photo will be deleted. This can't be undone.
            To hide them temporarily instead, choose Deactivate.
          </>
        )}
        confirmLabel="Delete"
        onConfirm={confirmRemove}
        onCancel={() => setConfirmDelete(null)}
      />
    </div>
  );
}
