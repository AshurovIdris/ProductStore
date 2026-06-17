using ProductStoreApi.DTOs.Product;
using ProductStoreApi.Models;
using ProductStoreApi.Responses;

namespace ProductStoreApi.Interfaces;

public interface IProductService
{
    Task<Response<List<Product>>> GetAllAsync();
    Task<Response<Product>> GetByIdAsync(int id);
    Task<Response<string>> CreateAsync(CreateProductDto dto);
    Task<Response<string>> UpdateAsync(int id, UpdateProductDto dto);
    Task<Response<string>> DeleteAsync(int id);
}