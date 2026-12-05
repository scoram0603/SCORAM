import { useCallback, useEffect, useRef, useState } from "react";
import { Link, useLocation } from "react-router-dom";
import { Menu, X, Smartphone } from "lucide-react";
import defaultLogo from "../../assets/scoram-logo-horizontal.png";
import { navLinks } from "../../data/landingContent";
import LandingLink from "./LandingLink";
import { useSlotImage } from "../../hooks/useSlotImage";
import { normalizeLandingHref } from "../../utils/scrollNav";

// PUBLIC NAVBAR
//   desktop (lg and up):  logo | Home  Inside SCORAM | Login  [Download App]  [Register]
//   below lg:             logo | hamburger -> drawer with Home, Inside SCORAM, Login, Download App, Register
// The centre links come from navLinks (data/landingContent.js). Login / Download App / Register stay real routes
// (/login, /download-app, /register) with plain-text anchors so search engines can read them as primary actions.
// Nothing here reads the signed-in state -- the landing/legal pages are the same for everyone, as before.

const DESKTOP_LINK = "relative whitespace-nowrap rounded-full px-3.5 py-2 text-[15px] font-medium transition-colors";
const DRAWER_LINK = "block rounded-xl px-3 py-3 text-[15px] font-medium transition-colors";

// A link is "current" when it points at the page we are on. "Home" is the landing page ("/").
function useIsCurrent() {
  const { pathname } = useLocation();
  return (item) => {
    const target = normalizeLandingHref(item.to ?? item.href);
    const path = typeof target === "string" ? target.split("#")[0] || "/" : "";
    return path === pathname;
  };
}

function DesktopNavItem({ item, current }) {
  return (
    <LandingLink
      item={item}
      aria-current={current ? "page" : undefined}
      className={`${DESKTOP_LINK} ${
        current ? "text-primary-600 after:absolute after:bottom-0.5 after:left-1/2 after:h-1 after:w-1 after:-translate-x-1/2 after:rounded-full after:bg-accent-500" : "text-ink-600 hover:bg-surface hover:text-primary-600"
      }`}
    />
  );
}

