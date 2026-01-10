using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Memoria.Data
{
    internal class Account
    {
        // Properties
        private string _username { get; set; }
        private string _password { get; set; }

        // Constructor
        public Account(string username, string password)
        {
            _username = username;
            _password = password;
        }

        // Methods
        // Method to store account data
        public void StoreAccountData()
        {
            {
                string filepath = GetFilePath(2);
                string accountInfo = $"{_username},{EncodePassword(_password)}";

                bool fileExists = DoesFileExist();
                bool accountExists = DoesAccountExist(_username);

                lock (typeof(Account))
                {
                    using (StreamWriter writer = new StreamWriter(filepath, true))
                    {
                        if (!fileExists)
                        {
                            writer.WriteLine("\n");
                        }
                        if (accountExists)
                        {
                            MessageBox.Show("Error: An account with this username already exists.");
                        }
                        else
                        {
                            writer.WriteLine(accountInfo + Environment.NewLine);
                            CreateAccountDataFile(_username);
                            MessageBox.Show("Great! Your account has been created!");
                        }
                    }
                }
            }
        }
        // Method to create the data file path
        static string GetFilePath(int number)
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string userdataFilePath = @"UserData.txt";
            string folderName = "Data";
            // Data folder 
            string filepath1 = Path.Combine(baseDirectory, folderName);
            // Login Data 
            string filepath2 = Path.Combine(filepath1, userdataFilePath);

            Debug.WriteLine($"The userdata file path is: {filepath2}");

            switch (number)
            {
                case 1:
                    return filepath1;
                case 2:
                    return filepath2;
                default:
                    return filepath1;
            }
        }
        // Get Specific User's stored data file path
        public static string GetUserFilePath(string username)
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string dataFolderName = "Data";
            string relativeFilePath = username + "StoredAccountData.txt";

            string filePath1 = Path.Combine(baseDirectory, dataFolderName);
            string filePath2 = Path.Combine(filePath1, relativeFilePath);

            return filePath2;
        }
        // Method to check if username already exists
        static bool DoesAccountExist(string username)
        {
            lock (typeof(Account))
            {
                string filepath = GetFilePath(2);
                string[] allLines = new string[0];

                if (!File.Exists(filepath))
                {
                    return false;
                }
                else
                {
                    allLines = File.ReadAllLines(filepath);
                }

                for (int i = 0; i < allLines.Length; i++)
                {
                    string[] parts = allLines[i].Split(',');

                    if (parts.Length < 2) continue;

                    string storedUsername = parts[0];
                    string storedPassword = parts[1];

                    if (storedUsername == username)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        // Method to check if file exists
        static bool DoesFileExist()
        {
            string filepath = GetFilePath(2);
            if (!File.Exists(filepath))
            {
                return false;
            }
            else { return true; }
        }

        /// <summary>
        /// Method to create data file for respective account.
        /// This is where it will store the data for all of the user's accounts.
        /// Not to be confused with the login data for this program, which is stored in UserData.txt.
        /// </summary>
        static void CreateAccountDataFile(string username)
        {
            string filepath = GetFilePath(1);
            string filename = username + "StoredAccountData" + ".txt";
            string newFilePath = Path.Combine(filepath, filename);

            using (StreamWriter writer = new StreamWriter(newFilePath))
            {
                if (File.Exists(newFilePath))
                {
                    writer.WriteLine();
                }
            }
        }
        private string EncodePassword(string password)
        {
            string encodedPassword = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
            string encodedPassword2 = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(encodedPassword));
            return encodedPassword2;
        }
    }
}
