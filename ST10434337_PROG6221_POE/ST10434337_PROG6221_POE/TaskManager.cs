using Christopher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Christopher
{

    public class TaskManager
    {
        private readonly User _user;
        private readonly List<string> _activityLog = new List<string>();

        public TaskManager(User user)
        {
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        // Main method to handle task addition with interactive prompts
        public string AddTaskInteractive(string title)
        {
            try
            {
                // Step 1: Get description
                string description = GetUserInput(
                    prompt: $"Add description for '{title}' (or type 'skip' to leave blank):",
                    skipAllowed: true);

                // Step 2: Get due date
                string dueDateInput = GetUserInput(
                    prompt: $"When is this due? (e.g., 'in 2 days' or '2023-12-25' or 'skip'):",
                    skipAllowed: true);

                TimeSpan remindIn = ParseDueDate(dueDateInput);

                // Create and add task
                var newTask = new MyTask(title, description, remindIn);
                _user.AddTask(newTask);
                LogActivity($"Added task: '{title}'");

                return $"✅ Task Added Successfully!\n" +
                       $"Title: {title}\n" +
                       $"Description: {(string.IsNullOrEmpty(description) ? "None" : description)}\n" +
                       $"Due: {(remindIn == TimeSpan.Zero ? "No due date" : DateTime.Now.Add(remindIn).ToString("yyyy-MM-dd"))}\n\n" +
                       GetTaskHelpMenu();
            }
            catch (Exception ex)
            {
                LogActivity($"Failed to add task: {ex.Message}");
                return $"❌ Couldn't add task: {ex.Message}";
            }
        }
        public string StartAddTaskInteractive(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return "Please provide a task title after 'add task'";

            // Store the pending task in the user object
            _user.PendingTask = new MyTask(title, "", TimeSpan.Zero);
            return $"Please describe task '{title}' (or type 'skip'):";
        }

        public string ProcessTaskDescription(string description)
        {
            if (_user.PendingTask == null)
                return "No task being added. Start with 'add task [title]'";

            _user.PendingTask.Description = description.Equals("skip", StringComparison.OrdinalIgnoreCase)
                ? ""
                : description;

            return "When is this due? (e.g. 'in 2 days' or '2023-12-31' or 'skip'):";
        }

        public string ProcessTaskDueDate(string dueInput)
        {
            if (_user.PendingTask == null)
                return "No task being added. Start with 'add task [title]'";

            try
            {
                var remindIn = dueInput.Equals("skip", StringComparison.OrdinalIgnoreCase)
                    ? TimeSpan.Zero
                    : ParseDueDate(dueInput);// (Code Monkey, 2024)

                _user.PendingTask.RemindIn = remindIn;
                _user.AddTask(_user.PendingTask);
                var task = _user.PendingTask;
                _user.PendingTask = null;

                return $"✅ Task Added!\n" +
                       $"Title: {task.Title}\n" +
                       $"Desc: {(string.IsNullOrEmpty(task.Description) ? "None" : task.Description)}\n" +
                       $"Due: {(task.RemindIn == TimeSpan.Zero ? "No due date" : DateTime.Now.Add(task.RemindIn).ToString("yyyy-MM-dd"))}";
            }
            catch (Exception ex)
            {
                _user.PendingTask = null;
                return $"❌ Invalid date: {ex.Message}\nPlease try again with format 'in 2 days' or '2023-12-31'";
            }
        }

        // Helper to get user input with skip option
        private string GetUserInput(string prompt, bool skipAllowed)
        {
            // In a real app, this would show a dialog or get console input
            // For WPF, you'll need to implement a proper input dialog
            Console.WriteLine(prompt);
            string input = Console.ReadLine()?.Trim() ?? "";// (Code Monkey, 2024)

            if (skipAllowed && input.Equals("skip", StringComparison.OrdinalIgnoreCase))
                return string.Empty;

            return input;
        }

        // Parse various date formats
        private TimeSpan ParseDueDate(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || input.Equals("skip", StringComparison.OrdinalIgnoreCase))
                return TimeSpan.Zero;

            // Try "in X days" format
            if (input.StartsWith("in ") && int.TryParse(input.Substring(3).Split(' ')[0], out int days))
                return TimeSpan.FromDays(days);

            // Try exact date format
            if (DateTime.TryParse(input, out DateTime dueDate))
                return dueDate - DateTime.Now;

            throw new ArgumentException("Invalid date format. Use 'in X days' or 'YYYY-MM-DD'");
        }

        public string RemoveTask(string taskTitle)
        {
            try
            {
                var task = _user.Tasks.FirstOrDefault(t =>
                    t.Title.Equals(taskTitle, StringComparison.OrdinalIgnoreCase));

                if (task == null)
                    return $"Task '{taskTitle}' not found.";

                _user.RemoveTask(taskTitle);
                LogActivity($"Removed task: '{taskTitle}'");
                return $"✅ Task '{taskTitle}' removed successfully.";
            }
            catch (Exception ex)
            {
                LogActivity($"Failed to remove task: {ex.Message}");
                return $"❌ Couldn't remove task: {ex.Message}";
            }
        }

        public string CheckDueTasks()
        {
            var dueTasks = _user.GetDueTasks();
            if (dueTasks.Count == 0)
                return null;

            var sb = new StringBuilder("📅 Tasks due:\n");
            foreach (var task in dueTasks)
            {
                sb.AppendLine($"- {task.Title} (Due: {task.DueDate:yyyy-MM-dd})"); // (Code Monkey, 2024)
            }
            return sb.ToString();
        }

        public string ListAllTasks()
        {
            if (_user.TaskCount == 0)
                return "No tasks found.";

            var sb = new StringBuilder("📋 Your Tasks:\n");
            foreach (var task in _user.Tasks.OrderBy(t => t.DueDate))
            {
                sb.AppendLine($"- {task.Title} (Due: {(task.DueDate == DateTime.MinValue ? "No due date" : task.DueDate.ToString("yyyy-MM-dd"))})");// (Code Monkey, 2024)
            }
            return sb.ToString();
        }

        private void LogActivity(string action)
        {
            _activityLog.Add($"{DateTime.Now:HH:mm}: {action}");
        }

        private string GetTaskHelpMenu()
        {
            return @"
📝 Task Commands Help:
----------------------
• add task [title] - Add a new task
• list tasks - Show all tasks
• remove task [title] - Delete a task
• tasks due - Show overdue tasks
• task help - Show this menu
";
        }
    }



}// End NameSpace