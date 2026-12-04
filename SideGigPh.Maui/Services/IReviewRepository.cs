using SideGigPh.Maui.Models;

namespace SideGigPh.Maui.Services;

/// <summary>Seekers' reviews of the Professionals they contacted.</summary>
public interface IReviewRepository
{
    /// <summary>The Professional's reviews, newest first.</summary>
    Task<IReadOnlyList<Review>> GetForProfessionalAsync(string professionalId);

    /// <summary>The reviews a Seeker wrote, newest first.</summary>
    Task<IReadOnlyList<Review>> GetBySeekerAsync(string seekerId);

    /// <summary>Adds the review, or replaces this Seeker's earlier review of the same pro.</summary>
    Task SaveAsync(Review review);

    /// <summary>Deletes the reviews this person wrote (the server's <c>DELETE reviews/mine</c>; the ones about them stay).</summary>
    Task DeleteForPersonAsync(string personId);
}
