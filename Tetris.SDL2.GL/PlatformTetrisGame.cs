using Tetris.UI;

namespace Tetris
{
    public class PlatformTetrisGame : TetrisGame
    {
        public PlatformTetrisGame()
        {
            graphics.PreferredBackBufferWidth = GameLayout.Landscape.Width;
            graphics.PreferredBackBufferHeight = GameLayout.Landscape.Height;
            Window.AllowUserResizing = true;
            Window.Title = "Tetris";
        }
    }
}
