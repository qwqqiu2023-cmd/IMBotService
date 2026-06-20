using IEIS.IMBotService.Application.Contracts.Model;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace IEIS.IMBotService.Application
{
    public static class BotCredentialService
    {
        public static BotCredentialIssueResult Issue()
        {
            var appId = $"bot_{Guid.NewGuid():N}";
            var appSecret = GenerateSecret();
            var salt = GenerateSalt();
            var hash = HashSecret(appSecret, salt);

            return new BotCredentialIssueResult
            {
                AppId = appId,
                AppSecretPlainText = appSecret,
                AppSecretSalt = salt,
                AppSecretHash = hash
            };
        }

        public static bool Verify(string providedSecret, string storedSalt, string storedHash)
        {
            var hash = HashSecret(providedSecret, storedSalt);

            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(hash),
                Encoding.UTF8.GetBytes(storedHash));
        }

        private static string GenerateSecret()
        {
            Span<byte> bytes = stackalloc byte[32];
            RandomNumberGenerator.Fill(bytes);

            return Convert.ToBase64String(bytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        private static string GenerateSalt()
        {
            Span<byte> bytes = stackalloc byte[16];
            RandomNumberGenerator.Fill(bytes);
            return Convert.ToHexString(bytes);
        }

        private static string HashSecret(string secret, string salt)
        {
            byte[] saltBytes = Convert.FromHexString(salt);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password: secret,
                salt: saltBytes,
                iterations: 100_000,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: 32);

            return Convert.ToHexString(hash);
        }
    }
}
