using System;
using Microsoft.Xna.Framework;

namespace Tetris.Gameplay
{
    public sealed class Tetromino
    {
        public const int Rotations = 4;

        static readonly Point[][] NoOffsets = Repeat(new[] { Point.Zero });

        static readonly Point[][] DefaultOffsets =
        {
            new[] { new Point(0, 0), new Point(0, 0), new Point(0, 0), new Point(0, 0), new Point(0, 0) },
            new[] { new Point(0, 0), new Point(1, 0), new Point(1, 1), new Point(0, -2), new Point(1, -2) },
            new[] { new Point(0, 0), new Point(0, 0), new Point(0, 0), new Point(0, 0), new Point(0, 0) },
            new[] { new Point(0, 0), new Point(-1, 0), new Point(-1, 1), new Point(0, -2), new Point(-1, -2) },
        };

        static readonly Point[][] LineOffsets =
        {
            new[] { new Point(0, 0), new Point(0, 0), new Point(0, 0), new Point(0, 0), new Point(0, 0) },
            new[] { new Point(0, 0), new Point(2, 0), new Point(-1, 0), new Point(2, -1), new Point(-1, 2) },
            new[] { new Point(0, 0), new Point(3, 0), new Point(-3, 0), new Point(3, 1), new Point(-3, 1) },
            new[] { new Point(0, 0), new Point(1, 0), new Point(-2, 0), new Point(1, 2), new Point(-2, -1) },
        };

        public static readonly Tetromino I = new Tetromino('I', LineOffsets, "....", "XXXX", "....", "....");
        public static readonly Tetromino O = new Tetromino('O', NoOffsets, "XX", "XX");
        public static readonly Tetromino T = new Tetromino('T', DefaultOffsets, ".X.", "XXX", "...");
        public static readonly Tetromino S = new Tetromino('S', DefaultOffsets, ".XX", "XX.", "...");
        public static readonly Tetromino Z = new Tetromino('Z', DefaultOffsets, "XX.", ".XX", "...");
        public static readonly Tetromino J = new Tetromino('J', DefaultOffsets, "X..", "XXX", "...");
        public static readonly Tetromino L = new Tetromino('L', DefaultOffsets, "..X", "XXX", "...");

        public static readonly Tetromino[] All = { I, O, T, S, Z, J, L };

        readonly Point[][] _cells = new Point[Rotations][];
        readonly Point[][] _offsets;

        Tetromino(char name, Point[][] offsets, params string[] rows)
        {
            Name = name;
            Size = rows.Length;
            _offsets = offsets;
            _cells[0] = ReadCells(rows);
            for (int rotation = 1; rotation < Rotations; rotation++)
                _cells[rotation] = Array.ConvertAll(_cells[rotation - 1], cell => new Point(Size - 1 - cell.Y, cell.X));
        }

        public char Name { get; }

        public int Size { get; }

        public int KickCount => _offsets[0].Length;

        public ReadOnlySpan<Point> CellsAt(int rotation) => _cells[rotation];

        public Point Kick(int from, int to, int attempt) => _offsets[from][attempt] - _offsets[to][attempt];

        static Point[] ReadCells(string[] rows)
        {
            var cells = new Point[4];
            int count = 0;
            for (int y = 0; y < rows.Length; y++)
            {
                for (int x = 0; x < rows[y].Length; x++)
                {
                    if (rows[y][x] == 'X')
                        cells[count++] = new Point(x, y);
                }
            }
            return cells;
        }

        static Point[][] Repeat(Point[] offsets) => new[] { offsets, offsets, offsets, offsets };
    }
}
