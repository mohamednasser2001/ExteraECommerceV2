using ExteraECommerceV2.Models;

namespace ExteraECommerceV2.ViewModels
{
    public class BrandWithRelatedVM
    {
        public List<Brand> Brands { get; set; } = default!;
        public double TotalPage { get; set; }
        public int CurrantPage { get; set; }
    }
}
