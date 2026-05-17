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
        int maxAllowed = 10; //becomes true when total guesses exceed allowed amount

        Console.WriteLine("Hello! I will generate a random number between 1- 50.");
        Console.WriteLine($"Guess the correct number within {maxAllowed} attempts given provided hints.");

        Random genNum = new Random();
        correctNum = genNum.Next(1, 51);

        do 
        {
            Console.Write("\nEnter your guess: ");
            guess = Convert.ToInt32(Console.ReadLine());
            userGuesses[numGuesses] = guess;
            correct = checkGuess(guess);
            numGuesses++;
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
