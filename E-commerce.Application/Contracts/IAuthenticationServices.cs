using E_commerce.Application.Common;
using E_commerce.Application.DTO_S.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Contracts
{
    public interface IAuthenticationServices
    {
        Task<Result<UserDto>> LoginAsync(LoginDto loginDto , CancellationToken ct = default);
        Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto , CancellationToken ct = default);
        Task<Result<bool>> CheckEmailAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> GetUserAddressAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> UpdateUserAddressAsync(string email, AddressDto addressDto , CancellationToken ct = default);
        Task<Result<UserDto>> GetCurrentUser(string email, CancellationToken ct = default);

    }
}
