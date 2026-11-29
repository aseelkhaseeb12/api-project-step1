using KASHOP.BLL.Common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace KASHOP.BLL
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService,
            SignInManager<ApplicationUser> signInManager, IEmailService emailService, ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _tokenService = tokenService;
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

        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                _logger.LogWarning("Login failed : email not found {Email}", request.Email);
                return Result<LoginResponse>.UnAuthorized(["invalid email or passwords"]);
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, true);

            if (result.IsNotAllowed)
                return Result<LoginResponse>.Forbidden(["confirm your email"]);

            if (result.IsLockedOut)
                return Result<LoginResponse>.Forbidden(["Account is locked, try again later"]);

            if (!result.Succeeded)
                return Result<LoginResponse>.UnAuthorized(["invalid email or passwords"]);

            var token = await _tokenService.GenerateJwt(user);

            return Result<LoginResponse>.Success(new LoginResponse { Token = token });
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
    }
}
