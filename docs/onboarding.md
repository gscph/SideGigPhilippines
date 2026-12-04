# Onboarding: Language, Sign In, then the Interview

> **Status:** Phase 1 is built (see §9). **Sign-in is now required before the app is used** (owner decision, 2026-11-11; §2.4): language → sign in → role → interview. The interview answers are still saved on the phone; listings, chats and reviews are in Azure SQL behind SideGigPh.Api ([`data-model.md`](data-model.md)).

**Supported towns (MVP)** (`ReferenceData.Cities`): **Angono · Antipolo · Taytay**, all in Rizal (`ReferenceData.ServiceAreaId`). With one area there is no province question: the area follows from the town. User-facing text calls the provider a **Skilled Worker**.

## 1. Decisions

| # | Decision | Why |
|---|----------|-----|
| 1 | **Sign in right after the language question.** `/` is a launch router; it sends anyone not signed in to `/verify`. | Owner decision: every API call needs a signed-in user, and a verified phone is how we keep listings honest (anti-fraud rule 1). The research below argues for later sign-in; it was weighed and overruled. |
| 2 | **First question: English or Taglish.** The screen itself shows both languages. | Many tradesmen aren't confident English readers. Language is the one question we can't phrase in "their" words yet, so it comes first. |
| 3 | **Second question: the role fork.** *"May ipapagawa ako"* (Seeker) or *"Mag hanap ng Tarbaho"* ("I am a Skilled Worker", Professional). | A two-sided app has to know who it's talking to before anything can be personal. Fiverr asks this first too (§3.4). |
| 4 | **Onboarding is an interview.** One question per screen, big icon tiles, mostly one tap. | Short, easy questions build momentum, but only if the answers visibly come back (§3.2). |
| 5 | **Money is the hook on both sides.** The Seeker gives a budget for the job. The Professional types their average price per service (the earnings-goal question was removed). | It's the real pain on both sides: households fear overpaying, pros want income. The Seeker gives a budget range; the Skilled Worker types one average price per service. A worker within the budget shows "Pasok sa budget mo"; one over it ranks lower, never hidden (§2.3). |
| 6 | **Answers are saved on the phone, with no account.** They go through `IOnboardingStore`, backed by one JSON file in app-private storage. | It's free, works offline and survives restarts. It can move to the server later behind the same port (§6). |
| 7 | **The phone number (SMS code) is the main sign-in for everyone, Pros and Seekers; Google (and Apple on iOS) sit below an "or".** A Skilled Worker who signed in with Google or Apple confirms their number by SMS at the interview's number step (after the selfie), once in their life (the number stays on the sign-in account, so later sign-ins never ask again); a phone sign-in already has it; a Seeker is never asked for a number beyond the sign-in. Another code to the same number waits 360 s, at most 3 a day per phone (`SmsSendLimit`); "Do this later" on that step (`AuthRoutes.AddPhone(…, canSkip: true)`), or a phone with today's codes used up, goes on to the interview and Publish asks again. Closing the app on the number step resumes at the interview, and Publish asks for the number then. | Owner decision (2026-11-17): a phone number is what everyone here has and knows, and it proves the number on the spot (anti-fraud rule 1). This reverses the earlier Google-first sign-in that saved SMS costs; the cost is accepted, and the code rationing stays. The listing number must still be a number the worker proved they own, and nobody types their name or number twice. |

## 2. The flows

