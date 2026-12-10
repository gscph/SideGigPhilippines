namespace SideGigPh.FrontDoor.Localization;

/// <summary>
/// Every word on the landing page, English and Taglish (from marketing/landing/copy.md). The app's copy rules hold:
/// workers are Kuya / Ate / Manong / Manang; service words, never job / hire / employment / salary; we never vouch for a
/// worker ("what we checked"); no stats, testimonials or launch dates.
/// </summary>
public static class Copy
{
    public static class Meta
    {
        // What Google shows as the result's title; the words people search (marketing/seo/keywords.md). The description
        // is index.html's own, so the page has exactly one.
        public static readonly Say Title = new("Aircon cleaning, tubero, electrician in Angono | Tarbaho", "Linis aircon, tubero, electrician sa Angono | Tarbaho");
    }

    public static class Header
    {
        public static readonly Say HowItWorks = new("How it works", "Paano gumagana");
        public static readonly Say Trades = new("Trades", "Mga serbisyo");
        public static readonly Say Faq = new("FAQ", "Mga tanong");
        public static readonly Say Download = new("Download", "I-download");
        public static readonly Say LanguageLabel = new("Choose language", "Pumili ng wika");
        public static readonly Say English = new("EN", "EN");
        public static readonly Say Taglish = new("Taglish", "Taglish");
        public static readonly Say Home = new("Tarbaho, back to top", "Tarbaho, balik sa taas");
    }

    public static class Hero
    {
        // The Facebook page's words, so the page and the posts say the same thing.
        public static readonly Say Eyebrow = new("Powered by AI · Android & iPhone", "Powered by AI · Android at iPhone");
        public static readonly Say Headline = new("Finding skilled workers has never been easier.", "Mas madali na ngayong humanap ng skilled worker.");
        public static readonly Say Sub = new(
            "Tarbaho connects homes in Angono, Antipolo and Taytay with skilled workers nearby: Aircon, Construction, Pasabay, Driver, Auto and Pest Control. See their prices, chat in the app.",
            "Kinokonekta ng Tarbaho ang mga bahay sa Angono, Antipolo at Taytay sa mga skilled worker na malapit: Aircon, Construction, Pasabay, Driver, Auto at Pest Control. Kita agad ang presyo, chat sa app.");
        public static readonly Say ShotSearch = new("The app: Aircon Technicians in Angono, each with a price", "Ang app: mga Aircon Technician sa Angono, may presyo bawat isa");
        public static readonly Say ShotOffer = new("The app: a worker sending a price for a request", "Ang app: si Kuya nagpapadala ng presyo sa isang request");
    }

    /// <summary>Section titles: the plain part, then the last word(s) shown on a tint highlight.</summary>
    public static class Titles
    {
        public static readonly (Say Lead, Say Mark) HowItWorks = (new("How it", "Paano"), new("works", "gumagana"));
        public static readonly (Say Lead, Say Mark) Why = (new("Why", "Bakit"), new("Tarbaho", "Tarbaho"));
        public static readonly (Say Lead, Say Mark) Trades = (new("Every kind of", "Bawat klase ng"), new("work", "gawa"));
        public static readonly (Say Lead, Say Mark) Trust = (new("Know who's", "Kilalanin ang"), new("coming", "darating"));
        public static readonly (Say Lead, Say Mark) Numbers = (new("Tarbaho in", "Tarbaho sa"), new("numbers", "numero"));
        public static readonly (Say Lead, Say Mark) Faq = (new("Your", "Mga"), new("questions", "tanong"));
    }

