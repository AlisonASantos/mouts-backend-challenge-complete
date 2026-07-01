namespace Ambev.DeveloperEvaluation.Application.Results.Products
{
    public class CreateProductResult
    {
        public Guid Id { get; set; } 
        public string Title { get; set; }       
        public string Description { get; set; }
        public decimal Price { get; set; }
    }
}
