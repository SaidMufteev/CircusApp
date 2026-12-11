using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace CircusApp
{
    public class CartTicket
    {
        public string Sector { get; set; }
        public int? Row { get; set; }
        public int? Seat { get; set; }
        public string VisitorName { get; set; }
        public string DisplayName { get; set; }
    }

    public partial class CashierPage : Page
    {
        private List<CartTicket> _cart = new List<CartTicket>();

        // ВНЕДРЯЕМ НАШ КЛАСС ЛОГИКИ
        private CircusLogic _logic = new CircusLogic();

        public CashierPage()
        {
            InitializeComponent();
            LoadSessions();
            LoadMyOrders();
        }

        private void LoadSessions()
        {
            using (var context = new CircusEntities())
                SessionCB.ItemsSource = context.Расписание_Гастролей.Include(s => s.Представления).ToList();
        }

        private void LoadMyOrders()
        {
            try
            {
                using (var context = new CircusEntities())
                {
                    var query = context.Заказы.AsQueryable();
                    if (StartDateDP.SelectedDate != null) query = query.Where(o => o.Дата_заказа >= StartDateDP.SelectedDate.Value);
                    if (EndDateDP.SelectedDate != null)
                    {
                        DateTime endDate = EndDateDP.SelectedDate.Value.AddDays(1);
                        query = query.Where(o => o.Дата_заказа < endDate);
                    }
                    MyOrdersGrid.ItemsSource = query.OrderByDescending(o => o.Дата_заказа).ToList();
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void FilterDate_Changed(object sender, SelectionChangedEventArgs e) { if (IsLoaded) LoadMyOrders(); }

        // ДОБАВЛЕНИЕ БИЛЕТА С ПРОВЕРКОЙ ЧЕРЕЗ CIRCUSLOGIC
        private void AddTicketBtn_Click(object sender, RoutedEventArgs e)
        {
            // 1. Проверка ряда (от 1 до 20)
            if (!_logic.IsValidRow(RowTB.Text, out int row))
            {
                MessageBox.Show($"Введите корректный ряд (от {CircusLogic.MinRow} до {CircusLogic.MaxRow})!");
                return;
            }

            // 2. Проверка места (от 1 до 50)
            if (!_logic.IsValidSeat(SeatTB.Text, out int seat))
            {
                MessageBox.Show($"Введите корректное место (от {CircusLogic.MinSeat} до {CircusLogic.MaxSeat})!");
                return;
            }

            // 3. Проверка на максимальное количество билетов (до 10)
            // ИСПРАВЛЕНИЕ: Переводим (_cart.Count + 1) в строку и используем out _
            if (!_logic.IsValidTicketCount((_cart.Count + 1).ToString(), out _))
            {
                MessageBox.Show($"В один заказ можно добавить не более {CircusLogic.MaxTickets} билетов!");
                return;
            }

            string sector = string.IsNullOrWhiteSpace(SectorTB.Text) ? null : SectorTB.Text.Trim();
            string visitorName = string.IsNullOrWhiteSpace(VisitorTB.Text) ? ClientNameTB.Text.Trim() : VisitorTB.Text.Trim();
            string displayName = string.IsNullOrWhiteSpace(VisitorTB.Text) ? "(Сам покупатель)" : visitorName;

            _cart.Add(new CartTicket { Sector = sector, Row = row, Seat = seat, VisitorName = visitorName, DisplayName = displayName });

            CartGrid.ItemsSource = null;
            CartGrid.ItemsSource = _cart;

            RowTB.Text = ""; SeatTB.Text = ""; VisitorTB.Text = "";
            UpdateTotalSum();
        }

        private void RemoveTicketBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CartGrid.SelectedItem is CartTicket selected)
            {
                _cart.Remove(selected);
                CartGrid.ItemsSource = null;
                CartGrid.ItemsSource = _cart;
                UpdateTotalSum();
            }
        }

        private void UpdateTotalSum()
        {
            if (SessionCB.SelectedItem is Расписание_Гастролей session)
            {
                // ИСПОЛЬЗУЕМ НАШ МЕТОД ДЛЯ РАСЧЕТА СУММЫ
                decimal total = _logic.CalculateTotalPrice(session.Представления.Цена, _cart.Count);
                TotalSumTB.Text = $"Итого: {total:C}";
            }
            else
            {
                TotalSumTB.Text = "Итого: 0 руб.";
            }
        }

        private void SaveOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ClientNameTB.Text) || SessionCB.SelectedItem == null)
            { MessageBox.Show("Заполните ФИО покупателя и выберите сеанс."); return; }

            if (_cart.Count == 0)
            { MessageBox.Show("Добавьте хотя бы один билет в заказ!"); return; }

            decimal totalSum = 0;

            try
            {
                using (var context = new CircusEntities())
                {
                    var session = (Расписание_Гастролей)SessionCB.SelectedItem;
                    decimal price = session.Представления.Цена;

                    // СЧИТАЕМ СУММУ ЧЕРЕЗ CIRCUSLOGIC
                    totalSum = _logic.CalculateTotalPrice(price, _cart.Count);

                    var order = new Заказы
                    {
                        ФИО_Клиента = ClientNameTB.Text.Trim(),
                        Дата_заказа = DateTime.Now,
                        Сумма = totalSum,
                        Статус = "Оплачен"
                    };
                    context.Заказы.Add(order);
                    context.SaveChanges();

                    foreach (var item in _cart)
                    {
                        var ticket = new Билеты
                        {
                            ID_Заказа = order.ID_Заказа,
                            ID_Сеанса = session.ID_Гастроли,
                            Количество = 1,
                            Цена = price,
                            Ряд = item.Row,
                            Место = item.Seat,
                            Сектор = item.Sector,
                            ФИО_Гостя = item.VisitorName
                        };
                        context.Билеты.Add(ticket);
                    }
                    context.SaveChanges();
                }

                MessageBox.Show($"Заказ оформлен! Сумма: {totalSum:C}");
                ClientNameTB.Text = ""; SectorTB.Text = ""; RowTB.Text = ""; SeatTB.Text = ""; VisitorTB.Text = "";
                _cart.Clear(); CartGrid.ItemsSource = null; UpdateTotalSum();
                LoadMyOrders();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void ExportPdfBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MyOrdersGrid.SelectedItem == null) { MessageBox.Show("Выберите заказ!"); return; }
            var selectedOrder = (Заказы)MyOrdersGrid.SelectedItem;

            using (var context = new CircusEntities())
            {
                var orderInfo = context.Заказы
                    .Include(o => o.Билеты.Select(b => b.Расписание_Гастролей.Представления))
                    .FirstOrDefault(o => o.ID_Заказа == selectedOrder.ID_Заказа);

                FlowDocument doc = new FlowDocument();
                doc.PagePadding = new Thickness(50);

                Paragraph title = new Paragraph(new Run("🎪 ЦИРК - БИЛЕТЫ")) { FontSize = 30, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center };
                doc.Blocks.Add(title);

                Paragraph info = new Paragraph();
                info.Inlines.Add(new Run($"Заказ №{orderInfo.ID_Заказа}\n") { FontWeight = FontWeights.Bold, FontSize = 16 });
                info.Inlines.Add(new Run($"Покупатель: {orderInfo.ФИО_Клиента}\n"));
                info.Inlines.Add(new Run($"Дата покупки: {orderInfo.Дата_заказа:dd.MM.yyyy HH:mm}\n\n"));
                doc.Blocks.Add(info);

                Table table = new Table();
                table.CellSpacing = 0;
                for (int i = 0; i < 6; i++) table.Columns.Add(new TableColumn());

                TableRowGroup group = new TableRowGroup();
                TableRow header = new TableRow() { Background = System.Windows.Media.Brushes.LightGray };
                header.Cells.Add(new TableCell(new Paragraph(new Run("Представление"))) { FontWeight = FontWeights.Bold });
                header.Cells.Add(new TableCell(new Paragraph(new Run("Дата"))) { FontWeight = FontWeights.Bold });
                header.Cells.Add(new TableCell(new Paragraph(new Run("Сектор"))) { FontWeight = FontWeights.Bold });
                header.Cells.Add(new TableCell(new Paragraph(new Run("Ряд"))) { FontWeight = FontWeights.Bold });
                header.Cells.Add(new TableCell(new Paragraph(new Run("Место"))) { FontWeight = FontWeights.Bold });
                header.Cells.Add(new TableCell(new Paragraph(new Run("Билет на имя"))) { FontWeight = FontWeights.Bold });
                group.Rows.Add(header);

                foreach (var ticket in orderInfo.Билеты)
                {
                    TableRow row = new TableRow();
                    row.Cells.Add(new TableCell(new Paragraph(new Run(ticket.Расписание_Гастролей.Представления.Название))));
                    row.Cells.Add(new TableCell(new Paragraph(new Run(ticket.Расписание_Гастролей.Дата_начала.ToString("dd.MM.yyyy")))));
                    row.Cells.Add(new TableCell(new Paragraph(new Run(ticket.Сектор ?? "-"))));
                    row.Cells.Add(new TableCell(new Paragraph(new Run(ticket.Ряд?.ToString() ?? "-"))));
                    row.Cells.Add(new TableCell(new Paragraph(new Run(ticket.Место?.ToString() ?? "-"))));
                    row.Cells.Add(new TableCell(new Paragraph(new Run(ticket.ФИО_Гостя ?? "-"))));
                    group.Rows.Add(row);
                }
                table.RowGroups.Add(group);
                doc.Blocks.Add(table);

                Paragraph total = new Paragraph(new Run($"\nИТОГО: {orderInfo.Сумма:C}")) { FontSize = 18, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Right };
                doc.Blocks.Add(total);

                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    IDocumentPaginatorSource idpSource = doc;
                    printDialog.PrintDocument(idpSource.DocumentPaginator, "Печать билета");
                }
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e) { CurrentUser.Clear(); Manager.MainFrame.Navigate(new AuthPage()); }
    }
}