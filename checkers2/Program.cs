using System;

class SimpleCheckers
{
    static char[,] board = new char[8, 8];
    static bool playerOneTurn = true;

    static void Main()
    {
        InitializeBoard();

        while (true)
        {
            Console.Clear();
            PrintBoard();

            Console.WriteLine(playerOneTurn ? "Player 1 (x) turn" : "Player 2 (o) turn");

            Console.Write("From Row: ");
            int fromRow = ReadNumber();

            Console.Write("From Column: ");
            int fromCol = ReadNumber();

            Console.Write("To Row: ");
            int toRow = ReadNumber();

            Console.Write("To Column: ");
            int toCol = ReadNumber();

            if (InsideBoard(fromRow, fromCol) && InsideBoard(toRow, toCol))
            {
                char piece = board[fromRow, fromCol];

                
                if (playerOneTurn && piece != 'x')
                {
                    Console.WriteLine("You must move your own piece (x). Press any key...");
                    Console.ReadKey();
                    continue;
                }

                if (!playerOneTurn && piece != 'o')
                {
                    Console.WriteLine("You must move your own piece (o). Press any key...");
                    Console.ReadKey();
                    continue;
                }

                
                board[toRow, toCol] = piece;
                board[fromRow, fromCol] = '.';

               
                playerOneTurn = !playerOneTurn;
            }
            else
            {
                Console.WriteLine("Invalid position. Press any key...");
                Console.ReadKey();
            }
        }
    }

    static void InitializeBoard()
    {
        
        for (int row = 0; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                board[row, col] = '.';
            }
        }

        
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                if ((row + col) % 2 == 1)
                {
                    board[row, col] = 'o';
                }
            }
        }

        
        for (int row = 5; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                if ((row + col) % 2 == 1)
                {
                    board[row, col] = 'x';
                }
            }
        }
    }

    static void PrintBoard()
    {
        Console.WriteLine("    0 1 2 3 4 5 6 7");
        Console.WriteLine("   -----------------");

        for (int row = 0; row < 8; row++)
        {
            Console.Write(row + " | ");
            for (int col = 0; col < 8; col++)
            {
                Console.Write(board[row, col] + " ");
            }
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("x = Player 1");
        Console.WriteLine("o = Player 2");
        Console.WriteLine(". = empty");
    }

    static int ReadNumber()
    {
        int number;
        while (!int.TryParse(Console.ReadLine(), out number) || number < 0 || number > 7)
        {
            Console.Write("Enter a number between 0 and 7: ");
        }
        return number;
    }

    static bool InsideBoard(int row, int col)
    {
        return row >= 0 && row < 8 && col >= 0 && col < 8;
    }
}