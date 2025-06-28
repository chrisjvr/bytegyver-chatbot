using System;
using System.Threading.Tasks;

namespace ST10434337_PROG6221_POE
{
    public class BotResponseEventArgs : EventArgs
    {
        public string Response { get; set; }
        //Flag
        public bool IsInstant { get; set; }
        public BotResponseEventArgs(string response, bool isInstant = false)
        {
            Response = response;
            IsInstant = isInstant;
        }
    }

    public class BotBrain
    {
        //Define bot Mode: Normal for Leaning , Game for Quiz Game
        public enum BotMode { Normal, Game }
        private BotMode _currentMode = BotMode.Normal; // Default to Normall Q/A Mode
     

        // Core components
        private BotBrainTopics _botBrainTopics;
        private ResponseManager _responseManager;
        private QuizManager _quizManager;
        // Same User instance as in MainWindow.xaml.cs
        private readonly User _user;


        // Events - need better comment
        public event EventHandler<BotResponseEventArgs> ResponseReceived;
        public event EventHandler TypingStarted;
     

        public BotBrain(User user)
        {
            _user = user;
            // Parse same user instance to BotBrainTopics.cs
            _botBrainTopics = new BotBrainTopics(_user);
            _responseManager = new ResponseManager(_user);

            // Initialize QuizManager with Questions
            var quizData = new QuizData();
            quizData.LoadData();
            _quizManager = new QuizManager(quizData.EasyQuestions, quizData.HardQuestions);

        } // End Constructor


        public async Task ProcessMessageAsync(string userMessage)
        {
            /*---------------------------------------------------------------------*/
            //  -   -   -   -    Typing  -   -   -   -   -    
            // Show typing indicator first
            TypingStarted?.Invoke(this, EventArgs.Empty);

            // Simulate thinking time (1-1.5 seconds)
            var thinkingTime = new Random().Next(650, 1400);
            await Task.Delay(thinkingTime);

            /*---------------------------------------------------------------------*/
            //  -   -   -   -    Process  -   -   -   -   -   

            string response;
            bool detectInstant = false; // Defaults to typing


            if (_currentMode == BotMode.Normal)
                response = HandleNormalMode(userMessage, out detectInstant);
            else
                response = HandleGameMode(userMessage);

            /*---------------------------------------------------------------------*/
            //  -   -   -   -    Return  -   -   -   -   - 
            // Raise the event to send response back to UI
            ResponseReceived?.Invoke(this, new BotResponseEventArgs(response, detectInstant));
        
        }// End ProcessMessageAsync()

        // Logic When playing Game or in Game Menu
        private string HandleGameMode(string input)
        {
            string lowered = input.ToLower();

            // If we're in the middle of a quiz question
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
                _currentMode = BotMode.Normal;// use btter -
                return "Exiting Game Mode. You're back to normal chat.\n Ask me anything about Cybersecurity!";
            }
            // After processing any command show menu, if not in a Question!
            if (!_quizManager.IsExpectingAnswer)
            {
                return RespondWithGameMenu();
            }

            // Default game menu
            return RespondWithGameMenu();

        }// End HandleGameMode()


        private string RespondWithGameMenu()
        {
            return "🎮 Game Mode Menu:" +
                "\n1. Easy Mode" +
                "\n2. Hard Mode" +
                "\n3. View Stats" +
                "\n4. Exit Game Mode" +
                "\n(Type a number '1', OR type the word 'view stats' etc.)";

        }// End RespondWithGameMenu()

        // Logic When Q/A with chatbot
        private string HandleNormalMode(string input, out bool detectInstant)
        {
            // Defaults to typing, as false
            detectInstant = false;
            string lowered = input.ToLower();

            // Detect: greeting, help
            if (DetectGreeting(lowered))
                return RespondWithGreeting();

            if (DetectHelpRequest(lowered))
            {
                detectInstant = true;
                return RespondWithHelpMenu();
            }

            // Detect: Change to Game mode
            if (DetectBotModeChange(lowered))
            {
                _currentMode = BotMode.Game;
                return GetGameModeStartMessage() + "\n\n" + RespondWithGameMenu();
            }
            // Process input as Q/A 
            string smartResponse = _botBrainTopics.ProcessInput(input);
            if (!string.IsNullOrEmpty(smartResponse))
                return smartResponse;

            // All Above Detections Failed: Must be garbage input!
            return $"Hmm, I couldn't understand '{input}'. Maybe try asking for 'help'.";
        
        } // End HandleNormalMode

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

        // Detect
        private bool DetectGreeting(string input)
        {
            var greetings = new[]
            {
                "hi",
                "hello",
                "hey",
                "greetings",
                "howdy",
                "hiya",
                "yo",
                "sup",
                "what's up",
                "good morning",
                "good afternoon",
                "good evening"
            };

            return greetings.Any(greet =>
                input.Contains(greet, StringComparison.OrdinalIgnoreCase));
        }//End DetectGreeting()

        // RespondWith
        private string RespondWithGreeting()
        {
            var greetings = new[]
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

        //Detect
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

        // RespondWith
        private string RespondWithHelpMenu()
        {
            return _responseManager.HelpMessage();

        }// End RespondWithGreeting()


        //Detect
        private bool DetectBotModeChange(string input)
        {
            // Ways user can ask for help, show help msg
            var switchMode = new[]
            {
                "let's play a game",
                "gametime",
                "start game",
                "i want to play",
                "play a game",
                "quiz time",
                "can we play",
                "ask me questions",
                "challenge me",
                "test my knowledge"
            };

            return switchMode.Any(greet =>
                input.Contains(greet, StringComparison.OrdinalIgnoreCase));
        }// End DetectHelpRequest()


        /*-------------------------------------------------------------------------------------------*/

    }// End Class


}// End Namesapce