using ProductStoreApi.DTOs.Category;
using ProductStoreApi.Models;
using ProductStoreApi.Responses;

namespace ProductStoreApi.Interfaces;

public interface ICategoryService
{
    Task<Response<List<Category>>> GetAllAsync();
    Task<Response<Category>> GetByIdAsync(int id);
    Task<Response<string>> CreateAsync(CreateCategoryDto dto);
    Task<Response<string>> UpdateAsync(int id, UpdateCategoryDto dto);
    Task<Response<string>> DeleteAsync(int id);
}