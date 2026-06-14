using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VendingFranchisorApp.Models;
using VendingFranchisorApp.Services;

namespace VendingFranchisorApp
{
    public partial class MonitorMachinesForm : Form
    {
        private ApiService _apiService;
        private List<VendingMachine> _allMachines;
        private List<VendingMachine> _filteredMachines;
        private Random _random = new Random();

        public MonitorMachinesForm()
        {
            InitializeComponent();
            _apiService = new ApiService();
        }

        private async void MonitorMachinesForm_Load(object sender, EventArgs e)
        {
            // Заполняем фильтры
            cmbMainStatus.Items.AddRange(new string[] { "Все", "Работает", "Вышел из строя", "В ремонте/на обслуживании" });
            cmbMainStatus.SelectedIndex = 0;

            cmbConnectionType.Items.AddRange(new string[] { "Все", "4G", "WiFi", "Ethernet" });
            cmbConnectionType.SelectedIndex = 0;

            cmbAdditionalStatus.Items.AddRange(new string[] { "Все", "Низкий запас товара", "Требуется обслуживание", "Ошибка связи" });
            cmbAdditionalStatus.SelectedIndex = 0;

            await LoadMachines();
        }

        private async System.Threading.Tasks.Task LoadMachines()
        {
            try
            {
                _allMachines = await _apiService.GetVendingMachinesAsync();
                if (_allMachines == null) _allMachines = new List<VendingMachine>();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _allMachines = new List<VendingMachine>();
                ApplyFilters();
            }
        }

        private void ApplyFilters()
        {
            if (_allMachines == null) return;

            _filteredMachines = new List<VendingMachine>(_allMachines);

            // Фильтр по основному статусу
            string mainStatus = cmbMainStatus.SelectedItem?.ToString();
            if (mainStatus != "Все")
            {
                _filteredMachines = _filteredMachines.Where(m => m.StatusName == mainStatus).ToList();
            }

            // Фильтр по типу подключения (эмуляция)
            string connectionType = cmbConnectionType.SelectedItem?.ToString();
            if (connectionType != "Все")
            {
                // Эмулируем: четные ID - 4G, нечетные - WiFi
                _filteredMachines = _filteredMachines.Where(m =>
                    (connectionType == "4G" && m.MachineID % 2 == 0) ||
                    (connectionType == "WiFi" && m.MachineID % 2 != 0) ||
                    (connectionType == "Ethernet" && m.MachineID > 8)).ToList();
            }

            // Фильтр по дополнительному статусу (эмуляция)
            string additionalStatus = cmbAdditionalStatus.SelectedItem?.ToString();
            if (additionalStatus != "Все")
            {
                // Эмулируем дополнительные статусы
                _filteredMachines = _filteredMachines.Where(m =>
                    (additionalStatus == "Низкий запас товара" && m.MachineID % 3 == 0) ||
                    (additionalStatus == "Требуется обслуживание" && m.MachineID % 4 == 0) ||
                    (additionalStatus == "Ошибка связи" && m.MachineID % 5 == 0)).ToList();
            }

            DisplayMachines();
            UpdateSummary();
        }

        private void DisplayMachines()
        {
            dgvMonitor.Rows.Clear();

            if (_filteredMachines == null || _filteredMachines.Count == 0)
            {
                lblNoData.Visible = true;
                return;
            }

            lblNoData.Visible = false;

            int rowNumber = 1;
            foreach (var m in _filteredMachines)
            {
                // Генерируем динамические данные
                string connectionType = m.MachineID % 2 == 0 ? "4G" : "WiFi";
                string load = _random.Next(20, 100).ToString() + "%";
                decimal cashMoney = (decimal)_random.Next(1000, 50000);
                string events = GetEvents(m);
                string equipment = GetEquipment(m);
                string info = GetInfo(m);
                string additional = GetAdditionalStatus(m);

                dgvMonitor.Rows.Add(
                    rowNumber++,
                    m.Model,
                    connectionType,
                    load,
                    cashMoney.ToString("N0"),
                    events,
                    equipment,
                    info,
                    additional
                );
            }
        }

        private string GetEvents(VendingMachine m)
        {
            var events = new List<string>();
            if (m.MachineID % 3 == 0) events.Add("⚠️ Низкий запас");
            if (m.MachineID % 4 == 0) events.Add("🔧 Требуется ТО");
            if (m.MachineID % 5 == 0) events.Add("📡 Ошибка связи");
            return events.Count > 0 ? string.Join(", ", events) : "✅ Нет событий";
        }

        private string GetEquipment(VendingMachine m)
        {
            return m.StatusName == "Работает" ? "🟢 Онлайн" : "🔴 Оффлайн";
        }

        private string GetInfo(VendingMachine m)
        {
            return $"Инкассация: {_random.Next(1, 30)} дней назад";
        }

        private string GetAdditionalStatus(VendingMachine m)
        {
            if (m.MachineID % 3 == 0) return "⚠️ Пополнение требуется";
            if (m.MachineID % 4 == 0) return "🔧 Плановое ТО";
            if (m.MachineID % 5 == 0) return "📡 Проблема с сетью";
            return "✅ В норме";
        }

        private void UpdateSummary()
        {
            lblTotalCount.Text = $"Итого автоматов: {_filteredMachines?.Count ?? 0}";

            decimal totalCash = 0;
            if (_filteredMachines != null)
            {
                foreach (var m in _filteredMachines)
                {
                    totalCash += (decimal)_random.Next(1000, 50000);
                }
            }
            lblTotalCash.Text = $"Денег в автоматах: {totalCash:N0} ₽";
        }

        private void btnApplyFilters_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnResetFilters_Click(object sender, EventArgs e)
        {
            cmbMainStatus.SelectedIndex = 0;
            cmbConnectionType.SelectedIndex = 0;
            cmbAdditionalStatus.SelectedIndex = 0;
            ApplyFilters();
        }
    }
}