using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Services;
using Domain.Entities;
using Domain.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public class JwtProvider(IConfiguration configuration, ILicenceDal licenceDal) : IJwtProvider
{
    public async Task<string> CreateMemberTokenAsync(Member member, int UserId)
    {
        var claims = new[]
        {
        new Claim("MemberName", member.FirmName),
        new Claim("HostUrl", member.MemberHost + member.MemberPort),
        new Claim("MemberNumber", member.MemberNumber.ToString()),
        new Claim(ClaimTypes.NameIdentifier, member.Id.ToString()),
        new Claim("LicenceCodes" , await licenceDal.GetMemberLicenceCode(member.Id ,UserId))
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"]));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

        var jwt = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            notBefore: DateTime.Now,
            expires: DateTime.Now.AddHours(24),
            signingCredentials: credentials);

        var token = new JwtSecurityTokenHandler().WriteToken(jwt);

        return token;
    }

    public async Task<string> CreateUserTokenAsync(AppUser appUser, IList<Claim> UserClaims)
    {

        var claims = new List<Claim>
        {
                new Claim("NameLastName" , appUser.Name + " " + appUser.Surname),
                new Claim("Distributor" , appUser.DistributorId.ToString()),
                new Claim(ClaimTypes.NameIdentifier , appUser.Id.ToString())
        };
        claims.AddRange(UserClaims);
        JwtSecurityToken jwt = new(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            notBefore: DateTime.Now,
            expires: DateTime.Now.AddHours(24),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"])), SecurityAlgorithms.HmacSha512));
        JwtSecurityTokenHandler handler = new();
        string token = handler.WriteToken(jwt);
        return token;
    }
}
