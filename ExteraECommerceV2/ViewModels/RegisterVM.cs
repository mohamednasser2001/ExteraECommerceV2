using System.ComponentModel.DataAnnotations;

namespace ExteraECommerceV2.ViewModels
{
    public record RegisterVM
    {
        [RegularExpression("[A-Za-z]*$",ErrorMessage ="use English ya hommar")]
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [DataType(DataType.Password),Length(8,32)]
        public string Password { get; set; }
        [Compare(nameof(Password)),Length(8, 32),DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }






}
