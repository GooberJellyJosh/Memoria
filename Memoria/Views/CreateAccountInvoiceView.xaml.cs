using Memoria.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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
    /// Interaction logic for CreateAccountInvoiceView.xaml
    /// </summary>
    public partial class CreateAccountInvoiceView : UserControl
    {
        public CreateAccountInvoiceView()
        {
            InitializeComponent();

            //Placeholder text event handlers
            Username_Textbox.GotFocus += RemoveUsernameText;
            Username_Textbox.LostFocus += AddUsernameText;
            Password_TextBox.GotFocus += RemovePasswordText;
            Password_TextBox.LostFocus += AddPasswordText;
        }


        //---BUTTON CLICKS---
        private void CreateAccountButton_Click(object sender, RoutedEventArgs e)
        {
            // List of invalid inputs
            string[] invalidInputs = new string[] { "Username", "Password", null };
            // Checks for invalid inputs
            if (invalidInputs.Contains(Username_Textbox.Text))
            {
                MessageBox.Show("Error: Invalid username. Please try again.");
            }
            else if (invalidInputs.Contains(Password_TextBox.Text))
            {
                MessageBox.Show("Error: Invalid password. Please try again.");
            }

            // Creates account and binds data
            else if (Username_Textbox.Text != null && Password_TextBox != null)
            {
                string tempUsername = Username_Textbox.Text;
                string tempPassword = Password_TextBox.Text;
                MessageBoxResult result = MessageBox.Show($"You entered \"{tempUsername}\" for your username and" +
                    $" \"{tempPassword}\" for your password. \n Is that correct?", "Create Account", MessageBoxButton.YesNo);

                switch (result)
                {
                    case MessageBoxResult.Yes:
                        // Creates account here;
                        // Also, checks to see if account already exists.
                        Account account = new Account(tempUsername, tempPassword);
                        account.StoreAccountData();
                        Window window = Window.GetWindow(this);
                        window.Content = new LoginInvoiceView();
                        break;
                    case MessageBoxResult.No:
                        MessageBox.Show("Please try again.");
                        break;
                }
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            Window window = Window.GetWindow(this);
            window.Content = new LoginView();
        }


        // Placeholder text events
        private void RemoveUsernameText(object sender, RoutedEventArgs e) { if (Username_Textbox.Text == "Username") Username_Textbox.Text = null; }
        private void AddUsernameText(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Username_Textbox.Text) || string.IsNullOrWhiteSpace(Username_Textbox.Text))
                Username_Textbox.Text = "Username";
        }
        private void RemovePasswordText(object sender, RoutedEventArgs e) { Password_TextBox.Text = null; }
        private void AddPasswordText(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Password_TextBox.Text) || string.IsNullOrWhiteSpace(Password_TextBox.Text))
                Password_TextBox.Text = "Password";
        }
    }
}
