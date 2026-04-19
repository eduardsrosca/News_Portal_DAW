using Lab06.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Lab06.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
}