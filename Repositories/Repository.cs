using KrishIndustriesApi.Data;
using KrishIndustriesApi.Interfaces;
using KrishIndustriesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace KrishIndustriesApi.Repositories;

public class Repository<T>(AppDbContext db) : IRepository<T>
    where T : Entity
{
    public IQueryable<T> Query() => db.Set<T>().AsQueryable();

    public Task<T?> GetAsync(int id) => db.Set<T>().FindAsync(id).AsTask();

    public async Task<T> AddAsync(T e)
    {
        await db.AddAsync(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task UpdateAsync(T e)
    {
        db.Update(e);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(T e)
    {
        db.Remove(e);
        await db.SaveChangesAsync();
    }

    public Task<int> SaveAsync() => db.SaveChangesAsync();
}
