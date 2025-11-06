using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using static System.Net.Mime.MediaTypeNames;

namespace Methos_labo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ShowTitle();
            ShowIntro();
            StartGame();



        }
        public static void ShowTitle()
        {
            Console.Clear();
            Console.WriteLine(@"
 ___                         ___
| __|___ __ __ _ _ __  ___  | _ \___  ___ _ __
| _|(_-</ _/ _` | '_ \/ -_) |   / _ \/ _ \ '  \
|___/__/\__\__,_| .__/\___| |_|_\___/\___/_|_|_|
                |_|
================================================
");
        }

        public static void ShowIntro()
        {
            Console.WriteLine("Solve the puzzles before time runs out!");
            Console.WriteLine("Press enter to start your adventure...");
            Console.ReadLine();
        }

        public static void ShowColoredText(string text, ConsoleColor color, bool appendLine = false)
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            if (appendLine)
            {
                Console.WriteLine();
            }
            Console.ResetColor();
             
        }


        public static void ShowStatus(int timeLeft, bool keypadSolved, bool riddleSolved)
        {
            ShowColoredText($"Time left: {timeLeft} minutes", ConsoleColor.Blue, true);
            ShowColoredText($"Keypad: {(keypadSolved ? "solved" : "unsolved")}", ConsoleColor.Blue, true);
            ShowColoredText($"Riddle: {(riddleSolved ? "solved" : "unsolved")}", ConsoleColor.Blue, true);
            Console.WriteLine();
        }

        public static void ShowMenu()
        {
            ShowColoredText("Choose an action:", ConsoleColor.White, true);
            ShowColoredText("  1) Try keypad", ConsoleColor.White, true);
            ShowColoredText("  2) Solve riddle", ConsoleColor.White, true);
            ShowColoredText("  3) Open final door", ConsoleColor.White, true);
            ShowColoredText("  9) Give up", ConsoleColor.White, true);
            ShowColoredText("Your choice: ", ConsoleColor.White, false);
        }

        public static int ReadAction()
        {
            string input = Console.ReadLine();
            if (int.TryParse(input, out int choice))
            {
                return choice;
            }
            return -1;

        }
        
        public static int ApplyPenalty(int timeLeft, int penalty)
        {
            int newTime = timeLeft - penalty;
            if (newTime < 0)
            {
                newTime = 0;
            }
            ShowColoredText($"Time penalty: -{penalty} minute(s).", ConsoleColor.DarkYellow, true);
            return newTime;
        }

        public static bool TryKeypad()
        {

            ShowColoredText("Enter 3-digit keypad code: ", ConsoleColor.Magenta);
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int code))
            {
                ShowColoredText("InvalidCode( not a number): ", ConsoleColor.DarkRed, true);
                return false;
            }
            else if (code != 314)
            {
                ShowColoredText("wrong code: ", ConsoleColor.Red, true);
                return false;
            }
            else
            {
                ShowColoredText("keypad unlocked:", ConsoleColor.Green, true);
                return true;

            }
        }

        public static bool SolveRiddle()
        {
            ShowColoredText("Riddle: Speak friend and enter...", ConsoleColor.Magenta, true);
            ShowColoredText("Type the secret word: ", ConsoleColor.Magenta);

            string answer = Console.ReadLine();

            string cleaned = answer.Trim();

            if(cleaned.Equals("open-sesame" , StringComparison.OrdinalIgnoreCase))
            {
                ShowColoredText("The wall slides aside  ", ConsoleColor.Green, true);
                    return true;

            }
            else
            {
                ShowColoredText("the wall remains silent", ConsoleColor.Red, true );
                return false;
            }


           
        }
        static bool FinalDoor(bool kepradSolved, bool riddleSolved )
        {
            //TODO: Controleer keypadSolved en riddleSolved

            if( kepradSolved == false || !riddleSolved )
            {
                ShowColoredText("The final door wont budge, Solve the other puzzle first.", ConsoleColor.Red, true);
                return false;
            }
            
                ShowColoredText("Final number (1..5): ", ConsoleColor.Magenta);
            string input = Console.ReadLine();

            if(!int.TryParse(input, out int number))
            {
                ShowColoredText("That is not between 1 and 5", ConsoleColor.Red, true);
                return false;
            }
            else if(number != 3)
            {
                ShowColoredText("A buzz sound.. wrong ", ConsoleColor.Red, true);
                return false;
            }
            else
            {
                ShowColoredText("You hear the locks clicks..", ConsoleColor.Green, true);
                return true;
            }
            

        }

        public static void StartGame()
        {
            int timeLeft = 15;
            bool keypadSolved = false;
            bool riddleSolved = false;
            bool escaped= false;

            while(timeLeft > 0 && !escaped)

            {
                ShowTitle();
                ShowStatus(timeLeft, keypadSolved, riddleSolved);
                ShowMenu();
                int action = ReadAction();

                if (action == 1)
                { 
                    if(TryKeypad()==true)
                    {
                        keypadSolved = true;
                    }
                    else
                    {
                        timeLeft = ApplyPenalty(timeLeft, 2);
                    }

                }
                else if (action == 2)
                {
                    if (SolveRiddle() == true)
                    {
                        riddleSolved = true;
                    }
                    else
                    {
                        timeLeft = ApplyPenalty(timeLeft, 2);
                    }


                }
                else if (action == 3)
                {
                    if (FinalDoor(keypadSolved,riddleSolved) == true)
                    {
                        escaped = true;
                    }
                    else
                    {
                        timeLeft = ApplyPenalty(timeLeft, 1);
                    }



                }
                else if (action == 9)
                {
                    ShowColoredText("you give up...:(- ", ConsoleColor.Blue);
                    break; // while loop word beeindigd
                }
                else
                {
                    //ongeldige optie
                    timeLeft = ApplyPenalty(timeLeft, 2);
                }
                Console.ReadLine();



            }


            if(timeLeft <=0)
            {
                ShowColoredText("time is up..", ConsoleColor.Red, true);
            }
            if(escaped == true)
            {
                ShowColoredText("You escaped", ConsoleColor.DarkGreen, true);
                Console.ReadLine();
            }
            Console.WriteLine("Druk op enter om af te sluiten: ");
            Console.ReadLine();
        }

     







    }
}
