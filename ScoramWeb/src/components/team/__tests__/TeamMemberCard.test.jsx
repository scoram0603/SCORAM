// @vitest-environment jsdom
import { afterEach, describe, expect, it } from "vitest";
import { cleanup, fireEvent, render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import TeamMemberCard from "../TeamMemberCard";
import { safeLinkedInUrl } from "../../../config/teamMedia";

afterEach(cleanup);

const base = { id: "1", fullName: "Vivek Shakya", designation: "Chief Business Officer (CBO)", photoUrl: null, biography: null, message: null, linkedInUrl: null };

describe("TeamMemberCard", () => {
  it("renders name, designation and a placeholder avatar, and no empty optional fields", () => {
    const { container } = render(<TeamMemberCard member={base} />);
    expect(screen.getByRole("heading", { name: "Vivek Shakya" })).toBeTruthy();
    expect(screen.getByText("Chief Business Officer (CBO)")).toBeTruthy();
    expect(screen.getByRole("img", { name: /Vivek Shakya, Chief Business Officer \(CBO\) at SCORAM/ })).toBeTruthy();
    expect(container.querySelector("img")).toBeNull();
    expect(container.querySelector("a")).toBeNull();
    expect(screen.queryByRole("button")).toBeNull();
  });

  it("renders a lazy, described photo and falls back to the placeholder if it fails to load", () => {
    const { container } = render(<TeamMemberCard member={{ ...base, photoUrl: "/assets/team/sarvoch.jpg" }} />);
    const img = container.querySelector("img");
    expect(img.getAttribute("src")).toBe("/assets/team/sarvoch.jpg");
    expect(img.getAttribute("loading")).toBe("lazy");
    expect(img.getAttribute("alt")).toMatch(/Vivek Shakya/);
    fireEvent.error(img);
    expect(container.querySelector("img")).toBeNull();
  });

  it("never loads a photo URL outside the allowed locations", () => {
    const { container } = render(<TeamMemberCard member={{ ...base, photoUrl: "https://evil.example.com/x.jpg" }} />);
    expect(container.querySelector("img")).toBeNull();
  });

  it("shows a short bio in full and clamps a long one behind Read more", async () => {
    const user = userEvent.setup();
    const { rerender } = render(<TeamMemberCard member={{ ...base, biography: "Short bio." }} />);
    expect(screen.getByText("Short bio.")).toBeTruthy();
    expect(screen.queryByRole("button", { name: "Read more" })).toBeNull();

    const long = "word ".repeat(80).trim();
    rerender(<TeamMemberCard member={{ ...base, biography: long }} />);
    const button = screen.getByRole("button", { name: "Read more" });
    expect(button.getAttribute("aria-expanded")).toBe("false");
    await user.click(button);
    expect(screen.getByRole("button", { name: "Show less" }).getAttribute("aria-expanded")).toBe("true");
  });

  it("links LinkedIn safely and ignores anything that is not a https linkedin.com address", () => {
    const { container, rerender } = render(<TeamMemberCard member={{ ...base, linkedInUrl: "https://www.linkedin.com/in/vivek" }} />);
    const a = container.querySelector("a");
    expect(a.getAttribute("href")).toBe("https://www.linkedin.com/in/vivek");
    expect(a.getAttribute("target")).toBe("_blank");
    expect(a.getAttribute("rel")).toContain("noopener");
    rerender(<TeamMemberCard member={{ ...base, linkedInUrl: "javascript:alert(1)" }} />);
    expect(container.querySelector("a")).toBeNull();
  });
});

describe("safeLinkedInUrl", () => {
  it("accepts https linkedin hosts only", () => {
    expect(safeLinkedInUrl("https://linkedin.com/in/x")).toBe("https://linkedin.com/in/x");
    expect(safeLinkedInUrl("http://linkedin.com/in/x")).toBeNull();
    expect(safeLinkedInUrl("https://linkedin.com.evil.com/in/x")).toBeNull();
    expect(safeLinkedInUrl("not a url")).toBeNull();
    expect(safeLinkedInUrl(null)).toBeNull();
  });
});
