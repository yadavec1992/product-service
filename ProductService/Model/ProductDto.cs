namespace ProductService.Model
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal StockQty { get; set; }
        public string ImageURl { get; set; }
    }
}
