using Application.Behaviors;
using Application.Helpers.AppLicence;
using Application.Helpers.Firewall;
using Application.Helpers.Kuveyt;
using Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MindFile;

namespace Application
{
    public static class ApplicationRegister
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
         
            services.AddMediatR(conf =>
            {
                conf.RegisterServicesFromAssembly(typeof(ApplicationRegister).Assembly);
                conf.AddOpenBehavior(typeof(ValidationBehavior<,>));
                conf.AddOpenBehavior(typeof(LoggingBehavior<,>));
                conf.AddOpenBehavior(typeof(AuthorizationBehavior<,>));
            });
            services.AddTransient<KuveytHashHelper>();
            services.AddTransient<LicenceKeyHelper>();
            services.AddTransient<IisHelper>();
            services.AddMindFile();
            services.AddValidatorsFromAssembly(typeof(ApplicationRegister).Assembly);
            return services;
        }
    }
}
