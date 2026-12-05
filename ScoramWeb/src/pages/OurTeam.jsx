import { Link } from "react-router-dom";
import { ArrowRight, RefreshCw, Smartphone } from "lucide-react";
import LandingNavbar from "../components/landing/LandingNavbar";
import LandingFooter from "../components/landing/LandingFooter";
import Seo from "../components/seo/Seo";
import TeamMemberCard, { TeamMemberCardSkeleton } from "../components/team/TeamMemberCard";
import { useTeamMembers } from "../hooks/useTeamMembers";

// OUR TEAM -- public page at /our-team (formerly "The Vision"; /vision and /the-vision redirect here, see App.jsx).
// Layout: hero -> leadership (dynamic, from GET /api/team-members) -> "Our Vision" -> call to action.
//
// The leadership cards are NEVER hard-coded: members, their order, photos, bios and LinkedIn links are managed in
// Admin > Team Management and appear here without a code change. The number of members is not assumed anywhere.
// If the API is down the rest of the page (including the vision text below) still renders.
//
// Everything below the leadership section is editorial copy kept in the constants so it can be edited without
// touching the layout. Nothing here states a date, user count, result or credential -- keep it that way unless the
// information is verified. The three "principles" are product principles, not feature claims.

const HERO = {
  eyebrow: "The people. The purpose. The vision.",
  title: "Building the Future of Learning.",
  description:
    "A dedicated team working together to make competitive exam preparation smarter, more accessible, and more effective for every aspirant.",
};

const LEADERSHIP_SKELETONS = 4;

// The original page's opening, story and vision text, preserved as the "Our Vision" section.
const VISION = {
  eyebrow: "Our Vision",
  heading: "More Than Practice. Progress with Purpose.",
  lead:
    "Exam preparation is more than solving questions. It is about understanding your progress, learning from every attempt, and becoming better every day. SCORAM is being built to help aspirants prepare with greater clarity, confidence, and direction.",
  description:
    "We want SCORAM to help aspirants move beyond simply attempting questions. By bringing practice resources and performance insights together, we aim to help students understand their preparation and make more informed decisions about what to improve next.",
  principles: [
    { title: "Practise with purpose", text: "Make practice a consistent and meaningful part of exam preparation." },
    { title: "Understand your progress", text: "Help aspirants review their performance and recognise areas that need attention." },
    { title: "Keep moving forward", text: "Encourage continuous learning through informed practice and improvement." },
  ],
};

const STORY = {
  heading: "Why We Started SCORAM",
  paragraphs: [
    "Every aspirant puts time, effort, and hope into preparing for an exam. But preparation becomes more meaningful when students can practise consistently, understand their performance, identify areas for improvement, and track their progress.",
    "SCORAM is built around this belief. Our goal is to bring useful preparation resources and meaningful performance insights together in one place, helping aspirants make every practice session count.",
    "We are continuing to build and improve SCORAM with students' real preparation needs in mind.",
  ],
  // The four things the story says a student should be able to do, in order.
  steps: ["Practise consistently", "Understand your performance", "Identify what to improve", "Track your progress"],
};

const MESSAGES_HEADING = "In Their Words";

const CTA = {
  heading: "Be a Part of the SCORAM Journey",
  description: "Prepare smarter, stay consistent, and move closer to your goals with SCORAM.",
  primary: { label: "Start Learning", to: "/register" },
  secondary: { label: "Download App", to: "/download-app" },
};

// Staircase for the story block: first step bottom-left, last step top-right. The list is in reading order in the
// DOM; flex-col-reverse only flips it visually so it climbs.
function StoryVisual({ steps }) {
  return (
    <div className="border-l-2 border-accent-500 bg-white p-6 sm:p-8">
      <ol className="flex flex-col-reverse gap-3" aria-label="How preparation becomes more meaningful">
        {steps.map((label, i) => {
          const last = i === steps.length - 1;
          return (
            <li
              key={label}
              className="flex items-center gap-3 rounded-xl bg-slate-50 px-4 py-3.5 ring-1 ring-primary-100"
              style={{ marginLeft: `${i * 7}%` }}
            >
              <span
                aria-hidden="true"
                className={`h-3 w-3 shrink-0 rounded-full ${last ? "bg-accent-500 ring-4 ring-accent-100" : "bg-primary-500"}`}
              />
              <span className="text-[15px] font-semibold text-primary-600">{label}</span>
            </li>
          );
        })}
      </ol>
    </div>
  );
}

