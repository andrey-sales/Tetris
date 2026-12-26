using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Tetris.Gameplay
{
    public sealed class GameSession
    {
        public const double LockDelay = 0.5;
        public const double ClearDuration = 0.28;
        public const int LinesPerLevel = 10;

        const double SoftDropInterval = 0.04;
        const int MaxLockResets = 15;
        const int MaxGravityLevel = 20;

        static readonly int[] LineScores = { 0, 100, 300, 500, 800 };

        readonly PieceBag _bag;
        readonly List<int> _clearingRows = new List<int>();

        double _fall;
        double _lock;
        double _clear;
        int _lockResets;
        int _lowestRow;

        public GameSession(Random random = null)
        {
            _bag = new PieceBag(random);
            Spawn(_bag.Take());
        }

        public Board Board { get; } = new Board();

        public Piece Current { get; private set; }

        public Tetromino Held { get; private set; }

        public bool CanHold { get; private set; } = true;

        public int Score { get; private set; }

        public int Lines { get; private set; }

        public int Level => Lines / LinesPerLevel + 1;

        public bool IsOver { get; private set; }

        public bool IsClearing => _clearingRows.Count > 0;

        public IReadOnlyList<int> ClearingRows => _clearingRows;

        public double ClearProgress => IsClearing ? 1 - Math.Max(_clear, 0) / ClearDuration : 0;

        bool IsPlayable => !IsOver && !IsClearing;

        public Tetromino Next(int index) => _bag.Peek(index);

        public static double GravityInterval(int level)
        {
            int step = Math.Min(level, MaxGravityLevel) - 1;
            return Math.Pow(0.8 - step * 0.007, step);
        }

        public Piece Ghost()
        {
            Piece ghost = Current;
            for (Piece next = ghost.Moved(0, 1); Board.Fits(next); next = next.Moved(0, 1))
                ghost = next;
            return ghost;
        }

        public void Update(double seconds, bool softDrop = false)
        {
            if (IsOver)
                return;

            if (IsClearing)
            {
                _clear -= seconds;
                if (_clear <= 0)
                    FinishClearing();
                return;
            }

            if (!Board.Fits(Current.Moved(0, 1)))
            {
                _fall = 0;
                _lock += seconds;
                if (_lock >= LockDelay)
                    LockCurrent();
                return;
            }

            double gravity = GravityInterval(Level);
            _fall += seconds / (softDrop ? Math.Min(gravity, SoftDropInterval) : gravity);
            while (_fall >= 1)
            {
                _fall--;
                if (!TryFall())
                {
                    _fall = 0;
                    break;
                }
                if (softDrop)
                    Score++;
            }
        }

        public bool Move(int columns)
        {
            if (!IsPlayable)
                return false;
            return TryReplace(Current.Moved(columns, 0));
        }

        public bool Rotate(int turns)
        {
            if (!IsPlayable)
                return false;

            for (int attempt = 0; attempt < Current.Shape.KickCount; attempt++)
            {
                if (TryReplace(Current.Rotated(turns, attempt)))
                    return true;
            }
            return false;
        }

        public void HardDrop()
        {
            if (!IsPlayable)
                return;

            Piece target = Ghost();
            Score += 2 * (target.Position.Y - Current.Position.Y);
            Current = target;
            LockCurrent();
        }

        public bool Hold()
        {
            if (!IsPlayable || !CanHold)
                return false;

            Tetromino previous = Held;
            Held = Current.Shape;
            Spawn(previous ?? _bag.Take());
            CanHold = false;
            return true;
        }

        internal void Replace(Tetromino shape)
        {
            CanHold = true;
            Spawn(shape);
        }

        bool TryReplace(in Piece piece)
        {
            if (!Board.Fits(piece))
                return false;

            Current = piece;
            if (_lock > 0 && _lockResets < MaxLockResets)
            {
                _lock = 0;
                _lockResets++;
            }
            TrackLowestRow();
            return true;
        }

        bool TryFall()
        {
            Piece next = Current.Moved(0, 1);
            if (!Board.Fits(next))
                return false;

            Current = next;
            TrackLowestRow();
            return true;
        }

        void TrackLowestRow()
        {
            if (Current.Position.Y <= _lowestRow)
                return;

            _lowestRow = Current.Position.Y;
            _lock = 0;
            _lockResets = 0;
        }

        void LockCurrent()
        {
            if (!Board.Place(Current))
            {
                IsOver = true;
                return;
            }

            CanHold = true;
            Board.FindFullRows(_clearingRows);
            if (IsClearing)
                _clear = ClearDuration;
            else
                Spawn(_bag.Take());
        }

        void FinishClearing()
        {
            Score += LineScores[_clearingRows.Count] * Level;
            Lines += _clearingRows.Count;
            Board.RemoveRows(_clearingRows);
            _clearingRows.Clear();
            Spawn(_bag.Take());
        }

        void Spawn(Tetromino shape)
        {
            Current = new Piece(shape, new Point((Board.Columns - shape.Size) / 2, 0));
            _lowestRow = 0;
            _fall = 0;
            _lock = 0;
            _lockResets = 0;

            if (!Board.Fits(Current))
                IsOver = true;
            else
                TryFall();
        }
    }
}
