using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10434337_PROG6221_POE
{
    // Represents a Single task, optional reminder
    public class MyTask
    {
        public string Title { get; set; }  // Task name (e.g., "Enable 2FA")
        public string Description { get; set; } // Optional details
        public TimeSpan RemindIn { get; set; } // When to remind (e.g., TimeSpan.FromDays(3))
        public DateTime CreatedAt { get; } // When task was created
        public DateTime DueDate => RemindIn == TimeSpan.Zero 
            ? DateTime.MinValue : CreatedAt + RemindIn; // Calculated due date // (Code Monkey, 2024)

        public MyTask(string title, string description, TimeSpan remindIn)
        {
            Title = title ?? throw new ArgumentNullException(nameof(title));
            Description = description ?? string.Empty;
            RemindIn = remindIn;
            CreatedAt = DateTime.Now;// (Code Monkey, 2024)
        }


        // Returns true if task is due (for reminder checks)
        public bool IsDue() => DateTime.Now >= DueDate;// (Code Monkey, 2024)
    }
}
