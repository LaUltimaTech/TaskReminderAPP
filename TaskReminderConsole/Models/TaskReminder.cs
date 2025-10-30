using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskReminderConsole.Models
{
    [Table("tbl_task_reminder")]
    public class TaskReminder
    {
        [Key]
        public int Task_Reminder_ID { get; set; }
        public int Task_Unique_ID { get; set; }
        public string Message_Description { get; set; }
        public DateTime Trigger_Timestamp { get; set; }
        public bool Reminder_Flag { get; set; } = true;

        public AssignTask Task { get; set; } // Navigation property
    }
}
