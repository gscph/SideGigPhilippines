using MobileAppTheme.Auth;
using SideGigPh.Maui.Services;
using SideGigPh.Tests.TestSupport;

namespace SideGigPh.Tests.Unit.Onboarding;

/// <summary>A side's page (tab layouts, chats, a profile) signs in first, then needs that side's interview finished.</summary>
public class PageEntryTests
{
    private static SignInGate Gate(AuthUser? user) => new(new FakeIdentity(user) { Methods = AuthMethods.Phone | AuthMethods.Google });

    [Fact]
    public async Task SignedOut_GoesToSignIn_WithoutLoadingTheSide()
    {
        var loaded = false;

        var away = await PageEntry.RedirectAsync(Gate(null), () => { loaded = true; return Task.FromResult(true); });

        away.Should().Be(AuthRoutes.SignIn);
        loaded.Should().BeFalse();
    }

    [Fact]
    public async Task SignedIn_ASideNotSetUp_GoesToTheStart() =>
        (await PageEntry.RedirectAsync(Gate(TestData.SeekerUser()), () => Task.FromResult(false))).Should().Be("/");

    [Fact]
    public async Task SignedIn_ASideSetUp_Shows() =>
        (await PageEntry.RedirectAsync(Gate(TestData.SeekerUser()), () => Task.FromResult(true))).Should().BeNull();
}
