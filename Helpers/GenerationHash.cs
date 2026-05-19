using System.Security.Cryptography;
using System.Text;

namespace APIFinancialContol.Helpers
{
    public class GenerationHash
    {
        #region HashPassword
        /// <summary>
        /// Method responsable for generate password hash for user login or user insert
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        public static string GeneratePassword(string password)
        {
            string hashPassword;
            using (SHA256 pass = SHA256.Create())
            {
                byte[] Bpassword = Encoding.UTF8.GetBytes(password);
                byte[] bytePass = pass.ComputeHash(Bpassword);
                hashPassword = BitConverter.ToString(bytePass).Replace("-", ".").ToLower();
            }

            return hashPassword;
        }
        #endregion
    }
}
