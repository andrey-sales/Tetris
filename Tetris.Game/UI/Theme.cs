using System;
using Microsoft.Xna.Framework;
using Tetris.Gameplay;

namespace Tetris.UI
{
    public static class Theme
    {
        public static readonly Color Background = new Color(14, 17, 34);
        public static readonly Color Surface = new Color(28, 33, 60);
        public static readonly Color SurfaceHover = new Color(43, 50, 86);
        public static readonly Color Well = new Color(20, 24, 46);
        public static readonly Color Text = new Color(240, 243, 255);
        public static readonly Color MutedText = new Color(160, 169, 208);
        public static readonly Color Accent = new Color(104, 76, 226);
        public static readonly Color AccentHover = new Color(126, 100, 240);
        public static readonly Color Dim = new Color(14, 17, 34) * 0.78f;

        public static Color Of(Tetromino shape) => Of(shape.Name);

        public static Color Of(char shape)
        {
            switch (shape)
            {
                case 'I': return new Color(46, 196, 232);
                case 'O': return new Color(247, 201, 54);
                case 'T': return new Color(168, 92, 240);
                case 'S': return new Color(76, 205, 112);
                case 'Z': return new Color(240, 78, 94);
                case 'J': return new Color(70, 118, 245);
                case 'L': return new Color(247, 146, 52);
                default: throw new ArgumentOutOfRangeException(nameof(shape));
            }
        }
    }
}
