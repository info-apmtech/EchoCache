using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface ITataAuthService
    {
        Task<TataLoginResponse> LoginAsync(TataLoginRequest request);
        Task<string> GenerateTokenAsync();
        Task<UserListResponse> GetUsersAsync();
        Task<UserResponse> GetUserByIdAsync(string userId);
    }
}
