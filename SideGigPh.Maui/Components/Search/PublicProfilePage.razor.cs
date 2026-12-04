using Microsoft.AspNetCore.Components;
using SideGigPh.Maui.Components.Seeker;
using SideGigPh.Maui.Models;
using SideGigPh.Maui.Services;

namespace SideGigPh.Maui.Components.Search;

/// <summary>
/// A worker as a Seeker sees them after tapping a search result, laid out like Airbnb's listing page, top to bottom:
/// their work photos edge to edge (<see cref="ProfileCover"/>, only when they added some), who and where
/// (<see cref="ProfileHero"/>, its photo overlapping the cover), a borderless stat row (<see cref="ProfileStatRow"/>),
/// "What we checked" (<see cref="ProfileTrust"/>), what they do (<see cref="JobList"/>) and the reviews
/// (<see cref="ReviewStrip"/>). Full screen outside the tab shell, like Airbnb's listing (no app bar over the cover, no
/// tabs under the footer): Back and Report sit on the page, the bar with the price and Contact is pinned to the bottom
/// (<see cref="ProfileFooter"/>), and the page does the tab layout's sign-in check and workspace load itself.
/// </summary>
public partial class PublicProfilePage : ComponentBase
{
    [Inject] private SeekerWorkspace Workspace { get; set; } = default!;
    [Inject] private AppText T { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;
    [Inject] private SignInGate Gate { get; set; } = default!;
    [Inject] private INetworkStatus Network { get; set; } = default!;

    [Parameter] public string Id { get; set; } = string.Empty;

    /// <summary>Where Back goes (e.g. the offers on a post); the results when missing.</summary>
    [SupplyParameterFromQuery(Name = "back")] public string? Back { get; set; }

    private ProfessionalListing? _pro;
    private IReadOnlyList<Review> _reviews = [];

    /// <summary>
    /// The reviews didn't come (a failed read comes back empty): offline, or the listing says there are some. The page
    /// then says so with Try again instead of "No reviews yet", and the stars come from the listing.
    /// </summary>
    private bool _reviewsFailed;

    private ReviewSummary? StatReviews => _reviewsFailed ? _pro?.Reviews : ProfileFacts.Summary(_reviews);
    private bool _loading = true;

    /// <summary>The work photos open the page as a cover (Airbnb style); without any, the plain centered top.</summary>
    private bool HasCover => !_loading && _pro is { WorkPhotoUrls.Count: > 0 };

    private string BackHref => SeekerRoutes.BackOrSearch(Back);

    private string? ReportHref => _pro is not null && _pro.Id != Workspace.MyId
        ? SeekerRoutes.Report(_pro.Id, ReportSubject.Listing, SeekerRoutes.Pro(_pro.Id))
        : null;

    protected override async Task OnParametersSetAsync()
    {
        // Signed out (e.g. a notification's link after a sign-out): sign in first, as the tab layouts do.
        if (await Gate.RedirectAsync("/") is { } signIn)
        {
            Nav.NavigateTo(signIn, replace: true);
            return;
        }

        if (!await Workspace.EnsureLoadedAsync())
        {
            Nav.NavigateTo("/", replace: true);
            return;
        }

        await LoadAsync();
    }

    /// <summary>
    /// Reads the worker and their reviews. A failed read comes back as no worker, so offline the page says "No
    /// internet" with Try again (the <see cref="EmptyState"/>), never "not found", and reloads once back online.
    /// </summary>
    private async Task LoadAsync()
    {
        _loading = true;
        // Side by side: the listing usually comes from the search just made, the reviews from the server.
        var reviews = Workspace.GetReviewsAsync(Id);
        _pro = await Workspace.GetProAsync(Id);
        _reviews = _pro is null ? [] : await reviews;
        _reviewsFailed = HasMissingReviews();
        _loading = false;
    }

    private async Task LoadReviewsAsync()
    {
        _reviews = await Workspace.GetReviewsAsync(Id);
        _reviewsFailed = HasMissingReviews();
    }

    private bool HasMissingReviews() =>
        _pro is not null && _reviews.Count == 0 && (!Network.IsOnline || _pro.Reviews is { Count: > 0 });
}
