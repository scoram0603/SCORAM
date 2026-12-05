import { useState } from "react";
import { resolveTeamPhotoUrl, safeLinkedInUrl } from "../../config/teamMedia";

// OUR TEAM -- one leadership card. Optional parts (photo, biography, LinkedIn) are simply not rendered when empty.
// Every card has the same photo frame (4:5), so the grid never shifts when a photo loads or is missing.

const BIO_PREVIEW_CHARS = 150;

// Neutral placeholder avatar (no initials, no stock photo) shown when a member has no photo or it fails to load.
function AvatarPlaceholder({ label }) {
  return (
    <div role="img" aria-label={label} className="flex h-full w-full items-end justify-center bg-primary-50">
      <svg viewBox="0 0 120 150" className="h-[78%] w-auto text-primary-100" fill="currentColor" aria-hidden="true">
        <circle cx="60" cy="48" r="26" />
        <path d="M10 150c0-34 22-56 50-56s50 22 50 56z" />
      </svg>
    </div>
  );
}

function LinkedInGlyph() {
  return (
    <svg viewBox="0 0 24 24" className="h-4 w-4" fill="currentColor" aria-hidden="true">
      <path d="M20.45 20.45h-3.56v-5.57c0-1.33-.03-3.04-1.85-3.04-1.86 0-2.14 1.45-2.14 2.94v5.67H9.34V9h3.42v1.56h.05c.48-.9 1.64-1.85 3.37-1.85 3.6 0 4.27 2.37 4.27 5.46v6.28zM5.34 7.43a2.06 2.06 0 1 1 0-4.13 2.06 2.06 0 0 1 0 4.13zM7.12 20.45H3.56V9h3.56v11.45zM22.22 0H1.77C.79 0 0 .77 0 1.73v20.54C0 23.23.79 24 1.77 24h20.45c.98 0 1.78-.77 1.78-1.73V1.73C24 .77 23.2 0 22.22 0z" />
    </svg>
  );
}

export default function TeamMemberCard({ member, priority = false, editorial = false, reverse = false }) {
  const [failed, setFailed] = useState(false);
  const [expanded, setExpanded] = useState(false);

  const photo = failed ? null : resolveTeamPhotoUrl(member.photoUrl);
  const alt = `${member.fullName}, ${member.designation} at SCORAM`;
  const bio = typeof member.biography === "string" ? member.biography.trim() : "";
  const longBio = bio.length > BIO_PREVIEW_CHARS;
  const linkedIn = safeLinkedInUrl(member.linkedInUrl);
  const bioId = `team-bio-${member.id}`;

  return (
    <article className={editorial ? "grid items-center gap-7 border-b border-slate-200 pb-12 md:grid-cols-2 md:gap-16" : "group flex h-full flex-col overflow-hidden rounded-xl2 border border-primary-100 bg-white shadow-card transition-shadow duration-200 hover:shadow-cardHover"}>
      <div className={editorial ? `relative mx-auto aspect-[4/5] w-full max-w-[340px] overflow-hidden rounded-2xl bg-slate-100 ${reverse ? "md:order-1" : "md:order-2"}` : "relative aspect-[4/5] w-full overflow-hidden bg-primary-50"}>
        {photo ? (
          <img
            src={photo}
            alt={alt}
            loading={priority ? "eager" : "lazy"}
            decoding="async"
            onError={() => setFailed(true)}
            className="h-full w-full object-cover object-[center_20%]"
          />
        ) : (
          <AvatarPlaceholder label={alt} />
        )}
      </div>

      <div className={editorial ? `flex flex-col ${reverse ? "md:order-2" : "md:order-1"}` : "flex flex-1 flex-col p-5"}>
        <h3 className={editorial ? "text-3xl font-bold tracking-tight text-primary-600 sm:text-4xl" : "text-lg font-bold leading-snug text-primary-600"}>{member.fullName}</h3>
        <p className={editorial ? "mt-3 text-sm font-semibold uppercase tracking-widest text-accent-600" : "mt-1 text-sm font-semibold text-accent-600"}>{member.designation}</p>

        {bio && (
          <div className="mt-3">
            <p
              id={bioId}
              className={`whitespace-pre-line text-ink-600 ${editorial ? "text-base leading-8" : "text-sm leading-6"} ${editorial || expanded || !longBio ? "" : "line-clamp-4"}`}
            >
              {bio}
            </p>
            {!editorial && longBio && (
              <button
                type="button"
                onClick={() => setExpanded((v) => !v)}
                aria-expanded={expanded}
                aria-controls={bioId}
                className="mt-1.5 text-sm font-semibold text-secondary-600 hover:underline focus-visible:rounded focus-visible:outline-2 focus-visible:outline-secondary-500"
              >
                {expanded ? "Show less" : "Read more"}
              </button>
            )}
          </div>
        )}

        {linkedIn && (
          <div className="mt-auto pt-4">
            <a
              href={linkedIn}
              target="_blank"
              rel="noopener noreferrer"
              aria-label={`${member.fullName} on LinkedIn (opens in a new tab)`}
              className="inline-flex items-center gap-2 rounded-lg border border-primary-100 px-3 py-1.5 text-sm font-semibold text-primary-500 transition-colors hover:bg-primary-50 focus-visible:outline-2 focus-visible:outline-secondary-500"
            >
              <LinkedInGlyph />
              LinkedIn
            </a>
          </div>
        )}
      </div>
    </article>
  );
}

// Skeleton with the same frame as a real card, so the layout doesn't move when the data arrives.
export function TeamMemberCardSkeleton({ editorial = false, reverse = false } = {}) {
  if (editorial) return <div aria-hidden="true" className="grid items-center gap-7 border-b border-slate-200 pb-12 md:grid-cols-2 md:gap-16"><div className={`mx-auto aspect-[4/5] w-full max-w-[340px] animate-pulse rounded-2xl bg-slate-100 ${reverse ? "md:order-1" : "md:order-2"}`} /><div className={`space-y-4 ${reverse ? "md:order-2" : "md:order-1"}`}><div className="h-9 w-2/3 animate-pulse rounded bg-slate-100"/><div className="h-4 w-1/2 animate-pulse rounded bg-slate-100"/><div className="h-24 animate-pulse rounded bg-slate-100"/></div></div>;
  return (
    <div aria-hidden="true" className="flex h-full flex-col overflow-hidden rounded-xl2 border border-primary-100 bg-white">
      <div className="aspect-[4/5] w-full animate-pulse bg-primary-50" />
      <div className="space-y-3 p-5">
        <div className="h-5 w-2/3 animate-pulse rounded bg-primary-50" />
        <div className="h-4 w-1/2 animate-pulse rounded bg-primary-50" />
        <div className="h-3 w-full animate-pulse rounded bg-primary-50" />
        <div className="h-3 w-5/6 animate-pulse rounded bg-primary-50" />
      </div>
    </div>
  );
}
