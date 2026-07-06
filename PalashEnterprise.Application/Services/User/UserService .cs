using PalashEnterprise.Application.DTOs.User;
using PalashEnterprise.Application.Interfaces.Repositories.User;
using PalashEnterprise.Application.Interfaces.Services.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.Services.User
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<UserDto>> GetUsersAsync()
        {
            var users = await _repository.GetAllAsync();

            return users.Select(x => new UserDto
            {
               
                UserCode = x.UserCode,
                Email= x.Email
            });
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            return await _repository.LoginAsync(request);
        }
    }
}
