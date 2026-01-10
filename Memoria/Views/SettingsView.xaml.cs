using Memoria.ClassData;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for SettingsView.xaml
    /// </summary>
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();

            BackupDataFilePath_Textbox.Text = CurrentUser.GetUserBackupFilePath();
            MainDataFilePath_Textbox.Text = CurrentUser.GetUserFilePath();
        }

        private void BackupDataButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.BackupUserData();
            MessageBox.Show("Data has been successfully backed up. Don't worry, baby 😏");
        }
    }
}
