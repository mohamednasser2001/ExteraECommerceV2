using Microsoft.Build.Framework;

namespace ExteraECommerceV2.ViewModels
{
    public class ResendEmailConfirmationVM
    {

        [Required]
        public string EmailOrUserName { get; set; }
    }
}