export default function LandingNavbar() {
  // The drawer is open only for the page it was opened on, so whatever way of navigating (link, back button) is
  // used, it can never stay open on the next page. (Stored as the pathname it was opened at -- no effect needed.)
  const { pathname } = useLocation();
  const [openedAt, setOpenedAt] = useState(null);
  const drawerOpen = openedAt === pathname;
  const setDrawerOpen = useCallback(
    (next) => setOpenedAt((current) => ((typeof next === "function" ? next(current === pathname) : next) ? pathname : null)),
    [pathname],
  );
  const isCurrent = useIsCurrent();
  const menuButtonRef = useRef(null);
  const closeButtonRef = useRef(null);
  const drawerRef = useRef(null);
  const wasOpen = useRef(false);
  // Admin-managed logo with a centralised fallback to the bundled default (never a broken image).
  const { src: logoSrc, onError: onLogoError } = useSlotImage("logo");
  const logo = logoSrc || defaultLogo;

  const closeDrawer = useCallback(() => setDrawerOpen(false), [setDrawerOpen]);

  // Lock body scroll while the mobile drawer is open.
  useEffect(() => {
    document.body.style.overflow = drawerOpen ? "hidden" : "";
    return () => {
      document.body.style.overflow = "";
    };
  }, [drawerOpen]);

  // Keyboard: Esc closes, Tab stays inside the open drawer; focus moves into the drawer on open and back to the
  // menu button on close.
  useEffect(() => {
    if (drawerOpen) {
      wasOpen.current = true;
      closeButtonRef.current?.focus();
    } else if (wasOpen.current) {
      wasOpen.current = false;
      menuButtonRef.current?.focus();
    }
    if (!drawerOpen) return undefined;

    function onKeyDown(event) {
      if (event.key === "Escape") {
        setDrawerOpen(false);
        return;
      }
      if (event.key !== "Tab" || !drawerRef.current) return;
      const focusable = drawerRef.current.querySelectorAll("a[href], button:not([disabled])");
      if (focusable.length === 0) return;
      const first = focusable[0];
      const last = focusable[focusable.length - 1];
      if (event.shiftKey && document.activeElement === first) {
        event.preventDefault();
        last.focus();
      } else if (!event.shiftKey && document.activeElement === last) {
        event.preventDefault();
        first.focus();
      }
    }
    document.addEventListener("keydown", onKeyDown);
    return () => document.removeEventListener("keydown", onKeyDown);
  }, [drawerOpen, setDrawerOpen]);

  return (
    <>
      <header id="top" className="sticky top-0 z-40 pointer-events-none">
        <nav
          className="mx-auto flex min-h-[80px] max-w-7xl items-center justify-between gap-4 px-4 py-3 sm:px-6 lg:min-h-[96px] lg:px-8"
          aria-label="Main"
        >
          <LandingLink item={{ to: "/" }} className="pointer-events-auto flex shrink-0 items-center rounded-2xl border border-slate-200/70 bg-white/90 px-3 py-2 shadow-sm backdrop-blur-xl" aria-label="SCORAM home">
            <img src={logo} onError={onLogoError} alt="SCORAM — Learn, Discuss, Score" className="h-9 w-auto lg:h-11" />
          </LandingLink>

          {/* Independent floating navigation capsule, aligned right. */}
          <div className="pointer-events-auto hidden items-center gap-1 rounded-full border border-slate-200/80 bg-white/85 p-2 shadow-sm backdrop-blur-xl lg:flex">
            {navLinks.map((item) => (
              <DesktopNavItem key={item.label} item={item} current={isCurrent(item)} />
            ))}

            <Link
              to="/login"
              className="whitespace-nowrap rounded-lg px-3.5 py-2 text-sm font-semibold text-primary-600 transition-colors hover:bg-surface"
            >
              Login
            </Link>
            <Link
              to="/download-app"
              className="flex items-center gap-1.5 whitespace-nowrap rounded-full bg-slate-100 px-4 py-2.5 text-sm font-semibold text-primary-500 transition-colors hover:bg-primary-50"
            >
              <Smartphone className="h-4 w-4" strokeWidth={2.25} aria-hidden="true" />
              Download App
            </Link>
            <Link
              to="/register"
              className="whitespace-nowrap rounded-full bg-primary-600 px-5 py-2.5 text-sm font-semibold text-white transition-colors hover:bg-primary-600"
            >
              Register
            </Link>
          </div>

          {/* Hidden at exactly the breakpoint where the desktop links take over (lg), so there is never a width
              with neither a hamburger nor visible links. */}
          <button
            ref={menuButtonRef}
            type="button"
            onClick={() => setDrawerOpen((open) => !open)}
            aria-label={drawerOpen ? "Close menu" : "Open menu"}
            aria-expanded={drawerOpen}
            aria-controls="landing-mobile-menu"
            className="pointer-events-auto flex h-11 w-11 items-center justify-center rounded-full border border-slate-200 bg-white/90 text-primary-600 shadow-sm backdrop-blur-xl lg:hidden"
          >
            {drawerOpen ? <X className="h-5 w-5" strokeWidth={2.25} /> : <Menu className="h-5 w-5" strokeWidth={2.25} />}
          </button>
        </nav>
      </header>

      {/* Mobile drawer -- deliberately a SIBLING of <header>, not nested in it: an ancestor with backdrop-filter
          would become the containing block of this `position: fixed` drawer on iOS Safari and confine it to the
          header's height. `inert` while closed keeps its links out of the tab order and away from screen readers. */}
      <div
        id="landing-mobile-menu"
        inert={!drawerOpen}
        className={`fixed inset-0 z-50 transition-opacity lg:hidden ${
          drawerOpen ? "pointer-events-auto opacity-100" : "pointer-events-none opacity-0"
        }`}
      >
        <div className="absolute inset-0 bg-primary-900/50" onClick={closeDrawer} aria-hidden="true" />
        <div
          ref={drawerRef}
          role="dialog"
          aria-modal="true"
          aria-label="Main menu"
          className={`absolute right-0 top-0 flex h-full w-[82%] max-w-sm flex-col bg-white shadow-cardHover transition-transform duration-300 ${
            drawerOpen ? "translate-x-0" : "translate-x-full"
          }`}
        >
          <div className="flex items-center justify-between border-b border-primary-100 px-5 py-4">
            <img src={logo} onError={onLogoError} alt="SCORAM" className="h-8 w-auto" />
            <button
              ref={closeButtonRef}
              type="button"
              onClick={closeDrawer}
              aria-label="Close menu"
              className="flex h-9 w-9 items-center justify-center rounded-xl text-ink-600 hover:bg-surface"
            >
              <X className="h-5 w-5" strokeWidth={2.25} />
            </button>
          </div>

          <div className="flex flex-1 flex-col gap-1 overflow-y-auto px-3 py-4">
            {navLinks.map((item) => {
              const current = isCurrent(item);
              return (
                <LandingLink
                  key={item.label}
                  item={item}
                  onClick={closeDrawer}
                  aria-current={current ? "page" : undefined}
                  className={`${DRAWER_LINK} ${current ? "bg-primary-50 text-primary-600" : "text-ink-900 hover:bg-surface"}`}
                />
              );
            })}
            <Link to="/login" onClick={closeDrawer} className={`${DRAWER_LINK} text-ink-900 hover:bg-surface`}>
              Login
            </Link>
          </div>

          <div className="flex flex-col gap-2 border-t border-primary-100 p-4 safe-bottom">
            <Link
              to="/download-app"
              onClick={closeDrawer}
              className="flex items-center justify-center gap-2 rounded-xl border border-primary-500 bg-white px-4 py-3 text-center text-sm font-semibold text-primary-500"
            >
              <Smartphone className="h-4 w-4" strokeWidth={2.25} aria-hidden="true" />
              Download App
            </Link>
            <Link
              to="/register"
              onClick={closeDrawer}
              className="rounded-xl bg-primary-500 px-4 py-3 text-center text-sm font-semibold text-white"
            >
              Register
            </Link>
          </div>
        </div>
      </div>
    </>
  );
}
