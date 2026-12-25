using Azure.Core;
using Melodify.BusinessLayer.Abstract;
using Melodify.BusinessLayer.Concrete;
using Melodify.DtoLayer.AuthDtos;
using Melodify.EntityLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Melodify.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly UserManager<AppUser> _userManager;
        private readonly IPackageService _packageService;


        public AuthController(IAuthService authService, UserManager<AppUser> userManager, IPackageService packageService)
        {
            _authService = authService;
            _userManager = userManager;
            _packageService = packageService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var user = await _authService.RegisterAsync(registerDto);
            if (!user.Succeeded)
            {
                return BadRequest(user.Errors);
            }
            return StatusCode(StatusCodes.Status201Created, new
            {
                Message = "Kullanıcı kaydı başarıyla oluşturuldu."
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var token = await _authService.LoginAsync(loginDto);

            if(token is null)
            {
                return Unauthorized("E-Posta veya Şifre Hatalı!");
            }

            return Ok(new {AccessToken=token});

        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            return Ok(new
            {
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                UserName = User.Identity?.Name
            });
        }

        [Authorize]
        [HttpPut("change-package/{packageId}")]

        public async Task<IActionResult> ChangePackage(int packageId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return Unauthorized();
            }

            await _packageService.ChangePackageAsync(user.Id, packageId);
            return Ok("Paketiniz değiştirildi");

        }

    }
}
