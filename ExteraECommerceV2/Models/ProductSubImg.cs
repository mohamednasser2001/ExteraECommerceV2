using Microsoft.EntityFrameworkCore;

namespace ExteraECommerceV2.Models
{
    [PrimaryKey(nameof(SubImg),nameof(ProductId))]
    public class ProductSubImg
    {
        public string SubImg { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;
    }
}
