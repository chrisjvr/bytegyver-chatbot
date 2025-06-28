using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10434337_PROG6221_POE
{
    public class User
    {
        // Name
        public string Name { get; set; } = "User";
        
        // Memory feature: store topic the user is interested in - set as nullable
        public string? FavoratieTopic { get; set; } //(w3schools, n.d.) 

        // Game Stats
        public int HighScoreEasy { get; set; }
        public int HighScoreHard { get; set; }
        public int TotalQuestionsAnswered { get; set; }
        public int TotalQuestionsAnsweredCorrect { get; set; }
        public int TimesGotZeroForHardMode { get; set; }
        public int CurrentScore { get; set; }

        // Stores all user tasks
        public List<MyTask> Tasks { get; } = new List<MyTask>();
        public int TaskCount => Tasks.Count;

        //Tasks
        public MyTask PendingTask { get; set; } // Busy working with like add task
        public void AddTask(MyTask task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));
            Tasks.Add(task);
        }

        public void RemoveTask(string title)
        {
            Tasks.RemoveAll(t => t.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }

        public List<MyTask> GetDueTasks() =>
            Tasks.Where(t => t.IsDue()).ToList();

        public MyTask GetNextDueTask() =>
            Tasks.Where(t => t.IsDue()).OrderBy(t => t.DueDate).FirstOrDefault(); // (Code Monkey, 2024)


        public enum UserState { Normal, AddingTaskDescription, AddingTaskDueDate }
        public UserState CurrentState { get; set; } = UserState.Normal;
        //public MyTask PendingTask { get; set; } didnt get to implement


    }
}
