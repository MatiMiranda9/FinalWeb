using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace AppPruebaWeb1.Data
{
    public static class RoleInitializer
    {
        private static readonly string[] Roles = new[] { "Administrador", "Cliente" };

        public static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}
