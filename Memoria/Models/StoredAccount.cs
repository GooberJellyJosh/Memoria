using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memoria.ClassData
{
    /// <summary>
    /// NOTE:
    /// This class is for a specific user's stored accounts.
    /// This is unrelated to the user's login information used to sign into this application. 
    /// That is controlled by the 'Account' class.
    /// </summary>
    public class StoredAccount
    {
        //---PROPERTIES---
        public string username { get; set; }
        public string password { private get; set; }
        public string encodedPassword { get; set; }
        public string? email { get; set; }
        public string service { get; set; }
        public string? websiteURL { get; set; }
        public string? phonenumber { get; set; }
        public string? notes { get; set; }

        //---CONSTRUCTOR---
        public StoredAccount()
        {

        }
        //---METHODS---

        // Saves account to file.
        public void StoreAccount()
        {
            string filePath = CurrentUser.GetUserFilePath();
            encodedPassword = EncodePassword(password);
            string accountData = ($"{username},{encodedPassword},{email},{service},{websiteURL},{phonenumber},{notes}");
            File.AppendAllText(filePath, accountData + Environment.NewLine);
        }
        // Encodes password
        public static string EncodePassword(string password)
        {
            string encodedPassword1 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
            string encodedPassword2 = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(encodedPassword1));
            return encodedPassword2;
        }
        // Decodes password
        public static string DecodePassword(string encodedPassword)
        {
            string decodedPassword1 = System.Text.Encoding.ASCII.GetString(Convert.FromBase64String(encodedPassword));
            string decodedPassword2 = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(decodedPassword1));
            return decodedPassword2;
        }
    }
}
