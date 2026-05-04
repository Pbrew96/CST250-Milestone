using MinesweeperClassLibrary.Models;
using MinesweeperClassLibrary.Services.BusinessLogicLayer;

namespace MinesweeperClassLibrary.Tests;

public class BoardLogicTests
{
    [Fact]
    public void BoardModel_ShouldCreateCorrectSizeBoard()
    {
        BoardModel board = new BoardModel(10);

        Assert.Equal(10, board.Size);
        Assert.Equal(100, board.Cells.Length);
    }

    [Fact]
    public void CellModel_DefaultConstructor_ShouldSetDefaultValues()
    {
        CellModel cell = new CellModel();

        Assert.Equal(-1, cell.Row);
        Assert.Equal(-1, cell.Column);
        Assert.False(cell.IsVisited);
        Assert.False(cell.IsBomb);
        Assert.False(cell.IsFlagged);
        Assert.Equal(0, cell.NumberOfBombNeighbors);
        Assert.False(cell.HasSpecialReward);
    }

    [Fact]
    public void SetupBombs_ShouldPlaceBombsOnBoard()
    {
        BoardModel board = new BoardModel(10);
        BoardLogic logic = new BoardLogic();

        logic.SetupBombs(board);

        int bombCount = 0;

        for (int row = 0; row < board.Size; row++)
        {
            for (int col = 0; col < board.Size; col++)
            {
                if (board.Cells[row, col].IsBomb)
                {
                    bombCount++;
                }
            }
        }

        Assert.True(bombCount > 0);
    }

    [Fact]
    public void CountBombsNearby_ShouldSetBombCellsToNine()
    {
        BoardModel board = new BoardModel(3);
        BoardLogic logic = new BoardLogic();

        board.Cells[1, 1].IsBomb = true;

        logic.CountBombsNearby(board);

        Assert.Equal(9, board.Cells[1, 1].NumberOfBombNeighbors);
    }

    [Fact]
    public void CountBombsNearby_ShouldCountNeighborBombs()
    {
        BoardModel board = new BoardModel(3);
        BoardLogic logic = new BoardLogic();

        board.Cells[0, 0].IsBomb = true;
        board.Cells[0, 1].IsBomb = true;

        logic.CountBombsNearby(board);

        Assert.Equal(2, board.Cells[1, 1].NumberOfBombNeighbors);
    }

    [Fact]
    public void UseSpecialBonus_ShouldDecreaseRewardsRemaining()
    {
        BoardModel board = new BoardModel(5);
        BoardLogic logic = new BoardLogic();

        board.RewardsRemaining = 2;

        logic.UseSpecialBonus(board);

        Assert.Equal(1, board.RewardsRemaining);
    }

    [Fact]
    public void DetermineFinalScore_ShouldReturnNonNegativeScore()
    {
        BoardModel board = new BoardModel(5);
        BoardLogic logic = new BoardLogic();

        int score = logic.DetermineFinalScore(board);

        Assert.True(score >= 0);
    }
}