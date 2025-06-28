using System;
using System.Collections.Generic;
using System.Linq;

namespace ST10434337_PROG6221_POE
{
    public enum GameMode
    {
        Easy,
        Hard
    }

    public class QuizManager
    {
        // Game state properties
        public GameMode CurrentMode { get; private set; }
        public bool IsExpectingAnswer { get; private set; }
        private int _currentScore;
        private int _currentQuestionIndex;
        private readonly Random _random = new();  // (Microsoft, 2024)
        private bool _gameActive = false;

        // Question pools
        private readonly List<EasyQuestion> _easyQuestions;
        private readonly List<HardQuestion> _hardQuestions;
        private List<HardQuestion> _currentHardQuestions = new();
        private List<EasyQuestion> _currentEasyQuestions = new();

        // Statistics tracking
        public int HighScoreEasy { get; private set; }
        public int HighScoreHard { get; private set; }
        public int TotalQuestionsAnswered { get; private set; }
        public int TotalQuestionsCorrect { get; private set; }
        public int TimesZeroHard { get; private set; }
        private int _consecutivePerfectScores = 0;




        // Constructor
        public QuizManager(List<EasyQuestion> easyQuestions, List<HardQuestion> hardQuestions)
        {
            _easyQuestions = easyQuestions;
            _hardQuestions = hardQuestions;

        } // End Constructor

        public void StartNewGame(GameMode mode)
        {
            CurrentMode = mode;
            _currentScore = 0;
            _currentQuestionIndex = 0;
            IsExpectingAnswer = true;
            _gameActive = true;

            // Shuffle and select 10 questions for the game
            if (mode == GameMode.Easy) // (Code Monkey, 2024)
            {
                _currentEasyQuestions = _easyQuestions
                    .OrderBy(q => _random.Next())
                    .Take(10)
                    .ToList();
            }
            else
            {
                _currentHardQuestions = _hardQuestions
                    .OrderBy(q => _random.Next())
                    .Take(10)
                    .ToList();
            }
        }// End StartNewGame() 


        public string GetNextQuestion() // (Code Monkey, 2024)
        { 
            if (CurrentMode == GameMode.Easy && _currentQuestionIndex < _currentEasyQuestions.Count)
            {
                var question = _currentEasyQuestions[_currentQuestionIndex];
                return $"🧠 Question {_currentQuestionIndex + 1}:\n" +
                       $"Answer 'True' or 'False' \n{question.Question}\n"; //Like Question 1: \n T/F \n Question...
            }

            if (CurrentMode == GameMode.Hard && _currentQuestionIndex < _currentHardQuestions.Count)
            {
                var question = _currentHardQuestions[_currentQuestionIndex];
                var choices = question.GetShuffledChoices();
                return $"🧠 Question {_currentQuestionIndex + 1}:\n" +
                       $"{question.Question}\n" +
                       $"A) {choices[0]}\nB) {choices[1]}\nC) {choices[2]}\nD) {choices[3]}\n" +
                       "(Reply with A, B, C, or D)";// Like Question 1: Question (A B C D) as \n and this line 
            }

            return GameOverMessage();

        }// End GetNextQuestion()

        public string ProcessAnswer(string input)
        {
            input = input.Trim().ToLower();
            string feedback;

            if (CurrentMode == GameMode.Easy) // True/False
            {
                var question = _currentEasyQuestions[_currentQuestionIndex];
                bool? userAnswer = input switch // (Code Monkey, 2024)
                {
                    "true" or "t" or "yes" => true,
                    "false" or "f" or "no" => false,
                    _ => null
                };

                if (userAnswer == null)
                {
                    return $"❗ Invalid input. Please answer 'true' or 'false'.\n\n{GetNextQuestion()}";
                }

                bool correct = userAnswer == question.AnswerIsTrue;
                UpdateStats(correct);

                feedback = correct
                    ? $"✅ Correct! {question.AnswerExplanation}"
                    : $"❌ Incorrect. {question.AnswerExplanation}";
            }
            else // Hard mode - Multipule Choice
            {
                var question = _currentHardQuestions[_currentQuestionIndex];
                int choiceIndex = input switch
                {
                    "a" => 0,
                    "b" => 1,
                    "c" => 2,
                    "d" => 3,
                    _ => -1
                };

                if (choiceIndex == -1)
                {
                    return $"❗ Invalid input. Please answer A, B, C, or D.\n\n{GetNextQuestion()}";
                }

                bool correct = question.IsCorrect(question.Choices[choiceIndex]);
                UpdateStats(correct);

                if (!correct && _currentQuestionIndex == _currentHardQuestions.Count - 1 && _currentScore == 0)
                {
                    TimesZeroHard++;
                }

                feedback = correct
                    ? $"✅ Correct! {question.AnswerExplanation}"
                    : $"❌ Incorrect. {question.AnswerExplanation}";
            }

            _currentQuestionIndex++;
            IsExpectingAnswer = _currentQuestionIndex < 10;

            return IsExpectingAnswer
                ? $"{feedback}\n\n{GetNextQuestion()}"
                : $"{feedback}\n\n{GameOverMessage()}";
        
        }// End ProcessAnswer()

