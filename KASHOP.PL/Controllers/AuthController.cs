using KASHOP.BLL;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.PL.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private const string RefreshTokenCookies = "refreshToken";
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            return result.IsSuccess ? Ok() : result.ToErrorResponse();
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            if (!result.IsSuccess) return result.ToErrorResponse();

            var tokens = result.Data;
            SetRefreshTokenCookies(tokens.RefreshToken, tokens.RefreshTokenExpiresAt);

            return Ok(new LoginResponse { Token = tokens.AccessToken });
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
        {
            var result = await _authService.ConfirmEmailAsync(userId, token);
            return result.IsSuccess ? Ok(result.Data) : result.ToErrorResponse();
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var refreshToken = Request.Cookies[RefreshTokenCookies];
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized(new { errors = new[] { "refresh token is missing" } });
            }
            var result = await _authService.RefreshAsync(refreshToken);
            if (!result.IsSuccess)
            {
                return result.ToErrorResponse();
            }

            return Ok(new LoginResponse { Token = result.Data });
        }

        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies[RefreshTokenCookies];
            if (!string.IsNullOrEmpty(refreshToken))
            {
                await _authService.LogoutAsync(refreshToken);
            }
            deleteRefreshTokenCookie();
            return NoContent();
        }

        //helper
        private void deleteRefreshTokenCookie()
        {
            var cookiesOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/api/auth"
            };
            Response.Cookies.Delete(RefreshTokenCookies, cookiesOptions);
        }

        private void SetRefreshTokenCookies(string refreshToken, DateTime expiresAt)
        {
            var cookiesOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expiresAt,
                Path = "/api/auth"
            };
            Response.Cookies.Append(RefreshTokenCookies, refreshToken, cookiesOptions);
        }
    }
}
