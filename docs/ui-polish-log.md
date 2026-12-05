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

## 4. Inbox: an unread chat stands out at a glance

- **Before:** an unread chat had a red dot and its last message a little heavier, but its name and time looked the
  same as a read one (the code's own note promised a bold name), so a full Inbox read as one gray list.
- **After:** an unread row's name, time and last message are bold and in ink; read rows stay regular with gray time
  and message (`ChatRow`, both sides' Inboxes and the home "Messages" section). The last message keeps one size
  (`body2`) either way, so rows don't jump in height. New skeleton helper `.app-strong` in "MudBlazor gaps".
- **Why:** Airbnb's and every mail app's Inbox show unread by weight, not only by a dot, which is easy to miss for
  people who scan quickly. Code: `Components/Chats/ChatRow`, `mobile-app-theme.css`.

## 5. No results: a clear title and a next step

- **Before:** a search with nobody found showed one gray line, "No Kuyas here yet… soon!", which promised nothing
  real and said nothing about what to do; the post card under it had no lead-in.
- **After:** a bold "No Kuyas here yet" / "Wala pang Kuya dito" (honorific kept) over a gray "Try another service,
  or post what you need done below." (`Copy.ResultsEmptyHint`), then the post card. The skeleton `EmptyState`
  gained an optional `Title` for empty screens that need a next step (offline it still says only "No internet").
  Checked on the emulator (Aircon Technician in Angono).
- **Why:** an empty screen is an invitation to act; Airbnb's no-results screen is a bold "No exact matches" plus
  what to change. Code: `MobileAppTheme/Components/Shared/EmptyState`, `Search/SearchPage.razor`,
  `Copy.ResultsEmpty` / `ResultsEmptyHint`, `HonorificsTests`.

## 6. My posts: each post shows its own job's picture

- **Before:** every post on the household's Post tab opened with the same megaphone, so a list of posts read as
  copies of one card, while the worker saw the same posts with each job's own picture.
- **After:** a post with no photo shows its service's picture (a plug for Electrical, sparkles for Aircon
  cleaning; the plus for "Others"), the same on both sides. `PostThumb` takes the `ServiceId` and has no megaphone
  default any more, so no new screen can forget it. Checked on the emulator.
- **Why:** Airbnb lists lead with the thing's own picture; a picture per job lets people who read little tell posts
  apart at a glance. Code: `Components/Shared/PostThumb`, its five callers in `JobPosts/`, docs/architecture.md.

## 7. Chat box: the round gray pill it was meant to be

- **Before:** the chat's message box showed a gray outline with 12px corners around a rounder gray fill, next to a
  fully round Send: two shapes that don't match. The CSS asked for no outline and 24px corners, but MudBlazor 9's
  own rule (`.mud-input.mud-input-outlined .mud-input-outlined-border`, three classes) outweighed ours (two
  classes), so it never applied. The search box's `app-pill-input` / `app-search-pill` borders had the same bug.
- **After:** those selectors repeat `.mud-input.mud-input-outlined`, so they win: the chat box is one soft gray
  rounded pill with no outline, matching Send (checked on the emulator); the focus outline is the hairline it was
  meant to be. A comment in the CSS says why the selectors look long.
- **Why:** Messenger's and Airbnb's message boxes are one calm pill; a box inside a box looks broken. Code:
  `MobileAppTheme/wwwroot/mobile-app-theme.css`.
- **Found, not fixed yet:** on the emulator, with the keyboard open the pinned chat box sits behind the keyboard
  (the page does not shrink), so you can't see what you type. Not caused by this change; next iteration's job.

## 8. The keyboard never covers the chat box (Android)

- **Before:** on Android 15+ (seen on the API 36 emulator) the keyboard opened over the app without shrinking it:
  the chat's pinned box, and any sticky Next button, sat behind the keyboard, so people typed blind. Android
  draws apps edge to edge from 15 and stops resizing them for the keyboard, and MAUI's
  `SafeAreaRegions.SoftInput` on `MainPage` did not shrink the `BlazorWebView` either (the WebView kept its full
  height, 136–2337 px, with the keyboard up).
- **After:** `Platforms/Android/KeyboardSpace` reads the keyboard's height from the window insets on each layout
  pass and gives the WebView that much bottom margin (less the navigation bar the safe area already leaves out),
  then 0 when the keyboard closes. With the keyboard up the WebView is 136–1518 px and the chat box sits right on
  top of the keyboard; closed, it is back to 2337. `MainPage` keeps only the `Container` safe area.
- **Why:** a box you can't see while typing is the worst chat bug there is; every top app keeps the composer on the
  keyboard. Code: `Platforms/Android/KeyboardSpace.cs`, `MainPage.xaml.cs`, CLAUDE.md theming line. Not yet seen on
  a real phone (the A15 was unplugged); iOS unchanged (its WebView does this itself).

## 9. Worker profile: full screen, like an Airbnb listing

- **Before:** the profile sat inside the tab shell: the app bar (logo, version, avatar) on top, then a second row
  with Back and Report; at the bottom, the price + Contact bar stacked on the tab bar. Two headers and two footers
  took about a third of the screen, and the work-photo cover started under the app bar instead of at the top.
- **After:** `/pro/{id}` is full screen outside the tab shell, like the chat and a worker's request page: one row
  with Back and Report (or the cover with them on the photo), and only the price + Contact bar pinned to the bottom
  (`ProfileFooter`, `sticky-footer`). The page now does the tab layout's sign-in check and workspace load itself.
  Checked on the emulator: opening from a chat and Back to it.
- **Why:** Airbnb's listing page hides the tabs so the photos and the one action (Reserve) own the screen; ours is
  Contact. Code: `Search/PublicProfilePage`, `Search/ProfileFooter`, CLAUDE.md, docs/architecture.md.

## 10. Recent searches: each row shows its job's picture

- **Before:** every recent search on Seeker home opened with the same gray clock icon, so three rows read as one
  repeated line, right under trade tiles and a post card that each have their own picture.
- **After:** each row leads with its job's own picture (the trade's when the search had no job, the plus for
  "Others") in the same soft gray rounded tile as the post card above it (`category-icon`), then the job and the
  town; "Post" stays on the right. Checked on the emulator (Aircon cleaning, Pest Control, Aircon Technician).
