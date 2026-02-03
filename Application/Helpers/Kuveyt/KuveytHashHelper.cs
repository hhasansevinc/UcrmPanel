using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Application.Helpers.Kuveyt
{
    public class KuveytHashHelper(IKuveytPaymentConfiguration configuration)
    {
        public string GenerateHashData(string OrderId, string Amount)
        {

            string data = configuration.MerchantId +
                      OrderId +
                      Amount +
                      configuration.OkUrl +
                      configuration.FailUrl +
                      configuration.UserName +
                     GenerateHashedPassword();
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Encoding encoding = Encoding.GetEncoding("ISO-8859-9");
            byte[] bytes = encoding.GetBytes(data);

            using (SHA1 sha = SHA1.Create())
            {
                byte[] hashBytes = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        private string GenerateHashedPassword()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Encoding encoding = Encoding.GetEncoding("ISO-8859-9");
            byte[] passwordBytes = encoding.GetBytes(configuration.Password);

            using (SHA1 sha1 = SHA1.Create())
            {
                byte[] hashedBytes = sha1.ComputeHash(passwordBytes);
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public string GenerateHashDataForProvision(string orderId, string amount)
        {
            string data = configuration.MerchantId +
                          orderId +
                          amount +
                          configuration.UserName +
                          GenerateHashedPassword();

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Encoding encoding = Encoding.GetEncoding("ISO-8859-9");
            byte[] bytes = encoding.GetBytes(data);

            using (SHA1 sha = SHA1.Create())
            {
                byte[] hashBytes = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}
