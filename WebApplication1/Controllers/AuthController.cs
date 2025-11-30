using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using WebApplication1.Models;



namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
	public class AuthController : ControllerBase
	{
		private readonly IConfiguration _config;

		public AuthController(IConfiguration config)
		{
			_config = config;
		}

		
		[HttpPost("register")]
		public IActionResult Register(User user)
		{
			using SqlConnection con = new SqlConnection(_config.GetConnectionString("dbcs"));
			con.Open();

			string query = "INSERT INTO Users (Username, PasswordHash) VALUES (@Username, @PasswordHash)";
			using SqlCommand cmd = new SqlCommand(query, con);

			cmd.Parameters.AddWithValue("@Username", user.Username);
			cmd.Parameters.AddWithValue("@PasswordHash", BCrypt.Net.BCrypt.HashPassword(user.PasswordHash));

			cmd.ExecuteNonQuery();
			return Ok(new { Message = "User registered successfully" });
		}

		
		[HttpPost("login")]
		public IActionResult Login(User login)
		{
			using SqlConnection con = new SqlConnection(_config.GetConnectionString("dbcs"));
			con.Open();

			string query = "SELECT * FROM Users WHERE Username = @Username";
			using SqlCommand cmd = new SqlCommand(query, con);

			cmd.Parameters.AddWithValue("@Username", login.Username);

			using SqlDataReader reader = cmd.ExecuteReader();
			if (!reader.Read())
			{
				return Unauthorized("User not found");
			}

			string? storedHash = reader["PasswordHash"].ToString();
			int userId = (int)reader["Id"];

			if (!BCrypt.Net.BCrypt.Verify(login.PasswordHash, storedHash))
			{
				return Unauthorized("Invalid password");
			}

			string token = GenerateJwtToken(userId, login.Username);
			return Ok(new { Token = token });
		}

		private string GenerateJwtToken(int userId, string username)
		{
			var claims = new[]
			{
				new Claim(JwtRegisteredClaimNames.Sub, username),
				new Claim("id", userId.ToString())
			};

			var jwtKey = _config["Jwt:Key"];

			if (string.IsNullOrWhiteSpace(jwtKey))
			{
				throw new Exception("JWT Key is missing in appsettings.json");
			}

			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			var token = new JwtSecurityToken(
				issuer: _config["Jwt:Issuer"],
				audience: _config["Jwt:Audience"],
				claims: claims,
				expires: DateTime.UtcNow.AddHours(3),
				signingCredentials: creds
			);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}