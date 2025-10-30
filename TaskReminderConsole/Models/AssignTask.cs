using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskReminderConsole.Models
{
    [Table("AssignTask")]
    public class AssignTask
    {
        [Key]
        public int Task_Unique_ID { get; set; }
        public string WhatsAppStatus { get; set; }

        // ✅ Add this to fix the error
        public DateTime Approx_Completion_Date { get; set; }
    }
}
