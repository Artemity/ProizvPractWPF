using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using практикаПроиз.DB;

namespace практикаПроиз
{
    /// <summary>
    /// Логика взаимодействия для AthleteDialog.xaml
    /// </summary>
    public partial class AthleteDialog : Window
    {
        public Athlete Athlete { get; private set; }

        public AthleteDialog()
        {
            InitializeComponent();
            Athlete = new Athlete();
            DataContext = Athlete;
        }

        public AthleteDialog(Athlete athlete)
        {
            InitializeComponent();
            Athlete = new Athlete
            {
                AthleteId = athlete.AthleteId,
                LastName = athlete.LastName,
                FirstName = athlete.FirstName,
                Patronymic = athlete.Patronymic,
                BirthYear = athlete.BirthYear,
                Team = athlete.Team,
                SportRank = athlete.SportRank
            };
            DataContext = Athlete;

            // Заполняем поля
            txtLastName.Text = athlete.LastName;
            txtFirstName.Text = athlete.FirstName;
            txtPatronymic.Text = athlete.Patronymic;
            txtBirthYear.Text = athlete.BirthYear?.ToString();
            txtTeam.Text = athlete.Team;

            // Устанавливаем разряд
            if (!string.IsNullOrEmpty(athlete.SportRank))
            {
                foreach (var item in cmbSportRank.Items)
                {
                    if (item is ComboBoxItem comboItem &&
                        comboItem.Content.ToString() == athlete.SportRank)
                    {
                        cmbSportRank.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите фамилию", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtLastName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFirstName.Focus();
                return;
            }

            // Парсим год рождения
            int birthYear;
            if (!string.IsNullOrWhiteSpace(txtBirthYear.Text))
            {
                if (!int.TryParse(txtBirthYear.Text, out birthYear) ||
                    birthYear < 1900 || birthYear > DateTime.Now.Year)
                {
                    MessageBox.Show("Введите корректный год рождения (1900-текущий год)",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBirthYear.Focus();
                    return;
                }
                Athlete.BirthYear = birthYear;
            }

            // Сохраняем данные
            Athlete.LastName = txtLastName.Text.Trim();
            Athlete.FirstName = txtFirstName.Text.Trim();
            Athlete.Patronymic = txtPatronymic.Text?.Trim();
            Athlete.Team = txtTeam.Text?.Trim();

            if (cmbSportRank.SelectedItem is ComboBoxItem selectedItem)
            {
                Athlete.SportRank = selectedItem.Content.ToString();
            }

            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
