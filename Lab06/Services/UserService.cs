using Lab06.Models;
using Lab06.Repositories;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Lab06.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.UserRepository.GetAllAsync(cancellationToken);
    }
}