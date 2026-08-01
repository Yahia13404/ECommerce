using E_commerce.Application.Common;
using E_commerce.Application.DTO_S.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Contracts
{
    public interface IIdentityServices
    {
        Task<Result<IdentityUserResult>> FindByEmailAsync(string email, CancellationToken ct = default);
        Task<Result<bool>> CheckPasswordAsync(string email, string password ,CancellationToken ct = default);
        Task<Result<IdentityUserResult>> CreateUser( RegisterDto registerDto , CancellationToken ct = default);

        Task<Result<IEnumerable<string>>> GetRolesAsync(string email);

        Task<Result<AddressDto>> GetAddressByEmailAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> UpdateAddressAsync(string email, AddressDto addressDto , CancellationToken ct = default);

        Task<Result<bool>> EmailExistAsync(string email, CancellationToken ct = default);


    }
}
