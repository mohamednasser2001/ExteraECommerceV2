using System.ComponentModel.DataAnnotations;

namespace ExteraECommerceV2.ViewModels
{
    public record LoginVM
    {
        [Required]
        public string EmailOrUserName { get; set; }
        [DataType(DataType.Password)]
        [Required]
        public string Password { get; set; }
        public bool RememberMe { get; set; }


    }

}
