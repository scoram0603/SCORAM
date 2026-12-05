// @vitest-environment jsdom
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import { cleanup, render, screen, waitFor, within } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, Route, Routes, Navigate } from "react-router-dom";

vi.mock("../../hooks/useSlotImage", () => ({ useSlotImage: () => ({ src: null, onError: () => {}, exhausted: true }) }));
vi.mock("../../components/landing/LandingFooter", () => ({ default: () => <footer data-testid="footer" /> }));
vi.mock("../../api/teamMembers", () => ({ getTeamMembers: vi.fn() }));

import OurTeam from "../OurTeam";
import { getTeamMembers } from "../../api/teamMembers";

const MEMBERS = [
  { id: "1", fullName: "Naman Priyadarshi", designation: "Founder", photoUrl: "/assets/team/sarvoch.jpg", biography: "Founder bio.", message: "Every meaningful idea begins with a vision.", linkedInUrl: null },
  { id: "2", fullName: "Dishu Jay", designation: "Co-founder", photoUrl: null, biography: "Co-founder bio.", message: null, linkedInUrl: null },
  { id: "3", fullName: "Raja Babu", designation: "Managing Director", photoUrl: null, biography: null, message: null, linkedInUrl: null },
  { id: "4", fullName: "Vivek Shakya", designation: "Chief Business Officer (CBO)", photoUrl: null, biography: null, message: null, linkedInUrl: null },
];

function renderPage(path = "/our-team") {
  return render(
    <MemoryRouter initialEntries={[path]}>
      <Routes>
        <Route path="our-team" element={<OurTeam />} />
        <Route path="vision" element={<Navigate to="/our-team" replace />} />
        <Route path="the-vision" element={<Navigate to="/our-team" replace />} />
      </Routes>
    </MemoryRouter>,
  );
}

beforeEach(() => vi.mocked(getTeamMembers).mockReset());
afterEach(cleanup);

describe("Inside SCORAM page", () => {
  it("has the new hero copy, in order, and sets the page title", async () => {
    vi.mocked(getTeamMembers).mockResolvedValue(MEMBERS);
    renderPage();
    expect(screen.getByText("The people. The purpose. The vision.")).toBeTruthy();
    expect(screen.getByRole("heading", { level: 1, name: "Building the Future of Learning." })).toBeTruthy();
    expect(screen.getByText(/A dedicated team working together to make competitive exam preparation smarter, more accessible, and more effective for every aspirant\./)).toBeTruthy();
    await waitFor(() => expect(document.title).toBe("Inside SCORAM | SCORAM"));
  });

  it("renders one card per member from the API, in the order given, without hard-coding the count", async () => {
    vi.mocked(getTeamMembers).mockResolvedValue(MEMBERS);
    renderPage();
    await screen.findByRole("heading", { name: "Raja Babu" });
    const names = screen.getAllByRole("heading", { level: 3 }).map((h) => h.textContent).filter((t) => MEMBERS.some((m) => m.fullName === t));
    expect(names).toEqual(MEMBERS.map((m) => m.fullName));
  });

  it("alternates editorial rows and displays the full biography", async () => {
    const biography = "Full biography. ".repeat(30);
    vi.mocked(getTeamMembers).mockResolvedValue([{ ...MEMBERS[0], biography }, MEMBERS[1]]);
    renderPage();
    const first = (await screen.findByRole("heading", { name: MEMBERS[0].fullName })).closest("article");
    const second = screen.getByRole("heading", { name: MEMBERS[1].fullName }).closest("article");
    expect(first.firstElementChild.className).toContain("md:order-2");
    expect(second.firstElementChild.className).toContain("md:order-1");
    expect(first.querySelector("[id^=team-bio-]").className).not.toContain("line-clamp");
    expect(within(first).queryByRole("button", { name: "Read more" })).toBeNull();
  });

  it("handles a different number of members (here 2) the same way", async () => {
    vi.mocked(getTeamMembers).mockResolvedValue(MEMBERS.slice(0, 2));
    renderPage();
    await screen.findByRole("heading", { name: "Dishu Jay" });
    expect(screen.queryByRole("heading", { name: "Raja Babu" })).toBeNull();
  });

  it("shows the founders' messages in Our Vision, and the preserved vision text", async () => {
    vi.mocked(getTeamMembers).mockResolvedValue(MEMBERS);
    renderPage();
    await screen.findByText(/Every meaningful idea begins with a vision\./);
    expect(screen.getByRole("heading", { level: 2, name: "More Than Practice. Progress with Purpose." })).toBeTruthy();
    expect(screen.getByText("Practise with purpose")).toBeTruthy();
    expect(screen.getByRole("heading", { name: "Why We Started SCORAM" })).toBeTruthy();
  });

  it("stays usable when the API fails: error with retry, vision and CTA still there, no messages block", async () => {
    const user = userEvent.setup();
    vi.mocked(getTeamMembers).mockRejectedValueOnce(new Error("down"));
    renderPage();
    const alert = await screen.findByRole("alert");
    expect(within(alert).getByText(/couldn't load our team/i)).toBeTruthy();
    expect(screen.getByText("Practise with purpose")).toBeTruthy();
    expect(screen.getByRole("heading", { name: "Be a Part of the SCORAM Journey" })).toBeTruthy();
    expect(screen.queryByText("In Their Words")).toBeNull();

    vi.mocked(getTeamMembers).mockResolvedValueOnce(MEMBERS);
    await user.click(within(alert).getByRole("button", { name: /try again/i }));
    await screen.findByRole("heading", { name: "Vivek Shakya" });
  });

  it("shows an empty message when nobody is active", async () => {
    vi.mocked(getTeamMembers).mockResolvedValue([]);
    renderPage();
    await screen.findByText(/profiles are coming soon/i);
  });

  it("has the CTA with the existing routes", async () => {
    vi.mocked(getTeamMembers).mockResolvedValue(MEMBERS);
    renderPage();
    expect(screen.getByText("Prepare smarter, stay consistent, and move closer to your goals with SCORAM.")).toBeTruthy();
    expect(screen.getByRole("link", { name: "Start Learning" }).getAttribute("href")).toBe("/register");
    const downloads = screen.getAllByRole("link", { name: "Download App" });
    expect(downloads.every((a) => a.getAttribute("href") === "/download-app")).toBe(true);
  });

  it.each(["/vision", "/the-vision"])("redirects the old %s URL to the Inside SCORAM page", async (path) => {
    vi.mocked(getTeamMembers).mockResolvedValue(MEMBERS);
    renderPage(path);
    expect(await screen.findByRole("heading", { level: 1, name: "Building the Future of Learning." })).toBeTruthy();
  });
});
