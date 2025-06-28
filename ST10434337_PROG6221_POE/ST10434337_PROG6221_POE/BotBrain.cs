using System;
using System.Threading.Tasks;

namespace ST10434337_PROG6221_POE
{
    // Event arguments class for bot response events
    // Contains the response text and a flag indicating if it should be shown instantly
    public class BotResponseEventArgs : EventArgs
    {
        // The bot's response message
        public string Response { get; set; }
        // Flag to bypass typing animation if true
        public bool IsInstant { get; set; }
        public BotResponseEventArgs(string response, bool isInstant = false)
        {
            Response = response;
            IsInstant = isInstant;
        }// End Constructor

    }// End Class

    // Main bot brain class that handles all message processing and mode management
    public class BotBrain
    {
        //Define bot Mode: Normal for Leaning , Game for Quiz Game
        public enum BotMode { Normal, Game }
        private BotMode _currentMode = BotMode.Normal; // Default to Normall Q/A Mode
     

        // Core components
        private BotBrainTopics _botBrainTopics; // Handles topic-based responses
        private ResponseManager _responseManager; // Manages response generation
        private QuizManager _quizManager; // Manages quiz game functionality
        private TaskManager _taskManager; // Handles task/reminder functionality

        // Same User instance as in MainWindow.xaml.cs
        private readonly User _user;


        // Events for communication with the UI
        public event EventHandler<BotResponseEventArgs> ResponseReceived; // Fired when bot has a response
        public event EventHandler TypingStarted; // Fired when bot starts "typing"

        // Constructor initializes all components
        public BotBrain(User user)
        {
            _user = user;
            // Parse same user instance to BotBrainTopics.cs
            _botBrainTopics = new BotBrainTopics(_user); // For topic-based conversations
            _responseManager = new ResponseManager(_user); // For managing responses
            _taskManager = new TaskManager(_user); // For task management

            // Initialize QuizManager with Questions
            var quizData = new QuizData();
            quizData.LoadData(); // Load all quiz questions
            _quizManager = new QuizManager(quizData.EasyQuestions, quizData.HardQuestions);

        } // End Constructor

        // Main message processing method - async to allow for typing simulation
        public async Task ProcessMessageAsync(string userMessage)
        {
            /*---------------------------------------------------------------------*/
            //  -   -   -   -    Typing  -   -   -   -   -    
            // Show typing indicator first
            TypingStarted?.Invoke(this, EventArgs.Empty);

            // Simulate thinking time (1-1.5 seconds)
            var thinkingTime = new Random().Next(650, 1400); // (Microsoft, 2024)
            await Task.Delay(thinkingTime);

            /*---------------------------------------------------------------------*/
            //  -   -   -   -    Process  -   -   -   -   -   

            string response;
            bool detectInstant = false; // Defaults to typing

            // Route message to appropriate handler based on current mode
            if (_currentMode == BotMode.Normal)
                response = HandleNormalMode(userMessage, out detectInstant); // (thenewboston, 2011)
            else
                response = HandleGameMode(userMessage);

            /*---------------------------------------------------------------------*/
            //  -   -   -   -    Return  -   -   -   -   - 
            // Raise the event to send response back to UI
            ResponseReceived?.Invoke(this, new BotResponseEventArgs(response, detectInstant));
        
        }// End ProcessMessageAsync()

        /*---------------------------------------------------------------------------------------------------------------------*/
        // GameMode Methods:

