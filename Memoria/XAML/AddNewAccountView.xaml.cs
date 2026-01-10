using Memoria.ClassData;
using Memoria.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    /// Interaction logic for AddNewAccountView.xaml
    /// </summary>
    public partial class AddNewAccountView : UserControl
    {
        string storedDataFilePath;
        StoredAccount account = new StoredAccount();
        public AddNewAccountView()
        {
            InitializeComponent();
            this.DataContext = account;

            // Gets the user's stored data filepath
            if (DoesUserFileExist() == true)
                storedDataFilePath = CurrentUser.GetUserFilePath();
        }

        //---METHODS---
        // Method to verify that the user has stored data file. This file is created upon account creation.
        private static bool DoesUserFileExist()
        {
            string username = CurrentUser.username;
            if (File.Exists(Account.GetUserFilePath(username)))
            {
                return true;
            }
            else
            {
                MessageBox.Show("Error 351:\nCannot find users stored data file. Was it renamed or deleted?\nContact The Joshinator for support (zelle him $5 to get a faster response).\n\nJK. Please read \"Common Error Fixes\" file for a potential solution (you can still send $5 though).");
                Debug.WriteLine("Error 351: Cannot find users stored data file. Was it renamed or deleted?\n This file is created upon account creation");
                return false;
            }
        }
        // Method to check that the required textboxes are filled out.
        private bool AreRequiredFieldsMet()
        {
            if (!string.IsNullOrWhiteSpace(Username_Textbox.Text) && !string.IsNullOrWhiteSpace(Password_Textbox.Text) && !string.IsNullOrWhiteSpace(Service_Textbox.Text))
                return true;
            else
                return false;
        }
        //---BUTTON CLICKS---
        // Home Button
        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            Window window = Window.GetWindow(this);
            window.Content = new HomeView();
            window.Height = 450;
            window.Width = 800;
            window.ResizeMode = ResizeMode.CanResize;
        }
        // Save Button
        private void SaveButton_Click(Object sender, RoutedEventArgs e)
        {
            bool requiredFieldsMet = AreRequiredFieldsMet();
            if (requiredFieldsMet == true)
            {
                account.StoreAccount();
                MessageBox.Show($"Account ({account.username}) has been saved!");

                // Sends you back to the home screen.
                Window window = Window.GetWindow(this);
                window.Content = new HomeView();
                window.Height = 450;
                window.Width = 800;
                window.ResizeMode = ResizeMode.CanResize;

                // Backs up user data.
                CurrentUser.BackupUserData();
            }
            else
            {
                MessageBox.Show("Error: Please fill out required fields.");
            }
        }

    }
}
