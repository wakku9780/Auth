using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using SecureAuthAPI.Models;
using SecureAuthAPI.Models.Auth;

namespace SecureAuthAPI.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> OAuthLoginAsync(OAuthRequest request);
    }

    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtService jwtService,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
            _logger = logger;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                _logger.LogWarning("Login failed: User with email {Email} not found", request.Email);
                throw new ApplicationException("Invalid login attempt");
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
            if (!result.Succeeded)
            {
                _logger.LogWarning("Login failed: Invalid password for user {Email}", request.Email);
                throw new ApplicationException("Invalid login attempt");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var token = await _jwtService.GenerateJwtToken(user, roles);

            _logger.LogInformation("User {Email} logged in successfully", request.Email);
            
            return new AuthResponse
            {
                Token = token,
                ExpiresIn = 60 * 60, // 1 hour
                User = new UserResponse
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Roles = roles
                }
            };
        }

        public async Task<AuthResponse> OAuthLoginAsync(OAuthRequest request)
        {
            // This is a simplified example. In a real application, you would validate the OAuth token
            // with the provider (Google, Facebook, etc.) and then create or get the user.
            // For now, we'll just simulate a successful OAuth login.
            
            // In a real app, you would validate the token with the provider first
            // var userInfo = await _httpClient.GetFromJsonAsync<UserInfo>($"https://www.googleapis.com/oauth2/v3/userinfo?access_token={request.Token}");
            
            // For demo purposes, we'll just create/get a user based on the token
            var email = $"{Guid.NewGuid()}@example.com"; // In a real app, get this from the provider
            var user = await _userManager.FindByEmailAsync(email);
            
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = "OAuth",
                    LastName = "User"
                };
                
                var createResult = await _userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                {
                    throw new ApplicationException("Failed to create user");
                }
                
                // Add user to default role
                await _userManager.AddToRoleAsync(user, "User");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var token = await _jwtService.GenerateJwtToken(user, roles);

            _logger.LogInformation("OAuth login successful for user {Email}", email);
            
            return new AuthResponse
            {
                Token = token,
                ExpiresIn = 60 * 60, // 1 hour
                User = new UserResponse
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Roles = roles
                }
            };
        }
    }
}
