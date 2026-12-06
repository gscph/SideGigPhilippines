# Legal pages and store readiness

The public pages, what the app does to meet the Play Store and App Store rules, and what is still left for you.
**They were drafted without a Philippine lawyer.** Have one review them before launch (see "Still to do").

| Page | File (the one source) | Public address (the website, `SideGigPh.FrontDoor`) |
|---|---|---|
| Privacy Policy | [`privacy-policy.md`](privacy-policy.md) | https://www.tarbaho.com/privacy |
| Terms of Service | [`terms-of-service.md`](terms-of-service.md) | https://www.tarbaho.com/terms |
| Your data / delete your account | [`data-handling.md`](data-handling.md) | https://www.tarbaho.com/data |
| Help and common questions (not legal; Me → About Tarbaho → Help) | [`help.md`](help.md) | https://www.tarbaho.com/help |

The website (`SideGigPh.FrontDoor`, tarbaho.com) embeds the four Markdown files and shows them as pages, prerendered
at publish so they open without JavaScript (`Pages/PrivacyPage`… → `Components/Documents/DocumentView`, `Documents/SiteDocument`); a merge to `main` that
changes a file here redeploys the site by itself (`deploy-website.yml`). They must stay free of `[placeholders]`
(`DocumentPagesTests`). The app links to the same addresses (`AppTheme.Legal`, `AppTheme.About`). The old API
addresses (`https://api.tarbaho.com/api/legal/privacy|terms|data|help`, `LegalFunctions`) answer with a permanent
redirect to these, for app builds and links from before the move.

**Where these addresses must be typed** (by hand, after the website is deployed):

| Where | Field | Address |
|---|---|---|
| Play Console → Policy → App content | Privacy policy | https://www.tarbaho.com/privacy |
| Play Console → App content → Data safety | Delete account URL | https://www.tarbaho.com/data |
| Play Console → Store presence → Store settings | Website | https://www.tarbaho.com/ |
| App Store Connect → App Privacy | Privacy Policy URL | https://www.tarbaho.com/privacy |
| App Store Connect → the version | Support URL / Marketing URL | https://www.tarbaho.com/help / https://www.tarbaho.com/ |
| TestFlight → Test information | Privacy Policy URL, Feedback / marketing | https://www.tarbaho.com/privacy |
| Google Cloud → Google Auth Platform → Branding (Firebase Google sign-in consent screen) | App home page, privacy policy, terms of service, authorized domain `tarbaho.com` | https://www.tarbaho.com/, …/privacy, …/terms |
| Firebase → Project settings → General | Public-facing name / support email unchanged; no URL | — |

**Operator:** Joseph F. Cadiao, an individual doing business as Tarbaho; Data Protection Officer: the same; address
Unit 409, Tower C, The Hive Residences, Ortigas Ave. Ext., Brgy. San Isidro, Taytay, Rizal; one inbox for privacy,
support and legal. **Promise:** reports, data requests and deletion-by-email are answered within **5 business days**
(blocking works at once). Venue: the courts of Rizal with jurisdiction over Taytay. Liability cap ₱1,000.

## What the app does for the stores

| # | Rule | Where it is done |
|---|---|---|
| 1 | **Delete account** in the app (Apple 5.1.1(v), Google Play) | Me → Delete account (`MePage`, `ConfirmActionCard`) → `LocalAccount.DeleteAccountAsync` → `DELETE users/me/account` (`UserStore.DeleteAccountAsync`: listing, photos, any references stored before they were dropped, chats, reviews written **and received**, blocks, devices, profile; then the Firebase account through the Admin SDK, `FirebaseAccountDeleter`) → the phone deletes the Firebase account itself if the server couldn't, and signs out. Without the app: [`data-handling.md`](data-handling.md) §4 (the Play Console "Delete account URL") |
| 2 | **Report and block** (Apple 1.2, Google Play user-generated content) | 🚩 on a worker's profile, on each review, and in both chat screens → `ReportPage` (`/report/{side}/{subject}/{uid}`): reason, note, "also block" (on by default), or block only. `POST reports`, `PUT blocks/{uid}` (`SafetyStore`). A block either way hides the two from each other at once: search, profile (404), Inbox, new messages (`403 blocked`) |
| 3 | **Agree to the Terms and Privacy Policy** at sign-in | `LegalConsent` under the sign-in buttons ("By continuing, you agree to our Terms of Service and Privacy Policy", both linked) |
| 4 | **Policy links in the app** | Me (both sides) → "Privacy and terms": the three pages |
| 5 | **Sign in with Apple** next to Google (Apple 4.8), iOS only | `AppleSignInButton`, `FirebaseIdentityProvider.SignInWithAppleAsync`, `Platforms/iOS/Entitlements.plist` |
| 6 | ~~Reference consent~~ | **Gone with references** (dropped November 18, 2026): the app no longer asks for third people's details. Rows stored before then are read by nothing and purged by Delete account (Privacy Policy §3.4) |
| 7 | **Act on reports** within 5 business days | `dbo.Reports` (query below) |
| 8 | **Public policy pages** | The website pages above (`SideGigPh.FrontDoor`: `/privacy`, `/terms`, `/data`, `/help`); the API's `GET legal/{page}` only redirects (`LegalFunctions`) |

### Reading and closing reports