        // Handles all game mode logic including quiz questions and menu navigation
        private string HandleGameMode(string input)
        {
            string lowered = input.ToLower();

            // If we're in the middle of a quiz question (expecting answer)
            if (_quizManager.IsExpectingAnswer)
            {
                return _quizManager.ProcessAnswer(input);
            }

            // Handle menu selections
            if (lowered is "1" or "easy" or "easymode")
            {
                _quizManager.StartNewGame(GameMode.Easy);
                return _quizManager.GetNextQuestion();
            }

            if (lowered is "2" or "hard" or "hardmode")
            {
                _quizManager.StartNewGame(GameMode.Hard);
                return _quizManager.GetNextQuestion();
            }

            if (lowered is "3" or "view stats" or "stats")
                return _quizManager.GetStats()+"\n\n What would you like to do next?";

            if (lowered.Contains("exit") || lowered.Contains("normal"))
            {
                _currentMode = BotMode.Normal;
                return "Exiting Game Mode. You're back to normal chat.\n Ask me anything about Cybersecurity!";
            }
            // Default case - show game menu if not in a Question!
            if (!_quizManager.IsExpectingAnswer)
            {
                return RespondWithGameMenu();
            }

            // Default game menu
            return RespondWithGameMenu();

        }// End HandleGameMode()

        // Returns the game mode menu text
        private string RespondWithGameMenu()
        {
            return "🎮 Game Mode Menu:" +
                "\n1. Easy Mode" +
                "\n2. Hard Mode" +
                "\n3. View Stats" +
                "\n4. Exit Game Mode" +
                "\n(Type a number '1', OR type the word 'view stats' etc.)";

        }// End RespondWithGameMenu()

        // Returns a random game start message
        private string GetGameModeStartMessage()
        {
            var say = new[]
            {
                "Awesome! Let's play a game! 🕹",
                "Game time activated! Get ready for a challenge. 🎮",
                "Let's go! Starting the quiz now. ✨",
                "Game mode: ON. Time to test your knowledge! 🧠",
                "Alright! I hope you're ready — the game begins now. �",
                "Starting the game! Type 'exit gamemode' to leave anytime.",
                "Here we go! I'll ask the questions — you give the answers. 🔍",
                "Let's get competitive! You vs. me. Ready? 🥊"
            };

            return say[new Random().Next(say.Length)];
        }// End GetGameModeStartMessage()



        /*---------------------------------------------------------------------------------------------------------------------*/
        // NormalMode Methods:

        // Logic When Q/A with chatbot
        private string HandleNormalMode(string input, out bool detectInstant) // (thenewboston, 2011)
        {
            // Default to showing typing animation
            detectInstant = false;
            string lowered = input.ToLower();

            // Detect: greeting, help
            if (DetectGreeting(lowered))
                return RespondWithGreeting();

            if (DetectHelpRequest(lowered))
            {
                detectInstant = true; // Show help menu instantly
                return RespondWithHelpMenu();
            }
            /*--------------------------------------------------------------------------*/

            // Handle task commands
            if (_user.CurrentState == User.UserState.AddingTaskDescription)
                return _taskManager.ProcessTaskDescription(input);

            if (_user.CurrentState == User.UserState.AddingTaskDueDate)
                return _taskManager.ProcessTaskDueDate(input);

            // Handle cancellation
            if (lowered == "cancel" && _user.CurrentState != User.UserState.Normal)
            {
                _user.PendingTask = null;
                _user.CurrentState = User.UserState.Normal;
                return "Task addition cancelled.";
            }
            else if (IsRemoveTaskCommand(lowered, out string taskToRemove)) // (thenewboston, 2011)
            {
                detectInstant = true;
                return _taskManager.RemoveTask(taskToRemove);
            }
            else if (IsListTasksCommand(lowered))
            {
                detectInstant = true;
                return _taskManager.ListAllTasks();
            }
            else if (IsTasksDueCommand(lowered))
            {
                detectInstant = true;
                return _taskManager.CheckDueTasks() ?? "No tasks are due.";
            }

            /*-----------------------------------------------------------------------------------*/

            // Detect: Request to switch to game mode
            if (DetectBotModeChange(lowered))
            {
                _currentMode = BotMode.Game;
                return GetGameModeStartMessage() + "\n\n" + RespondWithGameMenu();
            }
            // Process input as normal Q&A if no special cases matched
            string smartResponse = _botBrainTopics.ProcessInput(input);
            if (!string.IsNullOrEmpty(smartResponse))
                return smartResponse;

            // All Above Detections Failed: Must be garbage input!
            return $"Hmm, I couldn't understand '{input}'. Maybe try asking for 'help'.";

        } // End HandleNormalMode

