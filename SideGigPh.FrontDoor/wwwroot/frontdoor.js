// The landing page's few browser helpers (PageScript.cs calls them). Storage can be blocked (private tabs, the
// Facebook in-app browser), so every read and write is wrapped: the page works without it.

export function read(key) {
    try { return localStorage.getItem(key); } catch { return null; }
}

export function write(key, value) {
    try {
        if (value === null || value === undefined) localStorage.removeItem(key);
        else localStorage.setItem(key, value);
    } catch { /* storage blocked: nothing to remember */ }
}

export function browserLanguage() {
    return (navigator.languages && navigator.languages[0]) || navigator.language || "";
}

export function setHtmlLang(lang) {
    document.documentElement.lang = lang === "tl" ? "fil" : "en";
}

// Blazor runs the scroll buttons from here on, so index.html's early click handler stands down.
window.fdReady = true;

// Scrolls a section into view; a card (the hero's download card) is centred.
export function scrollToSection(id, center) {
    const target = document.getElementById(id);
    if (!target) return;
    target.scrollIntoView({ behavior: "smooth", block: center ? "center" : "start" });
}

export function scrollToTop() {
    window.scrollTo({ top: 0, behavior: "smooth" });
}

// Tells .NET whether a section is on screen (the header hides its "Download" button while the download card shows).
const watchers = new Map();
export function watchSection(id, dotnet) {
    const target = document.getElementById(id);
    if (!target || !("IntersectionObserver" in window)) return;
    const observer = new IntersectionObserver(entries => {
        for (const e of entries) dotnet.invokeMethodAsync("SectionVisible", e.isIntersecting);
    }, { threshold: 0.15 });
    observer.observe(target);
    watchers.set(id, observer);
}

export function unwatchSection(id) {
    const observer = watchers.get(id);
    if (observer) { observer.disconnect(); watchers.delete(id); }
}
