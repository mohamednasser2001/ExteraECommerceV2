namespace ExteraECommerceV2.ViewModels
{
    public class CreateBrandWithLogo
    {
        public string Name { get; set; } = string.Empty;
        public bool Status { get; set; }

        public IFormFile logo { get; set; } = default!;
    }
}
