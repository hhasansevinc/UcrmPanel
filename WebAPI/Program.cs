using Application;
using Application.ResultPattern;
using Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Persistance;
using Scalar.AspNetCore;
using Serilog;
using System.Net;
using System.Text;
using WebAPI;
using WebAPI.Middlewares;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder =>
        {
            builder.AllowAnyOrigin()  // Tüm origin'lere izin verir
                   .AllowAnyMethod()  // Tüm HTTP method'larýna izin verir
                   .AllowAnyHeader(); // Tüm header'lara izin verir
        });
});

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(cfr =>
            {
                cfr.TokenValidationParameters = new()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = false,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"])),
                    ClockSkew = TimeSpan.Zero,
                };
                cfr.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        // Default davranýþý engelle
                        context.HandleResponse();

                        context.Response.StatusCode = 401;
                        context.Response.ContentType = "application/json";

                        var result = System.Text.Json.JsonSerializer.Serialize(new Result
                        {
                            Success = false,
                            Message = "Yetkisiz iþlem Token süreniz dolmuþ veya geçersiz",
                            StatusCode = HttpStatusCode.Unauthorized
                        });

                        await context.Response.WriteAsync(result);
                    }
                };
            });
builder.Services.AddAuthorization(
    options =>
{
    options.AddPolicy("Admin", policy => policy.RequireClaim("UserType", "Admin"));
    options.AddPolicy("Distributor", policy => policy.RequireClaim("UserType", "Distributor"));
}
);
builder.Services.AddHttpClient();
builder.Services.AddPersistance(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddExceptionHandler<ExceptionMiddleware>().AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    //options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

var app = builder.Build();
app.UseCors("AllowAllOrigins");

app.MapOpenApi();
app.MapScalarApiReference();
app.UseHttpsRedirection();
app.MapStaticAssets();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseExceptionHandler();
app.Run();
