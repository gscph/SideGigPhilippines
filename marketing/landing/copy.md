# Tarbaho landing page: copy (English / Taglish)

> **Superseded by the built page (23 Nov 2026).** The live wording is `SideGigPh.FrontDoor/Localization/Copy.cs` and the layout `SideGigPh.FrontDoor/Components/Landing/`; change those, not this brief. Since this brief: Pest Control replaced Solar, a worker's price is one number, no line may say "0% commission" / "walang komisyon" (it could later look like bait-and-switch), the form asks Android or iPhone first (iPhone gets the public TestFlight link at once), the privacy, terms, data and help pages are on the site itself (www.tarbaho.com/privacy|terms|data|help), the Early Access form sits in the hero at the top, a Numbers section (real counts only) follows Trades and towns, the layout follows the Tivo template (purple header and hero band, rounded shadowed cards) in Tarbaho's colors, and sign-ups are kept in Azure SQL (`dbo.EarlyAccessSignups`).

Rules kept: workers are Kuya / Ate / Manong / Manang; no job / hire / employment / salary / "minimum wage"; we never vouch for a worker ("what we checked"); no stats, users, testimonials or launch dates; the app is not in stores yet ("soon").

---

## Page meta

- `<title>`
  - EN: Tarbaho: find a Kuya or Ate nearby
- Meta description
  - EN: Tarbaho is a free local directory in Rizal. Post what you need done, get offers from Kuya and Ate nearby, and pay them directly. Angono first.
- Open Graph title
  - EN: Tarbaho: a Kuya or Ate near you
  - TL: Tarbaho: may Kuya o Ate na malapit sa'yo
- Open Graph description
  - EN: Aircon, construction, errands and more in Angono, Antipolo and Taytay. Get early access.
  - TL: Aircon, construction, errands at iba pa sa Angono, Antipolo at Taytay. Mag-early access na.

---

## Header

- Nav: How it works
  - EN: How it works
  - TL: Paano gumagana
- Nav: For workers
  - EN: For workers
  - TL: Para sa workers
- Nav: Towns
  - EN: Towns
  - TL: Mga bayan
- Nav: FAQ
  - EN: FAQ
  - TL: Mga tanong
- Nav button
  - EN: Get early access
  - TL: Mag-early access
- Language toggle: English
  - EN: English
  - TL: English
- Language toggle: Taglish
  - EN: Taglish
  - TL: Taglish
- Language toggle aria-label
  - EN: Choose language
  - TL: Pumili ng wika

---

## Hero

- Headline (≤ 8 words)
  - EN: Need work done at home? Kuya's nearby.
  - TL: May ipapagawa sa bahay? May Kuya malapit.
- Sub (≤ 22 words)
  - EN: Post what you need done and your budget. Kuya and Ate nearby send offers. You pay them directly.
  - TL: I-post ang ipapagawa at budget mo. Mag-aalok ang mga Kuya at Ate na malapit. Diretso ang bayad sa kanila.
- Primary CTA (scrolls to the form)
  - EN: Get early access
  - TL: Mag-early access
