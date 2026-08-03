using Microsoft.AspNetCore.Components;

namespace RecipeApp.Components.Account;

internal static class IdentityRedirect
{
    /// <summary>
    /// Navigates to <paramref name="returnUrl"/> when it points back into this app,
    /// and to the home page otherwise. Guards against open redirects, since ReturnUrl
    /// comes straight off the query string.
    /// </summary>
    public static void ToLocal(NavigationManager navigation, string? returnUrl)
    {
        navigation.NavigateTo(IsLocalUrl(returnUrl) ? returnUrl! : "/");
    }

    private static bool IsLocalUrl(string? url) =>
        !string.IsNullOrEmpty(url)
        && Uri.IsWellFormedUriString(url, UriKind.Relative)
        && !url.StartsWith("//", StringComparison.Ordinal)
        && !url.StartsWith("/\\", StringComparison.Ordinal);
}
