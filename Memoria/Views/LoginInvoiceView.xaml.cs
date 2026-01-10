using Memoria.ClassData;
using Memoria.Data;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Memoria
{
    /// <summary>
    /// Interaction logic for LoginInvoiceView.xaml
    /// </summary>
    public partial class LoginInvoiceView : UserControl
    {
        static string storedUsername = string.Empty;
        static string storedPassword = string.Empty;
        public LoginInvoiceView()
        {
            InitializeComponent();

            //Textbox placeholder event handlers;
            usernameTextbox.GotFocus += RemoveUsernameText;
            passwordTextbox.GotFocus += RemovePasswordText;
            usernameTextbox.LostFocus += AddUsernameText;
            passwordTextbox.LostFocus += AddPasswordText;
        }

        //---BUTTON CLICKS---
        // Back button click
        private void BackButton_Click(object sender, EventArgs e)
        {
            Window window = Window.GetWindow(this);
            window.Content = new LoginView();
        }
        // ForgotPassword button click
        private void ForgotPasswordButton_Click(Object sender, EventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Why did you forget? Are you stupid?", "Forgot Password", MessageBoxButton.YesNo);
            switch (result)
            {
                case MessageBoxResult.Yes:
                    MessageBox.Show("I can tell.");
                    break;
                case MessageBoxResult.No:
                    MessageBox.Show("Yeaa... Whatever you say buddy...");
                    break;
            }
        }
        // Login button click
        private void LoginButton_Click(Object sender, EventArgs args)
        {
            string username = usernameTextbox.Text;
            string password = passwordTextbox.Text;
            bool accountExists = DoesAccountExist(username);

            switch (accountExists)
            {
                case true:
                    if (IsPasswordCorrect(password))
                    {
                        CurrentUser.username = username;
                        Debug.WriteLine($"The current user has been set to: {CurrentUser.username}");
                        MessageBox.Show($"Welcome back {storedUsername}! Thanks for logging in!");
                        Window window = Window.GetWindow(this);
                        window.Content = new HomeView();
                    }
                    else
                    {
                        MessageBox.Show("Error: Incorrect Password.");
                    }
                    break;
                case false:
                    MessageBox.Show("Error: Account not found.");
                    Debug.WriteLine("Error: Account not found.");
                    break;
            }
        }


        //---METHODS---

        // Method to check if an account with the username entered exists.
        static bool DoesAccountExist(string username)
        {
            string filePath = GetFilePath();
            string[] userData = new string[0];

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Error: No accounts exist within the system. Please try creating an account first!");
                Debug.WriteLine("Error: Filepath could not be found from within LoginInvoiceView.xaml.cs");
                return false;
            }
            else
            {
                userData = File.ReadAllLines(filePath);
                for (int i = 0; i < userData.Length; i++)
                {
                    string[] dataParts = userData[i].Split(',');
                    if (dataParts.Length < 2) { continue; }

                    if (dataParts[0] == username)
                    {
                        storedUsername = dataParts[0];
                        storedPassword = dataParts[1];
                        return true;
                    }
                }
                return false;
            }
        }

        // Method to check if password is correct.
        static bool IsPasswordCorrect(string password)
        {
            string encodedPassword = EncodePassword(password);
            if (encodedPassword == storedPassword) return true;
            else { return false; }
        }
        // Method to encode the entered password (before calling IsPasswordCorrect method.
        private static string EncodePassword(string password)
        {
            string encodedPassword = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
            string encodedPassword2 = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(encodedPassword));
            return encodedPassword2;
        }
        // Method to get the UserData filepath
        static string GetFilePath()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string fileName = @"Data\UserData.txt";
            string filepath = System.IO.Path.Combine(baseDirectory, fileName);

            return filepath;
        }

        // Placeholder textbox text events
        private void RemoveUsernameText(object sender, RoutedEventArgs e) 
        {
            if (string.IsNullOrWhiteSpace(usernameTextbox.Text) || usernameTextbox.Text.Equals("Username"))
                usernameTextbox.Text = string.Empty; 
        }
        private void RemovePasswordText(object sender, RoutedEventArgs e) 
        {
            if (string.IsNullOrWhiteSpace(passwordTextbox.Text) || passwordTextbox.Text.Equals("Password"))
                passwordTextbox.Text = string.Empty; 
        }
        private void AddUsernameText(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(usernameTextbox.Text))
                usernameTextbox.Text = "Username";
        }
        private void AddPasswordText(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(passwordTextbox.Text))
                passwordTextbox.Text = "Password";
        }
    }
}