- Secondary link (scrolls to workers' steps)
  - EN: Skilled worker? Get more customers
  - TL: Skilled worker ka? Dagdag kliyente
- Store badges caption
  - EN: Android and iOS: soon
  - TL: Android at iOS: malapit na

---

## How it works: households

- Section heading
  - EN: How it works
  - TL: Paano gumagana
- Tab / sub-heading
  - EN: For households
  - TL: Para sa mga nagpapagawa
- Step 1 title
  - EN: Post what you need done
  - TL: I-post ang ipapagawa
- Step 1 text
  - EN: Pick the service, your town and your own budget. Add photos if you like.
  - TL: Piliin ang serbisyo, bayan at sariling budget mo. Lagyan ng picture kung gusto mo.
- Step 2 title
  - EN: Get offers nearby
  - TL: Tumanggap ng alok
- Step 2 text
  - EN: Kuya and Ate near you send their price. See their reviews and what we checked.
  - TL: Magpapadala ng presyo ang mga Kuya at Ate na malapit. Tingnan ang reviews at ang na-check namin.
- Step 3 title
  - EN: Pick, chat, pay after
  - TL: Piliin, mag-chat, bayad pagkatapos
- Step 3 text
  - EN: Chat in the app. Pay the worker directly after the work, at the price you both agreed.
  - TL: Mag-chat sa app. Bayaran si Kuya o Ate pagkatapos ng trabaho, sa presyong napagkasunduan.

## How it works: workers

- Tab / sub-heading
  - EN: For skilled workers
  - TL: Para sa skilled workers
- Intro line
  - EN: More customers near you. Keep 100% of what they pay.
  - TL: Dagdag kliyente na malapit sa'yo. Sa'yo ang buong bayad.
- Step 1 title
  - EN: List yourself for free
  - TL: Mag-lista nang libre
- Step 1 text
  - EN: Your trade, the towns you go to, and your own price.
  - TL: Ang trade mo, mga bayan na pinupuntahan mo, at sariling presyo mo.
- Step 2 title
  - EN: See Requests nearby
  - TL: Tingnan ang Requests sa malapit
- Step 2 text
  - EN: Households post what they need done. Send your offer or take their budget.
  - TL: Nagpo-post ang mga nagpapagawa. Mag-alok ng presyo o kunin ang budget nila.
- Step 3 title
  - EN: Get the work, keep it all
  - TL: Makuha ang gawa, buo ang bayad
- Step 3 text
  - EN: The household pays you after the work. Your number stays private until they pick you.
  - TL: Ikaw ang babayaran pagkatapos ng gawa. Private ang number mo hanggang piliin ka.

---

## Trades strip

- Heading
  - EN: Kuya and Ate for every kind of work
  - TL: May Kuya at Ate sa bawat klase ng gawa
- Labels (match the app's trade names)
  - EN: Aircon · Construction · Errands · Driver (On-Call) · Car Mechanic · Pest Control
  - TL: Aircon · Construction · Errands · Driver (On-Call) · Mekaniko · Pest Control
- Construction sub-line
  - EN: Foreman, carpentry, electrical, plumbing, masonry, tiles, welding, roofing
  - TL: Foreman, karpintero, electrical, tubero, mason, tiles, welding, bubong at alulod

---

## Early Access block (centre of the page)

- Eyebrow
  - EN: Early access
  - TL: Early access
- Big headline
  - EN: Be first in Angono
  - TL: Mauna ka sa Angono
- Sub
  - EN: Leave your email. We'll tell you the moment Tarbaho opens near you.
  - TL: Iwan ang email mo. Sasabihan ka namin pag bukas na ang Tarbaho sa inyo.
- Worker perk line (shown when Worker is picked)
  - EN: Workers on the list set up their profile first and see Requests first.
  - TL: Ang workers na nasa listahan, unang makakapag-setup at unang makakakita ng Requests.
- Email label
  - EN: Email
  - TL: Email
- Email placeholder
  - EN: you@gmail.com
  - TL: ikaw@gmail.com
- Role question label
  - EN: I am a…
  - TL: Ako ay…
- Role option: Household
  - EN: Household: I need work done
  - TL: Nagpapagawa: may ipapagawa ako
- Role option: Worker
  - EN: Worker: I offer my skills
  - TL: Worker: may skills akong ia-alok
- Button
  - EN: Get early access
  - TL: Mag-early access
- Privacy line
  - EN: Only to tell you about Tarbaho. No spam. Leave anytime.
  - TL: Para lang sa balita ng Tarbaho. Walang spam. Pwede kang umalis kahit kailan.
- Privacy link text (after the privacy line)
  - EN: Privacy Policy
  - TL: Privacy Policy

### Validation

- Empty email
  - EN: Please type your email.
  - TL: Pakilagay ang email mo.
- Invalid email
  - EN: That email looks wrong. Check it again.
  - TL: Mukhang mali ang email. Pakicheck ulit.
- No role picked
  - EN: Pick one: Household or Worker.
  - TL: Pumili isa: Nagpapagawa o Worker.

### States

- Sending (button text)
  - EN: Sending…
  - TL: Sine-send…
- Success title
  - EN: Salamat! You're on the list.
  - TL: Salamat! Nasa listahan ka na.
- Success text
  - EN: We'll email you when Tarbaho is ready in Angono. Share it with a neighbor or a Kuya you trust.
  - TL: I-email ka namin pag ready na ang Tarbaho sa Angono. I-share mo sa kapitbahay o sa kakilalang Kuya.
- Already on the list
  - EN: You're already on the list. We'll email you soon.
  - TL: Nasa listahan ka na. I-email ka namin agad.
- Error
  - EN: That didn't send. Please try again.
  - TL: Hindi na-send. Pakisubukan ulit.
- Offline
  - EN: No internet. Check your connection and try again.
  - TL: Walang internet. I-check ang connection at subukan ulit.

---

## Trust section

- Heading
  - EN: Why Tarbaho
  - TL: Bakit Tarbaho
- Point 1 title
  - EN: Pay the worker directly
  - TL: Diretso ang bayad
- Point 1 text
  - EN: Cash or GCash, straight to Kuya or Ate. The money never passes through the app.
  - TL: Cash o GCash, diretso kay Kuya o Ate. Hindi dumadaan sa app ang bayad.
- Point 2 title
  - EN: Numbers stay private
  - TL: Private ang number
- Point 2 text
  - EN: Chat in the app first. Numbers show only after the household picks a worker.
  - TL: Chat muna sa app. Lalabas lang ang number pag may napili na.
- Point 3 title
  - EN: What we checked
  - TL: Ang na-check namin
- Point 3 text
  - EN: Workers can add a government ID or NBI / police clearance badge. A person checks each one, with AI help on IDs.
  - TL: Pwedeng maglagay si Kuya o Ate ng government ID o NBI / police clearance badge. Tao ang nagche-check, may tulong ng AI sa ID.
- Point 4 title
  - EN: Real reviews
  - TL: Totoong reviews
- Point 4 text
  - EN: Reviews come after the work, from both sides.
  - TL: Ang reviews, pagkatapos ng gawa, galing sa magkabilang side.

---

## Towns section

- Heading
  - EN: Starting in Rizal
  - TL: Sa Rizal muna
- Sub
  - EN: We start in one town, then grow barangay by barangay.
  - TL: Isang bayan muna, tapos isa-isang barangay.
- Angono
  - EN: Angono: first
  - TL: Angono: una
- Antipolo
  - EN: Antipolo: next
  - TL: Antipolo: susunod
- Taytay
  - EN: Taytay: next
  - TL: Taytay: susunod
- Footnote
  - EN: Not in these towns yet? Join the list anyway and we'll let you know.
  - TL: Wala ka sa mga bayang ito? Sumali pa rin, sasabihan ka namin.

---

## FAQ

- Heading
  - EN: Questions
  - TL: Mga tanong
- Q1
  - EN: Is Tarbaho free?
  - TL: Libre ba ang Tarbaho?
- A1
  - EN: Yes. Free to post and free to list.
  - TL: Oo. Libre mag-post at libre mag-lista.
- Q2
  - EN: How do I pay?
  - TL: Paano magbayad?
- A2
  - EN: You pay the worker directly after the work, at the price you both agreed. The money never passes through the app.
  - TL: Diretso mong babayaran si Kuya o Ate pagkatapos ng gawa, sa presyong napagkasunduan. Hindi dumadaan sa app ang bayad.
- Q3
  - EN: Where does it work?
  - TL: Saan ito pwede?
- A3
  - EN: Angono first, then Antipolo and Taytay in Rizal.
  - TL: Angono muna, tapos Antipolo at Taytay sa Rizal.
- Q4
  - EN: When can I use it?
  - TL: Kailan ko magagamit?
- A4
  - EN: Soon on Android and iOS. Join the early access list and we'll email you when it opens.
  - TL: Malapit na sa Android at iOS. Sumali sa early access at i-email ka namin pag bukas na.
- Q5
  - EN: How are workers checked?
  - TL: Paano chine-check ang workers?
- A5
  - EN: Workers can send a government ID or an NBI / police clearance. A person looks at each one; AI helps read IDs. Each profile shows what we checked, and reviews come after the work.
  - TL: Pwedeng magpadala ang workers ng government ID o NBI / police clearance. Tao ang tumitingin sa bawat isa; tumutulong ang AI sa pagbasa ng ID. Makikita sa profile ang na-check namin, at may reviews pagkatapos ng gawa.

---

## Bottom repeat CTA

- Headline
  - EN: Ready when Angono is
  - TL: Handa na pag bukas sa Angono
- Sub
  - EN: Households and workers: get on the list now.
  - TL: Nagpapagawa man o worker: sumali na sa listahan.
- Button (scrolls to the form)
  - EN: Get early access
  - TL: Mag-early access

---

## Footer

- Tagline (same as the app)
  - EN: Offer your skills, or find a Kuya or Ate nearby.
  - TL: Umextra para sa Pamilya, o maghanap ng Kuya o Ate malapit sa'yo.
- Privacy link
  - EN: Privacy
  - TL: Privacy
- Terms link
  - EN: Terms
  - TL: Terms
- Copyright
  - EN: © 2026 Tarbaho
  - TL: © 2026 Tarbaho
