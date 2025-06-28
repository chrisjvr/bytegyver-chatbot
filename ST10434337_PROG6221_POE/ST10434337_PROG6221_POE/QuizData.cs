using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10434337_PROG6221_POE
{

    // Inside file for tidyness
    public class EasyQuestion : IQuizQuestion // (Code Monkey, 2024)
    {
        public string Question { get; set; } = string.Empty; // Initialise as empty
        public bool AnswerIsTrue { get; set; }
        public string AnswerExplanation { get; set; } = string.Empty;
    }

    // Inside file for tidyness
    public class HardQuestion : IQuizQuestion // (Code Monkey, 2024)
    {
        public string Question { get; set; } = string.Empty;
        public string CorrectAnswer { get; set; } = string.Empty;
        public string FeedbackPrefix { get; set; } = string.Empty;
        public string AnswerExplanation { get; set; } = string.Empty;
        public List<string> Choices { get; set; } = new(); //Initialize empty List

        public List<string> GetShuffledChoices()
        {
            return Choices.OrderBy(c => Guid.NewGuid()).ToList(); // (Code Monkey, 2024)
        }

        public bool IsCorrect(string selectedChoice)
        {
            return selectedChoice == CorrectAnswer;
        }
    }

    // Inside file for tidyness
    public interface IQuizQuestion // (Code Monkey, 2024)
    {
        string Question { get; }
    }


    public class QuizData
    {
        public List<EasyQuestion> EasyQuestions { get; set; } = new();
        public List<HardQuestion> HardQuestions { get; set; } = new();

        public void LoadData()
        {
            #region Populate EasyMode Questions
            // Easy Mode Questions
            EasyQuestions.AddRange(new List<EasyQuestion> // (Code Monkey, 2024)
            {
                new()
                {
                    Question = "Using the same password for all your accounts is safe as long as it’s strong.",
                    AnswerIsTrue = false,
                    AnswerExplanation = "If one account is breached, all your accounts become vulnerable."
                },
                new()
                {
                    Question = "Malware can be hidden inside email attachments.",
                    AnswerIsTrue = true,
                    AnswerExplanation = "Attackers often disguise malware in attachments to trick users into opening them."
                },
                new()
                {
                    Question = "‘Incognito mode’ completely hides your identity online.",
                    AnswerIsTrue = false,
                    AnswerExplanation = "It only prevents local tracking; websites and ISPs can still see your activity."
                },
                new()
                {
                    Question = "It’s safer to use a password manager than to remember all your passwords.",
                    AnswerIsTrue = true,
                    AnswerExplanation = "Password managers store and generate strong, unique passwords securely."
                },
                new()
                {
                    Question = "It’s okay to connect to open Wi-Fi networks if you’re just browsing social media.",
                    AnswerIsTrue = false,
                    AnswerExplanation = "Open networks are often insecure and expose your data to eavesdropping."
                },
                new()
                {
                    Question = "Phishing emails may use urgent language to trick you into acting quickly.",
                    AnswerIsTrue = true,
                    AnswerExplanation = "Scammers try to rush you so you don't think critically before clicking."
                },
                new()
                {
                    Question = "Updating your browser regularly can help protect against security flaws.",
                    AnswerIsTrue = true,
                    AnswerExplanation = "Updates patch known vulnerabilities that hackers could exploit."
                },
                new()
                {
                    Question = "It’s a good idea to let apps access all your phone data by default.",
                    AnswerIsTrue = false,
                    AnswerExplanation = "Unnecessary permissions increase the risk of data misuse or leaks."
                },
                new()
                {
                    Question = "Strong passwords should include a mix of uppercase letters, numbers, and symbols.",
                    AnswerIsTrue = true,
                    AnswerExplanation = "A diverse mix of characters makes passwords harder to crack."
                },
                new()
                {
                    Question = "Hovering over links can help you see where they really lead before clicking.",
                    AnswerIsTrue = true,
                    AnswerExplanation = "This helps you avoid clicking on malicious or misleading links."
                },
                new()
                {
                    Question = "Wi-Fi Protected Setup (WPS) is a secure way to connect devices.",
                    AnswerIsTrue = false,
                    AnswerExplanation = "WPS is easily exploited and should be disabled for better Wi-Fi security."
                },
                new()
                {
                    Question = "Using a guest network helps isolate visitors from your main devices.",
                    AnswerIsTrue = true,
                    AnswerExplanation = "Guest networks restrict access to your personal files and systems."
                },
                new()
                {
                    Question = "You should scan unknown USB drives before opening their contents.",
                    AnswerIsTrue = true,
                    AnswerExplanation = "USBs can carry malware that executes automatically when opened."
                },
                new()
                {
                    Question = "It’s perfectly fine to post your location and birthday publicly.",
                    AnswerIsTrue = false,
                    AnswerExplanation = "Sharing personal details publicly makes you vulnerable to identity theft."
                },
                new()
                {
                    Question = "Using ‘123456’ or your pet’s name makes a great password.",
                    AnswerIsTrue = false,
                    AnswerExplanation = "Simple or common passwords are easy to guess or crack."
                }
            });
            #endregion

            #region Populate HardMode Questions

            // Hard Mode Questions
            HardQuestions.AddRange(new List<HardQuestion> // (Code Monkey, 2024)
        {
            new()
            {
                Question = "What’s a key reason to use a password manager?",
                CorrectAnswer = "It securely stores and generates strong passwords for all your accounts.",
                FeedbackPrefix = "Using a password manager helps you generate and store complex passwords securely.",
                AnswerExplanation = "Password managers keep your credentials encrypted and reduce password reuse.",
                Choices = new()
                {
                    "It securely stores and generates strong passwords for all your accounts.",
                    "It saves all your passwords in a Word document on your desktop.",
                    "It automatically logs you into every website, even unknown ones.",
                    "It reminds you of your pet’s name for every password reset."
                }
            },
            new()
            {
                Question = "Which of the following makes a password stronger?",
                CorrectAnswer = "Using 12+ characters with mixed case, numbers, and symbols.",
                FeedbackPrefix = "Strong passwords should be long and use a variety of characters.",
                AnswerExplanation = "Long, complex passwords are harder for attackers to crack or guess.",
                Choices = new()
                {
                    "Using 12+ characters with mixed case, numbers, and symbols.",
                    "Using only uppercase letters because they look secure.",
                    "Using your birthday and favorite color — easy to remember!",
                    "Writing 'password123' with extra confidence."
                }
            },
            new()
            {
                Question = "What is phishing?",
                CorrectAnswer = "A scam where attackers pose as trusted sources to steal your data.",
                FeedbackPrefix = "Phishing attacks try to trick you into giving up sensitive information.",
                AnswerExplanation = "Phishing uses fake identities to manipulate people into revealing personal info.",
                Choices = new()
                {
                    "A scam where attackers pose as trusted sources to steal your data.",
                    "Clicking fun links your friends send you.",
                    "Hackers who fish for Wi-Fi signals.",
                    "When someone emails you asking if you want to buy actual fish."
                }
            },
            new()
            {
                Question = "Why should you avoid using public/shared computers to log into accounts?",
                CorrectAnswer = "They may store your passwords insecurely or have malware.",
                FeedbackPrefix = "Public computers may have malware or insecure settings that can steal your info.",
                AnswerExplanation = "You can’t trust security or privacy on shared systems.",
                Choices = new()
                {
                    "They may store your passwords insecurely or have malware.",
                    "They can connect to Wi-Fi without a password.",
                    "Public computers are just slower.",
                    "They're haunted by ghosts of bad passwords."
                }
            },
            new()
            {
                Question = "Why should you check email sender addresses carefully?",
                CorrectAnswer = "Attackers often use addresses that look similar to trusted sources.",
                FeedbackPrefix = "Phishing emails often use slightly fake email addresses.",
                AnswerExplanation = "Attackers spoof legitimate email domains to trick users into clicking.",
                Choices = new()
                {
                    "Attackers often use addresses that look similar to trusted sources.",
                    "To see if the sender used emojis.",
                    "So you can block anyone with 'noreply' in the name.",
                    "Because it’s fun to judge their username choices."
                }
            },
            new()
            {
                Question = "Which website helps you check if your email was in a data breach?",
                CorrectAnswer = "https://haveibeenpwned.com/",
                FeedbackPrefix = "HaveIBeenPwned is a trusted site for checking email breaches.",
                AnswerExplanation = "This site lets you check if your credentials have been leaked online.",
                Choices = new()
                {
                    "https://haveibeenpwned.com/",
                    "https://isthisphishingorwhat.net",
                    "https://myemailsarefine.org",
                    "https://definitelynotbreached.lol"
                }
            },
            new()
            {
                Question = "What should you do before opening files from a USB drive?",
                CorrectAnswer = "Scan the USB for malware using antivirus software.",
                FeedbackPrefix = "USB drives can carry malware — always scan before opening.",
                AnswerExplanation = "USBs can spread malware if opened without scanning.",
                Choices = new()
                {
                    "Scan the USB for malware using antivirus software.",
                    "Plug it in and open everything fast.",
                    "Delete all files to be safe.",
                    "Blow on the USB like it’s an old video game cartridge."
                }
            },
            new()
            {
                Question = "Why is WEP encryption not recommended for Wi-Fi?",
                CorrectAnswer = "It’s outdated and easily hackable.",
                FeedbackPrefix = "WEP is an insecure, outdated Wi-Fi encryption method.",
                AnswerExplanation = "WEP has serious security flaws that are easily exploited by attackers.",
                Choices = new()
                {
                    "It’s outdated and easily hackable.",
                    "It’s too complicated for modern routers.",
                    "It causes slow internet speeds.",
                    "It stands for 'Wi-Fi Eats Passwords.'"
                }
            },
            new()
            {
                Question = "What’s a passphrase?",
                CorrectAnswer = "A long phrase like 'Coffee$Bicycle$Planet!' that’s secure and easier to remember.",
                FeedbackPrefix = "Passphrases are long, memorable, and secure.",
                AnswerExplanation = "Passphrases combine length and complexity in a memorable format.",
                Choices = new()
                {
                    "A long phrase like 'Coffee$Bicycle$Planet!' that’s secure and easier to remember.",
                    "A secret question answer.",
                    "A password that ends with a period.",
                    "A spell you shout when you log in."
                }
            },
            new()
            {
                Question = "What’s a good practice for web browsing privacy?",
                CorrectAnswer = "Use HTTPS websites and avoid unknown downloads.",
                FeedbackPrefix = "Looking for HTTPS and avoiding shady downloads helps you avoid many web-based threats.",
                AnswerExplanation = "HTTPS ensures encrypted communication and downloading only from trusted sources reduces risk.",
                Choices = new()
                {
                    "Use HTTPS websites and avoid unknown downloads.",
                    "Use only incognito mode and leave cookies on.",
                    "Only browse at night so hackers can’t see you.",
                    "Whisper your passwords into the mouse before clicking."
                }
            },
            new()
            {
                Question = "Why use a guest network at home?",
                CorrectAnswer = "To keep visitors from accessing your main devices or files.",
                FeedbackPrefix = "Guest networks isolate visitors from your devices and data, reducing risk.",
                AnswerExplanation = "Guest networks limit exposure by segmenting visitor traffic from your primary devices.",
                Choices = new()
                {
                    "To keep visitors from accessing your main devices or files.",
                    "So guests get slower Wi-Fi.",
                    "So you can charge them for internet.",
                    "Because it makes them feel more welcome."
                }
            },
            new()
            {
                Question = "Which tool checks the strength of your password?",
                CorrectAnswer = "https://bitwarden.com/password-strength/",
                FeedbackPrefix = "Bitwarden’s password checker helps you test how strong your passwords really are.",
                AnswerExplanation = "This tool evaluates password length and complexity to assess security.",
                Choices = new()
                {
                    "https://bitwarden.com/password-strength/",
                    "https://passwordsarecool.com",
                    "https://guessmypassword.net",
                    "https://passwordmuscleflex.zone"
                }
            },
            new()
            {
                Question = "What is ‘spear phishing’",
                CorrectAnswer = "A highly targeted phishing attack using personal details.",
                FeedbackPrefix = "Spear phishing uses personal details to make fake emails look real and convincing.",
                AnswerExplanation = "Spear phishing is customized to you, making it much harder to detect.",
                Choices = new()
                {
                    "A highly targeted phishing attack using personal details.",
                    "A hacker that pretends to be your friend.",
                    "Phishing with long emails.",
                    "When pirates send emails with actual spears in them."
                }
            },
            new()
            {
                Question = "What does 'hovering over a link' do?",
                CorrectAnswer = "Lets you see where the link will actually take you before clicking.",
                FeedbackPrefix = "Hovering your mouse over a link lets you preview its real destination URL.",
                AnswerExplanation = "Hovering reveals the true link, helping spot fake or malicious destinations.",
                Choices = new()
                {
                    "Lets you see where the link will actually take you before clicking.",
                    "Automatically previews the web page.",
                    "Sends the link to antivirus instantly.",
                    "Increases your chances of flight."
                }
            }
        });
            #endregion

        }// End LoadData()


        public void ShuffleAll() // (Code Monkey, 2024)
        {
            EasyQuestions = EasyQuestions.OrderBy(q => Guid.NewGuid()).ToList();
            HardQuestions = HardQuestions.OrderBy(q => Guid.NewGuid()).ToList();
        }
    }



}
