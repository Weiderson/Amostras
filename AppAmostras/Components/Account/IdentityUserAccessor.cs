using AppAmostras.Data;
using Microsoft.AspNetCore.Identity;

namespace AppAmostras.Components.Account
{
    internal sealed class IdentityUserAccessor(UserManager<ApplicationUser> userManager, IdentityRedirectManager redirectManager)
    {
        public async Task<ApplicationUser> GetRequiredUserAsync(HttpContext context)
        {
            var user = await userManager.GetUserAsync(context.User);

            if (user is null)
            {
                redirectManager.RedirectToWithStatus("Account/InvalidUser", "Erro: não foi possível localizar a conta.", context);
            }

            return user;
        }
    }
}
