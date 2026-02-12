using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EnglishPlacementApp
{
    class Program
    {
        // Relative paths ensure it works on any PC
        static string questionFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "questions.csv");
        static string scoreFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "scores.txt");

        static void Main(string[] args)
        {
            // Requirement 15: Sentinel/Flag
            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== ENGLISH LEARNING CENTER ===");
                Console.WriteLine("1. Start Placement Quiz");
                Console.WriteLine("2. View High Scores (Sorted)");
                Console.WriteLine("3. Search for Student Result");
                Console.WriteLine("4. Admin: Add/Generate Questions");
                Console.WriteLine("5. Exit");
                Console.Write("\nSelect an option: ");
                
                string choice = Console.ReadLine();

                switch (choice) // Requirement 5: Complex Selection
                {
                    case "1": RunFullQuiz(); break;
                    case "2": ShowLeaderboard(); break;
                    case "3": SearchScore(); break;
                    case "4": AdminMenu(); break;
                    case "5": running = false; break;
                    default: Console.WriteLine("Invalid choice. Press any key..."); Console.ReadKey(); break;
                }
            }
        }

        #region Quiz Logic
        static void RunFullQuiz()
        {
            var questions = LoadFromCSV();
            if (questions.Count == 0) return;

            int score = 0;
            foreach (var q in questions)
            {
                Console.Clear();
                Console.WriteLine(q.Text);
                for (int i = 0; i < q.Options.Length; i++)
                    Console.WriteLine($"{i + 1}. {q.Options[i]}");

                Console.Write("\nYour Answer: ");
                if (int.TryParse(Console.ReadLine(), out int ans))
                {
                    if (ans - 1 == q.CorrectIndex) score++;
                }
            }

            Console.WriteLine($"\nQuiz Complete! Your Score: {score}/{questions.Count}");
            Console.Write("Enter your name to save results: ");
            string name = Console.ReadLine();
            SaveScore(name, score);
        }

        static List<Question> LoadFromCSV()
        {
            var list = new List<Question>();
            if (!File.Exists(questionFile))
            {
                Console.WriteLine("Error: questions.csv missing. Add questions in Admin menu first.");
                Console.ReadKey();
                return list;
            }

            var lines = File.ReadAllLines(questionFile);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('|');
                if (parts.Length == 3)
                    list.Add(new Question(parts[0], parts[1].Split(','), int.Parse(parts[2])));
            }
            return list;
        }
        #endregion

        #region Admin Tools
        static void AdminMenu()
        {
            Console.Clear();
            Console.WriteLine("--- ADMIN PANEL ---");
            Console.WriteLine("1. Manually Add New Question");
            Console.WriteLine("2. Auto-Generate Grammar Question");
            Console.WriteLine("3. Back to Main Menu");
            
            string choice = Console.ReadLine();
            if (choice == "1") AddQuestionManual();
            else if (choice == "2") AutoGenerateQuestion();
        }

        static void AddQuestionManual()
        {
            Console.Write("Enter Question: ");
            string q = Console.ReadLine();
            Console.Write("Enter 4 options (comma separated): ");
            string opt = Console.ReadLine();
            Console.Write("Enter Correct Index (0-3): ");
            string idx = Console.ReadLine();

            File.AppendAllText(questionFile, $"{q}|{opt}|{idx}{Environment.NewLine}");
            Console.WriteLine("Question saved! Press any key...");
            Console.ReadKey();
        }

        static void AutoGenerateQuestion()
        {
            // Logic-based generation (Requirement 14)
            string[] subjects = { "The student", "She", "He", "My teacher" };
            Random rng = new Random();
            string sub = subjects[rng.Next(subjects.Length)];

            string questionText = $"{sub} ___ English every single day.";
            string options = "study,studies,studying,studied";
            int correctIdx = 1; // "studies" is correct for all these subjects

            File.AppendAllText(questionFile, $"{questionText}|{options}|{correctIdx}{Environment.NewLine}");
            Console.WriteLine($"Generated and added: {questionText}");
            Console.ReadKey();
        }
        #endregion

        #region Scores & Searching
        static void ShowLeaderboard()
        {
            if (!File.Exists(scoreFile)) { Console.WriteLine("No scores yet."); Console.ReadKey(); return; }

            var scores = File.ReadAllLines(scoreFile).ToList();

            // Requirement 11: Sorting (Bubble Sort/Selection Sort Style)
            for (int i = 0; i < scores.Count - 1; i++)
            {
                for (int j = i + 1; j < scores.Count; j++)
                {
                    int sA = int.Parse(scores[i].Split(',')[1]);
                    int sB = int.Parse(scores[j].Split(',')[1]);
                    if (sB > sA)
                    {
                        var temp = scores[i];
                        scores[i] = scores[j];
                        scores[j] = temp;
                    }
                }
            }

            Console.WriteLine("\n--- LEADERBOARD (Ranked) ---");
            foreach (var s in scores) Console.WriteLine(s.Replace(",", ": "));
            Console.ReadKey();
        }

        static void SearchScore()
        {
            if (!File.Exists(scoreFile)) return;
            Console.Write("Enter student name to search: ");
            string target = Console.ReadLine().ToLower();
            
            // Requirement 12: Searching
            var lines = File.ReadAllLines(scoreFile);
            var found = lines.Where(l => l.ToLower().Contains(target)).ToList();

            if (found.Any()) found.ForEach(Console.WriteLine);
            else Console.WriteLine("No records found.");
            Console.ReadKey();
        }

        static void SaveScore(string name, int score) => File.AppendAllText(scoreFile, $"{name},{score}\n");
        #endregion
    }

    class Question
    {
        public string Text { get; set; }
        public string[] Options { get; set; }
        public int CorrectIndex { get; set; }
        public Question(string t, string[] o, int c) { Text = t; Options = o; CorrectIndex = c; }
    }
}