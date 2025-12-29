using ExteraECommerceV2.Models;

namespace ExteraECommerceV2.ViewModels
{
    public class ProductVM
    {
        public Product Product { get; set; } = default!;
        public List<Category> Categories { get; set; } = default!;
        public List<Brand> Brands { get; set; } = default!;
        public List<ProductSubImg>? ProductSubImages { get; set; }
        public List<ProductColor>? ProductColors { get; set; }
    }
}
