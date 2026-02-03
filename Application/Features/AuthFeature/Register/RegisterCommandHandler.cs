using Application.Helpers;
using Application.ResultPattern;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Application.Features.AuthFeature.Register
{
    public class RegisterCommandHandler(UserManager<AppUser> userManager) : IRequestHandler<RegisterCommand, Result>
    {
        public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var checkUserNameExist = await userManager.FindByNameAsync(request.Email);
            if (checkUserNameExist != null) return Result.Failure("Bu Email ile Kayıtlı bir kullanıcı zaten var");
            AppUser user = new AppUser()
            {
                Email = request.Email,
                UserName = request.Email,
                DistributorId = request.DistributorId,
            };
            UserType userType = request.DistributorId == 1 ? UserType.Admin : UserType.Distributor;
            var result = await userManager.CreateAsync(user, request.Password);
            if (result.Succeeded)
            {
                var bayiClaim = new Claim("UserType", EnumHelper.GetDescription(userType));
                await userManager.AddClaimAsync(user, bayiClaim);
            }
            return Result.Succeed("İşlem Başarılı");
        }
    }
}
