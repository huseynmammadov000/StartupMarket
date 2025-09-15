using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Services.Abstractions;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StartupMarketApp.Services.Concretes;

public class TokenService : ITokenService
{
	private readonly IConfiguration _configuration;

	public TokenService(IConfiguration configuration)
	{
		_configuration = configuration;
	}

	public string GenerateToken(User user)
	{
		var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
		var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

		var claims = new[]
	{
	new Claim(JwtRegisteredClaimNames.Name, user.UserName!),
	new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
	new Claim(JwtRegisteredClaimNames.Sid, user.Id),
	new Claim(ClaimTypes.Role, user.Role.ToString().ToUpper()),
	 new Claim("role", user.Role.ToString()),// Role claim'ini büyük harfe dönüştür
};

		var token = new JwtSecurityToken(
			issuer: _configuration["Jwt:Issuer"],
			audience: _configuration["Jwt:Audience"],
			claims: claims,
			expires: DateTime.Now.AddMinutes(double.Parse(_configuration["Jwt:ExpirationMinutes"]!)),
			signingCredentials: credentials
		);

		return new JwtSecurityTokenHandler().WriteToken(token);

	}
}
