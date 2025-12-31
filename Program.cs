using System;

namespace Dice_Game
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Dice Game!");
            Console.WriteLine("You vs Computer.Higher roll wins.\n");
            //Random is a class in the System namespace that generates pseudo-random numbers.
            //new Random() creates a new instance of the Random class.
            //var rng declares a variable named rng and assigns it that new Random object.
            //The var keyword means the compiler infers the type automatically(so rng is of type Random).
            var rng = new Random();
            int playerScore = 0;
            int computerScore = 0;
            int round = 1;

            while (true)
            {
                Console.WriteLine($"--Round{round}--");
                Console.WriteLine("Press ENTER to roll the die(or type 'q' to quit): ");

                // Reads a line of input from the user.
                // '?.' prevents null reference errors if ReadLine returns null.

                String input = Console.ReadLine()?.Trim().ToLower();
                if (input == "q")
                {
                    break;
                }
                int playerRoll = rng.Next(1, 7);//1 to 6

                int computerRoll = rng.Next(1, 7);

                Console.WriteLine($"You rolled:{playerRoll}");
                Console.WriteLine($"Computer rolled :{computerRoll}");

                if (playerRoll > computerRoll)
                {
                    Console.WriteLine("You win this round!");

                    playerScore++;
                }
                else if (playerRoll < computerRoll)
                {
                    Console.WriteLine("Computer wins this round!");
                    computerScore++;

                }
                else
                {

                    Console.WriteLine("--It's a tie!");

                }
                Console.WriteLine($"Score=> You:{playerScore}|Computer :{computerScore}\n");
                round++;
            }
            Console.WriteLine("\n Game Over!");
            Console.WriteLine($"Final Score => You:{playerScore} | Computer :{computerScore}");

            if(playerScore> computerScore)
            {
                Console.WriteLine("You won the game!");
            }else if(playerScore< computerScore)
            {
                Console.WriteLine("Computer won the game!");
            }
            else
            {
                Console.WriteLine("It is an overall tie!");
            }
            Console.WriteLine("Press any key to exit...");

            Console.ReadKey();
        }
    }
}