- **Why:** Airbnb's recent searches lead with a picture of the place, not a generic history icon; a picture per job
  lets people who read little find their last search at a glance. Code: `Seeker/RecentSearchRow`.
- **Merged first:** origin/main's skeleton loading (#146); the full-screen profile (iteration 9) now shows
  `ProfileSkeleton` while it loads.

## 11. Me tab: one plain title on both sides, "Profile"

- **Before:** the household's Me tab was titled "Your Account" (Title Case, and the same English in Taglish), while
  the worker's Me tab was titled with a whole sentence, "This is how customers will see you": two tabs in the same
  place with two kinds of title, neither in the sentence case every other screen uses.
- **After:** both open with "Profile" / "Profile mo" (`Copy.AccountTitle`). On the worker side the sentence stays as
  a gray caption right above the card it describes (`ProMePage`). Checked on the Galaxy A15 (household side).
- **Why:** Airbnb's tab title is the tab's name, one short word; the explanation belongs next to the thing it
  explains. Code: `Copy.AccountTitle`, `Professional/ProMePage.razor`.

## 12. Empty Inbox: a clear title, and one button at a time

- **Before:** an empty household Inbox showed one gray line ("No messages yet. Find a skilled worker and tap
  Contact."), then a filled "Find a Skilled Worker" button that sat outside the empty state. Offline, the line turned
  into "No internet" + an outlined Try again, and the filled Find button stayed under it: two buttons pulling
  different ways, the louder one useless without a connection.
- **After:** both Inboxes open on a bold "No messages yet" / "Wala pang message" over a gray next step
  (`Copy.InboxEmptyTitle`, `InboxEmpty`, `ProInboxEmpty`). The skeleton `EmptyState` gained a `ChildContent` slot
  for the next-step button, shown only while online; the household Inbox puts its Find button there. Offline the
  screen shows only Try again. Checked offline on the Galaxy A15 (its Wi-Fi blocks the API).
- **Why:** an empty screen should say what's empty and offer one clear next step, like Airbnb's empty Messages tab;
  offering a search that can't load is a dead end. Code: `MobileAppTheme/Components/Shared/EmptyState`,
  `Inbox/InboxPage`, `Professional/ProInboxPage`, `Copy.cs`, MobileAppTheme README.

## 13. Post tab: the big button where it helps, a quiet one once posts are there

- **Before:** a full-width filled "Post what you need" sat under the title on every visit: above an empty list's
  gray line, above "No internet", and above posts whose own cards carry the screen's main action ("See N offers"),
  so the tab often had two filled buttons.
- **After:** with no posts, the empty state says "Nothing posted yet" / "Wala ka pang post" over what to do and
  carries the filled button itself (`EmptyState` child, from iteration 12), hidden offline where only Try again
  helps. With posts, the same button is outlined in ink above the list. Checked offline on the Galaxy A15.
- **Why:** Airbnb's empty Trips tab is a title, one line and one button; once there is content, the content leads.
  One filled button per screen (CLAUDE.md). Code: `JobPosts/MyPostsPage.razor`, `Copy.PostsEmptyTitle` /
  `PostsEmpty`.

## 14. Worker home: "Show all" only when there is something to show

- **Before:** each of the worker home's sections (Newest near you, Recent messages, Latest reviews) had an underlined
  "Show all" even when it held nothing but its empty line, so a new worker's home read as three links to three more
  empty screens.
- **After:** a section links "Show all" only once it has rows (`ProfessionalHome` passes `Href` only then; the
  skeleton `HomeSection` doc says to leave it null while empty). The tabs still reach every full page. Checked on the
  Galaxy A15 (a new worker's home: headings and their empty lines, no links).
- **Why:** Airbnb shows "Show all" only over a row of items; a link to an empty page is a dead end that teaches
  people to ignore links. Code: `Professional/ProfessionalHome.razor`, `MobileAppTheme/Components/Shared/HomeSection`.
- **Seen, not changed:** offline, these empty lines still say "Nothing near you right now" instead of "No internet"
  (they are plain text, not `EmptyState`). A later iteration.

## 15. Worker home offline: no more "nothing here" that isn't true

- **Before:** offline, the worker home's empty sections still said "Nothing near you right now", "They show up here
  when a customer messages you" and "No reviews yet": a failed read comes back empty, so a worker with customers
  waiting was told they had none (seen in iteration 14).
- **After:** the skeleton `EmptyState` has a `Compact` mode, one gray line with no picture for a section inside a
  page. Offline it says "Couldn't load. It comes back when you're online." / "Hindi na-load. Babalik 'to pag online
  ka na." (`CommonCopy.SectionOffline`) with no button, and reloads the section by itself when the connection is
  back (`OnRetry`: the feed, chats and reviews). The worker home's three empty lines use it. A first try with the full
  "No internet…" line plus an underlined Try again under each section was honest but read as three alarms under a
  strip that already says offline, so it was cut to one quiet line. Checked offline on the Galaxy A15.
- **Why:** an empty state must never lie; Airbnb's offline home says it can't load, not that you have no trips. Code:
  `MobileAppTheme/Components/Shared/EmptyState`, `CommonCopy.SectionOffline`, `Professional/ProfessionalHome.razor`,
  MobileAppTheme README.

## 16. Worker profile offline: "No internet" and Try again, not "not found"

- **Before:** a profile that failed to load (no connection, a server that didn't answer) said "Skilled worker not
  found / This listing isn't available anymore": a failed read comes back as no worker, so a Seeker offline was told
  the worker was gone, with no way to try again but Back (seen in the #147 QA).
- **After:** the not-found text is the skeleton `EmptyState` (person-off picture, bold title, gray line) with
  `OnRetry`: offline it says "No internet" with Try again and reloads the profile by itself once the connection is
  back; online it still says the listing is gone. The page keeps one h1 for `FocusOnNavigate`, now visually hidden
  ("Skilled worker's profile" / "Profile ng skilled worker", `Copy.ProProfileTitle`). Build-checked; not walked on
  the Galaxy A15 (its Wi-Fi blocks the API, so search lists no worker to open).
- **Why:** an empty state must never lie (iteration 15); Airbnb's listing page offline says it can't load and offers
  a retry. Code: `Search/PublicProfilePage.razor(.cs)` (`LoadAsync`).
- **Seen, not changed:** an open chat that fails offline still says "not found". A later iteration.

## 17. Household's chat offline: "No internet" and Try again, not "not found"

- **Before:** opening a chat (`/inbox/{id}`, e.g. from a notification) that couldn't read the worker offline said
  "Skilled worker not found / This listing isn't available anymore", left over from iteration 16's list.
- **After:** the same `EmptyState` as the profile: offline "No internet" with Try again, and the chat reads again by
  itself once back online (`ThreadPage.RetryAsync`); online it still says the listing is gone. The page's h1 is the
  visually hidden "Skilled worker's profile" (`Copy.ProProfileTitle`). Build-checked; not walked on the Galaxy A15
  (its Wi-Fi blocks the API).
- **Why:** an empty state must never lie (iterations 15–16). Code: `Inbox/ThreadPage.razor(.cs)`.
- **Seen, not changed:** the worker's chat (`ProChatPage`) shows its skeleton for as long as the chat is missing, so a
  chat that never loads looks like it is still loading. A later iteration.

## 18. Worker's chat offline: "No internet" and Try again, not a silent jump to the Inbox

- **Before:** a worker's chat that couldn't be read (a notification tapped offline) sent them back to the Inbox
  without a word, so the customer's message they tapped on was lost from view; the chat's skeleton (seen in
  iteration 17) showed until then.
- **After:** offline, the chat stays open with the skeleton `EmptyState` ("No internet" + Try again, chat-bubble
  picture) and opens by itself once the connection is back (`ProChatPage.OpenAsync`, `INetworkStatus`); online a
  chat that isn't there still goes back to the Inbox. Visually hidden h1 "Chat" (`Copy.ChatTitle`), line
  `Copy.ChatNotOpened`. Build-checked; not walked on the Galaxy A15 (its Wi-Fi blocks the API).
- **Why:** a tap on a notification is a promise to show that message; Airbnb keeps you on the thread with a retry
  rather than dropping you on the list. Code: `Professional/ProChatPage.razor(.cs)`.

## 19. Offline strip: solid, so the page no longer shows through it

- **Before:** the sticky "you're offline" strip used MudAlert's Normal severity, whose background is a see-through
  tint (`--mud-palette-dark-hover`), so a page scrolling under it (the Me page's avatar, a chat's bubbles) showed
  through the words (seen on the Galaxy A15 in the #147 QA).
- **After:** the strip is solid gray (`--mud-palette-background-gray`) with the same hairline under it as the top
  bar, so it reads as part of the bar, not a sheet over the page. CSS only (`.app-offline-banner` in
  `mobile-app-theme.css`). Build-checked; not seen on the A15 (unplugged this run).
- **Why:** Airbnb's sticky bars are opaque with a hairline; text over moving content is hard to read and looks like
  a rendering glitch.

## 20. All reviews: an honest empty state, and the same Back as the profile

- **Before:** "Show all N reviews" (`/pro/{id}/reviews`) that failed to load offline said only "No reviews yet" as a
  bare page title, so a Seeker read a well-rated worker as unreviewed; its Back was the filled, theme-colored arrow
  while the profile it returns to uses the rounded ink one.
- **After:** the empty case is the skeleton `EmptyState` (star picture, "No reviews yet" over "Customers rate a
  worker after the service. Their reviews show up here." / Taglish, `Copy.ProReviewsEmpty`): offline it says "No
  internet" with Try again and reloads once back online (`ProReviewsPage.LoadAsync`). The h1 is the visually hidden
  "Reviews" (`Copy.ReviewsTitle`). Back is `Rounded.ArrowBack` in `Color.Dark`, like the profile and chats.
  Build-checked; not seen on the A15 (unplugged this run).
- **Why:** an empty state must never lie (iterations 15–18), and Airbnb's Back looks the same on every screen. Code:
  `Search/ProReviewsPage.razor(.cs)`.

## 21. One Back arrow everywhere

- **Before:** two screens still drew Back as the square-ended filled arrow: the worker profile (`ProfileActions`, on
  the cover and on the plain top) and the badge proof page (`BadgeProofPage`, also in the theme's purple instead of
  ink). Every other screen uses the rounded ink arrow, so the profile's Back looked different from the reviews page
  it opens (fixed in iteration 20).
- **After:** both use `Icons.Material.Rounded.ArrowBack` in `Color.Dark`. A grep for `ArrowBack` finds no other
  style left in the app or the skeleton. Build-checked; not seen on the A15 (unplugged this run).
- **Why:** Airbnb's Back is the same glyph and color on every screen; a different arrow reads as a different app.

## 22. Your own reviews pages: a title, a next step, and honest offline

- **Before:** the worker's Reviews tab page and the household's Me → Reviews page showed one long gray line ("No
  reviews yet. After the work, ask your customer…") with no title, and said it offline too, even to a worker with
  reviews (a failed read is an empty list).
- **After:** both use `EmptyState` with the bold "No reviews yet" over what to do next ("After the work, ask your
  customer to rate you on Tarbaho." / `Copy.ReviewsEmptyHow`; the household's `SeekerReviewsEmpty` lost its "No
  reviews yet." prefix), and `OnRetry` = the workspace's `RefreshActivityAsync`: offline "No internet" + Try again,
  reloading once back online. Worker home's one-line section keeps `ReviewsEmpty`. Build-checked; not seen on the
  A15 (unplugged this run).
- **Why:** the same empty-state shape as the Inbox and Post tab (iterations 12–13), and never "nothing here" when
  it's really "couldn't load" (15–20). Code: `Professional/ReviewsPage.razor`, `Seeker/SeekerReviewsPage.razor`.

## 23. Feedback board: a title over the empty board, and honest offline

- **Before:** an empty board (Me → Suggest a feature) showed one gray line, "No ideas yet. Be the first to suggest
  one.", also when the board simply hadn't loaded offline, which told people nobody had posted.
- **After:** `EmptyState` with the bold "No ideas yet" / "Wala pang idea" (`Copy.FeedbackEmptyTitle`) over "Be the
  first: tap Suggest a feature below." (pointing at the pinned button by its own words), and `OnRetry` =
  `FeedbackBoard.LoadAsync`: offline "No internet" + Try again, reloading once back online. Build-checked; not seen
  on the A15 (unplugged this run).
- **Why:** the same empty-state shape as the rest of the app (iterations 12–22); the next step names the button
  that does it. Code: `Feedback/FeedbackPage.razor`.

## 24. Worker's Me page: a smaller preview, and no name change

- **Before:** Me showed "This is how customers will see you" as a pretend search: a search pill, a gray skeleton row,
  the worker's own row, then another gray skeleton row, which pushed everything else down. A "Change name" button sat
  beside "New selfie".
- **After:** `ListingPreview Compact="true"` shows only the worker's own row (the interview's preview and the Ready
  step keep the full pretend search). "Change name" is gone from the worker's Me page, on the owner's call: the name
  customers see stays the one the worker signed up with. `Copy.ProfileNameChange` went with it. Checked on the
  emulator.
- **Why:** Me is a menu with more below; a preview there only needs the row itself. Code:
  `Shared/ListingPreview.razor(.cs)`, `Professional/ProMePage.razor`.

## 25. Where you work: drag the distance

- **Before:** "How far you go" was six chips (3, 5, 10, 20, 30, 50 km); the value picked was only the chip's color.
- **After:** a large filled `MudSlider` from 1 to 50 km (`WorkArea.MinRadiusKm`–`MaxRadiusKm`), dragged left and
  right, with the distance big in purple beside the title ("10 km"), a line that says what it means ("You see requests
  up to 10 km from your base", `Copy.WorkAreaRadiusHint`) and the ends labeled under the track. `WorkArea.RadiusChoices`
  is gone. Dragged on the emulator (10 → 33 km).
- **Why:** a distance is a range, and Airbnb's filters set ranges by dragging; any km the server takes can be picked.
  Code: `Professional/WorkAreaPage.razor`, `Services/WorkArea.cs`.

## 26. Search sheet: a page title for screen readers

- **Before:** the full-screen search sheet (`/seeker/find`) had no h1, so `FocusOnNavigate` had nothing to focus and
  `ui-lint.sh` failed on it.
- **After:** a visually hidden h1, "Find a Skilled Worker" (`Copy.SearchTitle`). Nothing changes on screen.
- **Why:** every page has one h1 (CLAUDE.md). Code: `Seeker/SearchSheetPage.razor`.

## 27. The worker's preview is their own row, everywhere

- **Before:** the interview's preview step and Publish → Ready still showed the pretend search (a search pill, a
  gray skeleton row, the worker's row, another gray row) that entry 24 took off the Me page.
- **After:** `ListingPreview` is always the worker's own row alone, in its dark outline; the `Compact` switch, the
  search pill and the still skeleton rows are gone, and `ResultRowSkeleton` lost its `Animated` / `Divider` options
  (only loading results use it now).
- **Why:** gray rows read as missing content; the row itself is the preview. Code: `Shared/ListingPreview.razor(.cs)`,
  `Search/ResultRowSkeleton.razor(.cs)`.

## 28. Me's sub-pages: a Back arrow and the same title size

- **Before:** Photos of your work, Badges and Where you work opened inside the tab shell with no visible way back
  (only the phone's Back) and an h5 title, smaller than the Badges page's own child (Badge proof, h4) and the
  Feedback page next to them on Me.
- **After:** each starts with the rounded ink Back arrow to Me, its glyph lined up with the title under it (skeleton
  gap helper `app-edge-start`), and an h4 title like every other page.
- **Why:** Airbnb's sub-pages always show the way back at the top left, and sibling pages share one title size.
  Code: `Professional/PhotosPage.razor`, `BadgesPage.razor`, `WorkAreaPage.razor`,
  `MobileAppTheme/wwwroot/mobile-app-theme.css`.

## 29. The worker's own badges say "your", not "their"

- **Before:** an approved badge on the worker's own Badges page read "We checked a government ID against their
  photo", the sentence written for customers on the profile.
- **After:** the worker's page says "We checked your government ID against your photo." / "We checked your NBI or
  police clearance." (Taglish "…mo"), `Copy.BadgeIdNoteMine` / `BadgeClearanceNoteMine` through `BadgeText.BadgeNote(…,
  mine: true)`; the profile keeps "their".
- **Why:** a page about you speaks to you. Code: `Services/Localization/BadgeText.cs`, `Professional/BadgesPage.razor.cs`.

## 30. Post form: towns are tiles, and "Any day" is a choice, not a second button

- **Before:** the Where sheet picked the town from a dropdown (`MudSelect`), while the interview and the search sheet
  use tiles for the same three towns. The When sheet's "Any day is fine" was a full-width button that turned filled
  purple whenever no day was picked (its default), so the sheet opened with two filled buttons (it and Save).
- **After:** Where shows the towns as compact `ChoiceTiles` (`T.TownChoices()`), the barangay under them. When shows
  "Any day is fine" as one compact tile with the calendar picture, outlined in purple while no day is picked; Save is
  the only filled button.
- **Why:** one control for one kind of answer across the app, and one filled button per screen. Code:
  `JobPosts/PostPartFields.razor(.cs)`.

## 31. Onboarding copy: no claims we can't back, and every "why" says what's in it for you

(The onboarding focus starts here: a review against `onboarding-ux-review` and `docs/onboarding.md`.)

- **Before:**
  - The worker's price step titled its guide chips "What others charge for this:".
  - The household's budget step said "Most people pay ₱1,000 for Aircon cleaning."
  - The photo nudges said "Customers pick workers with photos first."
  - Those numbers are the config's price guides, not measured behaviour: fake social proof, which the trust
    guardrails forbid.
  - Several "why" lines talked about the system ("So we can filter Skilled workers.") or both claimed to be "first"
    ("Customers look at this first." on experience, "Customers see it first." on price).
  - The role screen's Taglish called the worker tile "Mag hanap ng Tarbaho", while the English said "I am a Skilled
    Worker", and its hint repeated the label. The title named the household first, though the worker tile sits on top.
- **After:**
  - "Usual prices for these services:" / "Karaniwang presyo para dito:".
  - "A usual price for {job} is about ₱1,000."
  - "Workers with photos show higher in search", which is true (`SearchRanker.PhotosFeature`).
  - The jobs step: "You'll only see workers who do this."
  - Experience: "It shows on your listing."
  - Price: "It shows in green on your listing."
  - The role screen: "Skilled Worker ako" with "Magkaroon ng customer malapit sa'yo". The title now names the worker
    first, "Offer your skills or find a skilled worker", in the same order as the tiles.
- **Why:**
  - No fake numbers or social proof (trust guardrail).
  - Ask → Offer: every ask carries the person's own benefit.
  - The Spark Effect: a one-tap answer must be clear at a glance, in both languages alike.
- **Code:** `Services/Localization/Copy.cs`.

## 32. Sign-up: check boxes on "pick all that apply", and the budget starts on the middle range

Found in a sign-up from a fresh account on the emulator, before any change.

- **Before:**
  - On the services and towns steps, a picked tile only got a thin purple border, the same look as a one-pick question. Nothing showed that several could be picked.
  - The household's budget step opened with the cheapest range already picked ("₱755 – ₱1,000, Budget-friendly"), and its numbers filled the boxes. Nobody chose it, yet it went on to the results as a filter, so most workers would show "Above your budget".
- **After:**
  - A "pick all that apply" tile has a check box before its label: an empty gray box, and a purple tick once picked. `ChoiceTiles.Multiple` already promised this but never drew it.
  - The budget step starts on the middle range, from the usual price up to the high one ("₱1,000 – ₱1,500, Average"). That matches the "about ₱1,000" line above it, and most workers' prices fit.
- **Why:**
  - Hick's Law and the Spark Effect: the person sees at once they may tick several, with no extra words.
  - Defaults pre-filled, but an honest one: the middle choice, not the cheapest, so the first results don't look like everyone costs too much.
- **Code:** skeleton `ChoiceTile` (`Multiple`, check box icon) and `ChoiceTiles` (passes `Multiple`); `Pricing.CustomStart` (+ its test).

## 33. Use my location shows where you are on a map

- **Before:** after **Use my location**, the Where you work page and the post form only said "Location set from your
  phone." The person couldn't check the pin was really where they are.
- **After:** once there's a point, a map sits above that line with the app's own pin at its centre, a pulsing
  brand-purple dot under it and a dark "You're here" / "Nandito ka" label on top, like Grab / Angkas / Lalamove. The
  map is a still picture (no panning, `pointer-events: none`), so the pin can't drift off the place. OpenStreetMap's
  blue pin is left off (`MapLinks.Frame(…, marker: false)`), keeping blue for the verified check. The chat's map is
  unchanged. Only that phone shows it; the server still never sends the point back. The privacy policy says
  OpenStreetMap now also gets the map area on these two screens. The pin and label carry a small shadow so they stand
  out on a busy street map (the one place, besides `app-raised` cards, with a shadow).
- **Why:** ride apps taught people to check the pin before they trust it; a sentence alone gives no feedback.
- **Code:** skeleton `MapFrame` (`HereLabel`), `MapLinks.Frame(marker)`, `mobile-app-theme.css` (`app-map-here*`);
  `Shared/LocationButton.razor(.cs)` (`Point`), `Professional/WorkAreaPage.razor`, `JobPosts/PostPartFields.razor`,
  `Copy.LocationMapTitle` / `LocationYouAreHere`, `docs/legal/privacy-policy.md`; test in `MeetLocationTests`.
- **Checked on the emulator** (Chrome on the Pixel 7 AVD, the same OSM frame and CSS in a test page, Metro Manila
  point): the app's pin sits within ~2 px of OpenStreetMap's own pin for the same point. OSM's zoom buttons, dead on a
  still map, were showing; the frame is now 56 px wider than its box so they fall outside, and the pin moves with the
  centre (`left: calc(50% + 28px)`). The "© OpenStreetMap contributors" credit stays in view (the licence needs it),
  and the map is 220 px tall so the credit doesn't eat it.
- **Handover (next round):** not yet seen inside the app itself: the app opens on sign-in and the Firebase test phone
  number isn't in the repo (a wrong guess costs SMS sends, `SmsSendLimit`); ask the owner or sign in with Google.
  Then Me → Where you work → Use my location, and the post form's Where. Ideas left: the travel-distance circle on
  Where you work, a "Not right? Try again" link. Next: scan other pages.

## 34. Sign-in: "Phone number" stays on its box while you type

Found on the emulator, signed out, before any change: tap the phone box on Log in or sign up and type.

- **Before:** the moment the phone box had focus, its "Phone number" label vanished, leaving a bare box with digits in
  it under a labelled "Country/Region" box. The same happened in every stacked pair (`app-field-group`: first over
  last name).
- **After:** the label stays, shrunk at the top of the box, as in the box above it.
- **Cause:** a stacked group lifts the focused box (`z-index: 1`) so its dark border shows whole over its neighbour;
  the label is a sibling after the box with no z-index, so the box's white fill covered it. The group's labels now sit
  above (`z-index: 2`), and the group is `isolation: isolate` so they never paint over the sticky footer (Next,
  Save, Post) when the page scrolls under it (QA caught that).
- **Why:** a field must always say what it is (Nielsen: recognition over recall), most of all while you type in it.
- **Code:** skeleton `mobile-app-theme.css` (`.app-field-group > .app-field label.mud-input-label`).
- **Handover (next round):** still signed out on the emulator (no test sign-in in the repo; ask the owner for the
  Firebase test number, or sign in with Google), so only the sign-in sheet can be checked there. Also to check in the
  app once signed in: entry 33's "You're here" map. Next pages to scan by code when signed out: the SMS code step
  (`PhoneSignIn` `EnterCode`), `NamePage`.

## 35. Sign-in: a short number is said on the phone box, with an example

Found on the emulator, signed out: type "0917" and tap Continue (no SMS goes out; the number is checked first).

- **Before:** a red banner "Check the mobile number." appeared at the bottom, under Continue with Google, far from
  the box that was wrong; the box itself stayed gray, and the message didn't say what a right number looks like.
- **After:** the phone box turns red and says under it "Enter the whole mobile number, like 0917 123 4567." /
  "Ilagay ang buong mobile number, gaya ng 0917 123 4567." (`CommonCopy.AuthPhoneIncomplete`, the example is the
  region's `PhoneFormat.Placeholder`). Typing again clears it. A number the sign-in provider itself refuses still
  shows the banner (`AuthError.InvalidPhoneNumber`).
- **Why:** errors go next to the thing to fix (proximity) and say how to fix it (Nielsen: help users recover).
- **Code:** skeleton `Components/Auth/PhoneSignIn.razor(.cs)` (`_numberIncomplete`, `PhoneNumber` setter),
  `Localization/CommonCopy.cs`.
- **Handover (next round):** still signed out on the emulator (no test sign-in in the repo). Ideas on this screen:
  group the digits as you type ("0917 123 4567", like Grab); check the SMS code step and NamePage by code.

## Handover after #157 (for round 8)

- QA's open minor note on #35: if an earlier send failed (e.g. "No connection" banner) and Continue is then tapped
  with a short number, the old banner stays next to the new box error (banners clear only on the next result). A fix:
  let `PhoneSignIn` tell its parent to clear its banner (an `OnEditing` callback) when the box error shows or on typing.
- Still signed out on the emulator; the "You're here" map (#33) is unseen in the signed-in app.
- Ideas: group the phone digits as you type; scan the SMS code step and NamePage.

## 36. Sign-in: one error at a time

- **Before:** after a failed send (e.g. the "No connection" banner), tapping Continue with a short number showed the
  new red box error under the phone box and kept the old banner at the bottom: two errors at once, the old one no
  longer true. (QA's note on #35.)
- **After:** `PhoneSignIn` raises `NumberRejected` when the box shows its own error; the three pages that host it
  (`AuthPage`, `AddPhonePage`, onboarding `NumberField`) clear their banner (and the "number in use" card) then.
- **Why:** one message, about the current problem, next to what to fix.
- **Code:** skeleton `Auth/PhoneSignIn.razor.cs`, `AuthPage.razor`, `AddPhonePage.razor(.cs)`;
  `Onboarding/NumberField.razor(.cs)`.
- **Handover (next round):** still signed out on the emulator. Ideas: group the phone digits as you type; scan the SMS
  code step and NamePage by code.

## 37. Sign-in: the phone number groups itself as you type

- **Before:** the box showed "09171234567" in one run while its hint read "0917 123 4567"; an 11-digit run is hard to
  check at a glance, and a slip (one 1 too many) hides in it.
- **After:** the digits group as they are typed, the way the number is said: "0917 123 4567", "917 123 4567",
  "+63 917 123 4567". A landline or too many digits stays ungrouped (nothing lost; `TryNormalize` still decides).
- **Why:** chunking (Miller): people check 4-3-4 at a glance, like Grab's and GCash's number boxes.
- **Code:** skeleton `IPhoneNumberFormat.Group` (default: as typed), `PhoneSignIn.PhoneNumber` setter; the app's
  `PhilippineMobile.Group` + `PhilippinePhoneNumberFormat`; tests in `PhilippineMobileTests` (grouping never changes
  what the number is). Checked on the emulator by typing digit by digit.
- **Handover (next round):** editing in the middle of the number puts the cursor at the end after the regroup (a
  re-set value in a WebView input); rare on a phone box, but worth a look if testers mention it. Still signed out on
  the emulator. Next: the SMS code step and NamePage by code.

## 38. Sign-in: switch the language right there

- **Before:** the language is picked once, on the first screen. Android's Back returns there from sign-in, but an
  iPhone has no Back button, so someone who picked the wrong language read the whole sign-in in it.
- **After:** under the legal line, a link in the other language's own words: "Basahin sa Taglish" on the English page,
  "Read in English" on the Taglish one (`CommonCopy.AuthOtherLanguage`, Translate icon), through
  `IAppAccount.SetLanguageAsync` like the Me page's picker.
- **Found on the emulator while building it:** switching rebuilt only AuthPage's own text; the parts that read
  their own copy (`PhoneSignIn`'s "Bansa", hint and "Tuloy", `GoogleSignInButton`, `LegalConsent`) stayed in the old
  language. AuthPage now keys its `SheetPage` on `T.Language`, so a switch rebuilds them all (a number typed before
  the switch is cleared; acceptable on the first screen).
- **Code:** skeleton `Components/Auth/AuthPage.razor(.cs)`, `Localization/CommonCopy.cs`.
- **QA fix:** the link is ignored while a code is being sent (`PhoneSignIn.IsBusy`): a rebuild then would drop the
  code step that send opens, leaving a paid SMS that can't be typed in and the number locked for 6 minutes.
- **Checked on the emulator:** English → Taglish → English; every line switches, the box, the hint, Continue/Tuloy,
  the Google button and the legal line included.
- **Handover (next round):** the Taglish tagline's capital "Pamilya" is the same on the website and in
  `marketing/landing/copy.md`, so it looks like the owner's brand choice: left as is. The Me page's `LanguagePicker`
  may have the same partial-rerender issue for child components that read their own text: check it once signed in.
  Still signed out on the emulator (no test sign-in in the repo).

## Handover after #160 (for round 11)

- QA's minor note: an error banner on sign-in (`AuthPage._error`, already translated) stays in the old language when
  the language link is tapped; clearing `_error` in `SwitchLanguageAsync` fixes it.
- The emulator was stopped by Claude Code for low memory (5 Dec 2026); it is not restarted until the owner says so,
  so on-screen checks wait.
- Still signed out (no test sign-in); open: the "You're here" map in the signed-in app, the Me page's
  `LanguagePicker` partial rerender.

## 39. Sign-in: an error banner switches language with the page

- **Before:** the sign-in page kept its error banner as text already worded in the language at the time
  (`AuthPage._error = T.Describe(...)`), so after "Read in English" the whole page switched but the banner stayed in
  Taglish (QA's note on #160).
- **After:** the page keeps *which* error it was (`AuthError?`) and words it as it draws (`T.Describe(error)`), so the
  banner follows a switch and stays on screen. An error with no words (a cancelled Google sign-in) still shows no
  banner.
- **Why:** one language on screen at a time.
- **Code:** skeleton `Components/Auth/AuthPage.razor(.cs)`.
- **Not seen on the emulator:** it was stopped for low memory and stays off until the owner says. Checked by build and
  tests only. To see it: turn the emulator's network off, tap Continue with Google (a network error banner), then the
  language link.
- **Handover (next round):** same idea may apply to `AddPhonePage` / onboarding `NumberField` banners (they store
  worded text too), though neither has a language link on screen. Still signed out; emulator off.

## Round 12 audit: the lint's "2 h1s in source" warnings are false alarms (no change)

- `ui-lint.sh` warns on `ThreadPage`, `NewPostPage`, `RequestDetailPage` and `ProReviewsPage`. Each page's h1s sit in
  `@if` / `else if` / `else` branches that can't render together (loading, gone or failed, loaded), so only one
  shows at a time. Nothing to fix; don't re-check them.
- Not done, low value: `ProReviewsPage`'s loading state has no h1 (FocusOnNavigate finds none until the list loads).
- Handover (next round): the emulator is still off (stopped by Claude Code for low memory; restart only when the owner
  says), and there is no test sign-in, so every page past sign-in can only be changed blind. Prefer waiting for the
  owner's answer over more blind sign-in tweaks.
