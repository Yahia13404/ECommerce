using E_commerce.Application.Common;
using E_commerce.Application.Contracts;
using E_commerce.Application.DTO_S.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Services
{
    public class AuthenticationServices : IAuthenticationServices
    {
        private readonly IIdentityServices identityServices;
        private readonly ITokenServices tokenServices;

        public AuthenticationServices(IIdentityServices identityServices , ITokenServices tokenServices)
        {
            this.identityServices = identityServices;
            this.tokenServices = tokenServices;
        }

       

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
        {
            var UserResult = await identityServices.FindByEmailAsync(loginDto.Email ,ct );
            if (!UserResult.IsSuccess)
            {
                return Result<UserDto>.Fail(UserResult.Errors); 
            }
            var PasswordCheck = await identityServices.CheckPasswordAsync(loginDto.Email,loginDto.Password ,ct );
            if(!PasswordCheck.IsSuccess)
            {
                return Result<UserDto>.Fail(Error.Unauthorized("Invalid email or password"));
            }
            var rolesResult = await identityServices.GetRolesAsync(UserResult.data.Email); 
            var token =  tokenServices.CreateToken(UserResult.data.Id, UserResult.data.Email , UserResult.data.UserName , rolesResult.data );
            return Result<UserDto>.Ok(new UserDto()
            {
                Email = UserResult.data.Email,
                DisplayName = UserResult.data.DisplayName,
                Token = token

            } ); 


        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            var result = await identityServices.CreateUser(registerDto, ct);
            if(!result.IsSuccess || result.data is null)
            {
                return Result<UserDto>.Fail(result.Errors);
            }
            var rolesResult = await identityServices.GetRolesAsync(result.data.Email);
            var token = tokenServices.CreateToken(result.data.Id, result.data.Email, result.data.UserName, rolesResult.data);
            return Result<UserDto>.Ok(new UserDto()
            {
                Email = result.data.Email,
                DisplayName = result.data.DisplayName,
                Token = token

            });
        }
        public async Task<Result<bool>> CheckEmailAsync(string email, CancellationToken ct = default)
        {
            return await identityServices.EmailExistAsync(email, ct);
        }

       
        public async Task<Result<AddressDto>> GetUserAddressAsync(string email, CancellationToken ct = default)
        {
            var result =  await identityServices.GetAddressByEmailAsync(email, ct);
            if(!result.IsSuccess)
            {
                return Result<AddressDto>.Fail(result.Errors);
            }
            return Result<AddressDto>.Ok(result.data);
        }
        public async Task<Result<AddressDto>> UpdateUserAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {
            return await identityServices.UpdateAddressAsync(email, addressDto, ct);
        }

        public async Task<Result<UserDto>> GetCurrentUser(string email, CancellationToken ct = default)
        {
            var userResult =  await  identityServices.FindByEmailAsync(email, ct);
            if(!userResult.IsSuccess )
                return Result<UserDto>.Fail(userResult.Errors);
            var user = userResult.data;
            var rolesResult = await identityServices.GetRolesAsync(user.Email);
            if(!rolesResult.IsSuccess)
                return Result<UserDto>.Fail(rolesResult.Errors);
            var token = tokenServices.CreateToken(user.Id, user.Email, user.UserName, rolesResult.data);
            return Result<UserDto>.Ok(new UserDto()
             {
                 Email = user.Email,
                 DisplayName = user.DisplayName,
                 Token = token
             });
        }

    }
}
