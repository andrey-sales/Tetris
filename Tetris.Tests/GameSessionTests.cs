using Microsoft.Xna.Framework;
using Tetris.Gameplay;

namespace Tetris.Tests;

public class GameSessionTests
{
    const int Bottom = Board.Rows - 1;

    readonly GameSession _session = new GameSession(new Random(1));

    void FillRows(int count, int except)
    {
        for (int row = Board.Rows - count; row < Board.Rows; row++)
        {
            for (int column = 0; column < Board.Columns; column++)
            {
                if (column != except)
                    _session.Board[column, row] = Tetromino.J;
            }
        }
    }

    void DropLineAt(int column)
    {
        _session.Replace(Tetromino.I);
        Assert.True(_session.Rotate(1));
        while (_session.Current.Position.X + 2 < column)
            Assert.True(_session.Move(1));
        while (_session.Current.Position.X + 2 > column)
            Assert.True(_session.Move(-1));
        _session.HardDrop();
    }

    [Fact]
    public void MoveParaOsDoisLadosEParaNaParede()
    {
        _session.Replace(Tetromino.O);
        int start = _session.Current.Position.X;
        Assert.True(_session.Move(-1));
        Assert.True(_session.Move(1));
        Assert.Equal(start, _session.Current.Position.X);

        while (_session.Move(-1)) { }
        Assert.Equal(0, _session.Current.Position.X);
        while (_session.Move(1)) { }
        Assert.Equal(Board.Columns - 2, _session.Current.Position.X);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void GiraEncostadaNaParede(int turns)
    {
        _session.Replace(Tetromino.I);
        Assert.True(_session.Rotate(1));
        while (_session.Move(-1)) { }
        Assert.True(_session.Rotate(turns));
        Assert.True(_session.Board.Fits(_session.Current));
    }

    [Fact]
    public void GravidadeDesceUmaLinhaPorIntervalo()
    {
        int row = _session.Current.Position.Y;
        _session.Update(0.9);
        Assert.Equal(row, _session.Current.Position.Y);
        _session.Update(0.2);
        Assert.Equal(row + 1, _session.Current.Position.Y);
    }

    [Fact]
    public void ComecarADescidaRapidaNaoPulaLinhas()
    {
        int row = _session.Current.Position.Y;
        _session.Update(0.95);
        _session.Update(0.01, softDrop: true);
        Assert.Equal(row + 1, _session.Current.Position.Y);
        Assert.Equal(1, _session.Score);
    }

    [Fact]
    public void GravidadeAceleraComONivel()
    {
        for (int level = 1; level < 20; level++)
            Assert.True(GameSession.GravityInterval(level + 1) < GameSession.GravityInterval(level));
        Assert.True(GameSession.GravityInterval(500) > 0);
    }

    [Theory]
    [InlineData(1, 100)]
    [InlineData(2, 300)]
    [InlineData(3, 500)]
    [InlineData(4, 800)]
    public void LinhasCompletasSomemEPontuam(int count, int points)
    {
        FillRows(count, except: 9);
        DropLineAt(9);

        Assert.True(_session.IsClearing);
        Assert.False(_session.Move(-1));
        int before = _session.Score;
        _session.Update(GameSession.ClearDuration);

        Assert.False(_session.IsClearing);
        Assert.Equal(count, _session.Lines);
        Assert.Equal(before + points, _session.Score);
        Assert.Null(_session.Board[0, Bottom]);
        Assert.Equal(count < 4, _session.Board[9, Bottom] != null);
    }

    [Fact]
    public void DezLinhasSobemONivel()
    {
        for (int i = 0; i < 3; i++)
        {
            Assert.Equal(1, _session.Level);
            FillRows(4, except: 9);
            DropLineAt(9);
            _session.Update(GameSession.ClearDuration);
        }
        Assert.Equal(12, _session.Lines);
        Assert.Equal(2, _session.Level);
    }

    [Fact]
    public void PecaApoiadaTravaDepoisDoTempo()
    {
        _session.Replace(Tetromino.O);
        while (_session.Current.Position.Y < Bottom - 1)
            _session.Update(1);

        _session.Update(GameSession.LockDelay - 0.1);
        Assert.Null(_session.Board[4, Bottom]);
        Assert.True(_session.Move(1));
        _session.Update(GameSession.LockDelay - 0.1);
        Assert.Null(_session.Board[5, Bottom]);
        _session.Update(0.2);
        Assert.Same(Tetromino.O, _session.Board[5, Bottom]);
    }

    [Fact]
    public void MoverSemPararNaoSeguraAPecaParaSempre()
    {
        _session.Replace(Tetromino.O);
        while (_session.Current.Position.Y < Bottom - 1)
            _session.Update(1);

        int frames = 0;
        while (_session.Board[4, Bottom] == null && _session.Board[5, Bottom] == null && frames < 200)
        {
            _session.Update(0.1);
            _session.Move(frames++ % 2 == 0 ? 1 : -1);
        }
        Assert.InRange(frames, 5, 40);
    }

    [Fact]
    public void GuardarSoValeUmaVezPorPeca()
    {
        Tetromino first = _session.Current.Shape;
        Tetromino second = _session.Next(0);
        Assert.True(_session.Hold());
        Assert.Same(first, _session.Held);
        Assert.Same(second, _session.Current.Shape);
        Assert.False(_session.Hold());

        _session.HardDrop();
        Tetromino third = _session.Current.Shape;
        Assert.True(_session.Hold());
        Assert.Same(third, _session.Held);
        Assert.Same(first, _session.Current.Shape);
    }

    [Fact]
    public void SoltarPontuaDoisPorLinhaEParaNaSombra()
    {
        _session.Replace(Tetromino.O);
        Piece ghost = _session.Ghost();
        int distance = ghost.Position.Y - _session.Current.Position.Y;
        _session.HardDrop();
        Assert.Equal(distance * 2, _session.Score);
        Assert.Same(Tetromino.O, _session.Board[ghost.Position.X, ghost.Position.Y]);
    }

    [Fact]
    public void EmpilharAteOTopoTerminaAPartida()
    {
        for (int i = 0; i < 50 && !_session.IsOver; i++)
        {
            _session.Replace(Tetromino.O);
            _session.HardDrop();
        }
        Assert.True(_session.IsOver);

        int score = _session.Score;
        _session.HardDrop();
        _session.Update(5);
        Assert.False(_session.Move(1));
        Assert.False(_session.Rotate(1));
        Assert.False(_session.Hold());
        Assert.Equal(score, _session.Score);
    }

    [Fact]
    public void PartidasAleatoriasNuncaSobrepoemPecas()
    {
        for (int seed = 0; seed < 60; seed++)
        {
            var random = new Random(seed);
            var session = new GameSession(random);
            for (int step = 0; step < 6000 && !session.IsOver; step++)
            {
                switch (random.Next(8))
                {
                    case 0: session.Move(-1); break;
                    case 1: session.Move(1); break;
                    case 2: session.Rotate(1); break;
                    case 3: session.Rotate(-1); break;
                    case 4: session.Hold(); break;
                    case 5: session.HardDrop(); break;
                    default: session.Update(random.NextDouble() * 0.3, random.Next(2) == 0); break;
                }

                if (!session.IsOver && !session.IsClearing)
                    Assert.True(session.Board.Fits(session.Current));
            }
            Assert.True(session.IsOver);
        }
    }
}
