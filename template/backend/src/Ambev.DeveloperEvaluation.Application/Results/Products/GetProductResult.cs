namespace Ambev.DeveloperEvaluation.Application.Results.Products
{
    public class GetProductResult
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
    }
}