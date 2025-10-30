using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskReminderConsole.Models;

[Table("Employee")]
public class Employee
{
    [Key]
    public int Employee_ID { get; set; }
    public long Employee_WhatsApp_Number { get; set; }
}