```sql
-- Open reports, oldest first, with how many reports the same person has
SELECT r.Id, r.CreatedAt, r.Kind, r.Reason, r.Note, r.TargetUid, r.SubjectId,
       (SELECT COUNT(*) FROM dbo.Reports x WHERE x.TargetUid = r.TargetUid) AS ReportsAboutThem
FROM dbo.Reports r WHERE r.Status = 'open' ORDER BY r.CreatedAt;

-- After acting (e.g. removing a listing: DELETE dbo.Professionals WHERE Id = '<uid>'; or disabling the Firebase user)
UPDATE dbo.Reports SET Status = 'actioned', ResolvedAt = SYSDATETIMEOFFSET() WHERE Id = <id>;
-- Nothing wrong
UPDATE dbo.Reports SET Status = 'dismissed', ResolvedAt = SYSDATETIMEOFFSET() WHERE Id = <id>;
```

## Still to do (you)

1. **`FirebaseServiceAccount` on the Function App** (already used for notifications): without it the server can't
   delete Firebase accounts and the phone does it, which Firebase may refuse for an old sign-in.
2. **Sign in with Apple setup:** Apple Developer → the App ID → enable *Sign in with Apple*, regenerate the
   provisioning profile; Firebase console → Authentication → Sign-in method → enable **Apple**. Build iOS on a Mac
   (it can't be compile-checked on Windows).
3. **Store forms** (answers below), the support email on both listings, a **review test account** (Firebase →
   Authentication → Phone → a test number with a fixed code), age rating **18+**.
4. **A Philippine lawyer's review** of the four pages, especially whether a DOLE license question arises (Labor
   Code Art. 13(b)) and whether the Internet Transactions Act (RA 11967) needs DTI registration.
5. If you register a business name with DTI, add it to the operator line in all four pages.
6. Apple 1.2 also lists "a method for filtering objectionable material": the blocked-words filter covers posts, offers,
   reviews, ratings, display names and feedback (`SideGigPh.Contracts/Moderation/BlockedWords`); chats and a Skilled
   Worker's typed "Others" work on their listing are not filtered yet, and reporting and blocking cover them.

## Store forms

**Google Play → Data safety** and **App Store Connect → App Privacy** (no tracking, nothing used for ads, all
transferred encrypted, users can request deletion):

| Data type | Collected | Shared with third parties* | Purpose | Linked to user | Optional |
|---|---|---|---|---|---|
| Name | Yes | No | App functionality | Yes | No |
| Phone number | Yes | No | App functionality, fraud prevention | Yes | No |
| Email address | Yes (Google / Apple sign-in) | No | Account management | Yes | Yes |
| Photos | Yes | No | App functionality | Yes | Workers: no; Customers: yes |
| Messages (in-app chat) | Yes | No | App functionality | Yes | No |
| Other user content (listing, reviews, reports, "Others" text) | Yes | No | App functionality, safety, analytics (Others) | Yes | — |
| Crash logs / diagnostics | Yes | No | Analytics (app stability) | **No** | Yes (switch) |
| App activity: in-app search history and app interactions (our own usage counts, `app_events`, policy §3.3) | Yes | No | Analytics | Yes (opaque account id; removed on Delete account) | No |
| Device or other IDs (push token, random install id) | Yes | No | App functionality | Yes (push) / No (install id) | — |
| Precise location (optional: "Use my location"; a customer's "Send my location" to the worker they picked, removed when the job is done or cancelled) | Yes | No (sent on the user's own tap to one other user) | App functionality | Yes | Yes |
| Contacts, financial info, browsing history, health | **No** | — | — | — | — |

\* Firebase and Azure are **service providers** processing on our behalf, which both stores count as "not shared".
Usage counts are our own (`app_events`, no SDK). If an analytics or advertising SDK is ever added, update the policy §3.3 and this table first, and keep the
`AD_ID` permission out of the Android manifest so the Play form can still say no advertising ID.

## Legal-risk review (Philippine law)

| # | Risk | Status |
|---|---|---|
| L1 | Employment / recruitment wording (Labor Code Art. 13(b)) | **Fixed:** role screen "Find a skilled worker or offer your services", worker tile "I offer my skills", tagline "Offer your skills…"; reports can flag "Offering a job or hiring workers"; Terms §3.4 bans employment posts |
| L2 | "Minimum wage" price floor (control over pay; NCR wage shown in Rizal) | **Removed:** there is no wage or price floor any more (`023-schema-worker-price.sql` deleted the config rows). A worker types one average price per service, shown as "only a guide, not the final amount"; the price guides are only guides |
| L3 | "Why you can trust them" | **Fixed:** "What we checked" |
| L4 | Third-party data (references) | **Removed:** references are no longer collected (Privacy Policy §3.4). Old rows stay until a later guarded script drops the `ProfessionalReferences` table (needs the owner's OK); Delete account purges them meanwhile |
| L5 | Internet Transactions Act (RA 11967) | Report/block and a reachable inbox cover the usual duties; counsel to confirm DTI registration |
| L6 | Errands that handle money | Terms put it on the users; consider a safety line on the Errands trade |
| L7 | Licensed trades (electrical, refrigerants, pesticides) | Terms §5(c) puts it on the worker |
| L8 | NPC registration | DPO named; register with the NPC when the user count makes it mandatory |

No clause shields us from our own **fraud, bad faith or gross negligence** (Civil Code Arts. 1171–1172) or from
Data Privacy Act duties. The Terms hold up by staying honest about what the app does: no dispatching, no payments,
no control over how work is done, no promises about workers.
