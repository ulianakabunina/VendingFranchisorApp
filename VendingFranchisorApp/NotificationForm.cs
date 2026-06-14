using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace VendingFranchisorApp
{
    public partial class NotificationForm : Form
    {
        private Timer _autoCloseTimer;
        private int _displaySeconds;

        public NotificationForm(string message, string type, int displaySeconds = 5)
        {
            InitializeComponent();
            _displaySeconds = displaySeconds;

            lblMessage.Text = message;

            // Настройка внешнего вида в зависимости от типа
            switch (type.ToLower())
            {
                case "critical":
                    this.BackColor = Color.FromArgb(231, 76, 60);
                    lblType.Text = "❌ КРИТИЧЕСКАЯ ОШИБКА";
                    _displaySeconds = 10;
                    break;
                case "warning":
                    this.BackColor = Color.FromArgb(241, 196, 15);
                    lblType.Text = "⚠️ ПРЕДУПРЕЖДЕНИЕ";
                    _displaySeconds = 7;
                    break;
                default:
                    this.BackColor = Color.FromArgb(46, 204, 113);
                    lblType.Text = "ℹ️ ИНФОРМАЦИЯ";
                    _displaySeconds = 5;
                    break;
            }

            // Запускаем таймер автозакрытия
            _autoCloseTimer = new Timer();
            _autoCloseTimer.Interval = _displaySeconds * 1000;
            _autoCloseTimer.Tick += (s, e) => { this.Close(); };
            _autoCloseTimer.Start();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            _autoCloseTimer.Stop();
            this.Close();
        }
    }
}