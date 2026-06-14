using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VendingFranchisorApp.Models;
using VendingFranchisorApp.Services;

namespace VendingFranchisorApp
{
    public partial class AdminMachinesForm : Form
    {
        private ApiService _apiService;
        private List<VendingMachine> _allMachines;
        private List<VendingMachine> _filteredMachines;
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages;
        private bool _isLoading = false; // Флаг для предотвращения событий при загрузке

        public AdminMachinesForm()
        {
            InitializeComponent();
            _apiService = new ApiService();

            // Устанавливаем значения без вызова событий
            _isLoading = true;
            cmbPageSize.SelectedIndex = 0;
            _isLoading = false;
        }

        private async void AdminMachinesForm_Load(object sender, EventArgs e)
        {
            await LoadMachines();
        }

        private async System.Threading.Tasks.Task LoadMachines()
        {
            try
            {
                _allMachines = await _apiService.GetVendingMachinesAsync();

                if (_allMachines == null)
                {
                    _allMachines = new List<VendingMachine>();
                }

                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _allMachines = new List<VendingMachine>();
                ApplyFilter();
            }
        }

        private void ApplyFilter()
        {
            if (_allMachines == null)
            {
                _filteredMachines = new List<VendingMachine>();
                UpdatePagination();
                DisplayMachines();
                return;
            }

            string filterText = txtFilter.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filterText))
            {
                _filteredMachines = new List<VendingMachine>(_allMachines);
            }
            else
            {
                _filteredMachines = _allMachines
                    .Where(m => (m.Model != null && m.Model.ToLower().Contains(filterText)) ||
                                (m.Location != null && m.Location.ToLower().Contains(filterText)) ||
                                (m.SerialNumber != null && m.SerialNumber.ToLower().Contains(filterText)))
                    .ToList();
            }

            _currentPage = 1;
            UpdatePagination();
            DisplayMachines();
        }

        private void DisplayMachines()
        {
            dgvMachines.Rows.Clear();

            if (_filteredMachines == null || _filteredMachines.Count == 0)
            {
                lblTotalCount.Text = $"Всего: 0 из {_allMachines?.Count ?? 0}";
                return;
            }

            var machinesToShow = _filteredMachines
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            foreach (var m in machinesToShow)
            {
                int rowIndex = dgvMachines.Rows.Add(
                    m.MachineID,
                    m.Model ?? "",
                    m.Location ?? "",
                    m.SerialNumber ?? "",
                    m.StatusName ?? "",
                    m.FullIncome.ToString("N0"),
                    "✏️ Редактировать | 🗑️ Удалить | 📡 Отвязать модем"
                );

                // Подсветка нечетных строк
                if (rowIndex % 2 == 0)
                {
                    dgvMachines.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightGray;
                }
            }

            lblTotalCount.Text = $"Всего: {_filteredMachines.Count} из {_allMachines?.Count ?? 0}";
        }

        private void UpdatePagination()
        {
            if (_filteredMachines == null || _filteredMachines.Count == 0)
            {
                _totalPages = 1;
            }
            else
            {
                _totalPages = (int)Math.Ceiling((double)_filteredMachines.Count / _pageSize);
            }

            lblPageInfo.Text = $"Страница {_currentPage} из {_totalPages}";

            btnPrev.Enabled = _currentPage > 1;
            btnNext.Enabled = _currentPage < _totalPages;
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void cmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;

            if (int.TryParse(cmbPageSize.Text, out int newSize))
            {
                _pageSize = newSize;
                ApplyFilter();
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                DisplayMachines();
                UpdatePagination();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                DisplayMachines();
                UpdatePagination();
            }
        }

        private void dgvMachines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvMachines.Rows[e.RowIndex].Cells["colMachineID"].Value == null) return;

            int machineId = Convert.ToInt32(dgvMachines.Rows[e.RowIndex].Cells["colMachineID"].Value);
            var machine = _allMachines?.FirstOrDefault(m => m.MachineID == machineId);

            if (machine == null) return;

            // Колонка "Действия" (последняя)
            if (e.ColumnIndex == dgvMachines.Columns["colActions"].Index)
            {
                var dialogResult = MessageBox.Show(
                    $"Что сделать с автоматом {machine.Model} (ID: {machine.MachineID})?\n\nДа - Редактировать\nНет - Удалить\nОтмена - Отвязать модем",
                    "Выберите действие",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    EditMachine(machine);
                }
                else if (dialogResult == DialogResult.No)
                {
                    DeleteMachine(machine);
                }
                else if (dialogResult == DialogResult.Cancel)
                {
                    UnlinkModem(machine);
                }
            }
        }

        private void EditMachine(VendingMachine machine)
        {
            MessageBox.Show($"Редактирование ТА {machine.Model} (ID: {machine.MachineID})\n\nФункция в разработке",
                "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void DeleteMachine(VendingMachine machine)
        {
            var result = MessageBox.Show($"Удалить автомат {machine.Model} (ID: {machine.MachineID})?\nЭто действие необратимо.",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // TODO: DELETE запрос к API
                MessageBox.Show($"Автомат {machine.MachineID} удален (эмуляция)", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadMachines();
            }
        }

        private void UnlinkModem(VendingMachine machine)
        {
            var result = MessageBox.Show($"Отвязать модем от автомата {machine.Model} (ID: {machine.MachineID})?",
                "Подтверждение отвязки", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show($"Модем отвязан от ТА {machine.MachineID}\nПоле модема установлено в -1",
                    "Отвязка модема", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // TODO: обновить поле ModemID = -1 в БД
            }
        }
    }
}