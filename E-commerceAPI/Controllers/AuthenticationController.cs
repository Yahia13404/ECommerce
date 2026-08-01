using E_commerce.Application.DTO_S.Identity;
using E_commerce.Application.Contracts; 
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace E_commerceAPI.Controllers
{

    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationServices authenticationService;

        public AuthenticationController(IAuthenticationServices authenticationService)
        {
            this.authenticationService = authenticationService;
        }


        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto, CancellationToken ct)
        {
            return ToActionResult(await authenticationService.LoginAsync(loginDto, ct));
        }
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto, CancellationToken ct)
        {
            return ToActionResult(await authenticationService.RegisterAsync(registerDto, ct));
        }

        [HttpGet("emailexist")]
        public async Task<ActionResult<bool>> CheckEmail([FromQuery] string email, CancellationToken ct)
        {
            return ToActionResult(await authenticationService.CheckEmailAsync(email, ct));
        }

        [HttpGet("CurrentUser")]
        [Authorize]

        public async Task<ActionResult<UserDto>> GetCurrentUser([FromQuery] string email, CancellationToken ct)
        {
            return ToActionResult(await authenticationService.GetCurrentUser(email, ct));
        }

        [HttpGet("address")]
        [Authorize]
        public async Task<ActionResult<AddressDto>> GetUserAddress([FromQuery] string email, CancellationToken ct)
        {
            return ToActionResult(await authenticationService.GetUserAddressAsync(email, ct));
        }

        [HttpPost("address")]
        [Authorize]

        public async Task<ActionResult<AddressDto>> UpdateUserAddress([FromQuery] string email, [FromBody] AddressDto addressDto  ,CancellationToken ct)
        {
            return ToActionResult(await authenticationService.UpdateUserAddressAsync(email, addressDto ,ct));
        }


    }
}
