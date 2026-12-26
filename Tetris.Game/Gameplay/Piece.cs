using System;
using Microsoft.Xna.Framework;

namespace Tetris.Gameplay
{
    public readonly struct Piece
    {
        public Piece(Tetromino shape, Point position, int rotation = 0)
        {
            Shape = shape;
            Position = position;
            Rotation = rotation;
        }

        public Tetromino Shape { get; }

        public Point Position { get; }

        public int Rotation { get; }

        public ReadOnlySpan<Point> Cells => Shape.CellsAt(Rotation);

        public Piece Moved(int columns, int rows) =>
            new Piece(Shape, Position + new Point(columns, rows), Rotation);

        public Piece Rotated(int turns, int attempt)
        {
            int rotation = (Rotation + turns + Tetromino.Rotations) % Tetromino.Rotations;
            return new Piece(Shape, Position + Shape.Kick(Rotation, rotation, attempt), rotation);
        }
    }
}
