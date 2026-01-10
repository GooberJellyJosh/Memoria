using System.IO;
using System.Text;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainContent.Content = new LoginView();

            // Creates UserData folder
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string folderName = "Data";
            string folderPath = System.IO.Path.Combine(baseDirectory, folderName);
            Directory.CreateDirectory(folderPath);
            // Creates backup data folder
            string backupFolderName = "BackupData";
            string backupFolderPath = System.IO.Path.Combine(baseDirectory, backupFolderName);
            Directory.CreateDirectory(backupFolderPath);
        }
    }
}