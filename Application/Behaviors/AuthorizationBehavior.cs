using Domain.Abstract;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Application.Behaviors
{
    internal class AuthorizationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : class, IRequest<TResponse>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<AppUser> _userManager;

        public AuthorizationBehavior(IHttpContextAccessor httpContextAccessor , UserManager<AppUser> userManager)
        {
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {

            if (request is IRoleRestrictedRequest roleRestricted)
            {
                var userClaim = _httpContextAccessor.HttpContext?.User;

                var user = await _userManager.GetUserAsync(userClaim);

                if (user == null)
                    throw new UnauthorizedAccessException("Kullanıcı bulunamadı. Lütfen Giriş Yapın");

                var userRoles = await _userManager.GetRolesAsync(user);

                if (!roleRestricted.RequiredRoles.Any(r => userRoles.Contains(r)))
                {
                    throw new UnauthorizedAccessException("Yetkisiz işlem.");
                }
            }
            return await next();
        }
    }
}
