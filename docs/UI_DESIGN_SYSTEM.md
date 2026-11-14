# UI Design System

The interface uses the existing Academic Enterprise visual language: dark navy and purple accents, compact academic workspace navigation, restrained borders, rounded surfaces, and clear status colors. CSS variables in the layout define the primary, background, surface, text, muted, and border colors. Page styles consume shared shell variables rather than redefining the overall theme.

## Themes and forms

`MainLayout` applies the active light or dark theme. Shared `app.css` styles form controls, focus-visible outlines, validation borders, responsive page spacing, and reduced-motion behavior. Individual pages retain specialized layout rules for calendars, course forms, grades, Focus Lab, and Insights.

## Responsive behavior

The shell collapses to a mobile drawer and page CSS adjusts grids and controls at page-specific breakpoints. CSS contains compact breakpoints, but visual behavior has not been verified at every requested viewport. Record actual checks at 1920, 1366, 1024, 768, 375, and 320 CSS pixels in `FINAL_QA_REPORT.md`.

## Accessibility review

Controls include labels and many controls have accessible names. Shared styles provide visible keyboard focus; `prefers-reduced-motion` is respected. Keyboard traversal, contrast at all states, focus trapping/restoration in dialogs, and screen-reader behavior still require manual review; do not treat CSS presence as proof of WCAG conformance.
