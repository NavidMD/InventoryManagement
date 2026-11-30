using InventoryManagement.Application.Commands.AuthCommands;
using InventoryManagement.Application.DTOs.CommandDTOs.AuthCommandDTOs;
using InventoryManagement.Application.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IMediator mediator) : ControllerBase
    {
        //POST : {apibaseurl}/api/auth/login
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            var result = await mediator.Send(new LoginUserCommand(request));
            return Ok(result);
        }
        //POST : {apibaseurl}/api/auth/verify-otp
        [AllowAnonymous]
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VertificationRequestDTO request)
        {
            var result = await mediator.Send(new VerifyOtpCommand(request));
            Response.Cookies.Append("refreshToken", result.RefreshToken.RawRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = new DateTimeOffset(DateTime.SpecifyKind(result.RefreshToken.ExpiresAt, DateTimeKind.Utc))
            });
            return Ok(result.AccessToken);
        }
        //POST : {apibaseurl}/api/auth/refresh
        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            //رفرش توکن خالیه؟ میفرستیم به صفحه لاگین
            var currentRefreshToken = Request.Cookies["refreshToken"];
            if (currentRefreshToken == null) throw new InvalidRefreshTokenException();
            //رفرش توکن وجود داره؟ تولید و ذخیره توکن جدید
            var result = await mediator.Send(new RefreshTokenCommand(currentRefreshToken));
            Response.Cookies.Append("refreshToken", result.RefreshToken.RawRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = new DateTimeOffset(DateTime.SpecifyKind(result.RefreshToken.ExpiresAt, DateTimeKind.Utc))
            });
            return Ok(result.AccessToken);
        }
    }
}
    