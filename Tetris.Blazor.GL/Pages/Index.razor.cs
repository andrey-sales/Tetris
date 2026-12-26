using Microsoft.JSInterop;
using Microsoft.Xna.Framework;

namespace Tetris.Pages
{
    public partial class Index
    {
        Game _game;

        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);

            if (firstRender)
            {
                JsRuntime.InvokeAsync<object>("initRenderJS", DotNetObjectReference.Create(this));
            }
        }

        [JSInvokable]
        public void TickDotNet(int width, int height)
        {
            if (_game == null)
            {
                _game = new PlatformTetrisGame();
                _game.Run();
            }

            if (_game is TetrisGame sized)
                sized.ResizeBackBuffer(width, height);

            _game.Tick();
        }

        [JSInvokable]
        public void PointerPressedDotNet(long id, float x, float y, bool isTouch) => (_game as TetrisGame)?.PressPointer(id, x, y, isTouch);

        [JSInvokable]
        public void PointerMovedDotNet(long id, float x, float y) => (_game as TetrisGame)?.MovePointer(id, x, y);

        [JSInvokable]
        public void PointerReleasedDotNet(long id) => (_game as TetrisGame)?.ReleasePointer(id);

        [JSInvokable]
        public void FocusLostDotNet() => (_game as TetrisGame)?.LoseFocus();
    }
}