```mermaid
flowchart TD
    L[Launch router /] -->|nothing saved| LANG{"English / Taglish?"}
    L -->|unfinished| RES[Resume at the saved step]
    L -->|seeker, finished| R
    L -->|pro, finished| PH

    LANG --> AUTH[Sign in: phone + code, or Google]
    AUTH -->|phone, first time| NAME[What is your name?]
    AUTH -->|Google| F
    NAME --> F{"Ano'ng hanap mo?"}
    F -->|May ipapagawa ako| S1
    F -->|Mag hanap ng Tarbaho| P1

    subgraph Seeker["Seeker: 6 taps to results or a post"]
      S1[What do you need done?] --> S2[What kind of job?]
      S2 --> S3[Which town? one home town]
      S3 --> S4[When?]
      S4 --> S5[What's your budget?]
      S5 --> S6{Search or post?}
    end

    subgraph Pro["Professional: listing in about 2 min"]
      P1[What work do you do?] --> P2[Which jobs do you take?]
      P2 --> P3[What's your usual price per service?]
      P3 --> P4[Which towns do you go to?]
      P4 --> P5[How long have you done this?]
      P5 --> P6[Selfie]
      P6 --> P7[Confirm your number]
      P7 --> PV[Preview: how customers see you]
    end

    S6 -->|Search| R[Results, cheaper fits first]
    S6 -->|Post| JP[Post form, filled in]
    PV --> PH[Pro home]
    PH -.->|Publish; Google with no number: add phone| LIVE[Listing live]
```
Dotted arrow: a Skilled Worker's Google account with no verified number adds one (`/verify/phone`, SMS code) before publishing. Seekers go straight to the results.

### 2.0 Language (screen 1)
The title and subtitle are shown in both languages: **"Choose your language / Pumili ng wika"**. There are two tiles: **English** ("I'll read in English") and **Taglish** ("Tagalog na may halong English").

Copy rules for everything after this screen, because many readers aren't fluent in English:
- **Every tile has an icon.** Labels are a few words, and hints are short.
- **Numbers carry meaning:** peso amounts, years, towns. These read the same in both languages.
- **Service names stand on their own** ("Linis ng aircon", not just "Linis"). A tile then makes sense without its heading, and the same label drops cleanly into the pre-filled text message.
- **Taglish means everyday Taglish** ("Pa-freon ng aircon", "Tumitingin-tingin lang"), not formal Filipino.

### 2.1 Seeker interview (results in under 30 seconds)

| Step | Question (EN / Taglish) | Input | "Why we ask" | Answer reused at |
|------|--------------------------|-------|--------------|------------------|
| S1 | What do you need done? / Ano'ng ipapagawa mo? | The trade tiles from the config, with icon and hint (Aircon Technician, Construction, Errands, Driver (On-Call), Car Mechanic, Pest Control), then "Others" | none | Results chip, search |
| S2 | What kind of job? / Anong klaseng trabaho? | The category's jobs, most-requested first, ending with "Iba pa" | "So you only see pros who do exactly this." | Chip, ranking, **pre-filled text** |
| S3 | Where's the job? / Saan ang trabaho? | One home town: Angono · Antipolo · Taytay, stacked tiles (`TownPicker`; sets the area), the server's default town (Angono) shown picked. A town with barangays shows the optional `BarangayField` ("Not sure / skip" first) and waits for Next; a town without moves on when tapped | "See skilled workers near you." | Chip, search, pre-filled text |
| S4 | When do you need it? / Kailan mo kailangan? | Today (urgent) · This week · Tumitingin-tingin lang | "We'll tell the pro when you need it." | Chip, pre-filled text |
| S5 | What's your budget? / Magkano ang budget mo dito? | Two boxes, **From** and **Up to**; the job's guide ranges fill them in one tap; "Di ko pa alam" skips. The job's usual price shows as a guide, never a rule (they pay after the work) | "Pros who fit your budget show up first." | Chip, **"Pasok sa budget mo"** / "Above your budget" pills (over the budget ranks lower, never hidden) and the Sort menu (Lowest price) |
| S6 | How do you want to find a worker? / Paano mo gustong humanap ng gagawa? | **See workers now** · **Post what I need** (`ReferenceData.FindByChoices`, in code; `SeekerAnswers.FindBy`, advances on tap) | "You can do both later from Home." | Where the interview lands: the results, or the post form pre-filled with S1–S5 (`OnboardingSteps.FinishPath`) |

