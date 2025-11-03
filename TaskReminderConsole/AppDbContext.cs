using Microsoft.EntityFrameworkCore;
using TaskReminderConsole.Models;

namespace TaskReminderConsole.Data
{
    public class AppDbContext : DbContext
    {
        // 🔗 Table mappings
        public DbSet<AssignTask> AssignTasks { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<TaskReminder> TaskReminders { get; set; } // ✅ Use model name, not table name
        public DbSet<TaskMapping> TaskMappings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // 🔐 Replace with your actual connection string
            optionsBuilder.UseSqlServer("Server=tcp:trioaidb.database.windows.net,1433;Initial Catalog=assigntaskdb;Persist Security Info=False;User ID=teamdevplu;Password=yamaha@601;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 🔧 TaskReminder → AssignTask (FK: Task_Unique_ID)
            modelBuilder.Entity<TaskReminder>()
                .HasOne(r => r.Task)
                .WithMany()
                .HasForeignKey(r => r.Task_Unique_ID);

            // 🔧 TaskMapping → Employee (FK: Employee_ID)
            modelBuilder.Entity<TaskMapping>()
                .HasOne(m => m.Employee)
                .WithMany()
                .HasForeignKey(m => m.Employee_ID);

            // Optional: TaskMapping → AssignTask (if needed for joins)
            modelBuilder.Entity<TaskMapping>()
                .HasOne(m => m.Task)
                .WithMany()
                .HasForeignKey(m => m.Task_Unique_ID);
        }
    }
}
