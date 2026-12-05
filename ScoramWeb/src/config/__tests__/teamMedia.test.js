import { describe, expect, it } from "vitest";
import { resolveTeamPhotoUrl } from "../teamMedia";

const API = "https://api.example.com";

describe("resolveTeamPhotoUrl", () => {
  it("puts the API origin in front of an uploaded team photo", () => {
    expect(resolveTeamPhotoUrl("/uploads/team-members/3f2c1a9e-0000-4000-8000-000000000001.jpg", API)).toBe(
      `${API}/uploads/team-members/3f2c1a9e-0000-4000-8000-000000000001.jpg`,
    );
  });
  it("leaves a bundled website photo on the page's own origin", () => {
    expect(resolveTeamPhotoUrl("/assets/team/sarvoch.jpg", API)).toBe("/assets/team/sarvoch.jpg");
  });
  it("returns null for no photo", () => {
    expect(resolveTeamPhotoUrl(null, API)).toBeNull();
    expect(resolveTeamPhotoUrl(undefined, API)).toBeNull();
    expect(resolveTeamPhotoUrl("", API)).toBeNull();
    expect(resolveTeamPhotoUrl(42, API)).toBeNull();
  });
  it("refuses external, traversal, scheme and other-folder values", () => {
    [
      "https://evil.example.com/x.jpg",
      "//evil.example.com/x.jpg",
      "javascript:alert(1)",
      "data:image/png;base64,AAAA",
      "/uploads/team-members/../landing/logo.png",
      "/uploads/landing/logo.png",
      "/uploads/team-members/nested/x.jpg",
      "/uploads/team-members/x.svg",
      "/assets/team/../../secret.jpg",
      "/assets/other/x.jpg",
    ].forEach((v) => expect(resolveTeamPhotoUrl(v, API), v).toBeNull());
  });
});
