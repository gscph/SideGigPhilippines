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

## 2. Me page: a real page title, and Save only when there is something to save

- **Before:** the Me tab's title was a small `h6` while Inbox and the other tabs use the big bold `h4`; the
  Seeker's name box had a full-width filled Save button that sat greyed out almost all the time, taking the
  screen's one filled-button slot for nothing.
- **After:** both Me pages open with the same big `h4` title as every other tab (`MePage`, skeleton). Save appears
  only once the name was changed, and after saving it turns into a small green "Saved" check (`role="status"`).
- **Why:** Airbnb's Profile tab opens on a big bold title like its other tabs; a disabled primary button reads as
  "something is wrong here". Code: `MobileAppTheme/Components/Shared/MePage.razor`, `Seeker/SeekerMePage.razor`.

## 3. Home sections: a heading and "Show all", like Airbnb

- **Before:** each home section (Messages, To rate, the worker's home sections) had its title as a link with a `›`
  and, beside it, a second chevron that folded the section away (Slack style): two arrows that look alike but do
  different things, and a linked title that screen readers did not hear as a heading.
- **After:** a bold `h2` heading on the left and, when the section has its own page, an underlined "Show all" /
  "Tingnan lahat" on the right (`CommonCopy.ShowAll`, the same link style as "Show all N reviews" on a profile). No
  folding: home sections are short, and nobody looks for a hide button on a home screen.
- **Why:** Airbnb's home rows are a heading plus "Show all"; one control, one meaning. Code:
  `MobileAppTheme/Components/Shared/HomeSection` (skeleton, so both sides' homes get it).
