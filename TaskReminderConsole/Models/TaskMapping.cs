using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskReminderConsole.Models
{

    [Table("Task_To_Employee")]
    public class TaskMapping
    {
        [Key]
        public int Task_Unique_ID { get; set; }
        public int Employee_ID { get; set; }

        public Employee Employee { get; set; }

        // ✅ Add this navigation property
        public AssignTask Task { get; set; }
    }
}
