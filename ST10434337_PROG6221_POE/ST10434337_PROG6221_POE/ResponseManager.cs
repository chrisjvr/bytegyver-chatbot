using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10434337_PROG6221_POE
{
    // Holds all bot responces like menues, facts, quiz questions etc
    public class ResponseManager
    {
        /*can you give me a list of 5 topics that are relevant to cover I have hacked, passwords, phising scams, malware, privacy, browsing*/

        private readonly Dictionary<string, List<string>> _topicResponses;  // (Microsoft, 2024)

        private readonly User _user;

        public ResponseManager(User user)
        {
            // Set same instance of user as in BotBrain.cs/MainWindow.xaml.cs
            _user = user;


            // Initialize Dictonary with responses
            _topicResponses = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase) // (Microsoft, 2024)
            {
                ["password"] = new List<string>
                {

                    "Create strong passwords with at least 12 characters. Mix uppercase & lowercase letters, numbers, and symbols.",
                    "Use different passwords for every account to limit breach damage.",
                    "Avoid using personal information like birthdays or pet names in passwords.",
                    "Consider using a password manager like Bitwarden or 1Password to generate and store passwords securely.",
                    "Enable two-factor authentication (2FA) on important accounts like email and banking.",
                    "Use passphrases like 'Coffee$Bicycle$Planet!' for both strength and memorability.",
                    "Consider Checking how strong your current password is at: https://bitwarden.com/password-strength/",
                    "Check if your email has been in a data-breach: https://haveibeenpwned.com/  \n If they are it is likely that your passwords were compromised, update your passwords immediately!",
                    "Generate yourself a strong password or passphrase here: https://bitwarden.com/password-generator/"

                },
                ["malware"] = new List<string>
                {
                    "Malware is malicious software designed to harm devices or steal data. Common types include viruses, worms, and trojans.",
                    "Keep your operating system and software updated to patch security vulnerabilities that malware exploits.",
                    "Never open email attachments from unknown senders as they may contain malware.",
                    "Use reputable antivirus software and perform regular system scans. Free options like Windows Defender provide basic protection.",
                    "Be cautious with USB drives - scan them before opening files as they can spread malware between devices.",
                    "Enable 'Show file extensions' in Windows to spot disguised malware files (e.g., 'document.pdf.exe').",
                    "Consider checking for malware on your computer download and use the malwarebytes device scan tool: https://www.malwarebytes.com/",
                    "Consider testing suspicious files with VirusTotal: https://www.virustotal.com/"

                },
                ["network"] = new List<string>
                {
                    "Always use WPA2 or WPA3 encryption on your Wi-Fi network - never use these WEP encryption or ‘Open’ Wi-Fi.",
                    "Change your router’s default admin password to something strong and unique as they're publicly known.",
                    "Disable WPS (Wi-Fi Protected Setup) it’s easy to hack." ,
                    "Create a separate guest network for visitors to isolate them from your main devices and files.",
                    "Enable firewall protection on both your router and individual devices for layered security.",
                    "Monitor connected devices regularly and investigate any unknown devices on your network.",
                    "If you want to do a deep dive of what packets(data) gets sent across your Wi-Fi, consider checking our wireshark: https://www.wireshark.org/download.html",
                    "Consider using a VPN (Virtual Private Network) which is a tool that creates a secure encrypted tunnel when you connect to the internet. Consider looking at this comparison guide to find one for you: https://thatoneprivacysite.net/vpn-comparison-chart/"

                },
                ["phishing"] = new List<string>
                {
                    "Phishing is when criminals pretend to be trusted entities to steal your information.",
                    "Always check sender email addresses. Look for slight misspellings like 'amaz0n.com'.",
                    "Legitimate companies will never ask for passwords via email.",
                    "Watch for urgent language like 'Your account will be closed!'. This is a common trick to rush you into giving Threat Actors your information.",
                    "Hover over links before clicking to see the real destination URL.",
                    "When scammers target your email by sending out fraudulent messages posing as legitimate companies, this is phishing.",
                    "See if you can distinguish between legitimate emails and phishing scams, keep your eyes sharp for these tricks!\n" +
                    "Take Google's phishing quiz: https://phishingquiz.withgoogle.com/",
                    "When cybercriminals use your personal details (e.g., job title, employer, contacts) to craft highly targeted scams, it’s called spear phishing. " +
                    "These attacks mimic trusted sources to trick you into revealing passwords, money, or data.",
                    "Here is an example of how a spear phishing attack would look like, avoid clicking on suspicious links like this! \n" +
                    "Hi {userName},\nI noticed your recent promotion at [Your Company]. \n " +
                    "Click [here] to review your updated benefits, action required by your manager.\n" +
                    "(Link leads to a fake HR portal designed to steal credentials.)"

                },
                ["privacy"] = new List<string>
                {
                    "Review app permissions regularly on your phone. Disable access to contacts, location, or camera for apps that don't need them.",
                    "Use private/incognito mode when browsing to limit cookie tracking, but remember it doesn't make you anonymous.",
                    "Be cautious about sharing personal information online, always assume anything you post could become public permanently.",
                    "Enable two-factor authentication (2FA) on all important accounts to prevent unauthorized access to your private data.",
                    "Use encrypted messaging apps like Signal for sensitive conversations instead of standard SMS or email.",
                    "Check your privacy settings on social media monthly - limit posts to 'Friends Only' and disable facial recognition.",
                    "For maximum privacy, use these vetted tools to protect your digital life: https://www.privacytools.io/",
                    "Discover and manage your digital footprint, see what Google has collected about you: https://myactivity.google.com/",
                    "Take control of your online presence with professional data removal services: https://www.abine.com/deleteme/",
                    "Test your browser for tracking vulnerabilities and leaks: https://coveryourtracks.eff.org/"

                },
                ["browsing"] = new List<string> 
                {
                    "Avoid downloading files from untrusted sources.",
                    "Always check for 'HTTPS://' and the padlock icon before entering any sensitive information.",
                    "Update your browser weekly. Outdated versions have known security holes hackers exploit.",
                    "Never click 'Remember Password' on public or shared computers, it stores them unencrypted.",
                    "Clear cookies and cache regularly to remove tracking data.",
                    "Disable auto-fill for sensitive information like credit card numbers.",
                    "Install uBlock Origin (https://ublockorigin.com/) to block malicious ads and trackers.",
                    "Enable 'Enhanced Tracking Protection' in Firefox or 'Strict' mode in Chrome for privacy.",
                    "Use separate browser profiles (Chrome) or containers (Firefox) for work/personal/shopping.",
                    "Test your browser security: https://browserleaks.com/",
                    "Test your browser for tracking vulnerabilities and leaks: https://coveryourtracks.eff.org/"

                }
            }; // End _topicResponses instanciation 

            // Continue Constructor -------------------------------


        } // End Constructor


        // P2 Q2
        public string GetResponse(string topic)
        {
            // Check doent if topic exists in dictionary 
            if (!_topicResponses.ContainsKey(topic))
                return string.Empty;

            // Get the list of responses for the given topic
            var responses = _topicResponses[topic];

            // Select a random response
            var random = new Random(); // (Microsoft, 2024)
            string chosenResponse = responses[random.Next(responses.Count)];

            // Replace any "{userName}" placeholders with actual user name
            return chosenResponse.Replace("{userName}", _user.Name);
        }


        // Help Menu Text
        public string HelpMessage()
        {
            return @"
    🛠 ByteGyver Help Menu 🛠        

    👉 What I Can Do:
    - Ask cybersecurity questions (e.g., 'How to make strong passwords?')
    - Task management (see 📝 Task Commands below)
    - Play cybersecurity quiz ('start game')
    - Type 'help' any time to see this menu again.

------------------------------------------------
    🧠 Topics I Can Chat About:
------------------------------------------------
    🔐 Keeping Your Accounts Safe
    (strong passwords, login tips, 2FA)

    📧 Spotting Scams & Fake Emails
    (phishing tricks, suspicious messages, staying sharp)

    🌍 Browsing the Web Safely
    (safe websites, secure connections, private browsing)

    🙈 Protecting Your Personal Info
    (online privacy, app permissions, sharing smart)

    🦠 Avoiding Viruses & Bad Apps
    (malware, antivirus basics, sketchy downloads)

    📶 Staying Safe on Wi-Fi
    (public networks, routers, guest Wi-Fi tips)
------------------------------------------------
     📝 Task Commands:
------------------------------------------------
• add task [title] - Add new task with prompts
• list tasks - Show all your tasks
• remove task [title] - Delete a task
• tasks due - Show overdue tasks
------------------------------------------------
------------------------------------------------

    👍 Want to try the quiz? Just say:
    'start game' or 'quiz time'

";
        }// End HelpMessage()
    }// End Class
}//End Namespace
