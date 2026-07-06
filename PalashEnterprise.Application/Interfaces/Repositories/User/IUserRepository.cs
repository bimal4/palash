using PalashEnterprise.Application.DTOs.User;
using PalashEnterprise.Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.Interfaces.Repositories.User
{
    public interface IUserRepository
    {

        Task<IEnumerable<Users>> GetAllAsync();
        Task<LoginResponse> LoginAsync(LoginRequest request);

    }
}
