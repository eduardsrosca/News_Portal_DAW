using Lab06.Models;
using Lab06.Repositories;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Lab06.Services;

// SERVICE — contine logica de business
// Singurul layer pe care controllerul il apeleaza
// Nu stie de HTTP, nu stie de EF Core
public class ArticleService : IArticleService
{
    private readonly IUnitOfWork _unitOfWork; // acces la date prin UnitOfWork

    public ArticleService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Article>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ArticleRepository.GetAllWithDetailsAsync(cancellationToken);
    }

    public async Task<Article?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ArticleRepository.GetByIdWithDetailsAsync(id, cancellationToken);
    }

    // PASUL 2 — Service-ul primeste articolul de la Controller
    // Aici se aplica logica de business
    public async Task AddAsync(Article article, CancellationToken cancellationToken = default)
    {
        // PASUL 2.1 — Logica de business: data publicarii se seteaza aici, nu in controller
        article.PublishedAt = DateTime.Now;
        // PASUL 2.2 — Service-ul apeleaza Repository-ul prin UnitOfWork
        await _unitOfWork.ArticleRepository.AddAsync(article, cancellationToken);
        // PASUL 2.3 — UnitOfWork salveaza toate modificarile dintr-o singura tranzactie
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Article article, CancellationToken cancellationToken = default)
    {
        _unitOfWork.ArticleRepository.Update(article);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var article = await _unitOfWork.ArticleRepository.GetByIdAsync(id, cancellationToken);
        if (article != null)
        {
            _unitOfWork.ArticleRepository.Delete(article);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<int> CountAsync(int? categoryId = null, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ArticleRepository.CountAsync(categoryId, cancellationToken);
    }

    public async Task<List<Article>> GetPagedAsync(int page, int pageSize, int? categoryId = null, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ArticleRepository.GetPagedAsync(page, pageSize, categoryId, cancellationToken);
    }
}
