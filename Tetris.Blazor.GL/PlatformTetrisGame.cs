namespace Tetris
{
    public class PlatformTetrisGame : TetrisGame
    {
        public PlatformTetrisGame()
        {
            CanExit = false;
            UsesExternalPointer = true;
        }
    }
}
