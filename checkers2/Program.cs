using System;

class CheckersGame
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

            if (HasWinner())
            {
                Console.WriteLine();
                if (CountPieces('x', 'X') == 0)
                    Console.WriteLine("Player 2 wins!");
                else
                    Console.WriteLine("Player 1 wins!");
                break;
            }

            Console.WriteLine();
            Console.WriteLine(playerOneTurn ? "Player 1 turn (x / X)" : "Player 2 turn (o / O)");

            Console.Write("Enter the row of the piece to move: ");
            int fromRow = ReadNumber();

            Console.Write("Enter the column of the piece to move: ");
            int fromCol = ReadNumber();

            Console.Write("Enter the destination row: ");
            int toRow = ReadNumber();

            Console.Write("Enter the destination column: ");
            int toCol = ReadNumber();

            if (IsValidMove(fromRow, fromCol, toRow, toCol))
            {
                MakeMove(fromRow, fromCol, toRow, toCol);
                playerOneTurn = !playerOneTurn;
            }
            else
            {
                Console.WriteLine("Invalid move. Press any key to try again...");
                Console.ReadKey();
            }
        }

        Console.WriteLine("Game over. Press any key to exit...");
        Console.ReadKey();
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

        // Player 2 pieces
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

        // Player 1 pieces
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
        Console.WriteLine("x = Player 1 piece");
        Console.WriteLine("X = Player 1 king");
        Console.WriteLine("o = Player 2 piece");
        Console.WriteLine("O = Player 2 king");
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

    static bool IsValidMove(int fromRow, int fromCol, int toRow, int toCol)
    {
        if (!InsideBoard(fromRow, fromCol) || !InsideBoard(toRow, toCol))
            return false;

        char piece = board[fromRow, fromCol];
        char destination = board[toRow, toCol];

        if (destination != '.')
            return false;

        if (playerOneTurn)
        {
            if (piece != 'x' && piece != 'X')
                return false;
        }
        else
        {
            if (piece != 'o' && piece != 'O')
                return false;
        }

        int rowDiff = toRow - fromRow;
        int colDiff = toCol - fromCol;

        // Player 1 normal piece
        if (piece == 'x')
        {
            // normal move
            if (rowDiff == -1 && Math.Abs(colDiff) == 1)
                return true;

            // capture
            if (rowDiff == -2 && Math.Abs(colDiff) == 2)
            {
                int middleRow = (fromRow + toRow) / 2;
                int middleCol = (fromCol + toCol) / 2;
                char middlePiece = board[middleRow, middleCol];

                if (middlePiece == 'o' || middlePiece == 'O')
                    return true;
            }
        }

        // Player 2 normal piece
        if (piece == 'o')
        {
            // normal move
            if (rowDiff == 1 && Math.Abs(colDiff) == 1)
                return true;

            // capture
            if (rowDiff == 2 && Math.Abs(colDiff) == 2)
            {
                int middleRow = (fromRow + toRow) / 2;
                int middleCol = (fromCol + toCol) / 2;
                char middlePiece = board[middleRow, middleCol];

                if (middlePiece == 'x' || middlePiece == 'X')
                    return true;
            }
        }

        // Kings
        if (piece == 'X' || piece == 'O')
        {
            // normal move
            if (Math.Abs(rowDiff) == 1 && Math.Abs(colDiff) == 1)
                return true;

            // capture
            if (Math.Abs(rowDiff) == 2 && Math.Abs(colDiff) == 2)
            {
                int middleRow = (fromRow + toRow) / 2;
                int middleCol = (fromCol + toCol) / 2;
                char middlePiece = board[middleRow, middleCol];

                if (piece == 'X' && (middlePiece == 'o' || middlePiece == 'O'))
                    return true;

                if (piece == 'O' && (middlePiece == 'x' || middlePiece == 'X'))
                    return true;
            }
        }

        return false;
    }

    static void MakeMove(int fromRow, int fromCol, int toRow, int toCol)
    {
        char piece = board[fromRow, fromCol];

        // capture move
        if (Math.Abs(toRow - fromRow) == 2 && Math.Abs(toCol - fromCol) == 2)
        {
            int middleRow = (fromRow + toRow) / 2;
            int middleCol = (fromCol + toCol) / 2;
            board[middleRow, middleCol] = '.';
        }

        board[toRow, toCol] = piece;
        board[fromRow, fromCol] = '.';

        // king promotion
        if (piece == 'x' && toRow == 0)
            board[toRow, toCol] = 'X';

        if (piece == 'o' && toRow == 7)
            board[toRow, toCol] = 'O';
    }

    static bool InsideBoard(int row, int col)
    {
        return row >= 0 && row < 8 && col >= 0 && col < 8;
    }

    static bool HasWinner()
    {
        return CountPieces('x', 'X') == 0 || CountPieces('o', 'O') == 0;
    }

    static int CountPieces(char normalPiece, char kingPiece)
    {
        int count = 0;

        for (int row = 0; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                if (board[row, col] == normalPiece || board[row, col] == kingPiece)
                {
                    count++;
                }
            }
        }

        return count;
    }
}