    /// <summary>Real counts only (never users, sign-ups or ratings before there are any).</summary>
    public static class Numbers
    {
        public static readonly Say TradesTitle = new("Trades", "Klase ng serbisyo");
        public static readonly Say TradesText = new("Aircon, construction, errands, on-call driver, car mechanic and pest control.", "Aircon, construction, errands, driver, mekaniko at pest control.");
        public static readonly Say ConstructionTitle = new("Construction services", "Serbisyo sa construction");
        public static readonly Say ConstructionText = new("Foreman to helper: carpentry, electrical, plumbing, roofing and more.", "Foreman hanggang helper: karpintero, electrical, tubero, bubong at iba pa.");
        public static readonly Say TownsTitle = new("Towns in Rizal", "Bayan sa Rizal");
        public static readonly Say TownsText = new("Angono first, then Antipolo and Taytay.", "Angono muna, tapos Antipolo at Taytay.");
        public static readonly Say BadgesTitle = new("Badges we check", "Badge na chine-check");
        public static readonly Say BadgesText = new("Government ID and NBI or police clearance.", "Government ID at NBI o police clearance.");
    }

    public static class Stores
    {
        public static readonly Say AndroidPlay = new("On Google Play", "Nasa Google Play");
        public static readonly Say IosAppStore = new("On the App Store", "Nasa App Store");
        public static readonly Say AndroidLabel = new("Android app on Google Play", "Android app sa Google Play");
        public static readonly Say IosLabel = new("iPhone app on the App Store", "iPhone app sa App Store");
    }

    public static class Sides
    {
        public static readonly Say Household = new("I need work done", "May ipapagawa ako");
        public static readonly Say Worker = new("I'm a Kuya / Ate", "Kuya / Ate ako");
        public static readonly Say WorkerIntro = new("More customers near you, at your own price.", "Dagdag kliyente na malapit sa'yo, sa sarili mong presyo.");

        public static readonly Say H1Title = new("Post what you need done", "I-post ang ipapagawa");
        public static readonly Say H1Text = new("Pick the service, your town and your own budget. Add photos if you like.", "Piliin ang serbisyo, bayan at sariling budget mo. Lagyan ng picture kung gusto mo.");
        public static readonly Say H2Title = new("Get offers nearby", "Tumanggap ng alok");
        public static readonly Say H2Text = new("Kuya and Ate near you send their price. See their reviews and what we checked.", "Magpapadala ng presyo ang mga Kuya at Ate na malapit. Tingnan ang reviews at ang na-check namin.");
        public static readonly Say H3Title = new("Pick, chat, pay after", "Piliin, mag-chat, bayad pagkatapos");
        public static readonly Say H3Text = new("Chat in the app. Pay the worker directly after the work, at the price you both agreed.", "Mag-chat sa app. Bayaran si Kuya o Ate pagkatapos ng trabaho, sa presyong napagkasunduan.");

        public static readonly Say W1Title = new("List yourself for free", "Mag-lista nang libre");
        public static readonly Say W1Text = new("Your trade, the towns you go to, and your own price.", "Ang trade mo, mga bayan na pinupuntahan mo, at sariling presyo mo.");
        public static readonly Say W2Title = new("See Requests nearby", "Tingnan ang Requests sa malapit");
        public static readonly Say W2Text = new("Households post what they need done. Send your offer or take their budget.", "Nagpo-post ang mga nagpapagawa. Mag-alok ng presyo o kunin ang budget nila.");
        public static readonly Say W3Title = new("Get the work, get paid directly", "Makuha ang gawa, diretso ang bayad");
        public static readonly Say W3Text = new("The household pays you after the work. Your number stays private until they pick you.", "Ikaw ang babayaran pagkatapos ng gawa. Private ang number mo hanggang piliin ka.");

        public static readonly Say H1Shot = new("The app: posting what you need done, with where, when and your budget", "Ang app: pag-post ng kailangan mo, kung saan, kailan at budget mo");
        public static readonly Say H2Shot = new("The app: three offers for aircon cleaning, each with a price", "Ang app: tatlong offer para sa linis ng aircon, may presyo bawat isa");
        public static readonly Say H3Shot = new("The app: a chat between a household and a Kuya", "Ang app: chat ng household at ni Kuya");
        public static readonly Say W1Shot = new("The app: a Kuya typing his usual price per service", "Ang app: si Kuya nilalagay ang usual na presyo niya");
        public static readonly Say W2Shot = new("The app: a request nearby, and the Kuya sending his price", "Ang app: isang request malapit, at si Kuya nagpapadala ng presyo");
        public static readonly Say W3Shot = new("The app: chatting with the household that picked you", "Ang app: chat sa household na pumili sa iyo");
    }

