using KASHOP.BLL.Common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace KASHOP.BLL
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;
        private readonly IUnitofWork _unitofWork;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService, IConfiguration configuration,
            IUnitofWork unitofWork, SignInManager<ApplicationUser> signInManager, IEmailService emailService, ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _configuration = configuration;
            _unitofWork = unitofWork;
            _signInManager = signInManager;
            _emailService = emailService;
            _logger = logger;
        }
        public async Task<Result<bool>> RegisterAsync(RegisterRequest request)
        {
            var user = request.Adapt<ApplicationUser>();
            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                return Result<bool>.Validation(result.Errors.Select(e => e.Description).ToList());

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);

            var link = $"https://localhost:7261/api/auth/confirm-email?userId={user.Id}&token={encodedToken}";

            await _emailService.SendEmailAsync(user.Email, "Confirm Your Email", "" +
                "<div>" +
                $"<h2>welcome {user.UserName}</h2>" +
                $"<p>please confirm your email by clicking the link below</p>" +
                $"<a href='{link}'>Confirm Email</a>" +
                "</div>");

            await _userManager.AddToRoleAsync(user, "User");
            _logger.LogInformation("User {UserId} registered", user.Id);

            return Result<bool>.Success(true);
        }

        public async Task<Result<AuthTokens>> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                _logger.LogWarning("Login failed : email not found {Email}", request.Email);
                return Result<AuthTokens>.UnAuthorized(["invalid email or passwords"]);
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, true);

            if (result.IsNotAllowed)
                return Result<AuthTokens>.Forbidden(["confirm your email"]);

            if (result.IsLockedOut)
                return Result<AuthTokens>.Forbidden(["Account is locked, try again later"]);

            if (!result.Succeeded)
                return Result<AuthTokens>.UnAuthorized(["invalid email or passwords"]);

            var token = await _tokenService.GenerateJwt(user);
            var refreshToken = _tokenService.GenerateRefreshToken();
            var expiresAt = DateTime.UtcNow.AddDays(int.Parse(_configuration["Jwt:RefreshTokenDays"]));

            await _unitofWork.RefreshTokens.CreateAsync(new RefreshToken
            {
                TokenHash = _tokenService.HashToken(refreshToken),
                ExpiresAt = expiresAt,
                UserId = user.Id
            });

            await _unitofWork.SaveChangeAsync();

            return Result<AuthTokens>.Success(new AuthTokens
            {
                AccessToken = token,
                RefreshToken = refreshToken,
                RefreshTokenExpiresAt = expiresAt
            });
        }

        public async Task<Result<bool>> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return Result<bool>.Validation(["invalid confirmation link"]);

            if (user.EmailConfirmed)
                return Result<bool>.Success(true);

            var result = await _userManager.ConfirmEmailAsync(user, token);

            return result.Succeeded ? Result<bool>.Success(true) : Result<bool>.Validation(["invalid or expired confirmation link"]);
        }

        public async Task<Result<string>> RefreshAsync(string refreshToken)
        {
            var tokenHash = _tokenService.HashToken(refreshToken);
            var storedToken = await _unitofWork.RefreshTokens.GetOneAsync(
                    filter: t => t.TokenHash == tokenHash,
                    includes: [t => t.User]
                );

            if (storedToken is null || !storedToken.IsActive)
            {
                _logger.LogWarning("refresh failed : invalid or expired refresh token");
                return Result<string>.UnAuthorized(["invalid or expired refresh token"]);
            }

            var accessToken = await _tokenService.GenerateJwt(storedToken.User);
            return Result<string>.Success(accessToken);
        }

        public async Task<Result<bool>> LogoutAsync(string refreshToken)
        {
            var tokenHash = _tokenService.HashToken(refreshToken);
            var storedToken = await _unitofWork.RefreshTokens.GetOneAsync(
                    filter: t => t.TokenHash == tokenHash,
                    includes: [t => t.User]
                );

            if (storedToken is null || !storedToken.IsActive)
            {
                return Result<bool>.Success(true);
            }

            storedToken.RevokedAt = DateTime.UtcNow;
            await _unitofWork.SaveChangeAsync();
            return Result<bool>.Success(true);
        }
    }
}