        private void UpdateStats(bool correct)
        {
            TotalQuestionsAnswered++;
            if (correct)
            {
                _currentScore++;
                TotalQuestionsCorrect++;
            }
        }// End UpdateStats()


        // GameOver when answered all 10 Questions
        public string GameOverMessage()
        {
            string result = $"--- Game Over ---\nYou scored {_currentScore}/10.\n";

            if (CurrentMode == GameMode.Easy)
            {
                if (_currentScore > HighScoreEasy)
                {
                    HighScoreEasy = _currentScore;
                }
                result += GetEasyModeFeedback(_currentScore);
            }
            else
            {
                if (_currentScore > HighScoreHard)
                {
                    HighScoreHard = _currentScore;
                }
                result += GetHardModeFeedback(_currentScore);
            }

            IsExpectingAnswer = false;
            _gameActive = false;
            return result;

        }//End GameOverMessage()

        // End of Game round Feedback per score for EasyMode
        private string GetEasyModeFeedback(int score) 
        {
            if (score >= 8) return "Great job! 🔐 You've got a solid grip on the basics — like a secure password, your knowledge is strong and reliable 💪💻 Keep it up!";
            if (score >= 6) return "Almost there! 🔍 You're definitely picking up the core concepts — just a few slips, but you're on the right track. Keep asking questions, and you'll be locking things down like a pro! 🔐✅";
            return "Only a few correct? That's okay! Every expert started somewhere. Ask me anything you're unsure about — let's secure that knowledge one answer at a time 🔐👍";
        }//End GetEasyModeFeedback()

        // End of Game round Feedback per score for HardMode
        private string GetHardModeFeedback(int score)
        {
            if (score == 10)
            {
                _consecutivePerfectScores++;
                if (_consecutivePerfectScores == 2)
                    return "PERFECTION UNLOCKED! 10/10 like a true cyber sentinel! You've patched every vulnerability, blocked every exploit — total DOMINATION 💥👑⚡\nTwo perfect scores back-to-back? You're either a SOC wizard... or the quiz has met its match. 🧠💻";
                if (_consecutivePerfectScores >= 3)
                    return "PERFECTION UNLOCKED! 10/10 like a true cyber sentinel! You've patched every vulnerability, blocked every exploit — total DOMINATION 💥👑⚡\nOkay, we've checked the logs... and yeah, you just 3x 10/10'd this thing. Either you're an AI... or you're The One. Welcome to the mainframe, legend 👓💾";
                return "PERFECTION UNLOCKED! 10/10 like a true cyber sentinel! You've patched every vulnerability, blocked every exploit — total DOMINATION 💥👑⚡";
            }
            if (score == 9) return "9/10?! That's near-breach detection level reflexes! One more right and you're basically a human IDS 👀💻";
            if (score == 8) return "8/10! You're cracking codes and spotting threats like a rising analyst. The firewall is strong with this one 🔒🔥";
            if (score == 0)
            {
                // Zero message Easter Egg
                var zeroMessages = new[]
                {
                    "0 out of 10?! 👀 Someone left their brain on airplane mode. You might've just DDoS'd your own score 💀💾",
                    "Zero? Either you're testing our security... or you're a rogue script. In any case: Access denied with style 😎🚫",
                    "Not a single correct answer. Statistically impressive! You've discovered the mythical Full Breach Ending. The dark web salutes you 😂🕶️"
                };
                return zeroMessages[_random.Next(zeroMessages.Length)];
            }
            if (score <= 5) return "Hey, we all start somewhere! 🧠🔓 Looks like some cyber threats snuck past your firewall this time — but don't stress. Every good hacker started out confused by phishing links.";
            return "You're holding your own in the cyber trenches! ⚔️🖥️ Not bad at all — you're spotting the scams, dodging the malware, and protecting your digital perimeter.";
        }//End GetHardModeFeedback()


        public string GetStats()
        {
            double average = TotalQuestionsAnswered > 0
                ? (TotalQuestionsCorrect / (double)TotalQuestionsAnswered) * 100
                : 0;

            return $"📊 Your Stats:\n" +
                   $"Easy High Score: {HighScoreEasy}\n" +
                   $"Hard High Score: {HighScoreHard}\n" +
                   $"Total Answered: {TotalQuestionsAnswered}\n" +
                   $"Correct Answers: {TotalQuestionsCorrect}\n" +
                   $"Accuracy: {average:F1}%\n" +
                   $"Times Scored 0 in Hard Mode: {TimesZeroHard}";
        }//End GetStats()


        public void ResetGameState()
        {
            IsExpectingAnswer = false;
            _currentQuestionIndex = 0;
            _currentScore = 0;

        }// End ResetGameState()



    }//End Class

   }// End NameSpace

