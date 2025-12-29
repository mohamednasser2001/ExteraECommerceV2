//using System.Net;
//using System.Threading.Tasks;
//using ExteraECommerceV2.Data;
//using ExteraECommerceV2.Models;
//using ExteraECommerceV2.Utilites;
//using ExteraECommerceV2.ViewModels;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Identity.UI.Services;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
////using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Threading.Tasks;
using ExteraECommerceV2.Data;
using ExteraECommerceV2.Models;
using ExteraECommerceV2.Utilites;
using ExteraECommerceV2.ViewModels;

namespace ExteraECommerceV2.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class AccountController : Controller
    {
        private ApplicationDbContext db;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IEmailSender emailSender;
        private readonly RoleManager<IdentityRole> roleManager;
        private UserManager<ApplicationUser> userManager;

        public AccountController(UserManager<ApplicationUser> userManager, ApplicationDbContext db,
            SignInManager<ApplicationUser> signInManager,IEmailSender emailSender,RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.db = db;
            this.signInManager = signInManager;
            this.emailSender = emailSender;
            this.roleManager = roleManager;
        }
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
        [HttpGet]
        public async Task<IActionResult> Register()
        {
            if (roleManager.Roles.IsNullOrEmpty())
            {
                await roleManager.CreateAsync(new(SD.SUPER_ADMIN_ROLE));
                await roleManager.CreateAsync(new(SD.ADMIN_ROLE));
                await roleManager.CreateAsync(new(SD.EMPLOYEE));
                await roleManager.CreateAsync(new(SD.CUSTOMER));



            }
            return View(new RegisterVM());
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM registerVM)
        {
            if (!ModelState.IsValid)
                return View(registerVM);

            ApplicationUser applicationUser = new()
            {
                Name = registerVM.Name,
                Email = registerVM.Email,
                UserName = registerVM.Name
            };

            var result = await userManager.CreateAsync(applicationUser, registerVM.Password);

            if (!result.Succeeded)
            {
                // Print Errors
                TempData["error-notification"] = result.Errors.Select(e => e.Code);

                return View(registerVM);
            }

            // Send Email Confirmation
            var token = await userManager.GenerateEmailConfirmationTokenAsync(applicationUser);
            var link = Url.Action(nameof(Confirm), "Account", new { area = "Identity", applicationUser.Id, token }, Request.Scheme);

            await emailSender.SendEmailAsync(applicationUser.Email, "Pleas Confirm Your Account In Ecommerce Code Academy App",
                $"<h1>Please Confirm You Account By clicking <a href='{link}'>Here</a></h1>");

            //await userManager.AddToRoleAsync(applicationUser, SD.CUSTOMER);
            await userManager.AddToRoleAsync(applicationUser, SD.CUSTOMER);

            // Print Success msg
            TempData["success-notification"] = "Add Account Successfully";

            return RedirectToAction(nameof(Login));
        }

        
        public async Task<IActionResult> Confirm(string id,string token)
        {

            var user = await userManager.FindByIdAsync(id);

            if (user is null)
                return NotFound();

            var reuslt = await userManager.ConfirmEmailAsync(user, token);

            if (!reuslt.Succeeded)
                TempData["error-notification"] = "Invalid Verification";
            else
                TempData["success-notification"] = "Confirm You Account Successfully";

            return RedirectToAction(nameof(Login));

        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginVM());
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM loginVM)
        {
            if (!ModelState.IsValid)
                return View(loginVM);

            // Check Email Or UserName
            var user = await userManager.FindByEmailAsync(loginVM.EmailOrUserName) ?? await userManager.FindByNameAsync(loginVM.EmailOrUserName);

            // Return Invalid Email Or UserName
            if (user is null)
            {
                ModelState.AddModelError("EmailOrUserName", "Invalid Email Or User Name");
                return View(loginVM);
            }

            #region Solve 1
            //// Check Password
            //var result = await _userManager.CheckPasswordAsync(user, loginVM.Password);

            //// Return Invalid Password msg
            //if (!result)
            //{
            //    ModelState.AddModelError("Password", "Invalid Password");
            //    return View(loginVM);
            //}

            //// Sign In
            //await _signInManager.SignInAsync(user, loginVM.RememberMe);
            #endregion

            #region Solve 2

            var result = await signInManager.PasswordSignInAsync(user, loginVM.Password, loginVM.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError("EmailOrUserName", "Too many Attempts, Please try again later");
                    return View(loginVM);
                }

                if (!user.LockoutEnabled)
                {
                    ModelState.AddModelError("EmailOrUserName", $"You Have Blocked till {user.LockoutEnd}");
                    return View(loginVM);
                }
            }
            else
            {
                ModelState.AddModelError("Password", "Invalid Password");
                return View(loginVM);
            }

            #endregion

            // Return success msg
            TempData["success-notification"] = "Welcome Back";

            return RedirectToAction("Index", "Home", new { area = "Customer" });




        }


        [HttpGet]

        public IActionResult ResendEmailConfirmation()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> ResendEmailConfirmation(ResendEmailConfirmationVM resendEmailConfirmationVM)
        {
            if (!ModelState.IsValid)
            {
                return View(resendEmailConfirmationVM);
            }

           
            var user = await userManager.FindByEmailAsync(resendEmailConfirmationVM.EmailOrUserName) ??
                 await userManager.FindByNameAsync(resendEmailConfirmationVM.EmailOrUserName);
            if (user is null)
            {
                TempData[key: "error-notification"] = "reeor ";
                return View();
            }
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = Url.Action(nameof(Confirm), controller: "Account", new { area = "Identity", user.Id, token }, Request.Scheme);

            await emailSender.SendEmailAsync(user.Email,
                subject: "Resend - Pleas Confirm Your Account In Ecommer Academy App",
                htmlMessage: $"<h1>Please Confirm You Account By clicking <a href='{link}'>Here</a></h1>");

            TempData[key: "success-notification"] = "Send Email Successfully";

            return RedirectToAction(nameof(Login));

        }

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> ForgetPassword(ForgetPasswordVM forgetPasswordVM)
        {
            if (!ModelState.IsValid)
            {
                return View(forgetPasswordVM);
            }


            var user = await userManager.FindByEmailAsync(forgetPasswordVM.EmailOrUserName) ??
                 await userManager.FindByNameAsync(forgetPasswordVM.EmailOrUserName);
            if (user is null)
            {
                TempData[key: "error-notification"] = "error";
                return View(forgetPasswordVM);
            }
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var link = Url.Action(nameof(NewPassword), controller: "Account", new { area = "Identity", user.Id, token }, Request.Scheme);

            await emailSender.SendEmailAsync(user.Email,
                subject: "passord reset - Pleas reset passord Your Account In Ecommer Academy App",
                htmlMessage: $"<h1>Please password reset clicking <a href='{link}'>Here</a></h1>");

            TempData[key: "success-notification"] = "Send Email Successfully";

            return RedirectToAction(nameof(Login));

        }
        [HttpGet]
        public IActionResult NewPassword(string id,string Token)
        {
            return View(new NewPasswordVM()
            {
                Id = id,
                Token= Token,
            });
        }
        [HttpPost]
        public async Task<IActionResult> NewPassword(NewPasswordVM newPasswordVM)
        {
            if (!ModelState.IsValid)
                return View(newPasswordVM);

          
            var user = await userManager.FindByIdAsync(newPasswordVM.Id);

            if (user is null)
            {
                TempData["error-notification"] = "User Not Found";
                return View(newPasswordVM);
            }

            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var result = await userManager.ResetPasswordAsync(user, token, newPasswordVM.Password);

            if (!result.Succeeded)
            {
                TempData["error-notification"] = result.Errors;
                return View(newPasswordVM);
            }

            TempData["success-notification"] = "Change Password Successfully";
            return RedirectToAction(nameof(Login));
        }
    }
}