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
        public enum BotMode
        {
            Normal,
            Game
        }
        // Selected Bot Mode 
        private BotMode _currentMode = BotMode.Normal;
        private BotBrainTopics _botBrainTopics;
        private ResponseManager _responseManager;

        // Events - need better comment
        public event EventHandler<BotResponseEventArgs> ResponseReceived;
        public event EventHandler TypingStarted;
                
        // Same User instance as in MainWindow.xaml.cs
        private readonly User _user;

        public BotBrain(User user)
        {
            _user = user;
            // Parse same user instance to BotBrainTopics.cs
            _botBrainTopics = new BotBrainTopics(_user);
            _responseManager = new ResponseManager(_user);
        }


        public async Task ProcessMessageAsync(string userMessage)
        {
            // Show typing indicator first
            TypingStarted?.Invoke(this, EventArgs.Empty);

            // Simulate thinking time (1-1.5 seconds)
            var thinkingTime = new Random().Next(750, 1500);
            await Task.Delay(thinkingTime);

            /*---------------------------------------------------------------------*/
            //GET userMessage

            // PROCESS responce  Test
            // response = GenerateResponse(userMessage);
            // response is trimmed!
            string response;
            bool DetectIfInstant = false; // Defaults to typing


            switch (_currentMode)
            {
                case BotMode.Normal:
                    response = HandleNormalMode(userMessage, out DetectIfInstant);
                    break;

                case BotMode.Game:
                    response = HandleGameMode(userMessage);
                    break;

                default:
                    response = "Unknown mode";
                    break;

            }

            // SET and send back the responce to 
            /*---------------------------------------------------------------------*/
            // Raise the event to send response back to UI
            ResponseReceived?.Invoke(this, new BotResponseEventArgs(response, DetectIfInstant));
        }


        private string HandleNormalMode(string input, out bool DetectIfInstant)
        {
            // defaults to typing, as false
            DetectIfInstant = false; 
            string lowered = input.ToLower();

            // Check if 'input' is a command, greeting and such
            //For each case detect if and return string answer

            if (DetectGreeting(lowered))
                return RespondWithGreeting();

            if (DetectHelpRequest(lowered))
            {
                // Help messages will appreat instantly
                DetectIfInstant = true;
                return RespondWithHelpMenu();
            }


            if (DetectBotModeChange(lowered))
                return RespondWithConfirmBotModeChanged();

            

            // Try to get a answer form BotBrainTopics.cs Formerly BotBrain.cs
            // parse userMessage and current instance of user
            string smartResponse = _botBrainTopics.ProcessInput(input);

            // Check if anything meaningful was returned
            if (!string.IsNullOrEmpty(smartResponse))
            {
                return smartResponse;
            }

            // Return fallback/default reponse if no match
            return $"Hmm, I couldn't understand '{input}'. Maybe try asking for 'help'.";
        }

        private string HandleGameMode(string input)
        {
            if (input.ToLower().Trim() == "exit gamemode")
            {
                _currentMode = BotMode.Normal;
                return "Exiting Game Mode. You're back to normal chat.";
            }

            // do logic for game mode here

            return "HandleGameMode No Return";
        }

        /*---------------------------------------------------------------------------------------------------------------------*/
        // NormalMode Methods:

        // ReponceManager.cs should contain all bot responces and messages even if not the facts ;)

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

        // RespondWith
        private string RespondWithConfirmBotModeChanged()
        {
            var switchMode = new[]
            {
                "Awesome! Let's play a game! 🕹",
                "Game time activated! Get ready for a challenge. 🎮",
                "Let’s go! Starting the quiz now. ✨",
                "Game mode: ON. Time to test your knowledge! 🧠",
                "Alright! I hope you’re ready — the game begins now. 🏁",
                "Starting the game! Type 'exit gamemode' to leave anytime.",
                "Here we go! I’ll ask the questions — you give the answers. 🔍",
                "Let’s get competitive! You vs. me. Ready? 🥊"
            };
            // Pick a random greeting
            var random = new Random();
            return switchMode[random.Next(switchMode.Length)];

        }// End RespondWithGreeting()


    }// End Class


}// End Namesapce