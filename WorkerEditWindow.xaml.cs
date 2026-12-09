using System;
using System.Windows;
namespace CircusApp
{
    public partial class WorkerEditWindow : Window
    {
        private int? _editId = null;
        public WorkerEditWindow() { InitializeComponent(); Title = "Добавление"; }
        public WorkerEditWindow(Работники worker)
        {
            InitializeComponent(); Title = "Редактирование"; _editId = worker.ID_Работника;
            LastNameTB.Text = worker.Фамилия; FirstNameTB.Text = worker.Имя; MiddleNameTB.Text = worker.Отчество;
            BirthYearTB.Text = worker.Год_рождения.ToString(); HireYearTB.Text = worker.Год_поступления.ToString();
            ExperienceTB.Text = worker.Стаж?.ToString() ?? ""; PositionTB.Text = worker.Должность; GenderTB.Text = worker.Пол;
            PhoneTB.Text = worker.Телефон; CityTB.Text = worker.Город; AddressTB.Text = worker.Адрес;
        }
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameTB.Text) || string.IsNullOrWhiteSpace(FirstNameTB.Text)) { MessageBox.Show("Заполните ФИО!"); return; }
            if (!int.TryParse(BirthYearTB.Text, out int birth) || !int.TryParse(HireYearTB.Text, out int hire)) { MessageBox.Show("Года должны быть числами!"); return; }
            int.TryParse(ExperienceTB.Text, out int exp);
            try
            {
                using (var context = new CircusEntities())
                {
                    Работники w;
                    if (_editId == null) { w = new Работники(); context.Работники.Add(w); }
                    else { w = context.Работники.Find(_editId); if (w == null) return; }
                    w.Фамилия = LastNameTB.Text.Trim(); w.Имя = FirstNameTB.Text.Trim(); w.Отчество = MiddleNameTB.Text.Trim();
                    w.Год_рождения = birth; w.Год_поступления = hire; w.Стаж = exp; w.Должность = PositionTB.Text.Trim();
                    w.Пол = GenderTB.Text.Trim().ToUpper(); w.Телефон = PhoneTB.Text.Trim(); w.Город = CityTB.Text.Trim(); w.Адрес = AddressTB.Text.Trim();
                    context.SaveChanges();
                }
                DialogResult = true; Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void CancelBtn_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}