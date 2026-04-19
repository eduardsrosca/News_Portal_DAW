using Lab06.Data;
using Lab06.Models;
using System.Threading;
using System.Threading.Tasks;

namespace Lab06.Repositories;

// UNIT OF WORK — detine AppDbContext si coordoneaza SaveChangesAsync
// Toate repository-urile impart acelasi _context
// SaveChangesAsync salveaza modificarile din TOATE repository-urile dintr-o data
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context; // un singur context per request HTTP

    private IArticleRepository? _articleRepository;
    private ICategoryRepository? _categoryRepository;
    private IRepository<User>? _userRepository;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IArticleRepository ArticleRepository
        => _articleRepository ??= new ArticleRepository(_context);

    public ICategoryRepository CategoryRepository
        => _categoryRepository ??= new CategoryRepository(_context);

    public IRepository<User> UserRepository
        => _userRepository ??= new Repository<User>(_context);

    // PASUL 4 — UnitOfWork apeleaza AppDbContext.SaveChangesAsync
    // Toate modificarile din toate repository-urile se trimit la SQL Server
    // intr-o singura tranzactie — totul sau nimic
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);
}
