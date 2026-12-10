namespace SideGigPh.FrontDoor.Components.Landing;

/// <summary>The page's anchors (header links and every "Get early access" button scroll to them) and its outside links.</summary>
public static class Sections
{
    public const string HowItWorks = "how";
    public const string EarlyAccess = "early-access";
    public const string Trades = "trades";
    public const string Faq = "faq";

    /// <summary>
    /// The top of the page. Not an element id: the buttons carry their target as <c>data-scroll-to</c> so the
    /// prerendered page's own script (index.html) can scroll before Blazor has started.
    /// </summary>
    public const string Top = "top";

    /// <summary>What gets focus (wide screens only) when a button scrolls to the form.</summary>
    public const string EmailFieldSelector = "input[type=email]";

    /// <summary>The site's own text pages (docs/legal/, Pages/PrivacyPage… → DocumentView).</summary>
    public const string PrivacyUrl = "/privacy";
    public const string TermsUrl = "/terms";
    public const string DataUrl = "/data";
    public const string HelpUrl = "/help";

    /// <summary>The iPhone app on the App Store (bundle id com.tarbaho.app, Apple id 6837705349). Keep the /ph/ storefront: Tarbaho is
    /// only in the Philippine store, and a link without one falls back to the US store, a 404 on a computer or Android.</summary>
    public const string AppStoreUrl = "https://apps.apple.com/ph/app/tarbaho-home-services-app/id6837705349";

    /// <summary>The Android app on Google Play (package com.tarbaho.app).</summary>
    public const string PlayStoreUrl = "https://play.google.com/store/apps/details?id=com.tarbaho.app";

    /// <summary>The page's own address, shared by the Share buttons.</summary>
    public const string SiteUrl = "https://tarbaho.com/";
}
