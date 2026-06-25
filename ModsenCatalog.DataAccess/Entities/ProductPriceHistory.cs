namespace ModsenCatalog.DataAccess.Entities
{
    public class ProductPriceHistory : BaseEntity
    {
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public DateTime ChangeDate { get; set; }
        public Guid ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;
    }
}
