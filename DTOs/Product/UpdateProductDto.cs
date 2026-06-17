namespace ProductStoreApi.DTOs.Product;

public class UpdateProductDto
{
    public int CategoryId { get; set; }
    public string Name { get; set; }=null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}