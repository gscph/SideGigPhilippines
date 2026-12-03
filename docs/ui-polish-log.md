# UI polish log

One focused UI/UX improvement per iteration of the polish loop (branch `ui/polish-loop`), aiming at the
Airbnb-level look in CLAUDE.md. Each entry: the screen, what changed, why. Later iterations pick something not
listed here.

## 1. Seeker home: the search pill reads like Airbnb's

- **Before:** one outlined pill, a search icon and "Start your search", centered.
- **After:** a two-line pill: "Start your search" in ink over a gray "Any service · Angono · Any time" (the town
  the search would use), left-aligned with the icon, the same shape as the results' summary pill
  (`SearchSummaryPill`), so home and results read as one search.
- **Why:** Airbnb's pill tells you what the search covers before you tap; ours said nothing about the town, the
  one thing the launch town pre-picks. Code: `Seeker/SearchPill`, `SearchSheetText.HomeNote`,
  `Copy.SheetAnyService`; test in `SearchSheetTests`.
