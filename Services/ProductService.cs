using Dapper;
using ProductStoreApi.Data;
using ProductStoreApi.DTOs.Product;
using ProductStoreApi.Interfaces;
using ProductStoreApi.Models;
using ProductStoreApi.Responses;

namespace ProductStoreApi.Services;

public class ProductService : IProductService
{
    private readonly DapperContext _context;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        DapperContext context,
        ILogger<ProductService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<List<Product>>> GetAllAsync()
    {
        try
        {
            using var connection = _context.CreateConnection();

            var query = "select * from products order by id";

            var products =
                (await connection.QueryAsync<Product>(query)).ToList();

            return new Response<List<Product>>
            (
                200,
                "Products retrieved successfully",
                products
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting products");

            return new Response<List<Product>>
            (
                500,
                "Internal server error"
            );
        }
    }

    public async Task<Response<Product>> GetByIdAsync(int id)
    {
        try
        {
            using var connection = _context.CreateConnection();

            var query = "select * from products where id=@Id";

            var product =
                await connection.QueryFirstOrDefaultAsync<Product>(
                    query,
                    new { Id = id });

            if (product == null)
            {
                return new Response<Product>
                (
                    404,
                    "Product not found"
                );
            }

            return new Response<Product>
            (
                200,
                "Product retrieved successfully",
                product
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting product");

            return new Response<Product>
            (
                500,
                "Internal server error"
            );
        }
    }

    public async Task<Response<string>> CreateAsync(CreateProductDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return new Response<string>(400, "Name is required");

            if (dto.Price <= 0)
                return new Response<string>(400, "Price must be greater than 0");

            if (dto.Quantity < 0)
                return new Response<string>(400, "Quantity cannot be negative");

            using var connection = _context.CreateConnection();

            var category = await connection.QueryFirstOrDefaultAsync<Category>(
                "select * from categories where id=@Id",
                new { Id = dto.CategoryId });

            if (category == null)
                return new Response<string>(400, "Category not found");

            var query = """
                        insert into products
                        (category_id,name,description,price,quantity)
                        values
                        (@CategoryId,@Name,@Description,@Price,@Quantity)
                        """;

            await connection.ExecuteAsync(query, dto);

            _logger.LogInformation("Product created successfully");

            return new Response<string>
            (
                200,
                "Product created successfully"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating product");

            return new Response<string>
            (
                500,
                "Internal server error"
            );
        }
    }

    public async Task<Response<string>> UpdateAsync(
        int id,
        UpdateProductDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return new Response<string>(400, "Name is required");

            if (dto.Price <= 0)
                return new Response<string>(400, "Price must be greater than 0");

            if (dto.Quantity < 0)
                return new Response<string>(400, "Quantity cannot be negative");

            using var connection = _context.CreateConnection();

            var product = await connection.QueryFirstOrDefaultAsync<Product>(
                "select * from products where id=@Id",
                new { Id = id });

            if (product == null)
                return new Response<string>(404, "Product not found");

            var category = await connection.QueryFirstOrDefaultAsync<Category>(
                "select * from categories where id=@Id",
                new { Id = dto.CategoryId });

            if (category == null)
                return new Response<string>(400, "Category not found");

            var query = """
                        update products
                        set category_id=@CategoryId,
                            name=@Name,
                            description=@Description,
                            price=@Price,
                            quantity=@Quantity
                        where id=@Id
                        """;

            await connection.ExecuteAsync(query,
                new
                {
                    Id = id,
                    dto.CategoryId,
                    dto.Name,
                    dto.Description,
                    dto.Price,
                    dto.Quantity
                });

            _logger.LogInformation("Product updated successfully");

            return new Response<string>
            (
                200,
                "Product updated successfully"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating product");

            return new Response<string>
            (
                500,
                "Internal server error"
            );
        }
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        try
        {
            using var connection = _context.CreateConnection();

            var product = await connection.QueryFirstOrDefaultAsync<Product>(
                "select * from products where id=@Id",
                new { Id = id });

            if (product == null)
                return new Response<string>(404, "Product not found");

            await connection.ExecuteAsync(
                "delete from products where id=@Id",
                new { Id = id });

            _logger.LogInformation("Product deleted successfully");

            return new Response<string>
            (
                200,
                "Product deleted successfully"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting product");

            return new Response<string>
            (
                500,
                "Internal server error"
            );
        }
    }
}