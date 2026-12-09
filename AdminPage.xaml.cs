using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;

namespace CircusApp
{
    public partial class AdminPage : Page
    {
        public AdminPage() { InitializeComponent(); LoadData(); }

        private void LoadData()
        {
            try
            {
                using (var context = new CircusEntities())
                {
                    ToursGrid.ItemsSource = context.Расписание_Гастролей.Include(s => s.Представления).Include(s => s.Места_Гастролей).ToList();
                    UsersGrid.ItemsSource = context.Пользователи.Include(u => u.Роли_Пользователей).ToList();
                    ShowsGrid.ItemsSource = context.Представления.Include(s => s.Работники).Include(s => s.Работники1).Include(s => s.Работники2).ToList();
                    WorkersGrid.ItemsSource = context.Работники.ToList();

                    OrderShowCB.ItemsSource = context.Представления.ToList();
                    OrderShowCB.SelectedValuePath = "ID_Представления";
                    OrderShowCB.DisplayMemberPath = "Название";

                    var validOrders = context.Заказы.Where(o => o.Статус != "Отменён");
                    TotalOrdersTB.Text = validOrders.Count().ToString();
                    TotalRevenueTB.Text = (validOrders.Select(o => (decimal?)o.Сумма).Sum() ?? 0m).ToString("C");

                    var analytics = context.Билеты
                        .Where(b => b.Заказы.Статус != "Отменён")
                        .GroupBy(b => b.ID_Сеанса)
                        .Select(g => new {
                            ShowName = context.Расписание_Гастролей.Where(s => s.ID_Гастроли == g.Key).Select(s => s.Представления.Название).FirstOrDefault() ?? "Неизвестно",
                            TicketsCount = g.Sum(b => b.Количество),
                            Revenue = g.Sum(b => b.Цена * b.Количество)
                        }).OrderByDescending(x => x.Revenue).ToList();
                    AnalyticsGrid.ItemsSource = analytics;
                }
                ApplyOrderFilters();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки: " + ex.Message); }
        }

        private void FilterOrders_Changed(object sender, EventArgs e) { if (IsLoaded) ApplyOrderFilters(); }

        private void ResetFilterBtn_Click(object sender, RoutedEventArgs e)
        {
            SearchOrderTB.Text = "";
            OrderDateDP.SelectedDate = null;
            OrderShowCB.SelectedIndex = -1;
            ApplyOrderFilters();
        }

        private void ApplyOrderFilters()
        {
            using (var context = new CircusEntities())
            {
                var query = context.Заказы.AsQueryable();

                if (!string.IsNullOrWhiteSpace(SearchOrderTB.Text))
                {
                    string search = SearchOrderTB.Text.Trim().ToLower();
                    if (decimal.TryParse(search, out decimal searchSum))
                        query = query.Where(o => o.Сумма == searchSum || (o.ФИО_Клиента != null && o.ФИО_Клиента.ToLower().Contains(search)));
                    else
                        query = query.Where(o => o.ФИО_Клиента != null && o.ФИО_Клиента.ToLower().Contains(search));
                }

                if (OrderDateDP.SelectedDate != null)
                    query = query.Where(o => DbFunctions.TruncateTime(o.Дата_заказа) == OrderDateDP.SelectedDate.Value);

                if (OrderShowCB.SelectedValue != null && OrderShowCB.SelectedValue is int showId)
                    query = query.Where(o => o.Билеты.Any(b => b.Расписание_Гастролей.ID_Представления == showId));

                OrdersGrid.ItemsSource = query.OrderByDescending(o => o.Дата_заказа).ToList();
            }
        }

        private void ExportExcelBtn_Click(object sender, RoutedEventArgs e)
        {
            if (AnalyticsGrid.ItemsSource == null || AnalyticsGrid.Items.Count == 0) { MessageBox.Show("Нет данных!"); return; }
            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV файл (*.csv)|*.csv", FileName = "Отчет_" + DateTime.Now.ToString("dd_MM_yyyy") };
            if (sfd.ShowDialog() == true)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.GetEncoding(1251)))
                {
                    sw.WriteLine("Представление;Кол-во билетов;Выручка");
                    foreach (dynamic item in AnalyticsGrid.ItemsSource) sw.WriteLine($"{item.ShowName};{item.TicketsCount};{item.Revenue}");
                }
                MessageBox.Show("Сохранено!");
            }
        }

        private void AddTourBtn_Click(object sender, RoutedEventArgs e) { var win = new ScheduleEditWindow(); if (win.ShowDialog() == true) LoadData(); }
        private void EditTourBtn_Click(object sender, RoutedEventArgs e) { if (ToursGrid.SelectedItem == null) return; var win = new ScheduleEditWindow((Расписание_Гастролей)ToursGrid.SelectedItem); if (win.ShowDialog() == true) LoadData(); }

        private void DeleteTourBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ToursGrid.SelectedItem == null) return;
            if (MessageBox.Show("Удалить эту гастроль?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            try
            {
                using (var context = new CircusEntities())
                {
                    var db = context.Расписание_Гастролей.Find(((Расписание_Гастролей)ToursGrid.SelectedItem).ID_Гастроли);
                    if (db != null) { context.Расписание_Гастролей.Remove(db); context.SaveChanges(); }
                }
                LoadData();
            }
            catch (Exception) { MessageBox.Show("Невозможно удалить гастроль, так как на этот сеанс уже куплены билеты!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void AddUserBtn_Click(object sender, RoutedEventArgs e) { var win = new UserEditWindow(); if (win.ShowDialog() == true) LoadData(); }
        private void DeleteUserBtn_Click(object sender, RoutedEventArgs e)
        {
            if (UsersGrid.SelectedItem == null) return;
            var sel = (Пользователи)UsersGrid.SelectedItem;
            if (sel.ID_Пользователя == CurrentUser.ID_Пользователя) { MessageBox.Show("Нельзя себя!"); return; }
            try
            {
                using (var context = new CircusEntities()) { var db = context.Пользователи.Find(sel.ID_Пользователя); if (db != null) { context.Пользователи.Remove(db); context.SaveChanges(); } }
                LoadData();
            }
            catch (Exception) { MessageBox.Show("Нельзя удалить пользователя, есть связанные данные.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
        private void ToggleUserBtn_Click(object sender, RoutedEventArgs e) { if (UsersGrid.SelectedItem == null) return; using (var context = new CircusEntities()) { var db = context.Пользователи.Find(((Пользователи)UsersGrid.SelectedItem).ID_Пользователя); if (db != null) { db.Активен = !db.Активен; context.SaveChanges(); } } LoadData(); }

        private void AddShowBtn_Click(object sender, RoutedEventArgs e) { var win = new ShowEditWindow(); if (win.ShowDialog() == true) LoadData(); }
        private void EditShowBtn_Click(object sender, RoutedEventArgs e) { if (ShowsGrid.SelectedItem == null) return; var win = new ShowEditWindow((Представления)ShowsGrid.SelectedItem); if (win.ShowDialog() == true) LoadData(); }
        private void DeleteShowBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ShowsGrid.SelectedItem == null) return;
            if (MessageBox.Show("Удалить это представление?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            try
            {
                using (var context = new CircusEntities())
                {
                    var db = context.Представления.Find(((Представления)ShowsGrid.SelectedItem).ID_Представления);
                    if (db != null) { context.Представления.Remove(db); context.SaveChanges(); }
                }
                LoadData();
            }
            catch (Exception) { MessageBox.Show("Невозможно удалить, так как оно есть в расписании или на него проданы билеты!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void AddWorkerBtn_Click(object sender, RoutedEventArgs e) { var win = new WorkerEditWindow(); if (win.ShowDialog() == true) LoadData(); }
        private void EditWorkerBtn_Click(object sender, RoutedEventArgs e) { if (WorkersGrid.SelectedItem == null) return; var win = new WorkerEditWindow((Работники)WorkersGrid.SelectedItem); if (win.ShowDialog() == true) LoadData(); }
        private void DeleteWorkerBtn_Click(object sender, RoutedEventArgs e)
        {
            if (WorkersGrid.SelectedItem == null) return;
            try
            {
                using (var context = new CircusEntities())
                {
                    var db = context.Работники.Find(((Работники)WorkersGrid.SelectedItem).ID_Работника);
                    if (db != null) { context.Работники.Remove(db); context.SaveChanges(); }
                }
                LoadData();
            }
            catch (Exception) { MessageBox.Show("Невозможно удалить работника, он участвует в представлениях!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void CancelOrderBtn_Click(object sender, RoutedEventArgs e) { if (OrdersGrid.SelectedItem == null) return; using (var context = new CircusEntities()) { var db = context.Заказы.Find(((Заказы)OrdersGrid.SelectedItem).ID_Заказа); if (db != null) { db.Статус = "Отменён"; context.SaveChanges(); } } LoadData(); }

        private void Logout_Click(object sender, RoutedEventArgs e) { CurrentUser.Clear(); Manager.MainFrame.Navigate(new AuthPage()); }
    }
}