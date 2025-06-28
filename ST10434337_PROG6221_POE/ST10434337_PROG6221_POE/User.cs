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


    }
}
