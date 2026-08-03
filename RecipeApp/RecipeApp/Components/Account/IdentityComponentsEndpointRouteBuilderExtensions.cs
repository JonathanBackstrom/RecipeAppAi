using _1._Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace RecipeApp.Components.Account;

public static class IdentityComponentsEndpointRouteBuilderExtensions
{
    /// <summary>
    /// Endpoints that back the Identity UI but cannot be handled by a rendered component,
    /// because they have to touch the response before rendering starts.
    /// </summary>
    public static IEndpointConventionBuilder MapAdditionalIdentityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var accountGroup = endpoints.MapGroup("/Account");

        accountGroup.MapPost("/Logout", async (SignInManager<ApplicationUser> signInManager) =>
        {
            await signInManager.SignOutAsync();
            return TypedResults.LocalRedirect("~/");
        });

        return accountGroup;
    }
}
