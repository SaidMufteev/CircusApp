using System.Linq;
using System.Windows;
using System.Windows.Controls;
namespace CircusApp
{
    public partial class AuthPage : Page
    {
        public AuthPage() { InitializeComponent(); }
        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new CircusEntities())
            {
                var user = context.Пользователи.FirstOrDefault(u => u.Логин == LoginTB.Text && u.Пароль == PassPB.Password && u.Активен);
                if (user == null) { MessageBox.Show("Неверный логин или пароль"); return; }

                CurrentUser.ID_Пользователя = user.ID_Пользователя;
                CurrentUser.Логин = user.Логин;
                CurrentUser.ID_Роли = user.ID_Роли;
                CurrentUser.ID_Работника = user.ID_Работника;

                if (user.ID_Роли == 1) Manager.MainFrame.Navigate(new AdminPage());
                else if (user.ID_Роли == 2) Manager.MainFrame.Navigate(new ManagerPage());
                else if (user.ID_Роли == 3) Manager.MainFrame.Navigate(new CashierPage());
                else MessageBox.Show("Вход для этой роли запрещен.");
            }
        }
    }
}