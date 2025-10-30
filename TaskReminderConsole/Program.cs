using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskReminderConsole.Data;
using TaskReminderConsole.Models;
using System.Linq;

namespace TaskReminderConsole
{
    class Program
    {
        static readonly string logFile = "log.txt";

        static async Task Main(string[] args)
        {
            using var context = new AppDbContext();
            Log($"[{DateTime.Now:HH:mm:ss}] Reminder check started.");

            var reminders = await (
                from r in context.TaskReminders
                join t in context.AssignTasks on r.Task_Unique_ID equals t.Task_Unique_ID
                join m in context.TaskMappings on r.Task_Unique_ID equals m.Task_Unique_ID
                join e in context.Employees on m.Employee_ID equals e.Employee_ID
                where r.Reminder_Flag == true
                      && r.Trigger_Timestamp <= DateTime.Now
                      && t.WhatsAppStatus == "Active"
                      && t.Approx_Completion_Date >= DateTime.Today
                select new
                {
                    r.Task_Reminder_ID,
                    r.Task_Unique_ID,
                    r.Message_Description,
                    r.Trigger_Timestamp,
                    t.Approx_Completion_Date,
                    Employee_WhatsApp_Number = e.Employee_WhatsApp_Number.ToString()
                }).ToListAsync();

            Log($"Found {reminders.Count} reminders due.");

            int count = 0;
            foreach (var reminder in reminders)
            {
                count++;
                Log($"Reminder {count}: Trigger @ {reminder.Trigger_Timestamp:dd-MM-yyyy HH:mm:ss}");

                string formattedMessage = $"Dear Employee,\n\nThis is a gentle reminder regarding your assigned task:\n\n\"{reminder.Message_Description}\"\n\nPlease ensure completion by {reminder.Approx_Completion_Date:dd MMM yyyy}.\n\nThank you for your attention.";

                bool sent = await SendWhatsAppMessage(reminder.Employee_WhatsApp_Number, formattedMessage);

                if (sent)
                {
                    var r = await context.TaskReminders.FindAsync(reminder.Task_Reminder_ID);
                    r.Reminder_Flag = false;
                    Log($"✅ Message sent to {reminder.Employee_WhatsApp_Number}. Reminder marked inactive.");
                }
                else
                {
                    Log($"❌ Failed to send message to {reminder.Employee_WhatsApp_Number}.");
                }
            }

            await context.SaveChangesAsync();

            // ✅ Show upcoming reminders
            var upcoming = await context.TaskReminders
                .Where(r => r.Reminder_Flag == true && r.Trigger_Timestamp > DateTime.Now)
                .OrderBy(r => r.Trigger_Timestamp)
                .Take(10)
                .ToListAsync();

            Log($"\nUpcoming reminders:");
            foreach (var r in upcoming)
            {
                Log($"🔔 Task {r.Task_Unique_ID} → Trigger @ {r.Trigger_Timestamp:dd-MM-yyyy HH:mm:ss}");
            }

            Log($"[{DateTime.Now:HH:mm:ss}] Reminder check complete.\n");
        }

        // ✅ Logging helper
        static void Log(string message)
        {
            Console.WriteLine(message);
            File.AppendAllText(logFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}\n");
        }

        // ✅ WhatsApp sender
        static async Task<bool> SendWhatsAppMessage(string phone, string message)
        {
            var authKey = "cmgiygvoy02sqf0nc58y75a5l";
            var encodedMessage = Uri.EscapeDataString(message);
            var url = $"https://wts.vision360solutions.co.in/api/sendText?token={authKey}&phone={phone}&message={encodedMessage}";

            using var httpClient = new HttpClient();
            try
            {
                var response = await httpClient.GetAsync(url);
                Log($"📡 API Response: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Log($"⚠️ Error sending WhatsApp message: {ex.Message}");
                return false;
            }
        }
    }
}
