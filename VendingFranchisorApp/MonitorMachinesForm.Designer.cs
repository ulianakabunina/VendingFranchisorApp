namespace VendingFranchisorApp
{
    partial class MonitorMachinesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvMonitor;
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.Label lblMainStatus;
        private System.Windows.Forms.ComboBox cmbMainStatus;
        private System.Windows.Forms.Label lblConnectionType;
        private System.Windows.Forms.ComboBox cmbConnectionType;
        private System.Windows.Forms.Label lblAdditionalStatus;
        private System.Windows.Forms.ComboBox cmbAdditionalStatus;
        private System.Windows.Forms.Button btnApplyFilters;
        private System.Windows.Forms.Button btnResetFilters;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Label lblTotalCash;
        private System.Windows.Forms.Label lblNoData;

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
            this.dgvMonitor = new System.Windows.Forms.DataGridView();
            this.colNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConnection = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCash = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEvents = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEquipment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInfo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAdditional = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelFilters = new System.Windows.Forms.Panel();
            this.lblMainStatus = new System.Windows.Forms.Label();
            this.cmbMainStatus = new System.Windows.Forms.ComboBox();
            this.lblConnectionType = new System.Windows.Forms.Label();
            this.cmbConnectionType = new System.Windows.Forms.ComboBox();
            this.lblAdditionalStatus = new System.Windows.Forms.Label();
            this.cmbAdditionalStatus = new System.Windows.Forms.ComboBox();
            this.btnApplyFilters = new System.Windows.Forms.Button();
            this.btnResetFilters = new System.Windows.Forms.Button();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.lblTotalCash = new System.Windows.Forms.Label();
            this.lblNoData = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonitor)).BeginInit();
            this.panelFilters.SuspendLayout();
            this.panelSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvMonitor
            // 
            this.dgvMonitor.AllowUserToAddRows = false;
            this.dgvMonitor.AllowUserToDeleteRows = false;
            this.dgvMonitor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMonitor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMonitor.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colNumber,
                this.colModel,
                this.colConnection,
                this.colLoad,
                this.colCash,
                this.colEvents,
                this.colEquipment,
                this.colInfo,
                this.colAdditional});
            this.dgvMonitor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMonitor.Location = new System.Drawing.Point(0, 120);
            this.dgvMonitor.Name = "dgvMonitor";
            this.dgvMonitor.ReadOnly = true;
            this.dgvMonitor.RowHeadersVisible = false;
            this.dgvMonitor.Size = new System.Drawing.Size(1084, 441);
            this.dgvMonitor.TabIndex = 0;
            // 
            // colNumber
            // 
            this.colNumber.HeaderText = "№";
            this.colNumber.Name = "colNumber";
            this.colNumber.ReadOnly = true;
            this.colNumber.Width = 40;
            // 
            // colModel
            // 
            this.colModel.HeaderText = "ТП (Торговый аппарат)";
            this.colModel.Name = "colModel";
            this.colModel.ReadOnly = true;
            // 
            // colConnection
            // 
            this.colConnection.HeaderText = "Связь";
            this.colConnection.Name = "colConnection";
            this.colConnection.ReadOnly = true;
            // 
            // colLoad
            // 
            this.colLoad.HeaderText = "Загрузка";
            this.colLoad.Name = "colLoad";
            this.colLoad.ReadOnly = true;
            // 
            // colCash
            // 
            this.colCash.HeaderText = "Денежные средства (₽)";
            this.colCash.Name = "colCash";
            this.colCash.ReadOnly = true;
            // 
            // colEvents
            // 
            this.colEvents.HeaderText = "События";
            this.colEvents.Name = "colEvents";
            this.colEvents.ReadOnly = true;
            // 
            // colEquipment
            // 
            this.colEquipment.HeaderText = "Оборудование";
            this.colEquipment.Name = "colEquipment";
            this.colEquipment.ReadOnly = true;
            // 
            // colInfo
            // 
            this.colInfo.HeaderText = "Информация";
            this.colInfo.Name = "colInfo";
            this.colInfo.ReadOnly = true;
            // 
            // colAdditional
            // 
            this.colAdditional.HeaderText = "Доп.";
            this.colAdditional.Name = "colAdditional";
            this.colAdditional.ReadOnly = true;
            // 
            // panelFilters
            // 
            this.panelFilters.Controls.Add(this.lblMainStatus);
            this.panelFilters.Controls.Add(this.cmbMainStatus);
            this.panelFilters.Controls.Add(this.lblConnectionType);
            this.panelFilters.Controls.Add(this.cmbConnectionType);
            this.panelFilters.Controls.Add(this.lblAdditionalStatus);
            this.panelFilters.Controls.Add(this.cmbAdditionalStatus);
            this.panelFilters.Controls.Add(this.btnApplyFilters);
            this.panelFilters.Controls.Add(this.btnResetFilters);
            this.panelFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilters.Location = new System.Drawing.Point(0, 0);
            this.panelFilters.Name = "panelFilters";
            this.panelFilters.Size = new System.Drawing.Size(1084, 70);
            this.panelFilters.TabIndex = 1;
            // 
            // lblMainStatus
            // 
            this.lblMainStatus.AutoSize = true;
            this.lblMainStatus.Location = new System.Drawing.Point(12, 15);
            this.lblMainStatus.Name = "lblMainStatus";
            this.lblMainStatus.Size = new System.Drawing.Size(100, 15);
            this.lblMainStatus.TabIndex = 0;
            this.lblMainStatus.Text = "Общее состояние:";
            // 
            // cmbMainStatus
            // 
            this.cmbMainStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMainStatus.FormattingEnabled = true;
            this.cmbMainStatus.Location = new System.Drawing.Point(12, 35);
            this.cmbMainStatus.Name = "cmbMainStatus";
            this.cmbMainStatus.Size = new System.Drawing.Size(180, 23);
            this.cmbMainStatus.TabIndex = 1;
            // 
            // lblConnectionType
            // 
            this.lblConnectionType.AutoSize = true;
            this.lblConnectionType.Location = new System.Drawing.Point(210, 15);
            this.lblConnectionType.Name = "lblConnectionType";
            this.lblConnectionType.Size = new System.Drawing.Size(114, 15);
            this.lblConnectionType.TabIndex = 2;
            this.lblConnectionType.Text = "Тип подключения:";
            // 
            // cmbConnectionType
            // 
            this.cmbConnectionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConnectionType.FormattingEnabled = true;
            this.cmbConnectionType.Location = new System.Drawing.Point(210, 35);
            this.cmbConnectionType.Name = "cmbConnectionType";
            this.cmbConnectionType.Size = new System.Drawing.Size(150, 23);
            this.cmbConnectionType.TabIndex = 3;
            // 
            // lblAdditionalStatus
            // 
            this.lblAdditionalStatus.AutoSize = true;
            this.lblAdditionalStatus.Location = new System.Drawing.Point(380, 15);
            this.lblAdditionalStatus.Name = "lblAdditionalStatus";
            this.lblAdditionalStatus.Size = new System.Drawing.Size(124, 15);
            this.lblAdditionalStatus.TabIndex = 4;
            this.lblAdditionalStatus.Text = "Дополнительные статусы:";
            // 
            // cmbAdditionalStatus
            // 
            this.cmbAdditionalStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdditionalStatus.FormattingEnabled = true;
            this.cmbAdditionalStatus.Location = new System.Drawing.Point(380, 35);
            this.cmbAdditionalStatus.Name = "cmbAdditionalStatus";
            this.cmbAdditionalStatus.Size = new System.Drawing.Size(180, 23);
            this.cmbAdditionalStatus.TabIndex = 5;
            // 
            // btnApplyFilters
            // 
            this.btnApplyFilters.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnApplyFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyFilters.ForeColor = System.Drawing.Color.White;
            this.btnApplyFilters.Location = new System.Drawing.Point(600, 20);
            this.btnApplyFilters.Name = "btnApplyFilters";
            this.btnApplyFilters.Size = new System.Drawing.Size(100, 35);
            this.btnApplyFilters.TabIndex = 6;
            this.btnApplyFilters.Text = "Применить";
            this.btnApplyFilters.UseVisualStyleBackColor = false;
            this.btnApplyFilters.Click += new System.EventHandler(this.btnApplyFilters_Click);
            // 
            // btnResetFilters
            // 
            this.btnResetFilters.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            this.btnResetFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilters.ForeColor = System.Drawing.Color.White;
            this.btnResetFilters.Location = new System.Drawing.Point(720, 20);
            this.btnResetFilters.Name = "btnResetFilters";
            this.btnResetFilters.Size = new System.Drawing.Size(100, 35);
            this.btnResetFilters.TabIndex = 7;
            this.btnResetFilters.Text = "Сбросить";
            this.btnResetFilters.UseVisualStyleBackColor = false;
            this.btnResetFilters.Click += new System.EventHandler(this.btnResetFilters_Click);
            // 
            // panelSummary
            // 
            this.panelSummary.Controls.Add(this.lblTotalCount);
            this.panelSummary.Controls.Add(this.lblTotalCash);
            this.panelSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSummary.Location = new System.Drawing.Point(0, 70);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Size = new System.Drawing.Size(1084, 50);
            this.panelSummary.TabIndex = 2;
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalCount.Location = new System.Drawing.Point(12, 18);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(130, 17);
            this.lblTotalCount.TabIndex = 0;
            this.lblTotalCount.Text = "Итого автоматов: 0";
            // 
            // lblTotalCash
            // 
            this.lblTotalCash.AutoSize = true;
            this.lblTotalCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalCash.Location = new System.Drawing.Point(200, 18);
            this.lblTotalCash.Name = "lblTotalCash";
            this.lblTotalCash.Size = new System.Drawing.Size(166, 17);
            this.lblTotalCash.TabIndex = 1;
            this.lblTotalCash.Text = "Денег в автоматах: 0 ₽";
            // 
            // lblNoData
            // 
            this.lblNoData.AutoSize = true;
            this.lblNoData.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblNoData.ForeColor = System.Drawing.Color.Gray;
            this.lblNoData.Location = new System.Drawing.Point(350, 250);
            this.lblNoData.Name = "lblNoData";
            this.lblNoData.Size = new System.Drawing.Size(400, 24);
            this.lblNoData.TabIndex = 3;
            this.lblNoData.Text = "Нет данных, удовлетворяющих условиям фильтра";
            this.lblNoData.Visible = false;
            // 
            // MonitorMachinesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 561);
            this.Controls.Add(this.lblNoData);
            this.Controls.Add(this.dgvMonitor);
            this.Controls.Add(this.panelFilters);
            this.Controls.Add(this.panelSummary);
            this.Name = "MonitorMachinesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Монитор торговых автоматов";
            this.Load += new System.EventHandler(this.MonitorMachinesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonitor)).EndInit();
            this.panelFilters.ResumeLayout(false);
            this.panelFilters.PerformLayout();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridViewTextBoxColumn colNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConnection;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCash;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvents;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEquipment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAdditional;
    }
}