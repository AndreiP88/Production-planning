using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace data
{
    public static class LocalSessionStorage
    {
        // Путь к зашифрованному файлу сессии на текущем ПК
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ProductionPlanning",
            "session.dat"
        );

        public static void SaveSession(string login, string rawToken)
        {
            try
            {
                string dir = Path.GetDirectoryName(FilePath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                string payload = $"{login}|{rawToken}";
                byte[] plainBytes = Encoding.UTF8.GetBytes(payload);

                // Шифруем данные средствами Windows DPAPI (привязка к текущему ПК и учетке Windows)
                byte[] encryptedBytes = ProtectedData.Protect(plainBytes, null, DataProtectionScope.CurrentUser);
                File.WriteAllBytes(FilePath, encryptedBytes);
            }
            catch { /* Игнорируем ошибки, если нет прав на запись */ }
        }

        public static (string Login, string RawToken)? LoadSession()
        {
            try
            {
                if (!File.Exists(FilePath)) return null;

                byte[] encryptedBytes = File.ReadAllBytes(FilePath);
                byte[] plainBytes = ProtectedData.Unprotect(encryptedBytes, null, DataProtectionScope.CurrentUser);
                string payload = Encoding.UTF8.GetString(plainBytes);

                var parts = payload.Split('|');
                if (parts.Length == 2)
                {
                    return (parts[0], parts[1]);
                }
            }
            catch
            {
                ClearSession();
            }
            return null;
        }

        public static void ClearSession()
        {
            try
            {
                if (File.Exists(FilePath)) File.Delete(FilePath);
            }
            catch { }
        }
    }
}
