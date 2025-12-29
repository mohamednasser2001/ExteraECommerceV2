using ExteraECommerceV2.Migrations;
using ExteraECommerceV2.Models;

namespace ExteraECommerceV2.ViewModels
{
    public class ProductDetailsVM
    {
        public Product Product { get; set; } = default!;
        public List<Product>? productInSameCategory { get; set; }
        public List<Product>? ProductInSameName { get; set; }
        public List<Product>? ProductInSamePrice { get; set; }
        public List<Product>? TopProducts { get; set; }
        public List<Product>? ProductInSameBrand { get; set; }



    }
}