    public static class Promises
    {
        public static readonly Say ZeroTitle = new("Pay the worker directly", "Diretso ang bayad");
        public static readonly Say ZeroText = new("Cash or GCash, straight to Kuya or Ate. The money never passes through the app.", "Cash o GCash, diretso kay Kuya o Ate. Hindi dumadaan sa app ang bayad.");
        public static readonly Say PriceTitle = new("Your own price", "Sariling presyo");
        public static readonly Say PriceText = new("Households set a budget, workers set their own price. You agree on the final price.", "May budget ang nagpapagawa, may sariling presyo si Kuya o Ate. Kayo ang magkakasundo.");
        public static readonly Say PrivateTitle = new("Numbers stay private", "Private ang number");
        public static readonly Say PrivateText = new("Chat in the app first. Numbers show only after the household picks a worker.", "Chat muna sa app. Lalabas lang ang number pag may napili na.");
        public static readonly Say NearbyTitle = new("Nearby, pay after", "Malapit lang, bayad pagkatapos");
        public static readonly Say NearbyText = new("Kuya and Ate from your town. You pay after the work is done.", "Kuya at Ate na taga-bayan mo. Bayad pagkatapos ng gawa.");
    }

    /// <summary>The hero's download card and the store buttons at the bottom of the page.</summary>
    public static class Download
    {
        public static readonly Say Title = new("Get the free app", "I-download ang libreng app");
        public static readonly Say Sub = new("For households and for Kuya / Ate. Pick your phone:", "Para sa nagpapagawa at kay Kuya / Ate. Piliin ang phone mo:");
        public static readonly Say Android = new("Download for Android", "I-download sa Android");
        public static readonly Say Iphone = new("Download for iPhone", "I-download sa iPhone");
        public static readonly Say Note = new("Free on Google Play and the App Store.", "Libre sa Google Play at App Store.");
    }

    public static class Trades
    {
        public static readonly Say Heading = new("Kuya and Ate for every kind of work", "May Kuya at Ate sa bawat klase ng gawa");
        public static readonly Say ServicesHeading = new("Services in Angono, Antipolo and Taytay, Rizal", "Mga serbisyo sa Angono, Antipolo at Taytay, Rizal");
        public static readonly Say ServicesSub = new("Find a Kuya or Ate near you, see their price, and chat in the app.", "Humanap ng Kuya o Ate na malapit sa'yo, kita ang presyo, chat sa app.");
        public static readonly Say TownsHeading = new("Starting in Rizal", "Sa Rizal muna");
        public static readonly Say AllTrades = new("All trades", "Lahat ng serbisyo");
        public static readonly Say Construction = new("Construction", "Construction");
        public static readonly Say TownsSub = new("We start in one town, then grow barangay by barangay.", "Isang bayan muna, tapos isa-isang barangay.");
        public static readonly Say First = new("Starting here", "Dito muna");
        public static readonly Say Next = new("Next", "Susunod");
        public static readonly Say TownsFootnote = new("Not in these towns yet? Get the app anyway: we grow town by town.", "Wala ka sa mga bayang ito? I-download pa rin: isa-isang bayan kami lumalaki.");
    }

    public static class Trust
    {
        public static readonly Say BadgesTitle = new("What we checked", "Ang na-check namin");
        public static readonly Say BadgesText = new("Workers can add a government ID or NBI / police clearance badge. A person checks each one, with AI help on IDs.", "Pwedeng maglagay si Kuya o Ate ng government ID o NBI / police clearance badge. Tao ang nagche-check, may tulong ng AI sa ID.");
        public static readonly Say PrivateTitle = new("Chat first, number later", "Chat muna, number mamaya");
        public static readonly Say PrivateText = new("Talk in the app. Numbers show only once the household picks a worker.", "Mag-usap sa app. Lalabas lang ang number pag may napili na.");
        public static readonly Say ReportTitle = new("Report and block", "Report at block");
        public static readonly Say ReportText = new("On every profile and chat. We answer reports within 5 business days.", "Nasa bawat profile at chat. Sinasagot namin ang report sa loob ng 5 business days.");
        public static readonly Say Reviews = new("Reviews come after the work, from both sides.", "Ang reviews, pagkatapos ng gawa, galing sa magkabilang side.");
    }

