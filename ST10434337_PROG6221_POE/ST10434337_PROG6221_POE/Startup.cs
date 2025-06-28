using System.Windows;
using System.Windows.Media;

namespace ST10434337_PROG6221_POE
{
    public static class Startup
    {
        // soundplayer didnt work
        private static readonly MediaPlayer _mediaPlayer = new MediaPlayer(); // (The WPF Tutorial, n.d.)

        public static string AskUserName()
        {
            string name = "";

            do
            {
                // Use a simple dialog to prompt user for their name 
                name = Microsoft.VisualBasic.Interaction.InputBox(
                    "Welcome! What is your name?",
                    "User Setup",
                    "").Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Name cannot be empty. Please try again.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    continue;
                }
                if (name.Length < 3 || name.Length > 30)
                {
                    MessageBox.Show("Please use 3 - 30 characters. Please try again.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    continue;
                }
                if (name.Equals("bytegyver", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Nice try! That name is reserved. Please try again.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    continue;
                }
                //Break only when passes on each attempt
                break;
            }
            while (true);

            return name;
        }// End AskUserName()



        // Play Welcome Message After entered UserName
        public static void PlayWelcomeSound()
        {
            try
            {
                var soundUri = new Uri("Assets/WelcomeSound.wav", UriKind.Relative);
                _mediaPlayer.Open(soundUri);
                _mediaPlayer.Play();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Audio error: {ex.Message}");
            }
        }



        public static string WelcomeAscii()
        {
            //Ascii Banner
            return @"
 ____        _        ____                      
| __ ) _   _| |_ ___ / ___|_   ___   _____ _ __ 
|  _ \| | | | __/ _ \ |  _| | | \ \ / / _ \ '__|
| |_) | |_| | ||  __/ |_| | |_| |\ V /  __/ |   
|____/ \__, |\__\___|\____|\__, | \_/ \___|_|   
 ____  |___/               |___/                
/ ___|  ___  ___ _   _ _ __(_) |_ _   _         
\___ \ / _ \/ __| | | | '__| | __| | | |        
 ___) |  __/ (__| |_| | |  | | |_| |_| |        
|____/ \___|\___|\__,_|_|  |_|\__|\__, |        
                                  |___/       
                                                                 
    Cybersecurity Awareness Assistant
"; // (Patorjk.com, n.d)

        }// End WelcomeAscii()

    }// End Class
}//End Namesapce
