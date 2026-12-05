import { describe, expect, it } from "vitest";
import {
  DEFAULT_LIMITS, filterTeamMembers, isValidLinkedInUrl, nextDisplayOrder, validatePhotoFile, validateTeamMemberForm,
} from "../teamMemberForm";

const valid = { fullName: "Raja Babu", designation: "Managing Director", biography: "", message: "", linkedInUrl: "", displayOrder: "3", isActive: true };
const file = (name, size = 1000, type = "image/png") => ({ name, size, type });

describe("validateTeamMemberForm", () => {
  it("accepts the minimum (name, designation, order, status; no photo)", () => {
    expect(validateTeamMemberForm(valid, null)).toEqual({});
  });
  it("requires name and designation", () => {
    const e = validateTeamMemberForm({ ...valid, fullName: "  ", designation: "" }, null);
    expect(e.fullName).toMatch(/required/);
    expect(e.designation).toMatch(/required/);
  });
  it("enforces lengths", () => {
    expect(validateTeamMemberForm({ ...valid, fullName: "a".repeat(121) }, null).fullName).toMatch(/120/);
    expect(validateTeamMemberForm({ ...valid, biography: "a".repeat(1001) }, null).biography).toMatch(/1000/);
    expect(validateTeamMemberForm({ ...valid, message: "a".repeat(301) }, null).message).toMatch(/300/);
  });
  it("rejects markup and control characters", () => {
    expect(validateTeamMemberForm({ ...valid, fullName: "<b>x</b>" }, null).fullName).toBeTruthy();
    expect(validateTeamMemberForm({ ...valid, biography: "hi <script>x</script>" }, null).biography).toBeTruthy();
    expect(validateTeamMemberForm({ ...valid, biography: "line one\nline two" }, null).biography).toBeUndefined();
  });
  it("validates display order", () => {
    expect(validateTeamMemberForm({ ...valid, displayOrder: "" }, null).displayOrder).toMatch(/required/);
    expect(validateTeamMemberForm({ ...valid, displayOrder: "-1" }, null).displayOrder).toBeTruthy();
    expect(validateTeamMemberForm({ ...valid, displayOrder: "1.5" }, null).displayOrder).toBeTruthy();
    expect(validateTeamMemberForm({ ...valid, displayOrder: "10000" }, null).displayOrder).toBeTruthy();
    expect(validateTeamMemberForm({ ...valid, displayOrder: "0" }, null).displayOrder).toBeUndefined();
  });
  it("requires an explicit active status", () => {
    expect(validateTeamMemberForm({ ...valid, isActive: undefined }, null).isActive).toBeTruthy();
  });
  it("includes the photo check", () => {
    expect(validateTeamMemberForm(valid, file("x.gif")).photo).toBeTruthy();
    expect(validateTeamMemberForm(valid, file("x.png")).photo).toBeUndefined();
  });
});

describe("isValidLinkedInUrl", () => {
  it("accepts empty and real LinkedIn profile addresses", () => {
    ["", "  ", "https://www.linkedin.com/in/raja-babu", "https://linkedin.com/in/x", "linkedin.com/in/x", "www.linkedin.com/in/x", "https://in.linkedin.com/in/x/"].forEach((v) =>
      expect(isValidLinkedInUrl(v), v).toBe(true));
  });
  it("rejects other hosts, schemes and look-alikes", () => {
    [
      "https://evil.com/in/x", "https://linkedin.com.evil.com/in/x", "https://notlinkedin.com/in/x", "javascript:alert(1)",
      "data:text/html,x", "ftp://linkedin.com/in/x", "https://linkedin.com", "https://linkedin.com/", "https://user:pw@linkedin.com/in/x",
      "https://linkedin.com:8443/in/x", "https://linkedin.com/in/x y", "https://linkedin.com/<script>",
    ].forEach((v) => expect(isValidLinkedInUrl(v), v).toBe(false));
  });
});

describe("validatePhotoFile", () => {
  it("accepts jpg, jpeg, png and webp (any case) within the size limit", () => {
    ["a.jpg", "a.JPEG", "a.png", "a.WebP"].forEach((n) => expect(validatePhotoFile(file(n, 100, ""))).toBeNull());
  });
  it("rejects other extensions, wrong MIME, empty and oversize files", () => {
    expect(validatePhotoFile(file("a.svg", 100, "image/svg+xml"))).toBeTruthy();
    expect(validatePhotoFile(file("a.png", 100, "image/gif"))).toBeTruthy();
    expect(validatePhotoFile(file("a.png", 0))).toBeTruthy();
    expect(validatePhotoFile(file("a.png", DEFAULT_LIMITS.maxPhotoBytes + 1))).toMatch(/5 MB/);
    expect(validatePhotoFile(file("a.png", DEFAULT_LIMITS.maxPhotoBytes))).toBeNull();
  });
  it("treats no file as fine (the photo is optional)", () => {
    expect(validatePhotoFile(null)).toBeNull();
  });
});

describe("list helpers", () => {
  const items = [
    { id: "1", fullName: "Naman Priyadarshi", designation: "Founder", displayOrder: 1, isActive: true },
    { id: "2", fullName: "Dishu Jay", designation: "Co-founder", displayOrder: 2, isActive: true },
    { id: "3", fullName: "Raja Babu", designation: "Managing Director", displayOrder: 3, isActive: false },
  ];
  it("nextDisplayOrder is one after the highest", () => {
    expect(nextDisplayOrder([])).toBe(1);
    expect(nextDisplayOrder(items)).toBe(4);
  });
  it("searches name and designation, filters status and sorts by order", () => {
    expect(filterTeamMembers([...items], { search: "director" }).map((m) => m.id)).toEqual(["3"]);
    expect(filterTeamMembers([...items], { search: "JAY" }).map((m) => m.id)).toEqual(["2"]);
    expect(filterTeamMembers([...items], { status: "inactive" }).map((m) => m.id)).toEqual(["3"]);
    expect(filterTeamMembers([...items], { status: "active", sort: "order-desc" }).map((m) => m.id)).toEqual(["2", "1"]);
  });
});
