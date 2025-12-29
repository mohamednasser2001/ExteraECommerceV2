using System.ComponentModel.DataAnnotations;

namespace ExteraECommerceV2.ViewModels
{
    public class NewPasswordVM
    {
        public string Id { get; set; }
        public string Token { get; set; }
        [DataType(DataType.Password), Length(8, 32)]
        public string Password { get; set; }
        [Compare(nameof(Password)), Length(8, 32), DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }


    }
}
