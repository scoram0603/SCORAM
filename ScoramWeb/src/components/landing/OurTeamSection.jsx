import { useState } from "react";
import { useTeamMembers } from "../../hooks/useTeamMembers";
import { resolveTeamPhotoUrl } from "../../config/teamMedia";
import { Link } from "react-router-dom";
import { ArrowRight } from "lucide-react";
import ScrollReveal from "./ScrollReveal";

// Only active founders returned by the public team API, in its display order.
export function selectFounders(members) {
  return members.filter((member) => {
    const role = String(member.designation ?? "").trim().toLowerCase().replace(/[\s\-–—]/g, "");
    return role === "founder" || role === "cofounder";
  });
}

function MemberCard({ member }) {
  const [failed, setFailed] = useState(false);
  const src = resolveTeamPhotoUrl(member.photoUrl);
  const alt = `${member.fullName}, ${member.designation} at SCORAM`;
  return (
    <div className="flex flex-col items-center rounded-2xl border border-primary-100 bg-white p-6 text-center shadow-card">
      <div className="h-28 w-28 overflow-hidden rounded-full bg-primary-50 ring-4 ring-primary-100">
        {(!src || failed) ? (
          <div role="img" aria-label={alt} className="flex h-full w-full items-center justify-center bg-primary-500 text-4xl font-bold text-white">
            {member.fullName.charAt(0)}
          </div>
        ) : (
          <img
            key={src}
            src={src}
            alt={alt}
            loading="lazy"
            decoding="async"
            onError={() => setFailed(true)}
            className="h-full w-full object-cover object-[center_18%]"
          />
        )}
      </div>
      <h3 className="mt-4 text-lg font-extrabold text-ink-900">{member.fullName}</h3>
      <p className="mt-0.5 text-sm font-semibold text-teal-500">{member.designation}</p>
      {member.biography?.trim() && <p className="mt-3 max-w-xs whitespace-pre-line text-sm leading-relaxed text-ink-600">{member.biography}</p>}
    </div>
  );
}

export default function OurTeamSection() {
  const { members, loading, error, reload } = useTeamMembers();
  const founders = selectFounders(members);
  return (
    <section id="our-team" className="bg-surface py-20 lg:py-28" aria-labelledby="landing-team-title">
      <div className="mx-auto max-w-5xl px-4 sm:px-6 lg:px-8">
        <ScrollReveal className="text-center">
          <p className="text-sm font-semibold uppercase tracking-wide text-teal-500">Inside SCORAM</p>
          <h2 id="landing-team-title" className="mt-2 text-3xl font-extrabold tracking-tight text-ink-900 sm:text-4xl">
            Built with a Purpose. Driven by Aspirants.
          </h2>
          <p className="mx-auto mt-4 max-w-2xl text-[15px] leading-relaxed text-ink-600">
            Different strengths, one shared mission: helping aspirants prepare smarter.
          </p>
        </ScrollReveal>

        <div className="mx-auto mt-10 grid max-w-3xl grid-cols-1 gap-6 sm:grid-cols-2">
          {loading && <p role="status" className="col-span-full text-center text-ink-600">Loading leadership profiles…</p>}
          {error && <div role="alert" className="col-span-full text-center text-ink-600">Unable to load leadership profiles. <button type="button" onClick={reload} className="font-semibold text-primary-600 underline">Try again</button></div>}
          {!loading && !error && founders.length === 0 && <p className="col-span-full text-center text-ink-600">Leadership profiles are coming soon.</p>}
          {!loading && !error && founders.map((m, i) => (
            <ScrollReveal key={m.id} delay={i * 120}>
              <MemberCard key={`${m.id}:${m.photoUrl}`} member={m} />
            </ScrollReveal>
          ))}
        </div>

        <ScrollReveal className="mt-10 text-center">
          <Link
            to="/our-team"
            className="inline-flex items-center gap-2 rounded-xl2 bg-primary-600 px-6 py-3 text-sm font-semibold text-white transition-colors hover:bg-primary-700"
          >
            Meet the team
            <ArrowRight className="h-4 w-4" strokeWidth={2.5} />
          </Link>
        </ScrollReveal>
      </div>
    </section>
  );
}
