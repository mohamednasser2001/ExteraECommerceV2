namespace ExteraECommerceV2.Models
{
    public class Brand: AuditLogging
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool Status { get; set; }

        public string Logo  { get; set; }=string.Empty;
    }
}
