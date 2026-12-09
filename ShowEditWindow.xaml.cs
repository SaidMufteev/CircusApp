using System;
using System.Linq;
using System.Windows;
namespace CircusApp
{
    public partial class ShowEditWindow : Window
    {
        private int? _editId = null;
        public ShowEditWindow() { InitializeComponent(); Title = "Добавление"; LoadComboBoxes(); }
        public ShowEditWindow(Представления show)
        {
            InitializeComponent(); Title = "Редактирование"; _editId = show.ID_Представления; LoadComboBoxes();
            NameTB.Text = show.Название; PriceTB.Text = show.Цена.ToString(); AuthorTB.Text = show.Автор; GenreTB.Text = show.Жанр; TypeTB.Text = show.Тип;
            DirectorCB.SelectedValue = show.ID_Режиссера; ArtistCB.SelectedValue = show.ID_Художника; ConductorCB.SelectedValue = show.ID_Дирижера;
        }
        private void LoadComboBoxes()
        {
            using (var context = new CircusEntities())
            {
                // Фильтруем по должности (если в БД написано иначе, поменяй текст в кавычках)
                DirectorCB.ItemsSource = context.Работники.Where(w => w.Должность.Contains("Режиссер")).ToList();
                DirectorCB.SelectedValuePath = "ID_Работника";
                DirectorCB.DisplayMemberPath = "Фамилия";

                ArtistCB.ItemsSource = context.Работники.Where(w => w.Должность.Contains("Художник")).ToList();
                ArtistCB.SelectedValuePath = "ID_Работника";
                ArtistCB.DisplayMemberPath = "Фамилия";

                ConductorCB.ItemsSource = context.Работники.Where(w => w.Должность.Contains("Дирижер")).ToList();
                ConductorCB.SelectedValuePath = "ID_Работника";
                ConductorCB.DisplayMemberPath = "Фамилия";
            }
        }
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTB.Text) || !decimal.TryParse(PriceTB.Text, out decimal price)) { MessageBox.Show("Заполните название и цену!"); return; }

            if (DirectorCB.SelectedValue == null || ArtistCB.SelectedValue == null || ConductorCB.SelectedValue == null)
            { MessageBox.Show("Выберите режиссера, художника и дирижера!"); return; }

            try
            {
                using (var context = new CircusEntities())
                {
                    Представления show;
                    if (_editId == null) { show = new Представления(); context.Представления.Add(show); }
                    else { show = context.Представления.Find(_editId); if (show == null) return; }
                    show.Название = NameTB.Text.Trim(); show.Автор = AuthorTB.Text.Trim(); show.Жанр = GenreTB.Text.Trim(); show.Тип = TypeTB.Text.Trim(); show.Цена = price;
                    show.ID_Режиссера = (int)DirectorCB.SelectedValue; show.ID_Художника = (int)ArtistCB.SelectedValue; show.ID_Дирижера = (int)ConductorCB.SelectedValue;
                    context.SaveChanges();
                }
                DialogResult = true; Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void CancelBtn_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}