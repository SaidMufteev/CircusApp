using System;
using System.Linq;
using System.Windows;
namespace CircusApp
{
    public partial class ScheduleEditWindow : Window
    {
        private int? _editId = null;
        public ScheduleEditWindow() { InitializeComponent(); Title = "Добавление"; LoadData(); }
        public ScheduleEditWindow(Расписание_Гастролей s)
        {
            InitializeComponent(); Title = "Редактирование"; _editId = s.ID_Гастроли; LoadData();
            ShowCB.SelectedValue = s.ID_Представления; PlaceCB.SelectedValue = s.ID_Места; StartDateDP.SelectedDate = s.Дата_начала; EndDateDP.SelectedDate = s.Дата_окончания;
        }
        private void LoadData()
        {
            using (var context = new CircusEntities())
            {
                ShowCB.ItemsSource = context.Представления.ToList(); ShowCB.SelectedValuePath = "ID_Представления";
                PlaceCB.ItemsSource = context.Места_Гастролей.ToList(); PlaceCB.SelectedValuePath = "ID_Места";
            }
        }
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ShowCB.SelectedValue == null || PlaceCB.SelectedValue == null || StartDateDP.SelectedDate == null || EndDateDP.SelectedDate == null) { MessageBox.Show("Заполните поля!"); return; }
            try
            {
                using (var context = new CircusEntities())
                {
                    Расписание_Гастролей s;
                    if (_editId == null) { s = new Расписание_Гастролей(); context.Расписание_Гастролей.Add(s); }
                    else { s = context.Расписание_Гастролей.Find(_editId); if (s == null) return; }
                    s.ID_Представления = (int)ShowCB.SelectedValue; s.ID_Места = (int)PlaceCB.SelectedValue;
                    s.Дата_начала = StartDateDP.SelectedDate.Value; s.Дата_окончания = EndDateDP.SelectedDate.Value;
                    context.SaveChanges();
                }
                DialogResult = true; Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void CancelBtn_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}