**"Others" never blocks.** The last tile of the trade question (both sides) is "Others": the person types the work, it is saved as their trade and job (`other`), the job question is skipped and the interview goes on. Once "Others" is picked (a trade, or a Seeker's job) the tiles fold to that one tile with "Show the list again" under it (`OneChoiceTiles`, `Services/OtherChoice`), so the box sits right under the question and the keyboard never covers it; on Android the page also shrinks above the keyboard (`MainPage`, `SafeAreaRegions.SoftInput`). Workers and households who picked "Others" find each other by what they typed (search orders shared words first). The worker's price is one number they type; the guide's Low / Average / High chips only fill the box.

**S6 is never asked again:** changing an answer later goes straight back to the results, and someone who finished before S6 existed is never sent to it (Seeker home's `PostRequestCard` offers posting to everyone).

Then step 7 shows the next page's shape in gray (`ResultsSkeleton`, or the post form's card) while the answers save.

**Results:**
- A summary pill at the top opens the search sheet (`/seeker/find`).
- Cheaper workers within the budget rank higher, with a gray "Fits your budget" pill; a worker over it shows "Above your budget" and ranks lower, never hidden.
- Each worker is a `ResultRow` that opens their profile; Contact opens the in-app chat with a ready first message. Call and Text show on the chat only after the household picks that worker's offer (numbers stay private until then).
- **Cold start:** if no one serves the town, widen to the other served towns and say so. Never show an empty screen without a reason.

### 2.2 Professional interview (listing in about 2 minutes)

| Step | Question | Input | "Why we ask" | On the card / payoff |
|------|----------|-------|--------------|----------------------|
| P1 | What work do you do? / Ano'ng trabaho mo? | One trade (single pick, "Others" last) | "Pick the one you do best." | Trade line |
| P2 | Which jobs do you take? | Multi-select of their trade's jobs (`JobPicker`: "Select all" ticks every listed job but "Others", "Remove all" clears them; `OnboardingSteps.ToggleAllJobs`) | "Customers search for these exact jobs." | Job chips |
| P3 | **What's your usual price per service?** / Magkano ang karaniwang singil mo kada serbisyo? | One peso box they type into (`RatePriceField`), a note that it is their average and only a guide, not the final amount the customer pays, and Low / Average / High chips from their jobs' guides that fill the box | "Type one amount. Customers see it first." | 💰 ₱1,200 average per service |
| P4 | Which towns do you go to? / Saang mga bayan ka pumupunta? | Multi-select Angono · Antipolo · Taytay (`TownPicker`: stacked tiles, "Select all"; sets the area), the server's default town (Angono) ticked when none is (`PreselectDefaultTown`) | "Customers in these towns see you first." | 📍 Goes to … |
| P5 | How long have you done this work? | <1 / 1–3 / 3–10 / 10+ years | "Customers look at this first." | Experience |
| P6 | Take a selfie | The guide, then the front camera; the shutter works only while a face fills the oval (`SelfieField`) | "Customers want to see who is coming." | Your photo |
| P7 | Confirm your number | SMS code (`NumberField`); skipped when the account has a number or today's codes are used up; "Do this later" moves on | "Needed to publish." | Phone number verified |
| Preview | This is how customers will see you | Their card inside a mock search list | "Your listing, built from your answers." | "Ayos na 'to!" |

**Pro home** shows `SetupCard` while something is missing, then the newest requests near them, messages and reviews; `NotLiveBanner` says when the listing isn't visible yet.

**Not in the interview:** work photos. They are optional (never needed to publish) and added on Pro home or from the Me tab (`/professional/me/photos`), where the app encourages them ("customers pick workers with photos first"; they rank higher in search). Every photo gets a new random id (no duplicate check); they are uploaded to Azure Blob Storage through `SideGigPh.Api` (`ApiPhotoStore`).

### 2.3 The money hooks: what was proposed, with three adjustments

The proposal: ask pros what they want to earn, and ask seekers their budget for the trade they picked. **That's right.** It's the actual pain point on both sides, and the two answers are the same number seen from two sides. Three adjustments make it work in practice:

1. **The seeker budget uses ranges plus "Di ko pa alam", and comes after the job type.** Most households don't know what a fair price is, and the price depends on the job (cleaning vs. installation). An open number field would stall people. Ranges anchor them, and "not sure" never blocks.
2. **The budget sorts and badges results; it doesn't filter them.** In a new directory, a hard filter turns into empty screens. "Pasok sa budget mo" pros come first, and everyone else still shows.
3. **The pro side asks one money question:** their average price per service, shown on the card, which is what seekers actually need to see.

A worker "fits" when their price (`RatePesos`) is at or below the top of the Seeker's budget (`SearchHitDto.FitsBudget`); over it shows "Above your budget" and ranks lower.

**Guardrail: trust is the product.** No fake counters, no fake scarcity, no shaming copy. Every number shown is the user's own, or real data. Before launch the seeker results include **sample workers** from `SideGigPh.AzureSQL/Sql/002-seed.sql` (ids `seed-…`); `003-rollback-seed.sql` removes them (or `azure/wipe-user-data.sql` for a clean start).

### 2.4 Sign-in (built)
- **Where:** right after the language question, before the role fork. `LaunchRouter` asks the skeleton `SignInGate`, which returns the missing step: `/verify` (sign in), `/verify/name` (name, once, after a phone sign-in), or `/verify/phone` (add a verified number, for pages that need one).
- **Methods:** phone number + SMS code first (it verifies the number), "Continue with Google" below.
- **The name is never asked in the interview**; a worker with no verified number confirms it at step 7 (`NumberField`). The listing takes both from the account (`ListingMapper.TakeAccount`): the name from Google or the name screen, the number the account verified.
- **Pages that need a verified number:** only Publish (`/professional/publish`). Seekers are never asked for one (owner decision): Search results need only a sign-in. A Google account adds one there and comes back; the number is linked to the same account (`IIdentityProvider.LinkPhoneAsync`). If another account already has it (often their own earlier phone sign-in), the code they just typed signs them in to that account, never a second code, and the app carries on with their answers kept (`AuthResult.SwitchedAccount`); only a provider that can't do this (none today) tells them to sign in with that number instead.
- **Anti-fraud rule 1:** Firebase Auth allows one account per number, the API takes the listing number from the token's verified number, and Azure SQL has a unique key on it.

## 3. What each reference contributes

### 3.1 UserOnboard: *Bulletproof User Onboarding* (Samuel Hulick)
<https://www.useronboard.com/bulletproof-user-onboarding/>

Users arrive with different intentions and different familiarity, so onboarding has to flex. It names three principles, each the opposite of a failure mode of tooltip tours ("Distracting, Controlling, Flaky"):

| Principle | Article's test | Applied |
|-----------|----------------|---------|
| **Integrated** | Onboarding should be "indistinguishable from the 'natural' product", not "an interface on top of your interface". | The interview *is* the product. Seeker answers become the search, and pro answers become the real listing card (the same `ProCard` that search results use). There are no coach marks, carousels or intro video. |
| **Empowering** | Is it "guiding users into actions that genuinely lead to progress in their lives, or just a better understanding of your UI?" | Every step moves toward a real outcome: a fixed aircon at a fair price, or the pro's first customers. |
| **Steadfast** | Activation "can easily take days, if not weeks". | Onboarding continues on Pro home with the setup card, the profile levels and the badge/work-photo nudges. |

It also endorses three patterns we use: empty states that give a reason plus a CTA, progression systems ("graduate them to Level 2"), and behavior-driven lifecycle messages.

### 3.2 Growth.Design case studies
<https://growth.design/case-studies>

None of the 52 studies is a two-sided services app. We took the principles from five of them: Grammarly onboarding survey, Headspace, Blinkist, Too Good To Go and Duolingo.

| Principle (site's name) | Lesson | Where it lives |
|---|---|---|
| **Spark Effect** (Grammarly) | Start with short, simple questions. | Language and role are one tap each, and every question is mostly tiles. |
| **Reciprocity: "When users give, they expect to get"** (Grammarly) | Questionnaires raise expectations, so show early that you listened. | The preview card right after the rate, the answer chips on results, the pre-filled SMS. |
| **Personalization Clarity** (Grammarly, Blinkist) | Personalization done badly "can be worse than none". Never ask twice. | Every answer has a visible destination (the "reused at" columns). |
| **Respect > Data** (Blinkist) | "Build trust before you ask for data. And explain clearly why you need it." | The "Why we ask" line, the private-goal note, and auth only after the interview. |
| **Labor Illusion** (Headspace) | Visible effort raises perceived value, and spinners waste the moment. | Not used: skeletons instead of a loader (there is no loading screen). |
| **Tell → Show, Ask → Offer** (Too Good To Go) | Show the thing, and attach a benefit to every ask. | The pro preview shows the card inside a search list. Every ask comes with a benefit line. |
| **Endowment / IKEA Effect** (Headspace, Blinkist) | People value what feels like theirs. | The pro builds their own card before any auth ask. |
| **Investment right after a reward** (Duolingo) | "Right after a reward is the best moment to ask your user to invest." | Overruled for sign-in (it comes first now); still applies to the add-a-number step, which sits right after the loader peak and before Publish. |
| **Zeigarnik Effect** (Duolingo) | Unfinished tasks are remembered. | The exact step resumes after the app is killed. |
| **Hick's Law** (Duolingo) | More choices make decisions slower. | At most about 6 tiles per question. |
| **Exit points / no User Shaming** (Duolingo) | Let people leave cleanly. | "Di ko pa alam", "Depende sa trabaho", and back on every step. |
| **Positive framing** (Headspace) | Frame goals as benefits, not problems. | "Mag hanap ng Tarbaho" and "Kaya natin 'yan!" |

### 3.3 Appcues: Really Good UX (GoodUX)
The given link (<https://www.appcues.com/reallygoodux>) returns **404**. The collection is at <https://goodux.appcues.com/>.

| Example | Pattern | Our use |
|---------|---------|---------|
| **DoorDash: "reveals value ahead of friction"** | Browse as a guest and sign up at checkout, because "It reveals the value of the app before subjecting the user to a necessary point of friction." | Our "checkout" is the auth gate after the interview. |
| **Thinkific: jump-in/jump-out checklist** | Only the critical jobs, with progress bars, and nothing forced. | The future Pro home checklist. |
| **Stellar: friendly new-user survey** | Most important questions first, because "people, they just want us to get started". It reported a 15% conversion lift. | Seeker: 5 taps. Pro: the questions that build the card come first, and photos are deferred. |
| **ClickUp mobile (critique)** | "Demonstrating value before asking for commitment", using "Realistic 'Dummy Data' instead of misleading 'Demo Data'". | The preview uses grey skeleton cards around the pro's card, not fake competitors. |

### 3.4 Page Flows: how top apps sequence it
<https://pageflows.com/>

Screens and video are paywalled, but the timestamped step lists are public.

| App (flow) | Observed order | Lesson |
|---|---|---|
| **Duolingo** (onboarding, 2023) | Language → reason → goal → **a real lesson** → **"Account unlocked"** → create profile | **Language first**, value before account. Both are in our flow. |
| **Fiverr** (onboarding, 2022) | **Select account type** → interests → sign up | Role first in a two-sided app. |
| **Uber Driver** (signup, 2019) | Choose city → vehicle? → *then* documents | Qualification (trade, towns) before paperwork. |
| **Airbnb** (listing a property, 2024) | ID check right before publishing | Verification belongs at publish, which is the pro auth gate. |
| **Uber rider, Grab, Headspace, Noom** | Account within the first 5–20 seconds | **Deliberately not copied.** They're household names; we have to earn the ask. |

Thumbtack, TaskRabbit, Upwork and Carousell weren't reachable on Page Flows. They're worth checking by hand.

## 4. Screen rules (every interview step)

1. One question per screen. Tiles first, typing last.
2. Single-choice questions advance on tap. Multi-choice questions and text fields have a sticky **Next** (Tuloy) button.
3. Show a "Why we ask" line whenever the reason isn't obvious.
4. **Save whenever the user moves forward** (a single tap, or Next). A killed app resumes at the step they were on.
5. **Each step has its own URL** (`/start/seeker/3`), so Android hardware back walks the steps. The on-screen back button does the same.
6. The progress bar starts partly filled (Endowed Progress). It has no "n of N" text. A Skilled Worker has one bar from the first question to Publish's Ready step (`OnboardingSteps.ProgressOf`), so it never drops back when the interview hands over to Publish.
7. The same components as the real product: the preview card *is* the search-result card.
8. Mobile-first, MudBlazor components with theme colors only (`AppTheme`), and every string is bilingual (§5).

## 5. Implementation (Phase 1, as built)

### Routes
| Route | Component | Role |
|-------|-----------|------|
| `/` | `Onboarding/LaunchRouter` | Loads `IOnboardingStore`, applies the language and redirects to `/start`, `/start/role`, the resume step, `/seeker` or `/professional`. The splash shows at once only on the app's first visit (after `index.html`'s); the language and sign-in pass through here too, and then it shows only past `ShowSplashAfter` (300 ms), so a quick hop never flashes it. |
| `/start` | `Onboarding/LanguagePage` | English / Taglish. |
| `/start/role` | `Onboarding/RolePage` | Seeker / Professional fork. |
| `/start/seeker/{step?}` | `Onboarding/SeekerInterview` | S1–S6, then step 7 shows a skeleton of the next page while the answers save. |
| `/start/pro/{step?}` | `Onboarding/ProfessionalInterview` | 1 trade, 2 jobs, 3 rate, 4 towns, 5 experience, 6 selfie (required, `SelfieField`), 7 verified number (`NumberField`, only for a Google/Apple account with no number while an SMS code can still be sent today, "Do this later" moves on), 8 preview; its Done opens `/professional/publish` (which asks for the number again if it was put off). |
| `/seeker` | `Seeker/SeekerHome` | Seeker home in the shared `AppShell` (top bar + tabs Home, Post, Inbox, Me): the search pill, trade icon rail, post card, recent searches, recent messages. |
| `/seeker/search` | `Search/SearchPage` | Free-text or tapped search, the summary pill (opens the search sheet `/seeker/find`), Budget and Sort menus; ranked results grouped by town. The Seeker interview lands here or on the post form. |
| `/pro/{id}` | `Search/PublicProfilePage` | A pro's public profile with a pinned Contact button. |
| `/inbox` · `/inbox/{id}` | `Inbox/InboxPage` · `Inbox/ThreadPage` | Contacted pros; the thread has a ready message and Send; Call and Text only after a pick. |
| `/me` · `/me/reviews` · `/me/reviews/rate/{id}` | `Seeker/*Page` | The Me tab (`SeekerMePage`: name, "Become a Skilled Worker" card (or Switch to Skilled Worker once set up), Your reviews link, language, Delete account), the Seeker's reviews and pros to rate, and writing a review. |
| `/professional` | `Professional/ProfessionalHome` | Pro home in the shared `AppShell` (via `ProLayout`): setup card, new requests, messages, latest reviews. |
| `/professional/inbox` · `/professional/requests` · `/reviews` · `/me` · `/me/photos` | `Professional/*Page` | The other tabs. Me (`ProMePage`, also the avatar) has the photo, listing, Switch to customer, work photos, language and Delete account. |
| `/professional/publish` | `Professional/PublishPage` | Going live, step 1: **the promises** (`PublishChecklist`): honest work and prices, the Terms (linked), the community rules (reported, blocked, maybe the police), fair offers. Each its own checkbox, none ticked at first; Next only when all are ticked. Every "Publish" link opens here; a live listing goes home. Without a verified number (put off in the interview), its Ready step asks for one first. |
| `/professional/publish/ready` | `Professional/PublishReadyPage` | Going live, step 2: the card one last time and one button, **Ready** ("Game!" in Taglish), which publishes (one number, one listing). Back keeps the ticks. Without every promise ticked in this run of the app (a link, the app killed and reopened), it goes to step 1. |
| `/verify` | `Auth/AuthPage` (skeleton) | Sign in: phone + SMS code, Google below. Shown by `LaunchRouter` to anyone not signed in. |
| `/verify/name` | `Auth/NamePage` (skeleton) | First + last name, once, after a phone sign-in. |
| `/verify/phone` | `Auth/AddPhonePage` (skeleton) | Adds a verified number to a Google account, before Publish (never asked of Seekers). |

### Components
- **Shared (generic):** `InterviewStep` (back, progress, title, why, note, sticky Next), `ChoiceTiles` (single/multi icon tiles), Done's spinner at the end (`InterviewStep.Busy`), `ListingPreview` (the worker's own `ResultRow`), `MePage` (+ `LanguagePicker`, `ConfirmActionCard`).
- **Onboarding:** `LaunchRouter`, `LanguagePage`, `RolePage`, `SeekerInterview`, `ProfessionalInterview`, `ListingPreview`.
- **Layout:** `AppShell` (`AppTopBar`, `AppBottomNav`, `AppNavItem`), used by `ProLayout` and `SeekerLayout`.
- **Search:** `SearchPage`, `SearchBox`, `SearchSummaryPill`, `ResultGroup`, `ResultRow`, `ResultsSkeleton`, `PublicProfilePage` (`FilterMenu` is in the skeleton); ranking in `Services/Search`.
- **Inbox:** `InboxPage`, `ThreadPage`, `SeekerChatRow`; chat parts in `Chats/` (`ChatScreen`, `ChatBubble`, `ChatComposer`).
- **Seeker:** `SeekerLayout`, `SeekerHome`, `CategoryRail`, `PostRequestCard`, `RecentSearchRow`, `SeekerReviewsPage`, `ToRateRow`, `WriteReviewPage`, `SeekerMePage`.

### Text and reference data
- `Services/Localization/AppText`: a singleton holding the chosen language. Use `T.Get(text)` and `T.Format(text, args)`.
- `Services/Localization/Copy`: **every UI string** as a `LocalizedText(English, Taglish)` pair, side by side, so the Taglish copy can be reviewed in one file.
- `Services/ReferenceData`: categories and jobs, categories and jobs (with price guides), towns, urgency, experience, all bilingual.

### Ports
- `IOnboardingStore` → `Local/FileOnboardingStore` (JSON, source-generated serializer, atomic write).
- `IContactLauncher` → `Local/DeviceContactLauncher` (MAUI `PhoneDialer` / `Sms`; the Android manifest declares the `tel`/`smsto` intent queries).
- `IProfessionalProfileRepository.SearchAsync` → `Api/ApiProfessionalProfileRepository` (`GET search/professionals?categoryId=…&serviceId=…&cityId=…&budgetId=…&skip=…&take=4` on SideGigPh.Api, ranked on the server).

## 6. Where answers live on the phone

### 6.1 No cookies: what a MAUI app uses
Blazor Hybrid code runs as **native .NET**, not in a browser. The WebView's `localStorage` exists, but only through JS interop. It is wiped with the WebView's data and can't be reached by C# services.

| Need | MAUI API | Android / iOS | Use for |
|------|----------|---------------|---------|
| Small flags | `Preferences` | SharedPreferences / NSUserDefaults | Tiny independent flags (none yet) |
| A document | JSON file in `FileSystem.AppDataDirectory` | App-private files | **The interview state** (`onboarding.json`) |
| Photos | Files in `AppDataDirectory/photos` | App-private files | The pro's own and work photos, each named by a new random id |
| Secrets | `SecureStorage` | Keystore / Keychain | Nothing yet. Firebase keeps its own session. |
| Queryable data | SQLite (`sqlite-net-pcl`) | — | **Later:** favorites, recently viewed, offline cache |
| Server cache | — | — | **Later:** recent listings and chats for offline use |

**No SQLite yet.** Onboarding is one document, read at launch and written on every answer. Add SQLite when local data needs *querying*. Android backup is off, so a reinstall starts with no answers: a published worker's listing comes back from the server once they sign in (`ListingRestore`, called by `LaunchRouter` while the phone holds no answers) and they open Pro home; anyone else answers the role question again.

### 6.2 The port
```csharp
public interface IOnboardingStore
{
    Task<OnboardingState> LoadAsync();   // a new, empty state when nothing is saved
    Task SaveAsync(OnboardingState state);
}
```

### 6.3 Anonymous session (considered, not used: everyone signs in first)
These are verified in the packages already referenced:
- `Plugin.Firebase.Auth` 3.1.1: `SignInAnonymouslyAsync()`, `IFirebaseUser.IsAnonymous`, `LinkWithPhoneNumberVerificationCodeAsync(code)`.
- `Plugin.Firebase.Auth.Google` 3.1.2: `LinkWithGoogleAsync()`.

A silent anonymous session at launch gives a UID for API calls and App Check without a login screen. At the gate, linking the phone or Google credential keeps the same UID. It needs **Anonymous** enabled in the Firebase console.

### 6.4 Anti-fraud tie-ins
- **Rule 1:** enforced **server-side** when a pro goes live, keyed by E.164 phone (and later the GCash number). The local draft is never trusted for this.

## 7. What to measure
- Drop-off per step, for both interviews and the language and role screens.
- **Seeker activation:** the first Call/Text tap. Also time from launch to results, and the share of results that fit the budget.
- **Pro activation:** preview confirmed (later, listing live). Also drafts left unfinished, and the distribution of rates and goals per trade and town. That last one is real data for the seeker's price hints.

## 8. Open questions
1. ~~**Edit name**~~: done, Me → Change name (the skeleton name page in edit mode).
2. **Monetization:** subscription, boost or lead fees? This decides when GCash is collected.
3. **Barangay-level location:** the 3 towns' barangays are server data now (`dbo.Barangays`, optional on the Seeker's town step and the post form); search and the workers' feed don't rank by barangay yet, and workers don't pick barangays.
4. ~~**Non-trade pros**~~: done, the "Others" tile saves what they type as their trade.
5. **Per-service town coverage:** today a pro's towns apply to all their services. If pros need "I do installs only in Taytay", coverage has to move to each service (and later to barangays).
6. **Category count (6 + Others today):** past about 10 tiles, S1 should show popular categories first with a "More" option, or add search (Hick's Law).
7. **Viber / Messenger** contact buttons, alongside Call and Text.

## 9. Build order
1. ✅ **Phase 1 (local-first interview):** language, role, both interviews, the money hooks, the store, sample-data results with Call/Text, the pro preview and home. `AuthPage` moved to `/verify`.
2. **Phase 2:** ✅ sign-in first (phone + Google, name, verified-number gate); in-app chat, listings and search on Azure SQL through SideGigPh.Api with the server-side anti-fraud checks, work photos.
3. **Phase 3 (Steadfast):** Pro home checklist and Level 2, share links (Facebook/Messenger), review prompts, behavior-triggered push.