    public static class Faq
    {
        public static readonly (Say Q, Say A)[] Items =
        [
            (new("Is Tarbaho free?", "Libre ba ang Tarbaho?"),
             new("Yes. Free to post and free to list.", "Oo. Libre mag-post at libre mag-lista.")),
            (new("What can I find on Tarbaho?", "Ano'ng makikita sa Tarbaho?"),
             new("Aircon cleaning, repair, freon and installation; construction: plumbers (tubero), electricians, carpenters (karpintero), masons, tiles, welding and roof repair; pest control for termites (anay), cockroaches, rats and mosquitoes; errands like house cleaning, grocery and PasaBuy; on-call drivers for the day, out-of-town trips and airport transfers; and car mechanics (mekaniko).",
                 "Linis aircon, repair, pa-freon at pakabit; construction: tubero, electrician, karpintero, mason, tiles, welding at ayos bubong; pest control sa anay, ipis, daga at lamok; errands gaya ng linis bahay, pa-grocery at PasaBuy; driver per araw, pang-out of town at hatid-sundo sa airport; at mekaniko ng kotse.")),
            (new("How do I pay?", "Paano magbayad?"),
             new("You pay the worker directly after the work, at the price you both agreed. The money never passes through the app.", "Diretso mong babayaran si Kuya o Ate pagkatapos ng gawa, sa presyong napagkasunduan. Hindi dumadaan sa app ang bayad.")),
            (new("Where does it work?", "Saan ito pwede?"),
             new("Angono first, then Antipolo and Taytay in Rizal.", "Angono muna, tapos Antipolo at Taytay sa Rizal.")),
            (new("When can I use it?", "Kailan ko magagamit?"),
             new("Now. Android: free on Google Play. iPhone: free on the App Store.", "Ngayon na. Android: libre sa Google Play. iPhone: libre sa App Store.")),
            (new("How are workers checked?", "Paano chine-check ang workers?"),
             new("Workers can send a government ID or an NBI or police clearance. A person looks at each one; AI helps read IDs. Each profile shows what we checked, and reviews come after the work.",
                 "Pwedeng magpadala ang workers ng government ID o NBI o police clearance. Tao ang tumitingin sa bawat isa; tumutulong ang AI sa pagbasa ng ID. Makikita sa profile ang na-check namin, at may reviews pagkatapos ng gawa.")),
        ];
    }

    public static class Repeat
    {
        public static readonly Say Headline = new("Get Tarbaho today", "I-download na ang Tarbaho");
        public static readonly Say Sub = new("Free for households and workers, on Android and iPhone.", "Libre para sa nagpapagawa at sa workers, sa Android at iPhone.");
    }

    public static class NotFound
    {
        public static readonly Say Title = new("This page isn't here.", "Wala ang page na ito.");
        public static readonly Say Home = new("Go to Tarbaho", "Punta sa Tarbaho");
    }

    public static class Footer
    {
        public static readonly Say Tagline = new("Offer your skills, or find a Kuya or Ate nearby.", "Umextra para sa Pamilya, o maghanap ng Kuya o Ate malapit sa'yo.");
        public static readonly Say Line = new("A free local directory in Rizal.", "Libreng local directory sa Rizal.");
        public static readonly Say Privacy = new("Privacy", "Privacy");
        public static readonly Say Terms = new("Terms", "Terms");
        public static readonly Say Help = new("Help", "Tulong");
        public static readonly Say Data = new("Delete your account", "I-delete ang account");
        public static readonly Say Copyright = new("© 2026 Tarbaho", "© 2026 Tarbaho");
    }
}
