public class TicTacToe
{
	public static void Main(string[] args)
	{
		Char[,] charBoard = new char[3, 3];

		IntializeBoard(charBoard);

		char CurrentPlayer = 'X';
		bool gameover = false;

		while(!gameover)
		{
			Console.Clear();
			Console.WriteLine($"Player {CurrentPlayer},it's your turn!");

			while(true)
			{
				Console.WriteLine("Enter the row you want to edit:");
				bool nRow = int.TryParse(Console.ReadLine(), out int nRowValue);

				Console.WriteLine("Enter the column you want to edit:");
				bool nColumn = int.TryParse(Console.ReadLine(), out int nColumnValue);

				if(!nRow || !nColumn || nRowValue < 0 || nRowValue > 2 || nColumnValue < 0 || nColumnValue > 2)
				{
					Console.WriteLine("Invalid input! Please enter numbers between 0 to 2.");
				}

				else if(charBoard[nRowValue, nColumnValue] != ' ')
				{
					Console.WriteLine("The cell is already taken");
				}
				else
				{
					charBoard[nRowValue, nColumnValue] = CurrentPlayer;
					Console.WriteLine("Move Recorded");
				}

				PrintBoard(charBoard);
				CheckWinner(charBoard, CurrentPlayer);
			}
		}


		Console.WriteLine("\n Game over! Press any key to exit...");
		Console.ReadKey();
	}

	public static void IntializeBoard(char[,] board)
	{
		for(int i = 0; i < 3; i++)
		{
			for(int j = 0; j < 3; j++)
			{
				board[i, j] = ' ';
			}
		}
	}

	public static void PrintBoard(char[,] board)
	{
		Console.WriteLine();

		for(int i = 0; i < 3; i++)
		{
			for(int j = 0; j < 3; j++)
			{
				Console.Write(" " + board[i, j] + " ");
				if(j < 2) Console.Write("|");
			}

			Console.WriteLine();
			if(i < 2) Console.WriteLine("---+---+---+");
		}

		Console.WriteLine();
	}

	public static bool IsBoardFull(char[,] board)
	{
		foreach(char cell in board)
		{
			if(cell == ' ')
			{
				return false;
			}
		}

		return true;
	}

	public static bool CheckWinner(char[,] board, char player)
	{
		//rows
		for(int i = 0; i < 3; i++)
		{
			if(board[i, 0] == player && board[i, 1] == player && board[i, 2] == player)
			{
				return true;
			}
		}

		//Columns
		for(int j = 0; j < 3; j++)
		{
			if(board[j, 0] == player && board[j, 1] == player && board[j, 2] == player)
			{
				return true;
			}
		}

		//Diagonals
		if(board[0, 0] == player && board[1, 1] == player && board[2, 2] == player)
		{
			return true;
		}

		if(board[0, 2] == player && board[1, 1] == player && board[2, 0] == player)
		{
			return true;
		}

		return false;
	}
}