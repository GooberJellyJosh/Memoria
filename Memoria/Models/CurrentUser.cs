using Memoria.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace Memoria.ClassData
{
    /// <summary>
    /// Contains methods related to retrieving and saving the current user's data.
    /// </summary>
    internal class CurrentUser
    {
        //---PROPERTIES---
        public static string username { get; set; }

        //---METHODS---
        public static string GetUserFilePath()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string dataFolderName = "Data";
            string relativeFilePath = username + "StoredAccountData.txt";

            string filePath1 = System.IO.Path.Combine(baseDirectory, dataFolderName);
            string filePath2 = System.IO.Path.Combine(filePath1, relativeFilePath);

            return filePath2;
        }
        public static string GetUserBackupFilePath()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string backupDataFolderName = "BackupData";
            string filePath = System.IO.Path.Combine(baseDirectory, backupDataFolderName);
            return filePath;
        }

        public static void BackupUserData()
        {
            string filePath = GetUserFilePath();
            string backupFilePath = GetUserBackupFilePath();

            string dateTime = DateTime.Now.ToString(@"MM\-dd\-yyyy_hh\-mm_tt");
            string relativeFilePathName = $"{username}_BackupData_{dateTime}.txt";

            string relativeFilePath = System.IO.Path.Combine(backupFilePath, relativeFilePathName);

            string[] lines = File.ReadAllLines(filePath);
            using (StreamWriter sw = new StreamWriter(relativeFilePath))
            {
                foreach (string line in lines)
                {
                    sw.WriteLine(line);
                }
            }
            Debug.WriteLine($"{username}'s data was successfully backed up");
        }

        public static bool SaveEditedAccounts(List<StoredAccount> accounts)
        {
            BackupUserData();
            string filePath = GetUserFilePath();

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                for (int i = 0; i < accounts.Count; i++)
                {
                    string accountData = ($"{accounts[i].encodedUsername},{accounts[i].encodedPassword},{accounts[i].encodedEmail},{accounts[i].service},{accounts[i].websiteURL},{accounts[i].phonenumber},{accounts[i].encodedNotes}");
                    sw.WriteLine(accountData);
                }
                sw.Close();
            }
            return true;
        }
    }
}
