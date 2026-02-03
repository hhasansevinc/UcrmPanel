using System.Security.Cryptography;
using System.Text;

namespace Application.Helpers.AppLicence;

public class SecretKeyHelper
{
    public static string GenerateSecretKey()
    {
        const int byteSize = 64; // 512 bit

        byte[] randomBytes = new byte[byteSize];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }

        // Byte dizisini hex string'e dönüştür
        StringBuilder sb = new StringBuilder(byteSize * 2);
        foreach (var b in randomBytes)
            sb.AppendFormat("{0:x2}", b);

        // Benzersizlik için bir GUID ekleyelim
        string guidPart = Guid.NewGuid().ToString("N");

        return $"{sb}-{guidPart}";
    }
}
