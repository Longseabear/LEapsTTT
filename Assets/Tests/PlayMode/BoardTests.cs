using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;
using NUnit.Framework;
using TTT.Core;

public class BoardTests
{
    private Board board;

    [SetUp]
    public void SetUp() => board = new Board();

    private void Place(int y, int x, int player = 1, float time = 0)
    {
        board[y, x].CellAssignedInfo = new Cell.CellAssignedInformation(player, time, null, 0);
    }

    [TestCase(0, 1)]
    [TestCase(1, 0)]
    [TestCase(1, 1)]
    [TestCase(1, -1)]
    public void CompleteLineWinsInEachDirection(int dy, int dx)
    {
        for (int i = -1; i <= 1; i++) Place(i * dy, i * dx, 2);
        Assert.AreEqual(2, board.CheckFinish().WinPlayer);
    }

    [Test]
    public void CrossingLinesKeepBothAndIdentifyLastMove()
    {
        Place(0, -1);
        Place(0, 1);
        Place(-1, 0);
        Place(1, 0);
        Place(0, 0, time: 1);
        var result = board.CheckFinish();
        Assert.AreEqual(2, result.WinningCells.Count);
        Assert.AreSame(board[0, 0], result.GetWinningCell());
    }

    [Test]
    public void ExpandedRowRequiresEveryEnabledCell()
    {
        for (int x = -1; x <= 1; x++) Place(0, x);
        var original = board.CheckFinish();
        board[0, 2].IsEnabled = true;
        Assert.AreEqual(0, board.CheckFinish().WinPlayer);
        Place(0, 2, 2);
        Assert.AreEqual(0, board.CheckFinish().WinPlayer);
        Place(0, 2);
        Assert.AreEqual(4, board.CheckFinish().WinningCells[0].Count);
        Assert.AreEqual(3, original.WinningCells[0].Count);
    }

    [Test]
    public void TwoEnabledCellsCannotWin()
    {
        board[0, 1].IsEnabled = false;
        Place(0, -1);
        Place(0, 0);
        Assert.AreEqual(0, board.CheckFinish().WinPlayer);
    }

    [Test]
    public void CheckingAnUnfinishedBoardDoesNotAllocate()
    {
        Place(1, 1);
        Assert.IsFalse(board.TryGetWin(out _));
        Assert.That(() => { board.TryGetWin(out _); }, Is.Not.AllocatingGCMemory());
    }

    [Test]
    public void CheckingAnOccupiedLineDoesNotAllocate()
    {
        for (int x = -1; x <= 1; x++) Place(0, x);
        var line = board.CheckFinish().WinningCells[0];
        Assert.That(() => { line.GetWinner(); }, Is.Not.AllocatingGCMemory());
    }
}
