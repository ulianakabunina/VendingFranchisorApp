using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using VendingFranchisorApp.Models;
using VendingFranchisorApp.Services;

namespace VendingFranchisorApp
{
    public partial class MainForm : Form
    {
        private User _currentUser;
        private ApiService _apiService;
        private List<VendingMachine> _vendingMachines;
        private List<Sale> _sales;

        public MainForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _apiService = new ApiService();
            this.Text = $"Личный кабинет - {user.FullName}";

            lblUserName.Text = user.FullName;
            lblUserRole.Text = GetRoleName(user.RoleID);

            if (cbChartType.Items.Count > 0 && cbChartType.SelectedIndex == -1)
            {
                cbChartType.SelectedIndex = 0;
            }

            // Инициализация менеджера уведомлений
            NotificationManager.Initialize(this);
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await LoadData();
        }

        private async System.Threading.Tasks.Task LoadData()
        {
            try
            {
                _vendingMachines = await _apiService.GetVendingMachinesAsync();
                _sales = await _apiService.GetSalesAsync();

                UpdateEfficiencyBlock();
                UpdateStateBlock();
                UpdateSummaryBlock();
                UpdateSalesChart();
                LoadNews();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateEfficiencyBlock()
        {
            if (_vendingMachines == null || _vendingMachines.Count == 0)
            {
                lblEfficiencyValue.Text = "0%";
                return;
            }

            int workingCount = _vendingMachines.Count(vm => vm.StatusName == "Работает");
            int totalCount = _vendingMachines.Count;
            double efficiency = (double)workingCount / totalCount * 100;

            lblEfficiencyValue.Text = $"{efficiency:F0}%";
        }

        private void UpdateStateBlock()
        {
            if (_vendingMachines == null) return;

            int working = _vendingMachines.Count(vm => vm.StatusName == "Работает");
            int broken = _vendingMachines.Count(vm => vm.StatusName == "Вышел из строя");
            int maintenance = _vendingMachines.Count(vm => vm.StatusName == "В ремонте/на обслуживании");
            int total = _vendingMachines.Count;

            lblStateTitle.Text = $"Состояние сети\n🟢 Работает: {working}\n🔴 Не работает: {broken}\n🟡 Обслуживание: {maintenance}";
        }

        private void UpdateSummaryBlock()
        {
            if (_sales == null) return;

            decimal totalSales = _sales.Sum(s => s.SaleSum);
            lblSalesTotal.Text = $"Продажи: {totalSales:N0} ₽";

            int totalCollection = _sales.Count;
            lblCollectionTotal.Text = $"Инкассаций: {totalCollection}";

            int totalMaintenance = _vendingMachines?.Sum(vm => vm.MaintenanceTimeHours) ?? 0;
            lblMaintenanceTotal.Text = $"Обслуживаний: {totalMaintenance} ч";
        }

        private void UpdateSalesChart()
        {
            try
            {
                if (_sales == null || _sales.Count == 0)
                {
                    salesChart.Series.Clear();
                    return;
                }

                var grouped = _sales
                    .GroupBy(s => s.SaleDateTime.Date)
                    .OrderBy(g => g.Key)
                    .ToList();

                var last10Days = grouped.Skip(Math.Max(0, grouped.Count - 10)).ToList();

                salesChart.Series.Clear();

                System.Windows.Forms.DataVisualization.Charting.Series series =
                    new System.Windows.Forms.DataVisualization.Charting.Series("Продажи");
                series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

                bool showBySum = (cbChartType.SelectedIndex == 0);

                foreach (var day in last10Days)
                {
                    double value;
                    if (showBySum)
                    {
                        value = Convert.ToDouble(day.Sum(s => s.SaleSum));
                    }
                    else
                    {
                        value = Convert.ToDouble(day.Sum(s => s.Quantity));
                    }

                    series.Points.AddXY(day.Key.ToString("dd.MM"), value);
                }

                salesChart.Series.Add(series);

                if (salesChart.ChartAreas.Count > 0)
                {
                    salesChart.ChartAreas[0].AxisX.Title = "Дата";
                    salesChart.ChartAreas[0].AxisY.Title = showBySum ? "Сумма (₽)" : "Количество (шт)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при отображении графика: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadNews()
        {
            listNews.Items.Clear();
            var news = new[]
            {
                "📢 Новый вендинговый аппарат установлен в ТЦ 'Галерея'",
                "💰 Акция: При покупке двух товаров — скидка 10%",
                "🔧 Плановое обслуживание: 15.05.2026 с 02:00 до 04:00",
                "📊 За месяц продажи выросли на 15%",
                "🎉 Новый партнер — сеть кофеен 'Кофе и Точка'"
            };

            foreach (var item in news)
            {
                listNews.Items.Add(item);
            }
        }

        private string GetRoleName(int roleId)
        {
            return roleId == 1 ? "Администратор" : "Оператор";
        }

        private void cbChartType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSalesChart();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            // Уже на главной
        }

        private void btnMonitor_Click(object sender, EventArgs e)
        {
            MonitorMachinesForm monitorForm = new MonitorMachinesForm();
            monitorForm.ShowDialog();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            AdminMachinesForm adminForm = new AdminMachinesForm();
            adminForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Выйти из системы?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }

        private void btnTestNotifications_Click(object sender, EventArgs e)
        {
            NotificationManager.GenerateTestNotification();
        }
    }
}