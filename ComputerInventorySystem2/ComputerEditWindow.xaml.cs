using System.Windows;
using ComputerInventorySystem2.Models;

namespace ComputerInventorySystem2
{
    public partial class ComputerEditWindow : Window
    {
        public Computer Computer { get; private set; }

        public ComputerEditWindow()
        {
            InitializeComponent();
            Computer = new Computer();
        }

        public ComputerEditWindow(Computer computerToEdit)
        {
            InitializeComponent();
            Computer = computerToEdit;
            FillFormWithData();
        }

        private void FillFormWithData()
        {
            TxtInventoryNumber.Text = Computer.InventoryNumber;
            TxtModel.Text = Computer.Model;
            TxtProcessor.Text = Computer.Processor;
            TxtRAM.Text = Computer.RAM;
            TxtStorage.Text = Computer.Storage;
            CmbStatus.Text = Computer.Status;
            TxtDepartment.Text = Computer.Department;
            TxtLocation.Text = Computer.Location;
            TxtNotes.Text = Computer.Notes;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtInventoryNumber.Text))
            {
                MessageBox.Show("Введите инвентарный номер", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Computer.InventoryNumber = TxtInventoryNumber.Text.Trim();
            Computer.Model = TxtModel.Text.Trim();
            Computer.Processor = TxtProcessor.Text.Trim();
            Computer.RAM = TxtRAM.Text.Trim();
            Computer.Storage = TxtStorage.Text.Trim();
            Computer.Status = CmbStatus.Text;
            Computer.Department = TxtDepartment.Text.Trim();
            Computer.Location = TxtLocation.Text.Trim();
            Computer.Notes = TxtNotes.Text.Trim();

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}