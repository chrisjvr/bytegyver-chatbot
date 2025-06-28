using System.ComponentModel;
using System.Windows;
using System.Windows.Media;

namespace ST10434337_PROG6221_POE
{
    // Enum to define different types of chat messages
    public enum MessageType
    {
        User,    // Messages sent by the user
        Bot,     // Messages sent by the chatbot
        System,  // System notifications or errors
        Typing   // Temporary typing indicator
    }

    // ChatMessage represents one message in the chat
    public class ChatMessage : INotifyPropertyChanged // (Payload, 2021) for all and (Metalama Team, 2024)
    {
        // Backing fields for each property
        private string _sender;
        private string _message;
        private string _timestamp;
        private MessageType _type;

        // The sender of the message (e.g., "You", "Bot", "System")
        public string Sender
        {
            get => _sender;
            set
            {
                _sender = value;
                OnPropertyChanged(nameof(Sender));
            }
        }

        // The message text/content
        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged(nameof(Message));
            }
        }

        // Time the message was created (displayed in chat bubble)
        public string Timestamp
        {
            get => _timestamp;
            set
            {
                _timestamp = value;
                OnPropertyChanged(nameof(Timestamp));
            }
        }

        // Type of message (User, Bot, etc.), which also affects styling
        public MessageType Type
        {
            get => _type;
            set
            {
                _type = value;
                // Update UI-related properties when type changes
                OnPropertyChanged(nameof(Type));
                OnPropertyChanged(nameof(BackgroundColor));
                OnPropertyChanged(nameof(SenderColor));
                OnPropertyChanged(nameof(Alignment));
            }
        }

        // Background color changes depending on message type
        public Brush BackgroundColor
        {
            get
            {
                return Type switch
                {
                    MessageType.User => new SolidColorBrush(Color.FromRgb(0, 123, 255)), // Blue
                    MessageType.Bot => new SolidColorBrush(Color.FromRgb(248, 249, 250)), // Light gray
                    MessageType.System => new SolidColorBrush(Color.FromRgb(255, 193, 7)), // Yellow
                    MessageType.Typing => new SolidColorBrush(Color.FromRgb(240, 240, 240)), // Lighter gray
                    _ => new SolidColorBrush(Colors.LightGray)
                };
            }
        }

        // Font color for the sender label based on message type
        public Brush SenderColor
        {
            get
            {
                return Type switch
                {
                    MessageType.User => new SolidColorBrush(Colors.White), // White on blue
                    MessageType.Bot => new SolidColorBrush(Color.FromRgb(52, 58, 64)), // Dark gray
                    MessageType.System => new SolidColorBrush(Color.FromRgb(52, 58, 64)), // Same
                    MessageType.Typing => new SolidColorBrush(Color.FromRgb(108, 117, 125)), // Medium gray
                    _ => new SolidColorBrush(Colors.Black)
                };
            }
        }

        // Alignment controls which side the message appears on in the chat
        public HorizontalAlignment Alignment
        {
            get
            {
                return Type switch
                {
                    MessageType.User => HorizontalAlignment.Right, // User messages go to the right
                    MessageType.Bot => HorizontalAlignment.Left, // Bot messages to the left
                    MessageType.System => HorizontalAlignment.Center, // System messages centered
                    MessageType.Typing => HorizontalAlignment.Left, // Typing indicator aligned like bot
                    _ => HorizontalAlignment.Left
                };
            }
        }

        // Required for UI data binding to react to property changes
        public event PropertyChangedEventHandler PropertyChanged;

        // Tells the UI to update when a property changes
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));// (Code Monkey, 2024)
        }
    }
}
