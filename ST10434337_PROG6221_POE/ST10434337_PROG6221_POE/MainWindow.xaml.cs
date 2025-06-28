using Christopher;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace ST10434337_PROG6221_POE
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<ChatMessage> _messages;
        private BotBrain _botBrain;
        private ChatMessage _currentTypingMessage;
        private User _user = new User();
        private TaskManager _taskManager;

        // Uses win.Threading
        private DispatcherTimer _reminderTimer;



        public MainWindow()
        {
            InitializeComponent();
            InitializeChat();
        }

        private void InitializeChat()
        {
            _messages = new ObservableCollection<ChatMessage>();// (Metalama Team, 2024)
            MessageHistoryList.ItemsSource = _messages;
            // Share same user instance
            _botBrain = new BotBrain(_user);

            // Subscribe to bot response event
            _botBrain.ResponseReceived += OnBotResponseReceived;
            _botBrain.TypingStarted += OnBotTypingStarted;

            // Ask for user name ONCE with VB 
            _user.Name = Startup.AskUserName();

            //Play welcome sound, display ascii
            Startup.PlayWelcomeSound();

            AddMessage("System", $"{Startup.WelcomeAscii()}", MessageType.System);

            // Welcome message using user's name
            AddMessage("Bot", $"Hello {_user.Name}! I'm ByteGyver. \n" +
                $"I am your Cybersecurity Awareness Assistant. Ask me anything about Cybersecurity or ask for 'help' if you are unsure.", MessageType.Bot);
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendMessage();
        }

        private async void ChatInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                await SendMessage();
            }
        }


        // Press Enter to send message, handle UI and sent to BrainBot.cs
        private async System.Threading.Tasks.Task SendMessage() // (Microsoft, 2024)
        {
            string userMessage = ChatInput.Text.Trim();

            if (string.IsNullOrEmpty(userMessage))
                return;

            // Add user message to chat
            AddMessage("You", userMessage, MessageType.User);

            // Clear input
            ChatInput.Text = string.Empty;

            // Disable send button while processing
            SendButton.IsEnabled = false;
            ChatInput.IsEnabled = false;

            try
            {
                //SEND userMessage to BrainBot.cs's method called ProcessMessageAsync(msgIn)
                // Send message to bot brain for processing 
                await _botBrain.ProcessMessageAsync(userMessage);
            }
            catch (System.Exception ex)
            {
                AddMessage("System", $"Error: {ex.Message}", MessageType.System);
            }
            finally
            {
                // Re-enable controls
                SendButton.IsEnabled = true;
                ChatInput.IsEnabled = true;
                ChatInput.Focus();
            }
        }

        private void OnBotResponseReceived(object sender, BotResponseEventArgs e)
        {
            // This will be called when the bot has a response ready
            Dispatcher.Invoke(async () =>
            {
                if (e.IsInstant)
                {
                    // Add message instantly (no typing effect)
                    AddMessage("Bot", e.Response, MessageType.Bot);
                }
                else
                {
                    // Show typing simulation
                    await SimulateTyping(e.Response);
                }
            });
        }

        private void OnBotTypingStarted(object sender, EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                ShowTypingIndicator();
            });
        }

        private void ShowTypingIndicator() // (Metalama Team, 2024)
        {
            _currentTypingMessage = new ChatMessage
            {
                Sender = "Bot",
                Message = "typing...",
                Timestamp = System.DateTime.Now.ToString("HH:mm"),
                Type = MessageType.Typing
            };

            _messages.Add(_currentTypingMessage);
            ScrollToBottom();
        }

        private async System.Threading.Tasks.Task SimulateTyping(string response) // (Microsoft, 2024)
        {
            if (_currentTypingMessage != null)
            {
                // Remove typing indicator
                _messages.Remove(_currentTypingMessage);
                _currentTypingMessage = null;
            }

            // Create the bot message
            var botMessage = new ChatMessage
            {
                Sender = "Bot",
                Message = "",
                Timestamp = System.DateTime.Now.ToString("HH:mm"),
                Type = MessageType.Bot
            };

            _messages.Add(botMessage);
            ScrollToBottom();

            // Simulate typing character by character
            for (int i = 0; i <= response.Length; i++)
            {
                botMessage.Message = response.Substring(0, i);

                // Random delay between 30-80ms for more realistic typing
                var delay = new Random().Next(30, 81);
                await System.Threading.Tasks.Task.Delay(delay);

                ScrollToBottom();
            }
        }

        private void AddMessage(string sender, string message, MessageType type)
        {
            var chatMessage = new ChatMessage
            {
                //Assign public properties
                Sender = sender,
                Message = message,
                Timestamp = System.DateTime.Now.ToString("HH:mm"),
                Type = type
            };

            _messages.Add(chatMessage);
            ScrollToBottom();
        }

        private void ScrollToBottom()
        {
            if (_messages.Count > 0)
            {
                MessageHistoryList.ScrollIntoView(_messages[_messages.Count - 1]);
            }
        }


    }
}