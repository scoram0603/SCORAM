// @vitest-environment jsdom
import { afterEach, describe, expect, it, vi } from "vitest";
import { cleanup, render, screen, within } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, Route, Routes } from "react-router-dom";

// The navbar's logo comes from the admin-managed landing content; here it just falls back to the bundled default.
vi.mock("../../../hooks/useSlotImage", () => ({ useSlotImage: () => ({ src: null, onError: () => {}, exhausted: true }) }));

import LandingNavbar from "../LandingNavbar";
import { navLinks } from "../../../data/landingContent";

function renderAt(path = "/") {
  return render(
    <MemoryRouter initialEntries={[path]}>
      <Routes>
        <Route path="*" element={<LandingNavbar />} />
      </Routes>
    </MemoryRouter>,
  );
}

afterEach(cleanup);

const REMOVED = ["PYP Practice", "PYQs", "Tests", "Mock Tests", "Quizzes", "Community", "Pricing", "The Vision"];

describe("navLinks", () => {
  it("is just Home and Inside SCORAM, pointing at /our-team", () => {
    expect(navLinks.map((l) => l.label)).toEqual(["Home", "Inside SCORAM"]);
    expect(navLinks[1].to).toBe("/our-team");
  });
});

describe("LandingNavbar", () => {
  it("shows Home and Inside SCORAM plus Login, Download App and Register, and none of the removed items", () => {
    renderAt("/");
    const nav = screen.getByRole("navigation", { name: "Main" });
    ["Home", "Inside SCORAM", "Login", "Download App", "Register"].forEach((label) =>
      expect(within(nav).getByRole("link", { name: label })).toBeTruthy());
    REMOVED.forEach((label) => expect(screen.queryByRole("link", { name: label })).toBeNull());
  });

  it("links Login, Download App and Register to the existing routes", () => {
    renderAt("/");
    const nav = screen.getByRole("navigation", { name: "Main" });
    expect(within(nav).getByRole("link", { name: "Login" }).getAttribute("href")).toBe("/login");
    expect(within(nav).getByRole("link", { name: "Download App" }).getAttribute("href")).toBe("/download-app");
    expect(within(nav).getByRole("link", { name: "Register" }).getAttribute("href")).toBe("/register");
    expect(within(nav).getByRole("link", { name: "Inside SCORAM" }).getAttribute("href")).toBe("/our-team");
  });

  it("marks the current page", () => {
    renderAt("/our-team");
    const nav = screen.getByRole("navigation", { name: "Main" });
    expect(within(nav).getByRole("link", { name: "Inside SCORAM" }).getAttribute("aria-current")).toBe("page");
    expect(within(nav).getByRole("link", { name: "Home" }).getAttribute("aria-current")).toBeNull();
  });

  it("opens the mobile drawer with the five items, closes on Escape and after navigating", async () => {
    const user = userEvent.setup();
    renderAt("/");
    const toggle = screen.getByRole("button", { name: "Open menu" });
    expect(toggle.getAttribute("aria-expanded")).toBe("false");

    await user.click(toggle);
    const drawer = screen.getByRole("dialog", { name: "Main menu" });
    ["Home", "Inside SCORAM", "Login", "Download App", "Register"].forEach((label) =>
      expect(within(drawer).getByRole("link", { name: label })).toBeTruthy());

    await user.keyboard("{Escape}");
    expect(screen.getByRole("button", { name: "Open menu" }).getAttribute("aria-expanded")).toBe("false");

    await user.click(screen.getByRole("button", { name: "Open menu" }));
    await user.click(within(screen.getByRole("dialog", { name: "Main menu" })).getByRole("link", { name: "Inside SCORAM" }));
    expect(screen.getByRole("button", { name: "Open menu" }).getAttribute("aria-expanded")).toBe("false");
  });
});
