/*
 * Patrick Brewster
 * CST 250
 * Milestone 1
 * 5/3/2026
 */
using MinesweeperClassLibrary.Models;
using MinesweeperClassLibrary.Services.BusinessLogicLayer;

namespace MinesweeperConsoleApp;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Hello, welcome to Minesweeper");

        BoardLogic boardLogic = new BoardLogic();

        BoardModel firstBoard = new BoardModel(10);
        firstBoard.Difficulty = 1;

        boardLogic.SetupBombs(firstBoard);
        boardLogic.CountBombsNearby(firstBoard);

        Console.WriteLine("Here is the answer key for the first board");
        PrintAnswers(firstBoard);

        BoardModel secondBoard = new BoardModel(15);
        secondBoard.Difficulty = 1;

        boardLogic.SetupBombs(secondBoard);
        boardLogic.CountBombsNearby(secondBoard);

        Console.WriteLine("Here is the answer key for the second board");
        PrintAnswers(secondBoard);
    }

    public static void PrintAnswers(BoardModel board)
    {
        PrintColumnNumbers(board.Size);
        PrintDividerLine(board.Size);

        for (int row = 0; row < board.Size; row++)
        {
            Console.Write(row.ToString().PadLeft(2) + " ");

            for (int col = 0; col < board.Size; col++)
            {
                Console.Write("| ");

                CellModel cell = board.Cells[row, col];

                if (cell.IsBomb)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("B");
                    Console.ResetColor();
                }
                else if (cell.NumberOfBombNeighbors > 0)
                {
                    SetNumberColor(cell.NumberOfBombNeighbors);
                    Console.Write(cell.NumberOfBombNeighbors);
                    Console.ResetColor();
                }
                else
                {
                    Console.Write(".");
                }

                Console.Write(" ");
            }

            Console.WriteLine("|");
            PrintDividerLine(board.Size);
        }

        Console.WriteLine();
    }

    private static void PrintColumnNumbers(int size)
    {
        Console.Write("   ");

        for (int col = 0; col < size; col++)
        {
            Console.Write("  " + col + " ");
        }

        Console.WriteLine();
    }

    private static void PrintDividerLine(int size)
    {
        Console.Write("   ");

        for (int col = 0; col < size; col++)
        {
            Console.Write("+---");
        }

        Console.WriteLine("+");
    }

    private static void SetNumberColor(int number)
    {
        if (number == 1)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
        }
        else if (number == 2)
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
        else if (number == 3)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
        }
    }
}