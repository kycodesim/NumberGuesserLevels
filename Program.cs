using System.Reflection;

class Guesser{
    static void Main()
    {
        Game();
    }

    static int correctNum;
    static int[] userGuesses = new int[10];
    static int numGuesses = 0;
    
    static void Game()
    {
        bool correct = false; //boolean that becomes true once the correct number is guessed
        int guess; //user input
        int maxAllowed; //becomes true when total guesses exceed allowed amount
        string level;
        Random genNum = new Random();
        correctNum = genNum.Next(1, 51);

        Console.WriteLine("Hello! I will generate a random number between 1- 50.");
        Console.WriteLine("Choose a difficulty level: Easy Medium Hard");
        level = Console.ReadLine() ?? "Easy";
        maxAllowed = checkLevel(level);
        Console.WriteLine($"Guess the correct number within {maxAllowed} attempts given provided hints.");

        do 
        {
            Console.Write("\nEnter your guess: ");
            if(Int32.TryParse(Console.ReadLine(), out guess))  //check if input is an integer
            {
                userGuesses[numGuesses] = guess;
                correct = checkGuess(guess);
                numGuesses++;
            }
            else
            {
                Console.WriteLine("Please enter an integer value.");
            }
            
        } 
        while(correct == false && numGuesses < maxAllowed);

        if(correct)
        {
            Console.WriteLine($"\nYou guessed the number {correctNum} correctly within {numGuesses} attempts!");
        }
        else
        {
            Console.WriteLine($"\nSorry, you did not guess correctly within {maxAllowed} attempts. Try again!");
        }

        Console.WriteLine("Your guesses were:");
        Console.Write("[ ");
        for(int i=0; i < numGuesses; i++)
        {
            Console.Write($"{userGuesses[i]} ");
        }
        Console.Write("]");
    }
    static int checkLevel(string difficulty)
    {
        difficulty = difficulty.Trim().ToLower();

        try{
            if(difficulty == "hard")
            {
                Console.WriteLine("Level: Hard");
                return 5;
            }
            else if (difficulty == "medium")
            {
                Console.WriteLine("Level: Medium");
                return 8;
            }
            else if (difficulty == "easy" || difficulty == "")
            {
                Console.WriteLine("Level: Easy");
                return 10;
            }
            else
            {
                throw new Exception("Invalid difficulty entered."); 
            }
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine("Defaulting to easy.");
            return 10;
        }  
    }
    static bool checkGuess(int input)
    {
        if(input == correctNum)
        {
            return true;
        }
        else
        {
            giveHint(input);
            return false;
        }
    }

    static void giveHint(int input)
    {
        string hint;

        if(input > correctNum)
        {
           hint = "Guess a lower number!";     
        }
        else
        {
            hint = "Guess a higher number!";   
        }

        Console.WriteLine(hint);
    }
}
