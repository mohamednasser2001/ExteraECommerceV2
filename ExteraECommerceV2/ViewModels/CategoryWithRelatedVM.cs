using ExteraECommerceV2.Models;

namespace ExteraECommerceV2.ViewModels
{
    public class CategoryWithRelatedVM
    {
        public  List<Category> Categories { get; set; } = default!;
        public  double TotalPage { get; set; }
        public int CurrantPage { get; set; }
    }
}
