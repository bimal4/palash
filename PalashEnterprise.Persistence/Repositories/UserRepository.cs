using Dapper;

using PalashEnterprise.Application.DTOs.User;
using PalashEnterprise.Application.Interfaces.Repositories.User;
using PalashEnterprise.Domain.Entities.User;
using PalashEnterprise.Persistence.Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Persistence.Repositories
{
    using BCrypt.Net;
    public class UserRepository : IUserRepository
    {
        private readonly IDapperHelper _dapper;

        public UserRepository(IDapperHelper dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<Users>> GetAllAsync()
        {
            return await _dapper.QueryAsync<Users>(
                "sp_GetUsers",
                new DynamicParameters(),
                CommandType.StoredProcedure);
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var parameter = new DynamicParameters();

            parameter.Add("@LoginId", request.UserCode);

            var user = await _dapper.QueryFirstOrDefaultAsync<Users>(
                "USP_User_Login",
                parameter,
                CommandType.StoredProcedure);

            if (user == null)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Invalid Login"
                };
            }
            string hash = BCrypt.HashPassword(request.Password);

           string pwd = hash;
            // Verify password here (BCrypt/PasswordHasher)

            if (!BCrypt.Verify(request.Password, user.Password))
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Invalid Password"
                };
            }

            return new LoginResponse
            {
                Success = true,
                User = new UserDto
                {
                    UserCode = user.UserCode,
                    Email = user.Email,
                    FullName = user.FullName,
                
                    RoleId = user.RoleId
                },
               
                
                Message = "Login Successful"
            };
        }
    }
}
