using SideGigPh.Contracts;
using SideGigPh.Maui.Models;

namespace SideGigPh.Maui.Services.Api;

/// <summary>
/// <see cref="IUserRepository"/> on SideGigPh.Api (<c>users/me</c>). The server only lets a person reach their own profile.
/// The phone's notification address goes once per account and token while the app runs (<see cref="SaveDeviceAsync"/>).
/// </summary>
public sealed class ApiUserRepository(ApiClient api, IIdentityProvider identity) : IUserRepository
{
    // The account, platform and token the server last took (PUT users/me/devices is an upsert): the same again changes
    // nothing there, so it isn't sent on every return to the tabs or every message. Another account, a new token, or the
    // server forgetting the person's phones (DeleteAsync, DeleteAccountAsync) sends it again.
    private string? _savedDevice;

    public Task<UserProfile?> GetAsync(string uid) => api.ReadAsync(async () =>
        (await api.GetAsync("users/me", ApiJson.Default.UserDto))?.ToModel(),
        null, $"the profile of {uid}");

    public async Task SaveAsync(UserProfile profile)
    {
        using var response = await api.SendJsonAsync(HttpMethod.Put, "users/me", profile.ToDto(), ApiJson.Default.UserDto);
        await api.EnsureWrittenAsync(response, "save the profile");
    }

    public async Task SaveDeviceAsync(string token, string platform)
    {
        var device = $"{(await identity.GetCurrentUserAsync())?.Uid}|{platform}|{token}";
        if (device == _savedDevice)
        {
            return;
        }

        using var response = await api.SendJsonAsync(HttpMethod.Put, "users/me/devices", new SaveDeviceRequest(token, platform), ApiJson.Default.SaveDeviceRequest);
        await api.EnsureWrittenAsync(response, "register this phone for notifications");
        _savedDevice = device;
    }

    public async Task<bool> DeleteAccountAsync()
    {
        using var response = await api.SendAsync(HttpMethod.Delete, "users/me/account");
        await api.EnsureWrittenAsync(response, "delete the account");
        _savedDevice = null; // the server forgot the phone with the account
        return response.StatusCode != System.Net.HttpStatusCode.Accepted;
    }

    public async Task DeleteAsync(string uid)
    {
        using var response = await api.SendAsync(HttpMethod.Delete, "users/me");
        await api.EnsureWrittenAsync(response, "delete the profile");
        _savedDevice = null; // the server forgot the phone with the profile
    }
}