        // Detect - if input contains a greeting
        private bool DetectGreeting(string input)
        {
            var greetings = new[]
            {
                "hi", "hello", "hey", "greetings", "howdy",
                "hiya", "yo", "sup", "what's up",
                "good morning", "good afternoon", "good evening"
            };

            return greetings.Any(greet =>
                input.Contains(greet, StringComparison.OrdinalIgnoreCase));
        }//End DetectGreeting()

        // RespondWith -  a random greeting personalized with user's name
        private string RespondWithGreeting()
        {
            var greetings = new[] // (Code Monkey, 2024)
            {
                $"Hey {_user.Name}, great to see you! :-)",
                $"Hi {_user.Name}! How can I help you today?",
                $"Hello there, {_user.Name}!",
                $"Howdy {_user.Name}! Ready to learn something new?",
                $"Greetings {_user.Name}, what’s on your mind?",
                $"Hey hey {_user.Name}! Got a question for me?",
                $"Welcome back, {_user.Name}! Let’s chat.",
                $"Yo {_user.Name}! Need some cyber wisdom?",
                $"What’s up, {_user.Name}? I’m all ears.",
                $"Good to see you, {_user.Name}! Let’s get started.",
                $"Hiya {_user.Name}! Hope you’re doing great!"
            };
            // Pick a random greeting
            var random = new Random();
            return greetings[random.Next(greetings.Length)];

        }// End RespondWithGreeting()

        //Detect - if input is a help request
        private bool DetectHelpRequest(string input)
        {
            // Ways user can ask for help, show help msg
            var helpRequests = new[]
            {
                "help",
                "what can you do"
            };

            return helpRequests.Any(greet =>
                input.Contains(greet, StringComparison.OrdinalIgnoreCase));
        }// End DetectHelpRequest()

        // RespondWith - the help menu text
        private string RespondWithHelpMenu()
        {
            return _responseManager.HelpMessage();

        }// End RespondWithGreeting()


        //Detect - if input requests switching to game mode
        private bool DetectBotModeChange(string input)
        {
            // Ways user can ask for help, show help msg
            var switchMode = new[] // (Code Monkey, 2024)
            {
                "let's play a game", "gametime", "start game", "i want to play",
                "play a game", "quiz time", "can we play", "ask me questions",
                "challenge me", "test my knowledge"
            };

            return switchMode.Any(greet =>
                input.Contains(greet, StringComparison.OrdinalIgnoreCase)); // (Code Monkey, 2024)

        }// End DetectHelpRequest()


        /*-------------------------------------------------------------------------------------------*/
        // Tasks, reminders and Activity log Methods 
        private bool IsAddTaskCommand(string input, out string title) // (thenewboston, 2011)
        {
            var prefixes = new[] { "add task", "create task", "new task" };
            foreach (var prefix in prefixes)
            {
                if (input.StartsWith(prefix))
                {
                    title = input.Substring(prefix.Length).Trim();
                    return true;
                }
            }
            title = null;
            return false;
        }

        private bool IsRemoveTaskCommand(string input, out string title)
        {
            var prefixes = new[] { "remove task", "delete task", "cancel task" };
            foreach (var prefix in prefixes)
            {
                if (input.StartsWith(prefix))
                {
                    title = input.Substring(prefix.Length).Trim();
                    return true;
                }
            }
            title = null;
            return false;
        }

        private bool IsListTasksCommand(string input)
        {
            var commands = new[] { "list tasks", "show tasks", "my tasks", "tasks" };
            return commands.Contains(input);
        }

        private bool IsTasksDueCommand(string input)
        {
            var commands = new[] { "tasks due", "due tasks", "what's due", "show due" };
            return commands.Contains(input);
        }



    }// End Class


}// End Namesapce