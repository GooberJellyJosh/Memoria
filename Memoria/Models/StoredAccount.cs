using System;
using System.Collections.Generic;
using System.Diagnostics;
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
        public string encodedUsername { get; set; }
        public string password { private get; set; }
        public string encodedPassword { get; set; }
        public string? email { get; set; }
        public string encodedEmail { get; set; }
        public string service { get; set; }
        public string? websiteURL { get; set; }
        public string? phonenumber { get; set; }
        public string? notes { get; set; }
        public string encodedNotes { get; set; }


        //---CONSTRUCTOR---
        public StoredAccount()
        {

        }
        //---METHODS---

        // Saves account to file.
        public void StoreAccount()
        {
            string filePath = CurrentUser.GetUserFilePath();
            encodedUsername = Encode(username);
            encodedPassword = Encode(password);
            encodedEmail = Encode(email);
            encodedNotes = Encode(notes);
            string accountData = ($"{encodedUsername},{encodedPassword},{encodedEmail},{service},{websiteURL},{phonenumber},{encodedNotes}");
            File.AppendAllText(filePath, accountData + Environment.NewLine);
        }
        // Encodes text
        public static string Encode(string text)
        {
            string encodedText1 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(text.Trim()));
            string encodedText2 = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(encodedText1));
            return encodedText2;
        }
        // Decodes text
        public static string Decode(string text)
        {
            try
            {
                string decodedText1 = System.Text.Encoding.ASCII.GetString(Convert.FromBase64String(text.Trim()));
                string decodedText2 = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(decodedText1));
                return decodedText2;
            }
            catch
            {
                Debug.WriteLine($"Could not decode text: {text}");
                return "";
            }
        }
    }
}