function LeadershipSection({ members, loading, error, reload }) {
  let body;
  if (loading) {
    // Same grid as the real cards, so nothing jumps when the data arrives.
    body = (
      <div className="grid grid-cols-1 gap-12" aria-busy="true" aria-label="Loading leadership team">
        {Array.from({ length: LEADERSHIP_SKELETONS }, (_, i) => (
          <TeamMemberCardSkeleton key={i} editorial reverse={i % 2 === 1} />
        ))}
      </div>
    );
  } else if (error) {
    body = (
      <div role="alert" className="mx-auto max-w-xl rounded-xl2 border border-primary-100 bg-surface p-8 text-center">
        <p className="text-base font-semibold text-primary-600">We couldn't load our team right now.</p>
        <p className="mt-2 text-sm text-ink-600">Please check your connection and try again.</p>
        <button
          type="button"
          onClick={reload}
          className="mt-5 inline-flex items-center gap-2 rounded-xl border border-primary-100 bg-white px-4 py-2.5 text-sm font-semibold text-primary-600 transition-colors hover:bg-primary-50"
        >
          <RefreshCw className="h-4 w-4" strokeWidth={2.25} />
          Try again
        </button>
      </div>
    );
  } else if (members.length === 0) {
    body = (
      <div className="mx-auto max-w-xl rounded-xl2 border border-primary-100 bg-surface p-8 text-center">
        <p className="text-base font-semibold text-primary-600">Our team profiles are coming soon.</p>
      </div>
    );
  } else {
    body = (
      <ul className="grid grid-cols-1 gap-12">
        {members.map((member, i) => (
          <li key={member.id}>
            <TeamMemberCard member={member} priority={i === 0} editorial reverse={i % 2 === 1} />
          </li>
        ))}
      </ul>
    );
  }

  return (
    <section className="bg-white" aria-labelledby="ot-leadership-title">
      <div className="mx-auto max-w-6xl px-4 py-14 sm:px-6 lg:px-8 lg:py-20">
        <h2 id="ot-leadership-title" className="mb-12 text-3xl font-bold tracking-tight text-primary-600 sm:text-4xl">
          The People Behind SCORAM
        </h2>
        {body}
      </div>
    </section>
  );
}

// The founders' personal messages come from the same team data (the "Message" field in Admin > Team Management).
// Hidden entirely when the API failed or nobody has one.
function MessagesBlock({ members }) {
  const withMessage = members.filter((m) => typeof m.message === "string" && m.message.trim());
  if (withMessage.length === 0) return null;
  return (
    <div className="mt-16 lg:mt-20">
      <h3 className="text-sm font-bold uppercase tracking-[0.16em] text-primary-500">{MESSAGES_HEADING}</h3>
      <ul className="mt-6 grid gap-5 md:grid-cols-2">
        {withMessage.map((m) => (
          <li key={m.id} className="border-l-2 border-accent-500 bg-white p-6">
            <figure>
              <blockquote className="text-lg font-semibold leading-snug text-ink-900">“{m.message.trim()}”</blockquote>
              <figcaption className="mt-4 text-sm text-ink-600">
                <span className="font-semibold text-primary-600">{m.fullName}</span>
                <span aria-hidden="true"> · </span>
                {m.designation}
              </figcaption>
            </figure>
          </li>
        ))}
      </ul>
    </div>
  );
}

