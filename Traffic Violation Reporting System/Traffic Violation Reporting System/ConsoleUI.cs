using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TrafficViolationReporting
{
    public static class ConsoleUI
    {
        public static void Header(string title)
        {
            Console.Clear();
            Console.WriteLine(new string('*', 66));
            Console.WriteLine("  " + title);
            Console.WriteLine(new string('*', 66));
        }
        public static string ReadRequired(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (input != "") return input;
                Console.WriteLine("  Input cannot be empty. Please try again.");
            }
        }
        public static int ReadMenuChoice(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (int.TryParse(input, out int choice) && choice >= min && choice <= max)
                    return choice;
                Console.WriteLine($"  Please enter a number from {min} to {max}.");
            }
        }

        public static bool Confirm(string prompt)
        {
            while (true)
            {
                Console.Write(prompt + " (Y/N): ");
                string answer = (Console.ReadLine() ?? "").Trim().ToUpper();
                if (answer == "Y") return true;
                if (answer == "N") return false;
                Console.WriteLine("  Please enter Y or N.");
            }
        }
        public static int ChooseIndex(string title, IList<string> options)
        {
            Console.WriteLine();
            Console.WriteLine(title);
            for (int i = 0; i < options.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {options[i]}");
            }
            return ReadMenuChoice("Enter choice: ", 1, options.Count) - 1;
        }

        public static string ChooseFromList(string title, IList<string> options)
        {
            return options[ChooseIndex(title, options)];
        }

        public static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }
        public static string Fit(string text, int width)
        {
            text ??= "";
            if (text.Length <= width) return text.PadRight(width);
            return text.Substring(0, width - 3) + "...";
        }
        public static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            StringBuilder sb = new StringBuilder();
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (sb.Length > 0)
                    {
                        sb.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    sb.Append(key.KeyChar);
                    Console.Write('*');
                }
            }
            return sb.ToString();
        }
        public static string ReadNewPassword()
        {
            while (true)
            {
                string first = ReadPassword("New password (at least 6 characters): ");
                if (first.Length < 6)
                {
                    Console.WriteLine("  Password is too short.");
                    continue;
                }
                string second = ReadPassword("Confirm password: ");
                if (first != second)
                {
                    Console.WriteLine("  Passwords do not match. Try again.");
                    continue;
                }
                return first;
            }
        }
        public static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.WriteLine();
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (input.Equals("now", StringComparison.OrdinalIgnoreCase)) return DateTime.Now;

                if (DateTime.TryParseExact(input, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime result))
                {
                    if (result <= DateTime.Now) return result;
                    Console.WriteLine("  The date and time cannot be in the future.");
                }
                else
                {
                    Console.WriteLine("  Invalid format. Use yyyy-MM-dd HH:mm (e.g. 2026-10-28 07:45) or type 'now'.");
                }
            }
        }

        public static void PrintPaged(List<string> lines, int pageSize = 25)
        {
            for (int i = 0; i < lines.Count; i++)
            {
                Console.WriteLine(lines[i]);
                if ((i + 1) % pageSize == 0 && i + 1 < lines.Count)
                {
                    Console.Write("  -- Press Enter for more --");
                    Console.ReadLine();
                }
            }
        }

        public static void PrintReportTable(List<Report> list)
        {
            List<string> lines = new List<string>();
            lines.Add($"  {Fit("ID", 6)}{Fit("Date & Time", 17)}{Fit("Plate", 11)}{Fit("Barangay", 19)}{Fit("Violation", 25)}Status");
            lines.Add("  " + new string('-', 88));
            foreach (Report r in list)
            {
                lines.Add($"  {Fit(r.ReportId.ToString(), 6)}{Fit(r.OccurredAt.ToString("yyyy-MM-dd HH:mm"), 17)}" +
                          $"{Fit(r.PlateNumber, 11)}{Fit(r.Barangay, 19)}{Fit(r.ViolationType, 25)}{r.Status}");
            }
            PrintPaged(lines);
        }
    }
}
