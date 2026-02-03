using System.Security.Cryptography;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Helpers.AppLicence
{
    public class LicenceKeyHelper(ILicenceDal licenceDal)
    {

        public async Task<List<LicenceKey>> CreateLicenceKeys(int LicenceId , int DistributorId , int CreatingLicenceCount)
        {
            Licence licence = await licenceDal.FindAsync(x => x.Id == LicenceId);
            DateTime timestamp = DateTime.Now;

            string licencePart = LicenceId.ToString("D4");
            string distributorPart = DistributorId.ToString("D5");
            string datePart = timestamp.ToString("yyMMdd"); // e.g. 250628 for 28 June 2025

            List<LicenceKey> keys = new List<LicenceKey>();

            using (var rng = RandomNumberGenerator.Create())
            {
                for (int i = 0; i < CreatingLicenceCount; i++)
                {
                    string randomPrefix1 = GenerateRandomString(4, rng);
                    string randomPrefix2 = GenerateRandomString(4, rng);
                    string randomTail = GenerateRandomString(4, rng);

                    string fullKey = $"{randomPrefix1}-{licencePart}-{randomPrefix2}-{distributorPart}-{datePart}-{randomTail}";

                    keys.Add(new LicenceKey
                    {
                        LicenceKeyNumber = fullKey,
                        LicenceId = LicenceId,
                        DistributorId = DistributorId,
                        ExpireDeadline = timestamp,
                    });
                }
            }

            return keys;
        }

        private string GenerateRandomString(int length, RandomNumberGenerator rng)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var result = new char[length];
            byte[] buffer = new byte[length];

            rng.GetBytes(buffer);

            for (int i = 0; i < length; i++)
            {
                result[i] = chars[buffer[i] % chars.Length];
            }

            return new string(result);
        }
    }
}
