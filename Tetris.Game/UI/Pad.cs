using Microsoft.Xna.Framework;
using Tetris.Input;

namespace Tetris.UI
{
    public readonly struct Pad
    {
        public Pad(PlayAction action, Rectangle bounds, string label = null)
        {
            Action = action;
            Bounds = bounds;
            Label = label;
        }

        public PlayAction Action { get; }

        public Rectangle Bounds { get; }

        public string Label { get; }
    }
}
