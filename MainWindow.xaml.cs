using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Collections;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using практикаПроиз.DB;

namespace практикаПроиз
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private SportDbContext _ctx;
        private List<Athlete> _allAthletes;
        private List<Athlete> _filtered;

        public MainWindow()
        {
            InitializeComponent();
            _ctx = new SportDbContext();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _allAthletes = _ctx.Athletes.ToList();
                _filtered = _allAthletes;
                dgAthletes.ItemsSource = _filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Поиск
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = txtSearch.Text.ToLower().Trim();
            _filtered = string.IsNullOrEmpty(searchText)
                ? _allAthletes
                : _allAthletes.Where(a => a.LastName != null &&
                                         a.LastName.ToLower().Contains(searchText)).ToList();
            dgAthletes.ItemsSource = _filtered;
        }

        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            _filtered = _allAthletes;
            dgAthletes.ItemsSource = _filtered;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        // Добавить
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AthleteDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _ctx.Athletes.Add(dialog.Athlete);
                    _ctx.SaveChanges();
                    LoadData();
                    MessageBox.Show("Спортсмен успешно добавлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Редактировать
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgAthletes.SelectedItem is not Athlete selected)
            {
                MessageBox.Show("Выберите спортсмена для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new AthleteDialog(selected);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var entity = _ctx.Athletes.Find(selected.AthleteId);
                    if (entity != null)
                    {
                        entity.LastName = dialog.Athlete.LastName;
                        entity.FirstName = dialog.Athlete.FirstName;
                        entity.Patronymic = dialog.Athlete.Patronymic;
                        entity.BirthYear = dialog.Athlete.BirthYear;
                        entity.Team = dialog.Athlete.Team;
                        entity.SportRank = dialog.Athlete.SportRank;

                        _ctx.SaveChanges();
                        LoadData();
                        MessageBox.Show("Данные успешно обновлены!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Удалить
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgAthletes.SelectedItem is not Athlete selected)
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить спортсмена {selected.LastName} {selected.FirstName}?\n" +
                "Будут удалены все связанные результаты и участия в соревнованиях.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                // Удаляем связанные записи
                var results = _ctx.Results.Where(r => r.AthleteId == selected.AthleteId);
                _ctx.Results.RemoveRange(results);

                var athleteSports = _ctx.AthleteSports.Where(asp => asp.AthleteId == selected.AthleteId);
                _ctx.AthleteSports.RemoveRange(athleteSports);

                _ctx.Athletes.Remove(selected);
                _ctx.SaveChanges();

                LoadData();
                MessageBox.Show("Запись успешно удалена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Запрос 1: Чемпионат Киева 2000 (шахматы) - только Киев
        private void btnQuery1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Показываем результаты только для Киева
                var query = from r in _ctx.Results
                            join a in _ctx.Athletes on r.AthleteId equals a.AthleteId
                            join c in _ctx.Competitions on r.CompetitionId equals c.CompetitionId
                            join s in _ctx.Sports on c.SportId equals s.SportId
                            where s.SportName != null &&
                                  s.SportName.ToLower().Contains("шахмат") &&
                                  c.CompetitionDate.HasValue &&
                                  c.CompetitionDate.Value.Year == 2000 &&
                                  c.Location != null &&
                                  c.Location.ToLower().Contains("киев")
                            orderby r.Place
                            select new
                            {
                                Место = r.Place,
                                Спортсмен = (a.LastName ?? "") + " " + (a.FirstName ?? "") + " " + (a.Patronymic ?? ""),
                                Команда = a.Team ?? "—",
                                Разряд = a.SportRank ?? "—",
                                Результат = r.Result1,
                                Соревнование = c.CompetitionName ?? "—",
                                Город = c.Location ?? "—",
                                Дата = c.CompetitionDate.HasValue ? c.CompetitionDate.Value.ToShortDateString() : "—"
                            };

                var results = query.ToList();

                if (results.Count == 0)
                {
                    // Показываем информацию о том, что есть в БД по шахматам в Киеве за 2000 год
                    var sports = _ctx.Sports.Where(s => s.SportName != null && s.SportName.ToLower().Contains("шахмат")).ToList();
                    var competitions = _ctx.Competitions
                        .Where(c => c.CompetitionDate.HasValue &&
                                   c.CompetitionDate.Value.Year == 2000 &&
                                   c.Location != null &&
                                   c.Location.ToLower().Contains("киев"))
                        .ToList();

                    string message = "По запросу ничего не найдено.\n\n";
                    message += $"Найдено видов спорта 'шахматы': {sports.Count}\n";
                    message += $"Найдено соревнований в Киеве за 2000 год: {competitions.Count}\n\n";

                    if (sports.Count > 0)
                    {
                        message += "Виды спорта 'шахматы' в БД:\n";
                        foreach (var s in sports)
                        {
                            message += $"  - {s.SportName}\n";
                        }
                    }

                    if (competitions.Count > 0)
                    {
                        message += "\nСоревнования в Киеве за 2000 год:\n";
                        foreach (var c in competitions.Take(5))
                        {
                            message += $"  - {c.CompetitionName} ({c.CompetitionDate.Value.Year})\n";
                        }
                    }
                    else
                    {
                        // Если нет соревнований в Киеве, показываем все соревнования за 2000 год
                        var allCompetitions2000 = _ctx.Competitions
                            .Where(c => c.CompetitionDate.HasValue && c.CompetitionDate.Value.Year == 2000)
                            .ToList();

                        if (allCompetitions2000.Count > 0)
                        {
                            message += "\nВсе соревнования 2000 года (для справки):\n";
                            foreach (var c in allCompetitions2000.Take(5))
                            {
                                message += $"  - {c.CompetitionName}, {c.Location}\n";
                            }
                        }
                    }

                    MessageBox.Show(message, "Нет данных", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    ShowQueryResult(results, "Шахматы в Киеве 2000 год");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Запрос 2: Спортсмены в >3 видах спорта
        // Запрос 2: Упрощенная версия
        private void btnQuery2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Получаем всех спортсменов с количеством видов спорта
                var query = _ctx.Athletes
                    .Select(a => new
                    {
                        Спортсмен = a.LastName + " " + a.FirstName + " " + a.Patronymic,
                        a.Team,
                        КоличествоВидов = _ctx.AthleteSports.Count(asp => asp.AthleteId == a.AthleteId),
                        ВидыСпорта = string.Join(", ",
                            _ctx.AthleteSports
                                .Where(asp => asp.AthleteId == a.AthleteId)
                                .Select(asp => asp.Sport.SportName)
                                .Distinct()
                                .ToList())
                    })
                    .Where(x => x.КоличествоВидов > 3)
                    .ToList();

                if (query.Count == 0)
                {
                    // Показываем всех спортсменов для анализа
                    var allAthletes = _ctx.Athletes
                        .Select(a => new
                        {
                            Спортсмен = a.LastName + " " + a.FirstName,
                            КоличествоВидов = _ctx.AthleteSports.Count(asp => asp.AthleteId == a.AthleteId)
                        })
                        .OrderByDescending(x => x.КоличествоВидов)
                        .Take(10)
                        .ToList();

                    string message = "Спортсменов с >3 видами спорта не найдено.\n\n";
                    message += "Топ-10 спортсменов по количеству видов спорта:\n";
                    foreach (var a in allAthletes)
                    {
                        message += $"  - {a.Спортсмен}: {a.КоличествоВидов} видов\n";
                    }

                    MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    ShowQueryResult(query, "Спортсмены в >3 видах спорта");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Запрос 3: Превысившие мировые рекорды
        private void btnQuery3_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var query = from r in _ctx.Results
                            join a in _ctx.Athletes on r.AthleteId equals a.AthleteId
                            join c in _ctx.Competitions on r.CompetitionId equals c.CompetitionId
                            join s in _ctx.Sports on c.SportId equals s.SportId
                            where s.WorldRecord.HasValue && r.Result1.HasValue
                            let isBetter = s.UnitOfMeasure == "секунды"
                                ? r.Result1.Value < s.WorldRecord.Value
                                : r.Result1.Value > s.WorldRecord.Value
                            where isBetter
                            select new
                            {
                                Спортсмен = (a.LastName ?? "") + " " + (a.FirstName ?? ""),
                                Вид_спорта = s.SportName,
                                Результат = r.Result1,
                                Мировой_рекорд = s.WorldRecord.Value,
                                Ед_измерения = s.UnitOfMeasure,
                                Дата = c.CompetitionDate,
                                Соревнование = c.CompetitionName
                            };

                ShowQueryResult(query.ToList(), "Превышение мировых рекордов");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}", "Ошибка");
            }
        }

        // Запрос 4: Лучший результат Караваева в беге
        private void btnQuery4_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var query = from a in _ctx.Athletes
                            join r in _ctx.Results on a.AthleteId equals r.AthleteId
                            join c in _ctx.Competitions on r.CompetitionId equals c.CompetitionId
                            join s in _ctx.Sports on c.SportId equals s.SportId
                            where a.LastName == "Караваев" &&
                                  s.SportName != null &&
                                  s.SportName.Contains("бег") &&
                                  r.Result1.HasValue
                            orderby s.UnitOfMeasure == "секунды" ? r.Result1 : -r.Result1
                            select new
                            {
                                Спортсмен = (a.LastName ?? "") + " " + (a.FirstName ?? ""),
                                Вид_спорта = s.SportName,
                                Результат = r.Result1,
                                Ед_измерения = s.UnitOfMeasure,
                                Соревнование = c.CompetitionName,
                                Дата = c.CompetitionDate,
                                Место = r.Place
                            };

                var result = query.FirstOrDefault();
                if (result != null)
                {
                    ShowQueryResult(new[] { result }, "Лучший результат Караваева в беге");
                }
                else
                {
                    MessageBox.Show("Данные не найдены", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}", "Ошибка");
            }
        }

        // Вспомогательный метод отображения результатов
        private void ShowQueryResult(object data, string title)
        {
            try
            {
                if (data is IEnumerable enumerable)
                {
                    dgQueryResults.ItemsSource = enumerable;
                    dgQueryResults.Visibility = Visibility.Visible;

                    // Подсчет количества элементов
                    int count = 0;
                    var enumerator = enumerable.GetEnumerator();
                    while (enumerator.MoveNext())
                    {
                        count++;
                    }

                    MessageBox.Show($"Найдено записей: {count}", title,
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Нет данных для отображения", title,
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отображения результатов: {ex.Message}", "Ошибка");
            }
        }
    }
}