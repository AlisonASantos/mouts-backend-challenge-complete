namespace Ambev.DeveloperEvaluation.Domain.Entities
{
    public class SaleItem : BaseEntity
    {
        public const int MaxQuantityPerProduct = 20;
        public const int MinQuantityForDiscount = 4;
        public const decimal DiscountTier1Percent = 0.10m;
        public const int DiscountTier2MinQuantity = 10;
        public const decimal DiscountTier2Percent = 0.20m;

        public Guid SaleId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsCancelled { get; set; }

        public void CalculateDiscount()
        {
            if (Quantity > MaxQuantityPerProduct)
                throw new InvalidOperationException($"Cannot sell more than {MaxQuantityPerProduct} identical items.");

            if (Quantity < MinQuantityForDiscount)
            {
                Discount = 0;
            }
            else if (Quantity >= DiscountTier2MinQuantity)
            {
                Discount = UnitPrice * Quantity * DiscountTier2Percent;
            }
            else
            {
                Discount = UnitPrice * Quantity * DiscountTier1Percent;
            }

            TotalAmount = (UnitPrice * Quantity) - Discount;
        }

        public void Cancel()
        {
            IsCancelled = true;
        }
    }
}
