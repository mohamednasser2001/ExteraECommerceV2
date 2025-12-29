//using ExteraECommerceV2.Models;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Threading.Tasks;
using ExteraECommerceV2.Models;

namespace ExteraECommerceV2.Utilites
{
    public class DBInitializer: IDBInitializer
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public DBInitializer(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            userManager = userManager;
            roleManager = roleManager;
        }

        public async Task Initialize()
        {
            //roleManager.Roles.IsNullOrEmpty()
            if (roleManager.Roles.IsNullOrEmpty())
            {
                await roleManager.CreateAsync(new(SD.SUPER_ADMIN_ROLE));
                await roleManager.CreateAsync(new(SD.ADMIN_ROLE));
                await roleManager.CreateAsync(new(SD.EMPLOYEE));
                await roleManager.CreateAsync(new(SD.CUSTOMER));

                await userManager.CreateAsync(new()
                {
                    UserName = "SuperAdmin",
                    Name = "SuperAdmin",
                    Email = "SuperAdmin@codeacademy.com",
                    EmailConfirmed = true,
                }, "Admin2525#");

                var user = await userManager.FindByNameAsync("SuperAdmin");

                await userManager.AddToRoleAsync(user, SD.SUPER_ADMIN_ROLE);
            }
        }
    }
}
