using System.Text.Json.Nodes;
using System.Text.Json;
using Application.Services;
using Microsoft.AspNetCore.Hosting; 
using Application.Helpers.AppLicence;
using Domain.Dtos;

namespace Infrastructure.Services;

public class FolderService(IWebHostEnvironment _env) : IFolderService
{
    public async Task CreateAndSetupMemberFolderAsync(SetupBackendFolderDto setupBackendFolderDto)
    {
        var fullTargetFolderPath = Path.Combine(setupBackendFolderDto.TargetFolderPath, setupBackendFolderDto.newMemberNumber.ToString());
        Directory.CreateDirectory(fullTargetFolderPath);

        var sourceFolderPath = Path.Combine(_env.WebRootPath, "MemberSourceCode");
        foreach (var file in Directory.GetFiles(sourceFolderPath))
        {
            var destFileName = Path.Combine(fullTargetFolderPath, Path.GetFileName(file));
            File.Copy(file, destFileName, overwrite: true);
        }

        var appSettingsPath = Path.Combine(fullTargetFolderPath, "appsettings.json");
        if (File.Exists(appSettingsPath))
        {
            var json = await File.ReadAllTextAsync(appSettingsPath);
            var jsonObj = JsonNode.Parse(json)?.AsObject() ?? new JsonObject();

            // Dinamik değerleri oluştur
            var secretKey = SecretKeyHelper.GenerateSecretKey();
            var connectionString = $"Data Source=178.157.15.111; Initial Catalog={setupBackendFolderDto.newMemberNumber}; Password=AnitDevAlphaPass!23; User Id=sa;  TrustServerCertificate=True; MultipleActiveResultSets=True;";

            // ConnectionStrings:DefaultConnection güncelle
            if (jsonObj["ConnectionStrings"] is not JsonObject connObj)
                jsonObj["ConnectionStrings"] = connObj = new JsonObject();
            connObj["HostConnection"] = connectionString;

            // Jwt:SecretKey güncelle
            if (jsonObj["Jwt"] is not JsonObject jwtObj)
                jsonObj["Jwt"] = jwtObj = new JsonObject();
            jwtObj["SecretKey"] = secretKey;
            if (jsonObj["FirstUserInfo"] is not JsonObject firstUserObj)
                jsonObj["FirstUserInfo"] = firstUserObj = new JsonObject();
            firstUserObj["Email"] = setupBackendFolderDto.FirstUserEmail;
            firstUserObj["Name"] = setupBackendFolderDto.FirstUserName;
            firstUserObj["Surname"] = setupBackendFolderDto.FirstUserSurName;

            var updatedJson = JsonSerializer.Serialize(jsonObj, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(appSettingsPath, updatedJson);
        }
    }
}
