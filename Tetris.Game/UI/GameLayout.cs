using System;
using Microsoft.Xna.Framework;
using Tetris.Gameplay;
using Tetris.Input;

namespace Tetris.UI
{
    public sealed class GameLayout
    {
        const int PortraitWidth = 540;
        const int MinPortraitHeight = 960;
        const int MaxPortraitHeight = 1200;

        public static readonly GameLayout Landscape = new GameLayout(1080, 720, 32, 40)
        {
            HoldPanel = new Rectangle(130, 40, 226, 140),
            StatsPanel = new Rectangle(130, 192, 226, 246),
            HelpPanel = new Rectangle(130, 450, 226, 230),
            NextPanel = new Rectangle(724, 40, 226, 326),
            PauseButton = new Rectangle(724, 378, 226, 60),
            Pads = new[]
            {
                new Pad(PlayAction.Left, new Rectangle(24, 456, 160, 108)),
                new Pad(PlayAction.Right, new Rectangle(196, 456, 160, 108)),
                new Pad(PlayAction.SoftDrop, new Rectangle(24, 576, 160, 104)),
                new Pad(PlayAction.Hold, new Rectangle(196, 576, 160, 104), "Guardar"),
                new Pad(PlayAction.RotateRight, new Rectangle(724, 456, 332, 108), "Girar"),
                new Pad(PlayAction.HardDrop, new Rectangle(724, 576, 332, 104), "Soltar"),
            },
        };

        GameLayout(int width, int height, int cellSize, int boardTop)
        {
            Width = width;
            Height = height;
            CellSize = cellSize;
            BoardArea = new Rectangle((width - cellSize * Board.Columns) / 2, boardTop,
                cellSize * Board.Columns, cellSize * Board.VisibleRows);
        }

        public int Width { get; }

        public int Height { get; }

        public int CellSize { get; }

        public bool IsPortrait => Height > Width;

        public Rectangle BoardArea { get; }

        public Rectangle HoldPanel { get; private set; }

        public Rectangle StatsPanel { get; private set; }

        public Rectangle HelpPanel { get; private set; }

        public Rectangle NextPanel { get; private set; }

        public Rectangle PauseButton { get; private set; }

        public Pad[] Pads { get; private set; }

        public static GameLayout For(int screenWidth, int screenHeight)
        {
            if (screenWidth >= screenHeight)
                return Landscape;

            int height = PortraitWidth * screenHeight / Math.Max(screenWidth, 1);
            return CreatePortrait(Math.Clamp(height, MinPortraitHeight, MaxPortraitHeight));
        }

        public Rectangle CellArea(int column, int visibleRow) =>
            new Rectangle(BoardArea.X + column * CellSize, BoardArea.Y + visibleRow * CellSize, CellSize, CellSize);

        static GameLayout CreatePortrait(int height)
        {
            const int top = 130;
            int padsTop = height - 194;
            int cellSize = (padsTop - 12 - top) / Board.VisibleRows;
            int boardTop = top + (padsTop - 12 - top - cellSize * Board.VisibleRows) / 2;

            return new GameLayout(PortraitWidth, height, cellSize, boardTop)
            {
                HoldPanel = new Rectangle(18, 16, 104, 102),
                StatsPanel = new Rectangle(132, 16, 146, 102),
                NextPanel = new Rectangle(288, 16, 156, 102),
                PauseButton = new Rectangle(454, 16, 68, 102),
                Pads = new[]
                {
                    new Pad(PlayAction.Left, new Rectangle(18, padsTop, 160, 84)),
                    new Pad(PlayAction.Right, new Rectangle(190, padsTop, 160, 84)),
                    new Pad(PlayAction.RotateRight, new Rectangle(362, padsTop, 160, 84), "Girar"),
                    new Pad(PlayAction.SoftDrop, new Rectangle(18, padsTop + 96, 160, 84)),
                    new Pad(PlayAction.HardDrop, new Rectangle(190, padsTop + 96, 160, 84), "Soltar"),
                    new Pad(PlayAction.Hold, new Rectangle(362, padsTop + 96, 160, 84), "Guardar"),
                },
            };
        }
    }
}
