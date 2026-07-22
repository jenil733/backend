using System.Linq.Expressions;
using KrishIndustriesApi.Models;

namespace KrishIndustriesApi.Interfaces;

public interface IRepository<T>
    where T : Entity
{
    IQueryable<T> Query();
    Task<T?> GetAsync(int id);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<int> SaveAsync();
}

public interface IFileService
{
    Task<string> SaveAsync(IFormFile file, string folder, CancellationToken ct = default);
    void Delete(string? relativePath);
}
