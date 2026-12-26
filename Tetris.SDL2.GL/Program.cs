using System;
using Microsoft.Xna.Framework;

namespace Tetris
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            using (Game game = new PlatformTetrisGame())
                game.Run();
        }
    }
}
