using Memoria.ClassData;
using Memoria.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace Memoria
{
    /// <summary>
    /// Interaction logic for HomeView.xaml
    /// </summary>
    public partial class HomeView : UserControl
    {
        public List<StoredAccount> retrievedAccounts = new List<StoredAccount>();
        public List<StoredAccount> filteredAccounts = new List<StoredAccount>();
        public HomeView()
        {
            InitializeComponent();
            ResetEverythingBackToNormal();
            CurrentUser.BackupUserData();

            // SearchTextbox Event Handlers
            Search_Textbox.GotFocus += RemoveText;
            Search_Textbox.LostFocus += AddText;

            Search_Textbox.TextChanged += SearchForAccounts;
        }

        //---BUTTON CLICKS---

        // AddNewAccount Button
        private void AddAccountButton_Click(object sender, RoutedEventArgs e)
        {
            Window window = Window.GetWindow(this);
            window.Content = new AddNewAccountView();
            window.Height = 500;
            window.Width = 450;
            window.ResizeMode = ResizeMode.NoResize;
            window.WindowState = WindowState.Normal;
        }
        // Toggle View Password Button
        private static bool passwordVisible = false;
        private void TogglePasswordButton_Click(Object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(selectedAccount.username))
            {
                switch (passwordVisible)
                {
                    // Makes password visible.
                    case false:
                        Password_Textbox.Text = StoredAccount.Decode(selectedAccount.encodedPassword);
                        Password_Textbox.Effect = null;
                        passwordVisible = true;
                        break;
                    case true:
                    // Blurs password.
                        BlurEffect blur = new BlurEffect { Radius = 10 };
                        Password_Textbox.Effect = blur;
                        Password_Textbox.Text = selectedAccount.encodedPassword;
                        passwordVisible = false;
                        break;
                }
            }
        }
        // Logout Button
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.BackupUserData();

            Window window = Window.GetWindow(this);
            window.Content = new LoginView();

            CurrentUser.username = string.Empty;
            Debug.WriteLine($"The current user has been set to: {CurrentUser.username}");
        }
        // Refresh Button
        private void RefreshButton_Click( object sender, RoutedEventArgs e )
        {
            ResetEverythingBackToNormal();
        }
        // View Button
        public StoredAccount selectedAccount = new StoredAccount();
        int selectedAccountIndex = new int();
        private void ViewButton_Click (Object sender, RoutedEventArgs e)
        {
            var selection = Accounts_Listbox.SelectedItem as StoredAccount;
            selectedAccount = selection;
            selectedAccountIndex = Accounts_Listbox.SelectedIndex;

            if (selectedAccount != null)
            {
                Username_Textbox.Text = selectedAccount.username;
                Password_Textbox.Text = selectedAccount.encodedPassword;
                Email_Textbox.Text = selectedAccount.email;
                Service_Textbox.Text = selectedAccount.service;
                WebsiteURL_Textbox.Text = selectedAccount.websiteURL;
                PhoneNumber_Textbox.Text = selectedAccount.phonenumber;
                Notes_Textbox.Text = selectedAccount.notes;
            }

            BlurEffect blur = new BlurEffect { Radius = 10 };
            Password_Textbox.Effect = blur;
            passwordVisible = false;
        }

        // Toggle Edit Mode Button
        static bool EditModeActive = false;
        private void ToggleEditModeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(string.IsNullOrWhiteSpace(selectedAccount.username) && string.IsNullOrWhiteSpace(selectedAccount.encodedPassword) && string.IsNullOrWhiteSpace(selectedAccount.email)))
            {
                switch (EditModeActive)
                {
                    // Turns Edit Mode on.
                    case false:
                        EditModeActive = true;
                        Accounts_Listbox.IsEnabled = false;
                        Search_Textbox.IsEnabled = false;
                        DeleteButton.Visibility = Visibility.Visible;

                        Password_Textbox.Text = StoredAccount.Decode(selectedAccount.encodedPassword);
                        Password_Textbox.Effect = null;
                        passwordVisible = true;
                        TogglePasswordButton.IsEnabled = false;

                        break;
                    // Turns Edit Mode off.
                    case true:
                        EditModeActive = false;
                        Accounts_Listbox.IsEnabled = true;
                        Search_Textbox.IsEnabled = true;
                        DeleteButton.Visibility = Visibility.Hidden;

                        BlurEffect blur = new BlurEffect { Radius = 10 };
                        Password_Textbox.Effect = blur;
                        Password_Textbox.Text = selectedAccount.encodedPassword;
                        passwordVisible = false;
                        TogglePasswordButton.IsEnabled = true;

                        break;
                }
            }
            else
            {
                MessageBox.Show("Please select an account before using Edit Mode.");
            }
        }
        // Save Edit Button
        private void SaveEditButton_Click(object sender, RoutedEventArgs e)
        {
            if (EditModeActive)
            {
                MessageBoxResult result = MessageBox.Show("Are you sure you want to save these changes?", "Save Edits", MessageBoxButton.YesNo);
                switch (result)
                {
                    case MessageBoxResult.Yes:
                        List<StoredAccount> accounts = new List<StoredAccount>();
                        RetrieveAllAccounts(accounts);

                        StoredAccount updatedInfo = new StoredAccount();
                        updatedInfo.encodedUsername = StoredAccount.Encode(Username_Textbox.Text);
                        updatedInfo.encodedPassword = StoredAccount.Encode(Password_Textbox.Text);
                        updatedInfo.encodedEmail = StoredAccount.Encode(Email_Textbox.Text);
                        updatedInfo.service = Service_Textbox.Text;
                        updatedInfo.websiteURL = WebsiteURL_Textbox.Text;
                        updatedInfo.phonenumber = PhoneNumber_Textbox.Text;
                        updatedInfo.encodedNotes = StoredAccount.Encode(Notes_Textbox.Text);
                        accounts[selectedAccountIndex] = updatedInfo;

                        Debug.WriteLine("Info updated to: " + updatedInfo.notes + updatedInfo.encodedNotes);

                        bool accountsSaved = CurrentUser.SaveEditedAccounts(accounts);
                        if (accountsSaved)
                        {
                            MessageBox.Show("Account Successfully Updated.");
                            ResetEverythingBackToNormal();
                        }
                        else { MessageBox.Show("Error 293: System interrupted. Please consult \"Potential Error Fixes\" file, as data loss may have occurred."); }
                        break;
                    case MessageBoxResult.No:
                        MessageBox.Show("No? NO?? NOOOO???? Thanks for wasting my time, loser.\n\n- Computer");
                        break;
                }
            }
            else { MessageBox.Show("Please enable Edit Mode before making changes."); }

        }
        // Settings Button
        private void SettingsButton_Click(object sender, EventArgs e)
        {
            Window settingsWindow = new Window();
            settingsWindow.Width = 350;
            settingsWindow.Height = 300;
            settingsWindow.ResizeMode = ResizeMode.NoResize;
            settingsWindow.Content = new SettingsView();
            settingsWindow.Show();
        }
        // Delete Button
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            MessageBoxResult result = MessageBox.Show($"Are you sure you want to delete \"{selectedAccount.username}\"?", "Delete Account", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                MessageBoxResult result2 = MessageBox.Show("This account will be deleted. You are okay with that?", $"\"{selectedAccount.username}\" will be deleted. Are you sure?", MessageBoxButton.OKCancel);
                if (result2 == MessageBoxResult.OK)
                {
                    List<StoredAccount> allAccounts = new List<StoredAccount>();
                    RetrieveAllAccounts(allAccounts);
                    int index = selectedAccountIndex;

                    allAccounts.RemoveAt(index);
                    if (CurrentUser.SaveEditedAccounts(allAccounts))
                    {
                        MessageBox.Show("Understood. All of your data has been deleted forever.", "Good Luck");
                        MessageBox.Show($"Jk. But seriously, deleting {selectedAccount.username} was pretty fucked up man.");
                    }

                    ResetEverythingBackToNormal();
                }
            }
            else { MessageBox.Show("Coward."); }
        }
        // Copy Password Button
        private void CopyPasswordButton_Click( object sender, EventArgs e)
        {
            System.Windows.Clipboard.SetText(StoredAccount.Decode(selectedAccount.encodedPassword));
        }
        //---METHODS---

        // Retrieves all stored accounts.
        private void RetrieveAllAccounts(List<StoredAccount> list)
        {
            if (File.Exists(CurrentUser.GetUserFilePath()))
            {
                string[] lines = File.ReadAllLines(CurrentUser.GetUserFilePath());
                if (lines.Length > 1)
                {
                    foreach (string line in lines)
                    {
                        StoredAccount account = new StoredAccount();
                        string[] lineParts = line.Split(',');
                        if (lineParts.Length > 1)
                        {
                            account.encodedUsername = lineParts[0];
                            account.encodedPassword = lineParts[1];
                            account.encodedEmail = lineParts[2];
                            account.encodedNotes = lineParts[6];

                            account.username = StoredAccount.Decode(lineParts[0]);
                            account.email = StoredAccount.Decode(lineParts[2]);
                            account.service = lineParts[3];
                            account.websiteURL = lineParts[4];
                            account.phonenumber = lineParts[5];
                            account.notes = StoredAccount.Decode(lineParts[6]);


                            list.Add(account);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Error 351:\nUser's stored data could not be found.\nWas the file moved or deleted?\nPlease contact yo mama for support.\n\nJK. Please read \"Common Error Fixes\" file for a potential solution.");
                Debug.WriteLine("Error 351: User's stored data could not be found. Was the file moved or deleted? This file is created upon account creation, and is stored in the data folder.");
            }
        }
        // Searches for accounts containing the SearchTextBoxes text. Add them to the 'filteredAccounts' list.
        private void SearchForAccounts(object sender, RoutedEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(Search_Textbox.Text) && Search_Textbox.Text != "Search for Account")
            {
                filteredAccounts.Clear();
                Accounts_Listbox.ItemsSource = filteredAccounts;
                foreach (StoredAccount account in retrievedAccounts)
                {
                    string accountData = $"{account.username} {account.email} {account.service} {account.websiteURL} {account.phonenumber} {account.notes}";
                    if (accountData.Contains(Search_Textbox.Text, System.StringComparison.CurrentCultureIgnoreCase))
                        filteredAccounts.Add(account);
                }
            }
            else if (string.IsNullOrWhiteSpace(Search_Textbox.Text))
               Accounts_Listbox.ItemsSource = retrievedAccounts;

            Accounts_Listbox.Items.Refresh();
        }
        // Resets everything back to normal after editing.
        private void ResetEverythingBackToNormal()
        {
            // Sets everything back to normal.
            retrievedAccounts.Clear();
            RetrieveAllAccounts(retrievedAccounts);
            Accounts_Listbox.ItemsSource = retrievedAccounts;
            Accounts_Listbox.Items.Refresh();
            // Sets everything back to normal.
            EditModeActive = false;
            Accounts_Listbox.IsEnabled = true;
            Search_Textbox.IsEnabled = true;
            DeleteButton.Visibility = Visibility.Hidden;
            Search_Textbox.Text = "Search for Account";
            Accounts_Listbox.ItemsSource = retrievedAccounts;
            // Sets everything back to normal.
            BlurEffect blur = new BlurEffect { Radius = 10 };
            Password_Textbox.Effect = blur;
            Password_Textbox.Text = selectedAccount.encodedPassword;
            passwordVisible = false;
            TogglePasswordButton.IsEnabled = true;
            // Sets everything back to normal.
            selectedAccount = new StoredAccount();
            Username_Textbox.Clear();
            Password_Textbox.Clear();
            Email_Textbox.Clear();
            Service_Textbox.Clear();
            WebsiteURL_Textbox.Clear();
            PhoneNumber_Textbox.Clear();
            Notes_Textbox.Clear();
        }
        // SearchTextbox Events
        public void RemoveText(object sender, RoutedEventArgs e)
        {
            if (Search_Textbox.Text == "Search for Account")
            {
                Search_Textbox.Text = string.Empty;
            }
        }
        public void AddText(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Search_Textbox.Text))
            {
                Search_Textbox.Text = "Search for Account";
            }
        }
    }
}

