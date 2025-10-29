using System.Linq;
using System.Windows;
using ComputerInventorySystem2.Data;
using ComputerInventorySystem2.Models;

namespace ComputerInventorySystem2
{
    public partial class MainWindow : Window
    {
        private DatabaseHelper _dbHelper;

        public MainWindow()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            LoadComputers();
        }

        private void LoadComputers()
        {
            ComputersDataGrid.ItemsSource = _dbHelper.GetComputers();
            StatusText.Text = $"Загружено записей: {_dbHelper.GetComputers().Count}";
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ComputerEditWindow();
            if (dialog.ShowDialog() == true)
            {
                _dbHelper.AddComputer(dialog.Computer);
                LoadComputers();
                StatusText.Text = "Компьютер успешно добавлен";
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (ComputersDataGrid.SelectedItem is Computer selectedComputer)
            {
                var dialog = new ComputerEditWindow(selectedComputer);
                if (dialog.ShowDialog() == true)
                {
                    _dbHelper.UpdateComputer(dialog.Computer);
                    LoadComputers();
                    StatusText.Text = "Данные обновлены";
                }
            }
            else
            {
                MessageBox.Show("Выберите компьютер для редактирования", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (ComputersDataGrid.SelectedItem is Computer selectedComputer)
            {
                var result = MessageBox.Show($"Удалить компьютер {selectedComputer.InventoryNumber}?",
                                           "Подтверждение удаления",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _dbHelper.DeleteComputer(selectedComputer.Id);
                    LoadComputers();
                    StatusText.Text = "Компьютер удален";
                }
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadComputers();
            StatusText.Text = "Список обновлен";
        }
    }
}