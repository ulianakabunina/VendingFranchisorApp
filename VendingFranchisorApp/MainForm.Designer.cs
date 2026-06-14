namespace VendingFranchisorApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnMonitor;
        private System.Windows.Forms.Button btnAdmin;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnTestNotifications;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Label lblWelcome;

        private System.Windows.Forms.Panel panelEfficiency;
        private System.Windows.Forms.Label lblEfficiencyTitle;
        private System.Windows.Forms.Label lblEfficiencyValue;

        private System.Windows.Forms.Panel panelState;
        private System.Windows.Forms.Label lblStateTitle;

        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.Label lblSalesTotal;
        private System.Windows.Forms.Label lblCollectionTotal;
        private System.Windows.Forms.Label lblMaintenanceTotal;

        private System.Windows.Forms.Panel panelChart;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.ComboBox cbChartType;
        private System.Windows.Forms.DataVisualization.Charting.Chart salesChart;

        private System.Windows.Forms.Panel panelNews;
        private System.Windows.Forms.Label lblNewsTitle;
        private System.Windows.Forms.ListBox listNews;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnTestNotifications = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnAdmin = new System.Windows.Forms.Button();
            this.btnMonitor = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelNews = new System.Windows.Forms.Panel();
            this.listNews = new System.Windows.Forms.ListBox();
            this.lblNewsTitle = new System.Windows.Forms.Label();
            this.panelChart = new System.Windows.Forms.Panel();
            this.cbChartType = new System.Windows.Forms.ComboBox();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.salesChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.lblMaintenanceTotal = new System.Windows.Forms.Label();
            this.lblCollectionTotal = new System.Windows.Forms.Label();
            this.lblSalesTotal = new System.Windows.Forms.Label();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.panelState = new System.Windows.Forms.Panel();
            this.lblStateTitle = new System.Windows.Forms.Label();
            this.panelEfficiency = new System.Windows.Forms.Panel();
            this.lblEfficiencyValue = new System.Windows.Forms.Label();
            this.lblEfficiencyTitle = new System.Windows.Forms.Label();
            this.panelSidebar.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelNews.SuspendLayout();
            this.panelChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.salesChart)).BeginInit();
            this.panelSummary.SuspendLayout();
            this.panelState.SuspendLayout();
            this.panelEfficiency.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panelSidebar.Controls.Add(this.btnTestNotifications);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.btnAdmin);
            this.panelSidebar.Controls.Add(this.btnMonitor);
            this.panelSidebar.Controls.Add(this.btnHome);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(189, 573);
            this.panelSidebar.TabIndex = 0;
            // 
            // btnTestNotifications
            // 
            this.btnTestNotifications.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnTestNotifications.FlatAppearance.BorderSize = 0;
            this.btnTestNotifications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestNotifications.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.btnTestNotifications.ForeColor = System.Drawing.Color.White;
            this.btnTestNotifications.Location = new System.Drawing.Point(0, 433);
            this.btnTestNotifications.Name = "btnTestNotifications";
            this.btnTestNotifications.Size = new System.Drawing.Size(189, 43);
            this.btnTestNotifications.TabIndex = 4;
            this.btnTestNotifications.Text = "🔔 Тест уведомлений";
            this.btnTestNotifications.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTestNotifications.UseVisualStyleBackColor = false;
            this.btnTestNotifications.Click += new System.EventHandler(this.btnTestNotifications_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 520);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(189, 43);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "🚪 Выход";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnAdmin
            // 
            this.btnAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnAdmin.FlatAppearance.BorderSize = 0;
            this.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.btnAdmin.ForeColor = System.Drawing.Color.White;
            this.btnAdmin.Location = new System.Drawing.Point(0, 139);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new System.Drawing.Size(189, 43);
            this.btnAdmin.TabIndex = 2;
            this.btnAdmin.Text = "⚙️ Администрирование";
            this.btnAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdmin.UseVisualStyleBackColor = false;
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);
            // 
            // btnMonitor
            // 
            this.btnMonitor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnMonitor.FlatAppearance.BorderSize = 0;
            this.btnMonitor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMonitor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.btnMonitor.ForeColor = System.Drawing.Color.White;
            this.btnMonitor.Location = new System.Drawing.Point(0, 95);
            this.btnMonitor.Name = "btnMonitor";
            this.btnMonitor.Size = new System.Drawing.Size(189, 43);
            this.btnMonitor.TabIndex = 1;
            this.btnMonitor.Text = "📊 Монитор ТА";
            this.btnMonitor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMonitor.UseVisualStyleBackColor = false;
            this.btnMonitor.Click += new System.EventHandler(this.btnMonitor_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(0, 52);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(189, 43);
            this.btnHome.TabIndex = 0;
            this.btnHome.Text = "🏠 Главная";
            this.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lblUserRole);
            this.panelTop.Controls.Add(this.lblUserName);
            this.panelTop.Controls.Add(this.lblWelcome);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(189, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(740, 63);
            this.panelTop.TabIndex = 1;
            // 
            // lblUserRole
            // 
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblUserRole.ForeColor = System.Drawing.Color.Gray;
            this.lblUserRole.Location = new System.Drawing.Point(17, 43);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(36, 15);
            this.lblUserRole.TabIndex = 2;
            this.lblUserRole.Text = "Роль";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblUserName.Location = new System.Drawing.Point(17, 26);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(45, 17);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "ФИО";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblWelcome.Location = new System.Drawing.Point(17, 9);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(141, 17);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Добро пожаловать, ";
            // 
            // panelMain
            // 
            this.panelMain.AutoScroll = true;
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelMain.Controls.Add(this.panelNews);
            this.panelMain.Controls.Add(this.panelChart);
            this.panelMain.Controls.Add(this.panelSummary);
            this.panelMain.Controls.Add(this.panelState);
            this.panelMain.Controls.Add(this.panelEfficiency);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(189, 63);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(17, 17, 17, 17);
            this.panelMain.Size = new System.Drawing.Size(740, 510);
            this.panelMain.TabIndex = 2;
            // 
            // panelNews
            // 
            this.panelNews.BackColor = System.Drawing.Color.White;
            this.panelNews.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelNews.Controls.Add(this.listNews);
            this.panelNews.Controls.Add(this.lblNewsTitle);
            this.panelNews.Location = new System.Drawing.Point(480, 121);
            this.panelNews.Name = "panelNews";
            this.panelNews.Size = new System.Drawing.Size(215, 347);
            this.panelNews.TabIndex = 4;
            // 
            // listNews
            // 
            this.listNews.FormattingEnabled = true;
            this.listNews.Location = new System.Drawing.Point(13, 35);
            this.listNews.Name = "listNews";
            this.listNews.Size = new System.Drawing.Size(185, 290);
            this.listNews.TabIndex = 1;
            // 
            // lblNewsTitle
            // 
            this.lblNewsTitle.AutoSize = true;
            this.lblNewsTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblNewsTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblNewsTitle.Location = new System.Drawing.Point(13, 13);
            this.lblNewsTitle.Name = "lblNewsTitle";
            this.lblNewsTitle.Size = new System.Drawing.Size(63, 17);
            this.lblNewsTitle.TabIndex = 0;
            this.lblNewsTitle.Text = "Новости";
            // 
            // panelChart
            // 
            this.panelChart.BackColor = System.Drawing.Color.White;
            this.panelChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelChart.Controls.Add(this.cbChartType);
            this.panelChart.Controls.Add(this.lblChartTitle);
            this.panelChart.Controls.Add(this.salesChart);
            this.panelChart.Location = new System.Drawing.Point(17, 121);
            this.panelChart.Name = "panelChart";
            this.panelChart.Size = new System.Drawing.Size(455, 347);
            this.panelChart.TabIndex = 3;
            // 
            // cbChartType
            // 
            this.cbChartType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChartType.FormattingEnabled = true;
            this.cbChartType.Items.AddRange(new object[] {
            "По сумме",
            "По количеству"});
            this.cbChartType.Location = new System.Drawing.Point(343, 10);
            this.cbChartType.Name = "cbChartType";
            this.cbChartType.Size = new System.Drawing.Size(95, 21);
            this.cbChartType.TabIndex = 1;
            this.cbChartType.SelectedIndexChanged += new System.EventHandler(this.cbChartType_SelectedIndexChanged);
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblChartTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblChartTitle.Location = new System.Drawing.Point(13, 13);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(278, 17);
            this.lblChartTitle.TabIndex = 0;
            this.lblChartTitle.Text = "Динамика продаж за последние 10 дней";
            // 
            // salesChart
            // 
            chartArea1.Name = "ChartArea1";
            this.salesChart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.salesChart.Legends.Add(legend1);
            this.salesChart.Location = new System.Drawing.Point(13, 35);
            this.salesChart.Name = "salesChart";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Продажи";
            this.salesChart.Series.Add(series1);
            this.salesChart.Size = new System.Drawing.Size(424, 295);
            this.salesChart.TabIndex = 2;
            this.salesChart.Text = "salesChart";
            // 
            // panelSummary
            // 
            this.panelSummary.BackColor = System.Drawing.Color.White;
            this.panelSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSummary.Controls.Add(this.lblMaintenanceTotal);
            this.panelSummary.Controls.Add(this.lblCollectionTotal);
            this.panelSummary.Controls.Add(this.lblSalesTotal);
            this.panelSummary.Controls.Add(this.lblSummaryTitle);
            this.panelSummary.Location = new System.Drawing.Point(480, 17);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Size = new System.Drawing.Size(215, 87);
            this.panelSummary.TabIndex = 2;
            // 
            // lblMaintenanceTotal
            // 
            this.lblMaintenanceTotal.AutoSize = true;
            this.lblMaintenanceTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMaintenanceTotal.Location = new System.Drawing.Point(13, 66);
            this.lblMaintenanceTotal.Name = "lblMaintenanceTotal";
            this.lblMaintenanceTotal.Size = new System.Drawing.Size(105, 15);
            this.lblMaintenanceTotal.TabIndex = 3;
            this.lblMaintenanceTotal.Text = "Обслуживаний: 0";
            // 
            // lblCollectionTotal
            // 
            this.lblCollectionTotal.AutoSize = true;
            this.lblCollectionTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCollectionTotal.Location = new System.Drawing.Point(13, 50);
            this.lblCollectionTotal.Name = "lblCollectionTotal";
            this.lblCollectionTotal.Size = new System.Drawing.Size(89, 15);
            this.lblCollectionTotal.TabIndex = 2;
            this.lblCollectionTotal.Text = "Инкассация: 0";
            // 
            // lblSalesTotal
            // 
            this.lblSalesTotal.AutoSize = true;
            this.lblSalesTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSalesTotal.Location = new System.Drawing.Point(13, 35);
            this.lblSalesTotal.Name = "lblSalesTotal";
            this.lblSalesTotal.Size = new System.Drawing.Size(83, 15);
            this.lblSalesTotal.TabIndex = 1;
            this.lblSalesTotal.Text = "Продажи: 0 ₽";
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSummaryTitle.Location = new System.Drawing.Point(13, 13);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(55, 17);
            this.lblSummaryTitle.TabIndex = 0;
            this.lblSummaryTitle.Text = "Сводка";
            // 
            // panelState
            // 
            this.panelState.BackColor = System.Drawing.Color.White;
            this.panelState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelState.Controls.Add(this.lblStateTitle);
            this.panelState.Location = new System.Drawing.Point(249, 17);
            this.panelState.Name = "panelState";
            this.panelState.Size = new System.Drawing.Size(215, 87);
            this.panelState.TabIndex = 1;
            // 
            // lblStateTitle
            // 
            this.lblStateTitle.AutoSize = true;
            this.lblStateTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblStateTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblStateTitle.Location = new System.Drawing.Point(13, 13);
            this.lblStateTitle.Name = "lblStateTitle";
            this.lblStateTitle.Size = new System.Drawing.Size(113, 17);
            this.lblStateTitle.TabIndex = 0;
            this.lblStateTitle.Text = "Состояние сети";
            // 
            // panelEfficiency
            // 
            this.panelEfficiency.BackColor = System.Drawing.Color.White;
            this.panelEfficiency.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelEfficiency.Controls.Add(this.lblEfficiencyValue);
            this.panelEfficiency.Controls.Add(this.lblEfficiencyTitle);
            this.panelEfficiency.Location = new System.Drawing.Point(17, 17);
            this.panelEfficiency.Name = "panelEfficiency";
            this.panelEfficiency.Size = new System.Drawing.Size(215, 87);
            this.panelEfficiency.TabIndex = 0;
            // 
            // lblEfficiencyValue
            // 
            this.lblEfficiencyValue.AutoSize = true;
            this.lblEfficiencyValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.lblEfficiencyValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.lblEfficiencyValue.Location = new System.Drawing.Point(13, 35);
            this.lblEfficiencyValue.Name = "lblEfficiencyValue";
            this.lblEfficiencyValue.Size = new System.Drawing.Size(65, 37);
            this.lblEfficiencyValue.TabIndex = 1;
            this.lblEfficiencyValue.Text = "0%";
            // 
            // lblEfficiencyTitle
            // 
            this.lblEfficiencyTitle.AutoSize = true;
            this.lblEfficiencyTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblEfficiencyTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblEfficiencyTitle.Location = new System.Drawing.Point(13, 13);
            this.lblEfficiencyTitle.Name = "lblEfficiencyTitle";
            this.lblEfficiencyTitle.Size = new System.Drawing.Size(147, 17);
            this.lblEfficiencyTitle.TabIndex = 0;
            this.lblEfficiencyTitle.Text = "Эффективность сети";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(929, 573);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new System.Drawing.Size(774, 525);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Личный кабинет франчайзера";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelSidebar.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelNews.ResumeLayout(false);
            this.panelNews.PerformLayout();
            this.panelChart.ResumeLayout(false);
            this.panelChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.salesChart)).EndInit();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            this.panelState.ResumeLayout(false);
            this.panelState.PerformLayout();
            this.panelEfficiency.ResumeLayout(false);
            this.panelEfficiency.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}