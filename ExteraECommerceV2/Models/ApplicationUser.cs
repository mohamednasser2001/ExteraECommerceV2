using Microsoft.AspNetCore.Identity;

namespace ExteraECommerceV2.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string Name { get; set; }
      
        public string? Address { get; set; }
        public string? Img { get; set; }

    }
}
