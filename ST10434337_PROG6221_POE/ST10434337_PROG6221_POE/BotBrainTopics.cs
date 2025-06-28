using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10434337_PROG6221_POE
{
    public class BotBrainTopics
    {
        private readonly User _user;
        private string _currentTopic;
        private readonly ResponseManager _responseManager;

        // Keeps track of how many times each topic has been asked
        private readonly Dictionary<string, int> _topicQueryCounts = new();


        // Interest acknowledgment messages per topic
        private readonly Dictionary<string, string> _interestAcknowledgements = new()
        {
            ["password"] = "Strong passwords are your first line of defense!",
            ["phishing"] = "Recognizing phishing attempts can save you from major headaches.",
            ["browsing"] = "Safe browsing keeps you out of harm’s way online.",
            ["privacy"] = "It’s a crucial part of staying safe online.",
            ["malware"] = "Understanding malware helps you avoid infections.",
            ["network"] = "Knowing how your network works is a powerful skill!"
        };

        public BotBrainTopics(User user)
        {
            // Set same instance of user as in BotBrain.cs/MainWindow.xaml.cs
            _user = user;

            _responseManager = new ResponseManager(_user);
        }


        // If returns null or empty then it triggers a fall back respose
        public string ProcessInput(string input)
        {
            input = input?.Trim() ?? string.Empty;

            // Detect topic - 1st!
            var detectedTopic = DetectTopic(input);

            // Detect Sentiment/tone - 2nd!
            string tone = DetectUserTone(input);

            // Handle "I'm interested in [topic]" statements - 3rd!
            if (DetectIntrestedInTopic(input))
            {
                if (!string.IsNullOrEmpty(detectedTopic))
                {
                    // Save the user's interest
                    _user.FavoratieTopic = detectedTopic;
                    // Store the topic as current topic
                    _currentTopic = detectedTopic; 

                    // Return acknowledgment message
                    if (_interestAcknowledgements.TryGetValue(detectedTopic, out string interestMessage))
                    {
                        return $"Great! I'll remember that you're interested in {detectedTopic}. {interestMessage}";
                    }
                    return $"Great! I'll remember that you're interested in {detectedTopic}.";
                }
                else
                {
                    return "Thanks for telling me you're interested! Could you be more specific about the topic?";
                }
            }// End if Intrested (Memory)


            // Handle "Tell me more" or follow-up query - 3.5th! - added late dont want to refactor all other comments
            if (DetectIsMoreRequest(input) && !string.IsNullOrEmpty(_currentTopic))
            {
                // Reuse last known topic if available
                var response = _responseManager.GetResponse(_currentTopic);

                // Track follow-up count
                if (!_topicQueryCounts.ContainsKey(_currentTopic))
                    _topicQueryCounts[_currentTopic] = 0;

                _topicQueryCounts[_currentTopic]++;

                // If they've asked 4+ times and it's their favorite - personalize
                if (_topicQueryCounts[_currentTopic] >= 4 &&
                    string.Equals(_user.FavoratieTopic, _currentTopic, StringComparison.OrdinalIgnoreCase))
                {
                    return $"As someone interested in {_currentTopic}, here's something useful: {response}";
                }

                // Add Empathetic message - NEW
                string empatheticIntro = GenerateEmpatheticPrefix(tone, _currentTopic);
                return $"{empatheticIntro} {response}";
            }

            // If a topic was detected, give a response - 4th!
            if (!string.IsNullOrEmpty(detectedTopic))
            {
                // Save detected topic for future 'more' requests
                _currentTopic = detectedTopic; 

                // Track how many times this topic has been asked
                if (!_topicQueryCounts.ContainsKey(detectedTopic))
                    _topicQueryCounts[detectedTopic] = 0;

                _topicQueryCounts[detectedTopic]++;

                // Get a tip from the response manager
                var response = _responseManager.GetResponse(detectedTopic);

                // If they've asked about this 4+ times and it's their favorite - 5th!
                if (_topicQueryCounts[detectedTopic] >= 4 &&
                    string.Equals(_user.FavoratieTopic, detectedTopic, StringComparison.OrdinalIgnoreCase))
                {
                    return $"As someone interested in {detectedTopic}, here's something useful: {response}";
                }

                // Add Empathetic message - 6th!
                string empatheticIntro = GenerateEmpatheticPrefix(tone, detectedTopic);
                return $"{empatheticIntro} {response}";
            }

            // No clear topic matched - 7th!
            return string.Empty;
        }



        /*-----------------------------------------------------------------------------------------------------*/
        // Detect
        private bool DetectIntrestedInTopic(string input)
        {
            // Match pharases user would say they are intrested in
            // so that the bot can remember they are intrested in the topic
            var intrestedInWord = new[]
            {
                "intrested in",
                "intrest in"
            };

            return intrestedInWord.Any(greet =>
                input.Contains(greet, StringComparison.OrdinalIgnoreCase));

        }

        // DetectTopic
        private string DetectTopic(string input)
        {
            var topicKeywords = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                ["password"] = new[] {
                    "password", "passwords", "login", "log in", "log me in", "sign in",
                    "sign into", "account access", "can't log in", "forgot password",
                    "reset my password", "secure my account", "my password sucks",
                    "my password got hacked", "change my password", "strong password",
                    "what makes a good password", "make a password", "safe password",
                    "get hacked", "someone logged in", "was I hacked"
                },
                ["phishing"] = new[] {
                    "phishing", "scam", "email scam", "dodgy email", "suspicious email",
                    "random email", "fake message", "someone tricked me", "got tricked",
                    "weird link", "clickbait", "someone asking for info", "fake website",
                    "i got scammed", "someone asking for my password", "is this email real",
                    "too good to be true email", "they stole my info", "why did i get this email"
                },
                ["browsing"] = new[] {
                    "browsing", "browser", "internet", "google stuff", "search the web",
                    "watching stuff online", "surf the web", "popup ads", "annoying ads",
                    "weird ads", "track me online", "they’re spying on me", "incognito",
                    "private mode", "how to browse safe", "safe surfing", "safe websites",
                    "should i trust this site", "chrome warning", "firefox alert",
                    "why did this website open", "why is this site blocked"
                },
                ["privacy"] = new[] {
                    "privacy", "private info", "they're watching me", "how do i stay private",
                    "who can see my info", "is facebook spying", "data protection",
                    "stop people tracking me", "they're listening", "google knows everything",
                    "hide my data", "limit what apps see", "my phone listens to me",
                    "do apps steal data", "they sold my data", "delete my info",
                    "make stuff private", "stop data collection", "creepy ads", "they know too much"
                },
                ["malware"] = new[] {
                    "malware", "virus", "got a virus", "my pc is acting weird",
                    "computer slow", "strange popup", "weird stuff happening",
                    "did i download a virus", "bad file", "file won't open",
                    "clicked a bad link", "my computer's sick", "spy stuff on my pc",
                    "how do i check for a virus", "clean my computer", "remove virus",
                    "stop popups", "scan my computer", "antivirus", "what is malware"
                },
                ["network"] = new[] {
                    "wifi", "my wifi", "internet is weird", "who's on my wifi", "my connection is slow",
                    "router", "modem", "network stuff", "hack my wifi", "public wifi",
                    "secure my connection", "someone on my internet", "hide my ip",
                    "vpn", "is my wifi safe", "wifi password", "wifi keeps disconnecting",
                    "hotspot", "my internet got hacked", "protect my wifi", "network protection",
                    "internet security"
                }
            };

            string lowerInput = input.ToLower();
            foreach (var topic in topicKeywords)
            {
                if (topic.Value.Any(keyword => lowerInput.Contains(keyword)))
                {
                    return topic.Key;
                }
            }
            return string.Empty;//was Null | (Microsoft, n.d.)
        }
        /*-------------------------------------------------------------------------------------------------------*/




        // Detects the tone/emotion of user input
        private string DetectUserTone(string input)
        {
            input = input.ToLower();

            if (new[] { "worried", "scared", "nervous", "afraid" }.Any(w => input.Contains(w)))
                return "worried";
            if (new[] { "angry", "frustrated", "annoyed" }.Any(w => input.Contains(w)))
                return "frustrated";
            if (new[] { "curious", "excited", "keen", "interested" }.Any(w => input.Contains(w)))
                return "curious";

            return "neutral"; // default if no tone detected
        }

        // Generates a prefix sentence based on user tone and topic
        private string GenerateEmpatheticPrefix(string tone, string topic)
        {
            string topicDescription = topic.ToLower() switch
            {
                "password" => "Passwords are your first line of defense online.",
                "malware" => "Malware can be sneaky, but you can outsmart it.",
                "phishing" => "Phishing scams can catch anyone off guard.",
                "privacy" => "Your personal data deserves to be protected.",
                "browsing" => "Safe browsing habits go a long way.",
                "network" => "Securing your network is key to online safety.",
                _ => "Cybersecurity matters, and you're right to ask."
            };

            return tone switch
            {
                "worried" => $"It's okay to feel concerned. {topicDescription} Let me share some tips to help you stay safe.",
                "frustrated" => $"I understand it can feel overwhelming. {topicDescription} Here's how to take control.",
                "curious" => $"Great to see your curiosity! {topicDescription} Let's dive into some helpful tips.",
                _ => topicDescription
            };
        }

        // Detect if user want to know more about current topic
        private bool DetectIsMoreRequest(string input)
        {
            var followUpTriggers = new[] { "more", "another", "else", "further", "explain", "tell me more" };
            return followUpTriggers.Any(trigger => input.Contains(trigger, StringComparison.OrdinalIgnoreCase));
        }



    }// End Class

}// End Namespace
