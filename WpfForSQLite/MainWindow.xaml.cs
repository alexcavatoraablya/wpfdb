using Microsoft.Data.Sqlite;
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

namespace WpfForSQLite
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        UserManager userManager;
        public MainWindow()
        {
            userManager = new UserManager();
            InitializeComponent();
        }

        private void btnCreateTable_Click(object sender, RoutedEventArgs e)
        {
            //створюємо юзера
            var user = new MyUser
            {
                Email = "ww@ww.ww",
                FirstName = "Віктор",
                LastName = "Вікторович",
                Phone = "098 223 56 738",
                Password = "12345"
            };
            userManager.CreateUser(user);
            MessageBox.Show("Створили таблицю для користувачів");
        }
    }
}