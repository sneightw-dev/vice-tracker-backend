using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ViceTracker.Models;

namespace ViceTracker.Auth;

public class JwtTokenService
{
    private readonly string _secret;

    public JwtTokenService(IConfiguration config)
    {
        _secret = config["JwtSecret"] ?? "keynotfound";
    }

    public string Generate(User user)
    {
        var claims = new List<Claim>
        {
            new Claim("userId", user.Id),
            new Claim("username", user.Name),
            new Claim("role", "user"),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
