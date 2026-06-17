using Dapper;
using ProductStoreApi.Data;
using ProductStoreApi.DTOs.Category;
using ProductStoreApi.Interfaces;
using ProductStoreApi.Models;
using ProductStoreApi.Responses;

namespace ProductStoreApi.Services;

public class CategoryService : ICategoryService
{
    private readonly DapperContext _context;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(
        DapperContext context,
        ILogger<CategoryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<List<Category>>> GetAllAsync()
    {
        try
        {
            using var connection = _context.CreateConnection();

            var query = "select * from categories order by id";

            var categories =
                (await connection.QueryAsync<Category>(query)).ToList();

            return new Response<List<Category>>
            (
                200,
                "Categories retrieved successfully",
                categories
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting categories");

            return new Response<List<Category>>
            (
                500,
                "Internal server error"
            );
        }
    }

    public async Task<Response<Category>> GetByIdAsync(int id)
    {
        try
        {
            using var connection = _context.CreateConnection();

            var query = "select * from categories where id=@Id";

            var category =
                await connection.QueryFirstOrDefaultAsync<Category>(
                    query,
                    new { Id = id });

            if (category == null)
            {
                return new Response<Category>
                (
                    404,
                    "Category not found"
                );
            }

            return new Response<Category>
            (
                200,
                "Category retrieved successfully",
                category
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting category");

            return new Response<Category>
            (
                500,
                "Internal server error"
            );
        }
    }

    public async Task<Response<string>> CreateAsync(CreateCategoryDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return new Response<string>
                (
                    400,
                    "Name is required"
                );
            }

            using var connection = _context.CreateConnection();

            var query = """
                        insert into categories
                        (name, description)
                        values
                        (@Name, @Description)
                        """;

            await connection.ExecuteAsync(query, dto);

            _logger.LogInformation("Category created successfully");

            return new Response<string>
            (
                200,
                "Category created successfully"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating category");

            return new Response<string>
            (
                500,
                "Internal server error"
            );
        }
    }

    public async Task<Response<string>> UpdateAsync(
        int id,
        UpdateCategoryDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return new Response<string>
                (
                    400,
                    "Name is required"
                );
            }

            using var connection = _context.CreateConnection();

            var category =
                await connection.QueryFirstOrDefaultAsync<Category>(
                    "select * from categories where id=@Id",
                    new { Id = id });

            if (category == null)
            {
                return new Response<string>
                (
                    404,
                    "Category not found"
                );
            }

            var query = """
                        update categories
                        set
                        name=@Name,
                        description=@Description
                        where id=@Id
                        """;

            await connection.ExecuteAsync(
                query,
                new
                {
                    Id = id,
                    dto.Name,
                    dto.Description
                });

            _logger.LogInformation("Category updated successfully");

            return new Response<string>
            (
                200,
                "Category updated successfully"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating category");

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

            var category =
                await connection.QueryFirstOrDefaultAsync<Category>(
                    "select * from categories where id=@Id",
                    new { Id = id });

            if (category == null)
            {
                return new Response<string>
                (
                    404,
                    "Category not found"
                );
            }

            await connection.ExecuteAsync(
                "delete from categories where id=@Id",
                new { Id = id });

            _logger.LogInformation("Category deleted successfully");

            return new Response<string>
            (
                200,
                "Category deleted successfully"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting category");

            return new Response<string>
            (
                500,
                "Internal server error"
            );
        }
    }
}