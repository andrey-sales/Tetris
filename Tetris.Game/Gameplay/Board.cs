using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Tetris.Gameplay
{
    public sealed class Board
    {
        public const int Columns = 10;
        public const int VisibleRows = 20;
        public const int HiddenRows = 2;
        public const int Rows = VisibleRows + HiddenRows;

        readonly Tetromino[] _cells = new Tetromino[Columns * Rows];

        public Tetromino this[int column, int row]
        {
            get => _cells[row * Columns + column];
            set => _cells[row * Columns + column] = value;
        }

        public bool Fits(in Piece piece)
        {
            foreach (Point cell in piece.Cells)
            {
                int column = piece.Position.X + cell.X;
                int row = piece.Position.Y + cell.Y;
                if (column < 0 || column >= Columns || row >= Rows)
                    return false;
                if (row >= 0 && this[column, row] != null)
                    return false;
            }
            return true;
        }

        public bool Place(in Piece piece)
        {
            bool visible = false;
            foreach (Point cell in piece.Cells)
            {
                int row = piece.Position.Y + cell.Y;
                if (row >= 0)
                    this[piece.Position.X + cell.X, row] = piece.Shape;
                visible |= row >= HiddenRows;
            }
            return visible;
        }

        public void FindFullRows(List<int> rows)
        {
            rows.Clear();
            for (int row = 0; row < Rows; row++)
            {
                if (IsFull(row))
                    rows.Add(row);
            }
        }

        public void RemoveRows(List<int> rows)
        {
            foreach (int row in rows)
            {
                Array.Copy(_cells, 0, _cells, Columns, row * Columns);
                Array.Clear(_cells, 0, Columns);
            }
        }

        bool IsFull(int row)
        {
            for (int column = 0; column < Columns; column++)
            {
                if (this[column, row] == null)
                    return false;
            }
            return true;
        }
    }
}
