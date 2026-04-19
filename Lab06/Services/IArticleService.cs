using Lab06.Models;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Lab06.Services;

public interface IArticleService
{
	Task<List<Article>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<Article?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
	Task AddAsync(Article article, CancellationToken cancellationToken = default);
	Task UpdateAsync(Article article, CancellationToken cancellationToken = default);
	Task DeleteAsync(int id, CancellationToken cancellationToken = default);
	Task<int> CountAsync(int? categoryId = null, CancellationToken cancellationToken = default);  // ← nou
	Task<List<Article>> GetPagedAsync(int page, int pageSize, int? categoryId = null, CancellationToken cancellationToken = default);  // ← nou
}