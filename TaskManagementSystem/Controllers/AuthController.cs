using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskManagementSystem.DTOs;
using TaskManagementSystem.Models;
using TaskManagementSystem.Services;

namespace TaskManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration config;
        private readonly EmailService emailService;

        public AuthController(UserManager<ApplicationUser> userManager, IConfiguration config, EmailService emailService)
        {
            this.userManager = userManager;
            this.config = config;
            this.emailService = emailService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            // 1️ Validation
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 2️ Check if email already exists
            var existingUser = await userManager.FindByEmailAsync(dto.Email);

            if (existingUser != null)
                return BadRequest(new { message = "Email already exists" });

            // 3️ Create user
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName
            };

            var result = await userManager.CreateAsync(user, dto.Password);

            // 4️ Check creation result
            if (!result.Succeeded)
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("Password", item.Description);
                }
                return BadRequest(ModelState);
            }

            // 5️ Add default role

            // 6️ Success response
            return Ok(new
            {
                message = "User registered successfully"
            });
        }



        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO userFromRequest)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser userFromDB =
                        await userManager.FindByEmailAsync(userFromRequest.Email);
                if (userFromDB != null)
                {
                    bool found =
                            await userManager.CheckPasswordAsync(userFromDB, userFromRequest.Password);
                    if (found == true)
                    {
                        //generate token
                        List<Claim> userClaims = new List<Claim>();

                        //Token Genrated Id Change (JWT predefind claims)
                        userClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
                        userClaims.Add(new Claim(ClaimTypes.NameIdentifier, userFromDB.Id));
                        userClaims.Add(new Claim(ClaimTypes.Name, userFromDB.UserName));
                        userClaims.Add(new Claim("FullName", userFromDB.FullName));
                        userClaims.Add(new Claim(ClaimTypes.Email, userFromDB.Email));
                        var UserRoles = await userManager.GetRolesAsync(userFromDB);
                        foreach (var roleName in UserRoles)
                        {
                            userClaims.Add(new Claim(ClaimTypes.Role, roleName));
                        }

                        var SignInKey =
                            new SymmetricSecurityKey
                            (Encoding.UTF8.GetBytes(config["JWT:SecritKey"]));

                        SigningCredentials signingCred =
                            new SigningCredentials(SignInKey, SecurityAlgorithms.HmacSha256);

                        //design token
                        JwtSecurityToken jwtSecurityToken = new JwtSecurityToken(

                            audience: config["JWT:AudienceIP"],
                            issuer: config["JWT:IssuerIP"],
                            expires: DateTime.Now.AddHours(1),
                            claims: userClaims,
                            signingCredentials: signingCred
                            );

                        //generate token response
                        return Ok(
                            new
                            {
                                token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                                expiration = DateTime.Now.AddHours(1),
                                 email = userFromDB.Email,
                                fullName = userFromDB.FullName
                            }

                            );

                    }
                }
                ModelState.AddModelError("UserName", "UserName or Password Invalid");
            }
            return BadRequest(ModelState);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgetPasswordDTO dto)
        {
    
            var user = await userManager.FindByEmailAsync(dto.Email);

            if (user == null)
                return BadRequest("Email not found");

            var code = new Random().Next(100000, 999999).ToString();

            user.ResetCode = code;
            user.ResetCodeExpiration = DateTime.UtcNow.AddMinutes(10);

            await userManager.UpdateAsync(user);

            await emailService.SendEmail(
                dto.Email,
                "Password Reset Code",
                 $@"
<div style='font-family:Arial;padding:20px;background:#f4f4f4'>
    <div style='max-width:500px;margin:auto;background:white;padding:30px;border-radius:10px'>
        
        <h2 style='color:#2c3e50;text-align:center'>
            Task Management System
        </h2>

        <p>Hello,</p>

        <p>You requested to reset your password.</p>

        <p>Your verification code is:</p>

        <h1 style='text-align:center;color:#007bff'>
            {code}
        </h1>

        <p>This code will expire in <b>10 minutes</b>.</p>

        <hr>

        <p style='font-size:12px;color:gray;text-align:center'>
            If you didn't request this, please ignore this email.
        </p>

    </div>
</div>
"
            );

            return Ok("Reset code sent to email");
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(VerifyCodeDTO dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);

            if (user == null)
                return BadRequest("Invalid email");

            if (user.ResetCode != dto.Code)
                return BadRequest("Invalid code");

            if (user.ResetCodeExpiration < DateTime.UtcNow)
                return BadRequest("Code expired");

            var token = await userManager.GeneratePasswordResetTokenAsync(user);

            var result = await userManager.ResetPasswordAsync(user, token, dto.NewPassword);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            user.ResetCode = null;
            user.ResetCodeExpiration = null;

            await userManager.UpdateAsync(user);

            return Ok("Password reset successfully");
        }
    }
}
