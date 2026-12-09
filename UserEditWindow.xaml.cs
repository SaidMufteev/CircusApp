using System;
using System.Linq;
using System.Windows;
namespace CircusApp
{
    public partial class UserEditWindow : Window
    {
        private int? _editId = null;
        public UserEditWindow() { InitializeComponent(); Title = "Добавление"; LoadData(); }
        public UserEditWindow(Пользователи user)
        {
            InitializeComponent(); Title = "Редактирование"; _editId = user.ID_Пользователя; LoadData();
            LoginTB.Text = user.Логин; PasswordTB.Text = user.Пароль; ActiveCB.IsChecked = user.Активен;
            RoleCB.SelectedValue = user.ID_Роли; WorkerCB.SelectedValue = user.ID_Работника;
        }
        private void LoadData()
        {
            using (var context = new CircusEntities())
            {
                RoleCB.ItemsSource = context.Роли_Пользователей.ToList();
                RoleCB.SelectedValuePath = "ID_Роли";
                WorkerCB.ItemsSource = context.Работники.ToList();
                WorkerCB.SelectedValuePath = "ID_Работника";
            }
        }
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTB.Text) || string.IsNullOrWhiteSpace(PasswordTB.Text) || RoleCB.SelectedValue == null) { MessageBox.Show("Заполните поля!"); return; }
            try
            {
                using (var context = new CircusEntities())
                {
                    Пользователи u;
                    if (_editId == null) { u = new Пользователи(); context.Пользователи.Add(u); }
                    else { u = context.Пользователи.Find(_editId); if (u == null) return; }
                    u.Логин = LoginTB.Text.Trim(); u.Пароль = PasswordTB.Text.Trim(); u.ID_Роли = (int)RoleCB.SelectedValue; u.Активен = ActiveCB.IsChecked ?? false;
                    u.ID_Работника = WorkerCB.SelectedValue as int?;
                    context.SaveChanges();
                }
                DialogResult = true; Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void CancelBtn_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}