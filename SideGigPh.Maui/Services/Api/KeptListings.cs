using SideGigPh.Maui.Models;

namespace SideGigPh.Maui.Services.Api;

/// <summary>
/// Workers' listings the API sent lately, whichever answer brought them (a page of search results, a profile, the
/// Seeker's Inbox, the offers on a post), kept for <see cref="ApiProfessionalProfileRepository.ListingFreshFor"/>. One
/// store the adapters share, so a listing that came with one screen's answer isn't asked for again on the next screen.
/// A listing that changed or was blocked is dropped (<see cref="Forget"/>), and all of them when a job is marked done
/// (<see cref="ForgetAll"/>).
/// </summary>
public sealed class KeptListings
{
    private readonly TimedCache<ProfessionalListing> _listings = new(ApiProfessionalProfileRepository.ListingFreshFor);

    public bool TryGet(string professionalId, out ProfessionalListing listing) => _listings.TryGet(professionalId, out listing);

    public void Keep(ProfessionalListing listing) => _listings.Set(listing.Id, listing);

    public void Forget(string professionalId) => _listings.Remove(professionalId);

    /// <summary>Drops every kept listing (a change that touches a listing the answer doesn't name).</summary>
    public void ForgetAll() => _listings.Clear();
}
