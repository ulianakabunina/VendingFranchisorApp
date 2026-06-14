using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace VendingFranchisorApp
{
    public static class NotificationManager
    {
        private static Queue<NotificationItem> _notificationQueue = new Queue<NotificationItem>();
        private static bool _isShowing = false;
        private static Form _ownerForm;

        public enum NotificationType
        {
            Info,
            Warning,
            Critical
        }

        private class NotificationItem
        {
            public string Message { get; set; }
            public NotificationType Type { get; set; }
            public int MachineID { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public static void Initialize(Form ownerForm)
        {
            _ownerForm = ownerForm;
        }

        public static void ShowNotification(string message, NotificationType type, int machineID = 0)
        {
            var item = new NotificationItem
            {
                Message = message,
                Type = type,
                MachineID = machineID,
                CreatedAt = DateTime.Now
            };

            _notificationQueue.Enqueue(item);

            // Логируем уведомление
            LogNotification(item);

            // Запускаем показ, если не показывается
            if (!_isShowing)
            {
                ShowNextNotification();
            }
        }

        private static void ShowNextNotification()
        {
            if (_notificationQueue.Count == 0)
            {
                _isShowing = false;
                return;
            }

            _isShowing = true;
            var item = _notificationQueue.Dequeue();

            int displaySeconds = 5;
            string typeStr = "info";

            switch (item.Type)
            {
                case NotificationType.Warning:
                    displaySeconds = 7;
                    typeStr = "warning";
                    break;
                case NotificationType.Critical:
                    displaySeconds = 10;
                    typeStr = "critical";
                    break;
            }

            // Создаём и показываем уведомление
            var notification = new NotificationForm(item.Message, typeStr, displaySeconds);

            // Позиционируем в правом нижнем углу
            notification.StartPosition = FormStartPosition.Manual;
            notification.Location = new Point(
                Screen.PrimaryScreen.WorkingArea.Width - notification.Width - 10,
                Screen.PrimaryScreen.WorkingArea.Height - notification.Height - 10
            );

            notification.FormClosed += (s, e) =>
            {
                // Показываем следующее уведомление
                ShowNextNotification();
            };

            notification.Show();
        }

        private static void LogNotification(NotificationItem item)
        {
            string logMessage = $"[{item.CreatedAt:HH:mm:ss}] [{item.Type}] MachineID:{item.MachineID} - {item.Message}";

            // Запись в файл лога
            string logPath = System.IO.Path.Combine(Application.StartupPath, "notifications.log");
            System.IO.File.AppendAllText(logPath, logMessage + Environment.NewLine);

            // TODO: Отправка на сервер через API
            System.Diagnostics.Debug.WriteLine(logMessage);
        }

        // Пример генерации тестовых уведомлений
        public static void GenerateTestNotification()
        {
            var random = new Random();
            int type = random.Next(0, 3);
            int machineId = random.Next(1, 11);

            string[] infoMessages = {
                "✅ Успешная оплата картой",
                "📦 Товар выдан, спасибо за покупку!",
                "💰 Совершена продажа на сумму 150 ₽"
            };

            string[] warningMessages = {
                "⚠️ Заканчивается товар (осталось 2 шт.)",
                "🔧 Требуется плановое обслуживание через 3 дня",
                "📡 Слабый сигнал связи"
            };

            string[] criticalMessages = {
                "❌ Ошибка: нет сдачи. Используйте точную сумму",
                "🔥 Перегрев аппарата, требуется срочное вмешательство",
                "🔒 Замятие товара, аппарат заблокирован"
            };

            NotificationType notificationType;
            string message;

            switch (type)
            {
                case 1:
                    notificationType = NotificationType.Warning;
                    message = warningMessages[random.Next(warningMessages.Length)];
                    break;
                case 2:
                    notificationType = NotificationType.Critical;
                    message = criticalMessages[random.Next(criticalMessages.Length)];
                    break;
                default:
                    notificationType = NotificationType.Info;
                    message = infoMessages[random.Next(infoMessages.Length)];
                    break;
            }

            ShowNotification($"Аппарат №{machineId}: {message}", notificationType, machineId);
        }
    }
}