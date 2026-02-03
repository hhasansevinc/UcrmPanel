using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Services
{
    public interface IJwtProvider
    {
        Task<string> CreateUserTokenAsync(AppUser appUser , IList<Claim> claims);
        Task<string> CreateMemberTokenAsync(Member member , int UserId);
    }
}
