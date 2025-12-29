using System.ComponentModel.DataAnnotations;

namespace ExteraECommerceV2.ViewModels
{
    public class ForgetPasswordVM
    {
        [Required]
        public string EmailOrUserName { get; set; }
    }
}
