using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Domain.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Product> Products { get;}
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}