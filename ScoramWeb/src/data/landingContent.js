// LANDING PAGE CONTENT -- all editable marketing copy lives here, separate from the section
// components in src/components/landing/. Edit this file to change wording; edit the components
// to change layout/behavior.
//
// Student testimonials are NOT kept here: the "Students Preparing with SCORAM" section renders live,
// moderator-approved reviews from the API (see TestimonialsSection.jsx) and never falls back to sample quotes.

import {
  FileClock,
  Layers,
  Timer,
  ClipboardCheck,
  Zap,
  Users,
  UserPlus,
  Target,
  TrendingUp,
  Trophy,
} from "lucide-react";

// PUBLIC NAVBAR -- intentionally just these two destinations (the account actions Login / Download App / Register are
// buttons in LandingNavbar). Only the navbar changed: the product pages (PYP Practice, PYQs, Tests, Mock Tests,
// Quizzes, Community), their routes and APIs, and the pricing / FAQ content on the landing page all still exist, and
// the product pages are still linked from the footer (footerLinks below).
export const navLinks = [
  { label: "Home", href: "#top" },
  { label: "Inside SCORAM", to: "/our-team" },
];

export const footerLinks = {
  quick: [
    { label: "Login", to: "/login" },
    { label: "Register", to: "/register" },
    { label: "Download App", to: "/download-app" },
    { label: "Home", href: "#top" },
    { label: "PYP Practice", to: "/pyq" },
    { label: "PYQs", to: "/question-bank" },
    { label: "Tests", to: "/tests" },
    { label: "Mock Tests", to: "/tests/mock" },
    { label: "Quizzes", to: "/quizzes" },
    { label: "Smart Progress", href: "#smart-progress" },
    { label: "Inside SCORAM", to: "/our-team" },
  ],
  community: [
    { label: "Group Chat", to: "/chat" },
    { label: "Discussions", to: "/discussions" },
    { label: "Leaderboard", to: "/leaderboard" },
    { label: "Rate SCORAM", to: "/rate-scoram" },
  ],
  support: [
    { label: "Help Center", href: "#faq" },
    { label: "Contact Us", href: "mailto:info@scoram.in" },
    { label: "Privacy Policy", to: "/privacy-policy" },
    { label: "Terms & Conditions", to: "/terms-and-conditions" },
    { label: "Delete Account", to: "/delete-account" },
  ],
};

// Legal/support routes (/privacy-policy, /terms-and-conditions, /delete-account) are live -- see
// App.jsx and config/legal.js.

export const features = [
  {
    icon: FileClock,
    title: "PYP Practice",
    description: "Practice real previous-year papers under real exam conditions.",
  },
  {
    icon: Layers,
    title: "PYQs",
    description: "Practice topic-wise questions with detailed, multi-method solutions.",
  },
  {
    icon: Timer,
    title: "Tests",
    description: "Timed exam-wise practice that mirrors the real test experience.",
  },
  {
    icon: ClipboardCheck,
    title: "Mock Tests",
    description: "Full-length mock tests that simulate the actual exam environment.",
  },
  {
    icon: Zap,
    title: "Quizzes",
    description: "Quick topic-wise challenges to sharpen weak areas and build streaks.",
  },
  {
    icon: Users,
    title: "Community",
    description: "Discuss questions, ask doubts, and learn together with other students.",
  },
];

export const howItWorks = [
  { step: "01", icon: UserPlus, title: "Create Account", description: "Sign up for free and set up your profile in under a minute." },
  { step: "02", icon: Target, title: "Choose Your Exam", description: "Pick the exams you're preparing for from SCORAM's exam list." },
  { step: "03", icon: TrendingUp, title: "Practice & Learn", description: "Solve questions, attempt tests, and discuss with the community." },
  { step: "04", icon: Trophy, title: "Track Progress & Score Higher", description: "Watch your accuracy and streaks improve as you keep practicing." },
];

export const faqs = [
  {
    question: "What is SCORAM?",
    answer: "SCORAM is an all-in-one platform for competitive and government exam preparation — previous year papers, a topic-wise question bank, practice and mock tests, quizzes, and a student discussion community, all in one place.",
  },
  {
    question: "Which exams are supported?",
    answer: "SCORAM covers a growing list of competitive and government exams. You can browse the full, current list on the Popular Exams section above or in PYQs.",
  },
  {
    question: "What is PYP Practice?",
    answer: "PYP Practice lets you attempt full previous-year papers as a single timed test, so you experience the real exam pattern instead of solving questions one at a time.",
  },
  {
    question: "What is PYQs?",
    answer: "PYQs is SCORAM's topic-wise question library — filter by subject, topic, exam, or year, and see multiple solving methods and discussions on each question.",
  },
  {
    question: "Can I discuss questions with other students?",
    answer: "Yes. Every question supports discussion, and SCORAM also has group chat rooms and direct messages so you can learn alongside other students, not alone.",
  },
  {
    question: "Is SCORAM available on mobile?",
    answer: "SCORAM's web app is fully responsive and works on any mobile browser. A dedicated mobile app is in progress — see the app section above.",
  },
  {
    question: "How do I create an account?",
    answer: "Tap \"Sign Up\", enter your details and a username, and you're ready to start practicing — it takes less than a minute.",
  },
  {
    question: "Is SCORAM free to use?",
    answer: "Yes — you can create a free account and start practicing right away.",
  },
];
