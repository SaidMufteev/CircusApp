using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CircusApp
{
    public partial class ManagerPage : Page
    {
        public ManagerPage() { InitializeComponent(); LoadData(); }

        private void LoadData()
        {
            try
            {
                using (var context = new CircusEntities())
                {
                    ToursGrid.ItemsSource = context.Расписание_Гастролей.Include(s => s.Представления).Include(s => s.Места_Гастролей).ToList();
                    ShowsGrid.ItemsSource = context.Представления.Include(s => s.Работники).Include(s => s.Работники1).Include(s => s.Работники2).ToList();
                    WorkersGrid.ItemsSource = context.Работники.ToList();

                    OrderShowCB.ItemsSource = context.Представления.ToList();
                    OrderShowCB.SelectedValuePath = "ID_Представления";
                    OrderShowCB.DisplayMemberPath = "Название";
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

        private void Logout_Click(object sender, RoutedEventArgs e) { CurrentUser.Clear(); Manager.MainFrame.Navigate(new AuthPage()); }
    }
}