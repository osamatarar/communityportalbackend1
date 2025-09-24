using CommunityPortal.DBModels;
using CommunityPortal.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CommunityPortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly CommunityPortalContext _context;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;
        public UserController(CommunityPortalContext context, IConfiguration config, IWebHostEnvironment env)
        {
            _context = context;
            _config = config;
            _env = env;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (_context.UmUsers.Any(u => u.Email == request.Email))
                return BadRequest(ApiResponse.Fail("Email already exists"));

            string password = PasswordHasher.GenerateRandomPassword();
            var user = new UmUser
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                FullName = request.FirstName + " " + request.LastName,
                Email = request.Email,
                Mobile = request.Mobile,
                DepartmentId = request.DepartmentId,
                Password = !string.IsNullOrEmpty(request.Password) ? PasswordHasher.HashPassword(request.Password)
                : PasswordHasher.HashPassword(password),
                AccountType = request.AccountType,
                DateOfBirth = request.DateOfBirth,
                Age = request.Age,
                Gender = request.Gender,
                Nationality = request.Nationality,
                Profession = request.Profession,
                ProfileImageUrl = request.ProfileImageUrl,
                Active = true,
                InsertDate = DateTime.UtcNow,
                InsertByUserId = User.GetUserId()
            };

            _context.UmUsers.Add(user);
            _context.SaveChanges();

            long roleId = request.AccountType == 26 ? 1219 : 1218;
            _context.UmUserRolesMappings.Add(new UmUserRolesMapping
            {
                UserId = user.Id,
                RoleId = roleId
            });
            _context.SaveChanges();

            await EmailHelper.SendWelcomeEmailAsync(request.Email, user.FullName, user.FirstName, !string.IsNullOrEmpty(request.Password) ? request.Password :password);
            
            return Ok(ApiResponse.Success(new { message = "User registered successfully", user.Id }));
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestParam request)
        { 
            var user = await _context.UmUsers.FirstOrDefaultAsync(u => u.Email == request.Email);
            
            if (user == null || !PasswordHasher.VerifyPassword(request.Password, user.Password ?? string.Empty))
                return Ok(ApiResponse.Fail("Invalid username or password"));

            var token = GenerateJwtToken(user);
           
            return Ok(ApiResponse.Success(
                new
                {
                    Token = token,
                    username = user.FullName,

                }));
        }
        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request)
        {
            var user = await _context.UmUsers.FindAsync(request.UserId);
            if (user == null)
                return Ok(ApiResponse.Fail("User not found"));


            var otpCode = new Random().Next(100000, 999999).ToString();
            var otp = new UmUserOtp
            {
                UserId = request.UserId,
                Code = otpCode,
                Purpose = request.Purpose,
                IsUsed = false,
                Active = true,
                ExpiresAt = DateTime.UtcNow.AddMinutes(request.ExpiryMinutes),
                InsertDate = DateTime.UtcNow
            };

            _context.UmUserOtps.Add(otp);
            await _context.SaveChangesAsync();

         
            await EmailHelper.SendOtpEmail(user.Email, otpCode, request.Purpose, request.ExpiryMinutes);

            return Ok(ApiResponse.Success("OTP sent successfully to email."));
        }


        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/{uniqueFileName}";

            return Ok(new { filePath = fileUrl, name = file.FileName });
        }

        [HttpGet ("GetFiles")]
        public IActionResult GetFiles()
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");

            if (!Directory.Exists(uploadsFolder))
                return Ok(new List<object>());

            var files = Directory.GetFiles(uploadsFolder)
                .Select(f => new
                {
                    name = Path.GetFileName(f),
                    url = $"{Request.Scheme}://{Request.Host}/uploads/{Path.GetFileName(f)}"
                })
                .ToList();

            return Ok(files);
        }
    


        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
        {
            var otp = await _context.UmUserOtps
                .Where(x => x.UserId == request.UserId
                         && x.Code == request.OtpCode
                         && x.Purpose == request.Purpose
                         && x.Active == true
                         && x.IsUsed == false)
                .OrderByDescending(x => x.InsertDate)
                .FirstOrDefaultAsync();

            if (otp == null)
                return Ok(ApiResponse.Fail("Invalid OTP."));

            if (otp.ExpiresAt < DateTime.UtcNow)
                return Ok(ApiResponse.Fail("OTP has expired."));

            otp.IsUsed = true;
            otp.UpdateDate = DateTime.UtcNow;
            otp.UpdateByUserId = request.UserId;

            await _context.SaveChangesAsync();

            return Ok(ApiResponse.Success("OTP verified successfully."));
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            var otp = await _context.UmUserOtps
                .Where(x => x.UserId == request.UserId
                         && x.Code == request.OtpCode
                         && x.Purpose == "ForgotPassword"
                         && x.Active == true
                         && x.IsUsed == false)
                .OrderByDescending(x => x.InsertDate)
                .FirstOrDefaultAsync();

            if (otp == null)
                return Ok(ApiResponse.Fail("Invalid OTP."));

            if (otp.ExpiresAt < DateTime.UtcNow)
                return Ok(ApiResponse.Fail("OTP has expired."));

            var user = await _context.UmUsers.FindAsync(request.UserId);
            if (user == null)
                return Ok(ApiResponse.Fail("User not found."));

            user.Password = PasswordHasher.HashPassword(request.NewPassword);
            user.UpdateDate = DateTime.UtcNow;
            user.UpdateByUserId = request.UserId;

            otp.IsUsed = true;
            otp.UpdateDate = DateTime.UtcNow;
            otp.UpdateByUserId = request.UserId;

            await _context.SaveChangesAsync();

            return Ok(ApiResponse.Success("Password reset successfully."));
        }


        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var user = await _context.UmUsers.FindAsync(request.UserId);
            if (user == null)
                return Ok(ApiResponse.Fail("User not found."));

            if (!PasswordHasher.VerifyPassword(request.CurrentPassword, user.Password))
                return Ok(ApiResponse.Fail("Current password is incorrect."));

            user.Password = PasswordHasher.HashPassword(request.NewPassword);
            user.UpdateDate = DateTime.UtcNow;
            user.UpdateByUserId = request.UserId;

            await _context.SaveChangesAsync();

            return Ok(ApiResponse.Success("Password changed successfully."));
        }

        [Authorize]
        [HttpGet ("GetMenu")]
        public async Task<IActionResult> GetMenu()
        {
            var menus = await (from m in _context.UmMenus
                               join rm in _context.UmRoleMenusMappings
                                   on m.Id equals rm.MenuId
                               where m.Active == true && rm.RoleId == User.GetRoleId()
                               orderby m.Code ascending
                               select m)
                     .ToListAsync();
            var finalmenu= BuildMenuHierarchy(menus, null);
            return Ok(new MenuResponse
            {
                items = finalmenu
            });
        }

        [HttpGet("GetReferenceTypes")]
        public async Task<IActionResult> GetReferenceTypes(int id)
        {
            var data = await _context.CommonReferenceTypes.Where(x => x.ReferenceId == id && x.Active == true).ToListAsync();
            return Ok(ApiResponse.Success(data));
           
        }

        #region Private Methods


        private string GenerateJwtToken(UmUser user)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]??string.Empty);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.FullName ?? string.Empty),
                new Claim("UserId", user.Id.ToString()),
                new Claim("RoleId", user.AccountType==26 ? "1219":"1218")
              //  new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

            var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(Convert.ToDouble(jwtSettings["ExpireHours"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public class LoginRequestParam
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }

        public class RegisterRequest
        {
            public string? FirstName { get; set; }
            public string? LastName { get; set; }
            public string Email { get; set; }
            public string Mobile { get; set; }
            public long? DepartmentId { get; set; }
            public string Password { get; set; }
            public long? AccountType { get; set; }
            public DateOnly? DateOfBirth { get; set; }
            public int? Age { get; set; }
            public long? Gender { get; set; }
            public long? Nationality { get; set; }
            public long? Profession { get; set; }
            public string? ProfileImageUrl { get; set; }

          
        }
        public class SendOtpRequest
        {
            public long UserId { get; set; }
            public string Purpose { get; set; } = "Login";
            public int ExpiryMinutes { get; set; } = 10;
        }

        public class VerifyOtpRequest
        {
            public long UserId { get; set; }
            public string OtpCode { get; set; } = string.Empty;
            public string Purpose { get; set; } = "Login";
        }

        public class ResetPasswordRequest
        {
            public long UserId { get; set; }
            public string OtpCode { get; set; } = string.Empty;
            public string NewPassword { get; set; } = string.Empty;
        }

        public class ChangePasswordRequest
        {
            public long UserId { get; set; }
            public string CurrentPassword { get; set; } = string.Empty;
            public string NewPassword { get; set; } = string.Empty;
        }

        public class MenuItemDto
        {
            public string label { get; set; } = string.Empty;
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public string? icon { get; set; }
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public List<string>? routerLink { get; set; }
        
            public List<MenuItemDto>? items { get; set; } = new();
        }
        private List<MenuItemDto> BuildMenuHierarchy(List<UmMenu> allMenus, long? parentId)
        {
            return allMenus.Where(m => m.ParentId == parentId)
                         .Select(m =>
                         {
                             var children = BuildMenuHierarchy(allMenus, m.Id);

                             return new MenuItemDto
                             {
                                 label = m.Name ?? string.Empty,
                                 icon = m.Icon,
                                 routerLink = string.IsNullOrWhiteSpace(m.Path) ? null : new List<string> { m.Path },
                                 items = children.Any() ? children : null
                             };
                         })
                         .ToList();
        }

        public class MenuResponse
        {
            public string label { get; set; }
            public List<MenuItemDto>? items { get; set; }
        }




        #endregion
    }
}
