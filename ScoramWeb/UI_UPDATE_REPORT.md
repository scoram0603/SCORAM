# SCORAM public UI update
- Split floating translucent navbar, right-aligned navigation and active indicator; existing accessible mobile drawer retained.
- Inside SCORAM public label and SEO heading updated; /our-team and existing legacy redirects retained.
- API-driven alternating editorial leadership rows with full biographies, existing image fallback and LinkedIn handling. Admin untouched.
- Neutral vision section, mission and values, existing story and dynamic quotes retained; compact shared footer.
- Sticky header overflow fix on public pages. Existing Inter font retained to avoid new external font dependency.
- Updated tests and added editorial layout regression test.
- Verification: TypeScript parser used for JS/JSX syntax; npm dependency installation unavailable (offline cache incomplete). Build and Vitest cannot be verified in this environment. Browser visual checks and live API checks not performed.
- Original production environment configuration retained unchanged; review before deployment.
