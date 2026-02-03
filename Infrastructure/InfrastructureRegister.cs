using Application.Helpers.Kuveyt;
using Application.Services;
using Infrastructure.Configurations;
using Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Scrutor;

namespace Infrastructure;

public static class InfrastructureRegister
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Scan(opt => opt
        .FromAssemblies(typeof(InfrastructureRegister).Assembly)
        .AddClasses(publicOnly: false)
        .UsingRegistrationStrategy(RegistrationStrategy.Skip)
        .AsImplementedInterfaces()
        .WithScopedLifetime()
        );
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.Configure<SmsConfigDto>(configuration.GetSection("SmsSettings"));
        services.Configure<EmailConfigDto>(configuration.GetSection("EmailSettings"));
        services.Configure<KuveytPaymentConfig>(configuration.GetSection("KuveytPayment"));
        services.AddSingleton<IKuveytPaymentConfiguration>(sp =>
             sp.GetRequiredService<IOptions<KuveytPaymentConfig>>().Value);
        return services;
    }
}
