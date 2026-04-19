using Lab06.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
namespace Lab06.Repositories;
public interface IRepository<T> where T : BaseEntity
{
	Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
	Task<List<T>> GetAllAsync(CancellationToken ct = default);
	Task AddAsync(T entity, CancellationToken ct = default);
	void Update(T entity);
	void Delete(T entity);
}