using Application.ResultPattern;
using Application.Services;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.AuthFeature.Login;

public class LoginCommandHandler(UserManager<AppUser> UserManager, IJwtProvider jwtProvider) : IRequestHandler<LoginCommand, DataResult<LoginCommandResponse>>
{
    public async Task<DataResult<LoginCommandResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        AppUser? appUser = await UserManager.Users.Where(x => x.Email == request.Email).FirstOrDefaultAsync();
        if (appUser == null) return DataResult<LoginCommandResponse>.Failure("Kullanıcı Bulunamadı");
        bool checkPassword = await UserManager.CheckPasswordAsync(appUser, request.Password);
        if (!checkPassword) return DataResult<LoginCommandResponse>.Failure("İşlem Başarısız");
        var userClaims = await UserManager.GetClaimsAsync(appUser);
        LoginCommandResponse loginCommandResponse = new()
        {
            AccessToken = await jwtProvider.CreateUserTokenAsync(appUser , userClaims)
        };
        return DataResult<LoginCommandResponse>.Succeed(loginCommandResponse);
    }
}
