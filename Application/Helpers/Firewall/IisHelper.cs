using Application.ResultPattern;
using Microsoft.Web.Administration;
using System.Security.Cryptography.X509Certificates;

namespace Application.Helpers.Firewall;

public class IisHelper
{
    public Result CreateAppPoolAndSite(string FolderPath ,string stringMemberNumber, int port)
    {
        if (!Directory.Exists(FolderPath + "\\" + stringMemberNumber))
        {

            return Result.Failure("Açılması istenilen site için klasör bulunamadı");
        }
        using (ServerManager serverManager = new ServerManager())
        {
            var appPool = serverManager.ApplicationPools.FirstOrDefault(p => p.Name == stringMemberNumber);
            appPool = serverManager.ApplicationPools.Add(stringMemberNumber);
            appPool.ManagedRuntimeVersion = "v4.0";
            appPool.ManagedPipelineMode = ManagedPipelineMode.Integrated;
            appPool.ProcessModel.IdentityType = ProcessModelIdentityType.ApplicationPoolIdentity;

            var existingSite = serverManager.Sites.FirstOrDefault(s => s.Name == stringMemberNumber);
            if (existingSite != null)
            {
                return Result.Failure("Oluşturulması istenilen site zaten mevcut");
            }
            Site site = serverManager.Sites.Add(stringMemberNumber, "https", $"{FolderPath}:{port}:", FolderPath);
            site.ApplicationDefaults.ApplicationPoolName = stringMemberNumber;

            var store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
            store.Open(OpenFlags.ReadOnly);
            var certificate = store.Certificates
                .Find(X509FindType.FindByThumbprint, "9a82664e589fbe8a0a07919ce1cc20a240e277fa", validOnly: false)
                .OfType<X509Certificate2>()
                .FirstOrDefault();
            store.Close();
            if (certificate == null)
            {
                return Result.Failure("Belirtilen SSL sertifikası bulunamadı.");
            }
            var binding = site.Bindings[0]; // zaten yukarıda 1 adet "https" binding oluşturduk
            binding.CertificateHash = certificate.GetCertHash();
            binding.CertificateStoreName = store.Name;
            binding.Protocol = "https";

            serverManager.CommitChanges();
            return Result.Succeed();
        }

    }
}