export default function OurTeam() {
  const { members, loading, error, reload } = useTeamMembers();

  return (
    <div className="min-h-screen overflow-x-clip bg-white">
      <Seo
        title="Inside SCORAM | SCORAM"
        description="Meet the leadership team behind SCORAM, working together to make competitive exam preparation smarter, accessible, and more effective."
        path="/our-team"
      />
      <LandingNavbar />

      <main>
        {/* 1 -- Hero: deliberately light and compact */}
        <section className="border-b border-slate-100 bg-white" aria-labelledby="ot-hero-title">
          <div className="mx-auto max-w-4xl px-4 py-14 text-center sm:px-6 sm:py-16 lg:px-8 lg:py-20">
            <p className="inline-flex items-center gap-3 text-xs font-semibold uppercase tracking-[0.18em] text-accent-600">
              <span aria-hidden="true" className="h-0.5 w-8 bg-accent-500" />
              {HERO.eyebrow}
              <span aria-hidden="true" className="h-0.5 w-8 bg-accent-500" />
            </p>
            <h1
              id="ot-hero-title"
              className="mt-5 text-4xl font-bold leading-tight tracking-tight text-primary-600 sm:text-6xl"
            >
              {HERO.title}
            </h1>
            <p className="mx-auto mt-5 max-w-2xl text-base leading-8 text-ink-600 sm:text-lg">{HERO.description}</p>
          </div>
        </section>

        {/* 2 -- Leadership (dynamic) */}
        <LeadershipSection members={members} loading={loading} error={error} reload={reload} />

        {/* 3 -- Our Vision */}
        <section className="bg-slate-50" aria-labelledby="ot-vision-title">
          <div className="mx-auto max-w-6xl px-4 py-16 sm:px-6 lg:px-8 lg:py-24">
            <p className="text-xs font-semibold uppercase tracking-[0.18em] text-accent-600">{VISION.eyebrow}</p>
            <h2
              id="ot-vision-title"
              className="mt-3 max-w-3xl text-3xl font-extrabold tracking-tight text-primary-600 sm:text-4xl lg:leading-tight"
            >
              {VISION.heading}
            </h2>
            <p className="mt-5 max-w-3xl text-lg font-medium leading-8 text-ink-900">{VISION.lead}</p>
            <p className="mt-4 max-w-3xl text-base leading-8 text-ink-600 sm:text-lg">{VISION.description}</p>

            <div className="mt-12 border-t border-slate-200 pt-8"><p className="text-xs font-semibold uppercase tracking-widest text-accent-600">Our Mission</p><h3 className="mt-3 text-2xl font-bold text-primary-600">Make meaningful preparation accessible.</h3><p className="mt-3 max-w-3xl leading-8 text-ink-600">Bring practice resources and progress insights together so aspirants can learn with clarity and confidence.</p></div>
            <h3 className="mt-12 text-2xl font-bold text-primary-600">Our Core Values</h3>
            <ol className="mt-8 grid gap-10 md:grid-cols-3 md:gap-0">
              {VISION.principles.map((item, i) => {
                const last = i === VISION.principles.length - 1;
                return (
                  <li key={item.title} className="relative border-t-2 border-primary-500/25 pt-7 md:pr-10">
                    {/* node on the progress line; the last one is the goal */}
                    <span
                      aria-hidden="true"
                      className={`absolute -top-[7px] left-0 h-3 w-3 rounded-full ring-4 ring-slate-50 ${last ? "bg-accent-500" : "bg-primary-500"}`}
                    />
                    <p className="text-4xl font-extrabold leading-none tracking-tight text-primary-600">{`0${i + 1}`}</p>
                    <h3 className="mt-4 text-base font-bold uppercase tracking-wide text-primary-600">{item.title}</h3>
                    <p className="mt-2 max-w-xs text-base leading-7 text-ink-600">{item.text}</p>
                  </li>
                );
              })}
            </ol>

            <div className="mt-16 grid items-start gap-10 lg:mt-20 lg:grid-cols-12 lg:gap-14">
              <div className="lg:col-span-7">
                <h3 className="text-2xl font-extrabold tracking-tight text-primary-600 sm:text-3xl">{STORY.heading}</h3>
                <div className="mt-6 max-w-2xl space-y-5 text-base leading-8 text-ink-600 sm:text-lg">
                  {STORY.paragraphs.map((p) => (
                    <p key={p}>{p}</p>
                  ))}
                </div>
              </div>
              <div className="lg:col-span-5">
                <StoryVisual steps={STORY.steps} />
              </div>
            </div>

            {!loading && !error && <MessagesBlock members={members} />}
          </div>
        </section>

        {/* 4 -- Call to action */}
        <section className="bg-primary-600" aria-labelledby="ot-cta-title">
          <div className="mx-auto max-w-4xl px-4 py-16 text-center sm:px-6 lg:px-8 lg:py-20">
            <h2 id="ot-cta-title" className="text-3xl font-extrabold leading-tight tracking-tight text-white sm:text-4xl">
              {CTA.heading}
            </h2>
            <p className="mx-auto mt-4 max-w-2xl text-base leading-8 text-white/85 sm:text-lg">{CTA.description}</p>
            <div className="mt-8 flex flex-col items-stretch justify-center gap-3 sm:flex-row sm:items-center">
              <Link
                to={CTA.primary.to}
                className="inline-flex items-center justify-center gap-2 rounded-xl bg-accent-500 px-7 py-3.5 text-base font-bold text-primary-900  transition-colors hover:bg-accent-100 focus-visible:outline-white"
              >
                {CTA.primary.label}
                <ArrowRight className="h-4 w-4" strokeWidth={2.75} />
              </Link>
              <Link
                to={CTA.secondary.to}
                className="inline-flex items-center justify-center gap-2 rounded-xl border border-white/40 bg-transparent px-7 py-3.5 text-base font-semibold text-white transition-colors hover:bg-white/10 focus-visible:outline-white"
              >
                <Smartphone className="h-4 w-4" strokeWidth={2.25} />
                {CTA.secondary.label}
              </Link>
            </div>
          </div>
        </section>
      </main>

      <LandingFooter />
    </div>
  );
}
