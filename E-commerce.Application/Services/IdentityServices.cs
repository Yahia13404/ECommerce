using E_commerce.Application.Common;
using E_commerce.Application.Contracts;
using E_commerce.Application.DTO_S.Identity;
using E_commerce.domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Services
{
    public class IdentityServices : IIdentityServices
    {
        private readonly UserManager<ApplicationUser> userManager;

        public IdentityServices(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }

        public async Task<Result<IdentityUserResult>> FindByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(email); 
            if (user == null)
            {
                return Result<IdentityUserResult>.Fail(Error.NotFound("User is not found"));
            }
            else
            {
                return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id , user.Email , user.UserName , user.DisplayName) );

            }
        }
        public async Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync (email);
            if (user is null)
            {
                return Result<bool>.Fail(Error.NotFound("User is not found"));
                
            }
            var isValid = await userManager.CheckPasswordAsync(user, password);
            return Result<bool>.Ok(isValid);
        }

        public async Task<Result<IdentityUserResult>> CreateUser(RegisterDto registerDto, CancellationToken ct = default)
        {
            var user = new ApplicationUser()
            {
                Email = registerDto.Email,
                UserName = registerDto.UserName,
                PhoneNumber = registerDto.PhoneNumber,
                DisplayName = registerDto.DisplayName,

            };
            var result = await userManager.CreateAsync(user , registerDto.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => new Error(e.Code , e.Description)).ToList();
                return Result<IdentityUserResult>.Fail(errors);
            }
            return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.Email, user.UserName, user.DisplayName)); 

        }

        public async Task<Result<IEnumerable<string>>> GetRolesAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return Result<IEnumerable<string>>.Fail(Error.NotFound("user is not found"));
            }
            var roles = await userManager.GetRolesAsync(user);
            return Result<IEnumerable<string>>.Ok(roles);
                 
        }

        public async Task<Result<AddressDto>> GetAddressByEmailAsync(string email, CancellationToken ct = default)
        {
            var user =  await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email , ct );
            if (user == null) return Result<AddressDto>.Fail(Error.NotFound("User is not found"));
            if (user.Address == null) return Result<AddressDto>.Fail(Error.NotFound("Address is not found"));
            return Result<AddressDto>.Ok(new AddressDto
            {
                FirstName = user.Address.FirstName,
                LastName = user.Address.LastName ,
                 Street = user.Address.Street,
                City = user.Address.City,
                Country = user.Address.Country
               
            });
        }

        public async Task<Result<AddressDto>> UpdateAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {
            var user = await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email ,ct );
            if (user == null) return Result<AddressDto>.Fail(Error.NotFound("User is not found"));
            if (user.Address == null)
            {
                user.Address = new Address
                {
                    FirstName = addressDto.FirstName,
                    LastName = addressDto.LastName,
                    Street = addressDto.Street,
                    City = addressDto.City,
                    Country = addressDto.Country
                };
            }
            else
            {
                user.Address.FirstName = addressDto.FirstName;
                user.Address.LastName = addressDto.LastName;
                user.Address.Street = addressDto.Street;
                user.Address.City = addressDto.City;
                user.Address.Country = addressDto.Country;
            }

            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => new Error(e.Code, e.Description)).ToList();
                return Result<AddressDto>.Fail(errors);
            }
            return Result<AddressDto>.Ok(addressDto); 
        }

        public async Task<Result<bool>> EmailExistAsync(string email, CancellationToken ct = default)
        {
            return await userManager.FindByEmailAsync(email) is not null; 
                 
        }
    }
}
