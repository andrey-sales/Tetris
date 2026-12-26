using Microsoft.Xna.Framework;
using Tetris.Gameplay;

namespace Tetris.Tests;

public class BoardTests
{
    readonly Board _board = new Board();

    void FillRow(int row, int except = -1)
    {
        for (int column = 0; column < Board.Columns; column++)
        {
            if (column != except)
                _board[column, row] = Tetromino.J;
        }
    }

    [Fact]
    public void PecaNaoSaiPelasLateraisNemPeloFundo()
    {
        Assert.True(_board.Fits(new Piece(Tetromino.O, new Point(0, 0))));
        Assert.False(_board.Fits(new Piece(Tetromino.O, new Point(-1, 0))));
        Assert.True(_board.Fits(new Piece(Tetromino.O, new Point(Board.Columns - 2, Board.Rows - 2))));
        Assert.False(_board.Fits(new Piece(Tetromino.O, new Point(Board.Columns - 1, 0))));
        Assert.False(_board.Fits(new Piece(Tetromino.O, new Point(0, Board.Rows - 1))));
    }

    [Fact]
    public void PecaNaoAtravessaOutra()
    {
        _board[4, 10] = Tetromino.T;
        Assert.False(_board.Fits(new Piece(Tetromino.O, new Point(4, 9))));
        Assert.True(_board.Fits(new Piece(Tetromino.O, new Point(5, 9))));
    }

    [Fact]
    public void LinhasSeparadasSaemJuntasEAsDeCimaDescem()
    {
        int last = Board.Rows - 1;
        FillRow(last);
        FillRow(last - 1, except: 3);
        FillRow(last - 2);
        _board[7, last - 3] = Tetromino.S;

        var rows = new List<int>();
        _board.FindFullRows(rows);
        Assert.Equal(new[] { last - 2, last }, rows);

        _board.RemoveRows(rows);
        Assert.Null(_board[3, last]);
        Assert.Same(Tetromino.J, _board[0, last]);
        Assert.Same(Tetromino.S, _board[7, last - 1]);
        Assert.Null(_board[0, last - 1]);
        Assert.Null(_board[7, last - 3]);
    }
}
