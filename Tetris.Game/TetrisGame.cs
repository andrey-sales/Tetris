using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Tetris.Gameplay;
using Tetris.Graphics;
using Tetris.Input;
using Tetris.UI;

namespace Tetris
{
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        GameOver,
        Farewell,
    }

    public class TetrisGame : Game
    {
        const double MaxFrameSeconds = 0.1;

        const string TitleShapes = "ZLOSIT";

        static readonly string[] TitleRows =
        {
            "XXX XXX XXX XX. XXX XXX",
            ".X. X.. .X. X.X .X. X..",
            ".X. XX. .X. XX. .X. XXX",
            ".X. X.. .X. X.X .X. ..X",
            ".X. XXX .X. X.X XXX XXX",
        };

        static readonly string[] HeapRows =
        {
            ".SS....ZZ......",
            "SS..OOJ.ZZ.L.T.",
            "IIIIOOJJJLLLTTT",
        };

        static readonly string[][] Help =
        {
            new[] { "Setas", "mover e descer" },
            new[] { "Cima / Z", "girar" },
            new[] { "Espaço", "soltar" },
            new[] { "C", "guardar" },
            new[] { "P / Esc", "pausar" },
        };

        static readonly Keys[] LeftKeys = { Keys.Left, Keys.A };
        static readonly Keys[] RightKeys = { Keys.Right, Keys.D };
        static readonly Keys[] SoftDropKeys = { Keys.Down, Keys.S };
        static readonly Keys[] HardDropKeys = { Keys.Space };
        static readonly Keys[] RotateRightKeys = { Keys.Up, Keys.W, Keys.X };
        static readonly Keys[] RotateLeftKeys = { Keys.Z };
        static readonly Keys[] HoldKeys = { Keys.C };

        protected GraphicsDeviceManager graphics;

        readonly InputState _input = new InputState();
        readonly AutoRepeat _repeat = new AutoRepeat();
        readonly List<Button> _buttons = new List<Button>();
        readonly Func<Vector2, Vector2> _toVirtual;

        Painter _painter;
        GameLayout _layout;
        Point _screenSize;
        GameState _state = GameState.Menu;
        GameSession _session;
        bool _buttonsChanged = true;
        bool _usesTouch;
        bool _newRecord;
        int _selected;
        int _record;

        public TetrisGame()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.KeyDown += (sender, e) => _input.QueueKeyPress(e.Key);
            Deactivated += (sender, e) => LoseFocus();
            _toVirtual = point => _painter.ToVirtual(point);
        }

        public bool CanExit { get; protected set; } = true;

        protected bool UsesExternalPointer
        {
            get => _input.UsesExternalPointer;
            set => _input.UsesExternalPointer = value;
        }

        bool ShowsPads => _layout.IsPortrait || _usesTouch;

        public void PressPointer(long id, float screenX, float screenY, bool isTouch)
        {
            _usesTouch = isTouch;
            _input.PressPointer(id, new Vector2(screenX, screenY));
        }

        public void MovePointer(long id, float screenX, float screenY) =>
            _input.MovePointer(id, new Vector2(screenX, screenY));

        public void ReleasePointer(long id) => _input.ReleasePointer(id);

        public void LoseFocus()
        {
            _input.Clear();
            if (_state == GameState.Playing)
                ChangeState(GameState.Paused);
        }

        public void ResizeBackBuffer(int width, int height)
        {
            if (width <= 0 || height <= 0 || GraphicsDevice == null)
                return;

            PresentationParameters current = GraphicsDevice.PresentationParameters;
            if (current.BackBufferWidth == width && current.BackBufferHeight == height)
                return;

            graphics.PreferredBackBufferWidth = width;
            graphics.PreferredBackBufferHeight = height;
            graphics.ApplyChanges();
        }

        protected override void LoadContent() => _painter = new Painter(GraphicsDevice, Content);

        protected override void Update(GameTime gameTime)
        {
            UpdateLayout();
            ReadInput();

            if (_state == GameState.Playing)
                UpdatePlaying(Math.Min(gameTime.ElapsedGameTime.TotalSeconds, MaxFrameSeconds));
            else
                UpdateScreen();

            base.Update(gameTime);
        }

        void ReadInput()
        {
            bool listening = UsesExternalPointer || IsActive;
            _input.Update(listening ? Keyboard.GetState() : default, listening ? Mouse.GetState() : default, _toVirtual);
        }

        void UpdateLayout()
        {
            Point size = GraphicsDevice.Viewport.Bounds.Size;
            if (size == _screenSize)
                return;

            _screenSize = size;
            _layout = GameLayout.For(size.X, size.Y);
            _buttonsChanged = true;

            float scale = Math.Max(Math.Min(size.X / (float)_layout.Width, size.Y / (float)_layout.Height), 0.01f);
            _painter.SetTransform(scale, new Vector2(size.X - _layout.Width * scale, size.Y - _layout.Height * scale) / 2f);
        }

        void UpdateScreen()
        {
            RefreshButtons();
            if (_input.WasPressed(Keys.Escape) || (_state == GameState.Paused && _input.WasPressed(Keys.P)))
            {
                GoBack();
                return;
            }

            if (_input.WasPressed(Keys.Enter))
            {
                _buttons[_selected].Action();
                return;
            }

            if (_input.WasPressed(Keys.Up))
                _selected = (_selected + _buttons.Count - 1) % _buttons.Count;
            if (_input.WasPressed(Keys.Down))
                _selected = (_selected + 1) % _buttons.Count;

            foreach (Button button in _buttons)
            {
                if (!_input.WasPressed(button.Bounds))
                    continue;
                button.Action();
                return;
            }
        }

        void GoBack()
        {
            switch (_state)
            {
                case GameState.Menu:
                    Leave();
                    break;
                case GameState.Paused:
                    ChangeState(GameState.Playing);
                    break;
                default:
                    ChangeState(GameState.Menu);
                    break;
            }
        }

        void UpdatePlaying(double seconds)
        {
            if (_input.WasPressed(Keys.Escape) || _input.WasPressed(Keys.P) || _input.WasPressed(_layout.PauseButton))
            {
                ChangeState(GameState.Paused);
                return;
            }

            if (WasPressed(PlayAction.Hold))
                _session.Hold();
            if (WasPressed(PlayAction.RotateRight))
                _session.Rotate(1);
            if (WasPressed(PlayAction.RotateLeft))
                _session.Rotate(-1);

            int steps = _repeat.Update(IsHeld(PlayAction.Left), IsHeld(PlayAction.Right),
                WasPressed(PlayAction.Left), WasPressed(PlayAction.Right), seconds);
            for (int i = Math.Abs(steps); i > 0; i--)
                _session.Move(Math.Sign(steps));

            if (WasPressed(PlayAction.HardDrop))
                _session.HardDrop();

            _session.Update(seconds, IsHeld(PlayAction.SoftDrop) || WasPressed(PlayAction.SoftDrop));

            if (_session.IsOver)
                FinishGame();
        }

        bool WasPressed(PlayAction action)
        {
            foreach (Keys key in KeysOf(action))
            {
                if (_input.WasPressed(key))
                    return true;
            }
            return TryGetPad(action, out Pad pad) && _input.WasPressed(pad.Bounds);
        }

        bool IsHeld(PlayAction action)
        {
            foreach (Keys key in KeysOf(action))
            {
                if (_input.IsDown(key))
                    return true;
            }
            return TryGetPad(action, out Pad pad) && _input.IsHeld(pad.Bounds);
        }

        bool TryGetPad(PlayAction action, out Pad found)
        {
            if (ShowsPads)
            {
                foreach (Pad pad in _layout.Pads)
                {
                    if (pad.Action != action)
                        continue;
                    found = pad;
                    return true;
                }
            }

            found = default;
            return false;
        }

        static ReadOnlySpan<Keys> KeysOf(PlayAction action)
        {
            switch (action)
            {
                case PlayAction.Left: return LeftKeys;
                case PlayAction.Right: return RightKeys;
                case PlayAction.SoftDrop: return SoftDropKeys;
                case PlayAction.HardDrop: return HardDropKeys;
                case PlayAction.RotateRight: return RotateRightKeys;
                case PlayAction.RotateLeft: return RotateLeftKeys;
                default: return HoldKeys;
            }
        }

        void StartGame()
        {
            _session = new GameSession();
            _newRecord = false;
            ChangeState(GameState.Playing);
        }

        void FinishGame()
        {
            _newRecord = _session.Score > _record;
            _record = Math.Max(_record, _session.Score);
            ChangeState(GameState.GameOver);
        }

        void Leave()
        {
            if (CanExit)
                Exit();
            else
                ChangeState(GameState.Farewell);
        }

        void ChangeState(GameState state)
        {
            _state = state;
            _selected = 0;
            _repeat.Reset();
            _buttonsChanged = true;
        }

        void RefreshButtons()
        {
            if (!_buttonsChanged)
                return;

            _buttonsChanged = false;
            _buttons.Clear();
            int middle = _layout.Height / 2;
            switch (_state)
            {
                case GameState.Menu:
                    AddButton(middle - 20, "Jogar", StartGame);
                    AddButton(middle + 64, "Sair", Leave);
                    break;
                case GameState.Paused:
                    AddButton(middle - 40, "Continuar", () => ChangeState(GameState.Playing));
                    AddButton(middle + 40, "Recomeçar", StartGame);
                    AddButton(middle + 120, "Menu", () => ChangeState(GameState.Menu));
                    break;
                case GameState.GameOver:
                    AddButton(middle + 40, "Jogar de novo", StartGame);
                    AddButton(middle + 120, "Menu", () => ChangeState(GameState.Menu));
                    break;
                case GameState.Farewell:
                    AddButton(middle + 20, "Voltar", () => ChangeState(GameState.Menu));
                    break;
            }
        }

        void AddButton(int y, string label, Action action) =>
            _buttons.Add(new Button(new Rectangle((_layout.Width - 260) / 2, y, 260, 68), label, action));

        protected override void Draw(GameTime gameTime)
        {
            UpdateLayout();
            RefreshButtons();
            GraphicsDevice.Clear(Theme.Background);
            _painter.Begin();

            switch (_state)
            {
                case GameState.Menu:
                    DrawTitle();
                    DrawHeap();
                    break;
                case GameState.Farewell:
                    DrawTitle();
                    DrawHeap();
                    _painter.Text("Obrigado por jogar!", new Vector2(_layout.Width / 2f, _layout.Height / 2f - 30), 34, Theme.Text, true);
                    break;
                default:
                    DrawGame();
                    break;
            }

            for (int i = 0; i < _buttons.Count; i++)
                DrawButton(_buttons[i], i == _selected);

            _painter.End();
            base.Draw(gameTime);
        }

        void DrawTitle()
        {
            const int size = 21;
            int left = (_layout.Width - TitleRows[0].Length * size) / 2;
            int top = _layout.Height / 2 - 230;
            for (int row = 0; row < TitleRows.Length; row++)
            {
                for (int column = 0; column < TitleRows[row].Length; column++)
                {
                    if (TitleRows[row][column] == 'X')
                        DrawBlock(new Rectangle(left + column * size, top + row * size, size, size), Theme.Of(TitleShapes[column / 4]));
                }
            }
        }

        void DrawHeap()
        {
            const int size = 36;
            int top = _layout.Height - HeapRows.Length * size;
            for (int column = 0; column < _layout.Width / size; column++)
            {
                for (int row = 0; row < HeapRows.Length; row++)
                {
                    char shape = HeapRows[row][column % HeapRows[row].Length];
                    if (shape != '.')
                        DrawBlock(new Rectangle(column * size, top + row * size, size, size), Theme.Of(shape));
                }
            }
        }

        void DrawGame()
        {
            DrawWell();
            DrawHoldPanel();
            DrawStats();
            DrawNextPanel();
            DrawPauseButton();

            if (ShowsPads)
                DrawPads();
            else
                DrawHelp();

            if (_state == GameState.Paused)
            {
                _painter.Fill(_layout.BoardArea, Theme.Well);
                DrawMessage("Pausado", -100, 44, Theme.Text);
            }
            else
            {
                DrawBoard();
            }

            if (_state != GameState.GameOver)
                return;

            _painter.Fill(_layout.BoardArea, Theme.Dim);
            DrawMessage("Fim de jogo", -130, 44, Theme.Text);
            DrawMessage(_session.Score.ToString(), -66, 56, Theme.Of('O'));
            DrawMessage(_newRecord ? "Novo recorde!" : "Recorde: " + _record, -14, 26, Theme.MutedText);
        }

        void DrawMessage(string text, int offset, float size, Color color) =>
            _painter.Text(text, new Vector2(_layout.Width / 2f, _layout.Height / 2f + offset), size, color, true);

        void DrawWell()
        {
            Rectangle frame = _layout.BoardArea;
            frame.Inflate(6, 6);
            _painter.FillRounded(frame, 10, Theme.Surface);
            _painter.Fill(_layout.BoardArea, Theme.Well);

            for (int column = 1; column < Board.Columns; column++)
            {
                Rectangle line = _layout.CellArea(column, 0);
                _painter.Fill(new Rectangle(line.X, line.Y, 1, _layout.BoardArea.Height), Theme.Surface * 0.6f);
            }
            for (int row = 1; row < Board.VisibleRows; row++)
            {
                Rectangle line = _layout.CellArea(0, row);
                _painter.Fill(new Rectangle(line.X, line.Y, _layout.BoardArea.Width, 1), Theme.Surface * 0.6f);
            }
        }

        void DrawBoard()
        {
            Board board = _session.Board;
            for (int row = Board.HiddenRows; row < Board.Rows; row++)
            {
                for (int column = 0; column < Board.Columns; column++)
                {
                    Tetromino shape = board[column, row];
                    if (shape != null)
                        DrawBlock(_layout.CellArea(column, row - Board.HiddenRows), Theme.Of(shape));
                }
            }

            foreach (int row in _session.ClearingRows)
            {
                Rectangle area = _layout.CellArea(0, row - Board.HiddenRows);
                area.Width = _layout.BoardArea.Width;
                _painter.Fill(area, Color.Lerp(Color.White, Theme.Well, (float)_session.ClearProgress));
            }

            if (_session.IsClearing || _session.IsOver)
                return;

            Piece ghost = _session.Ghost();
            Color ghostColor = Theme.Of(ghost.Shape) * 0.3f;
            foreach (Point cell in ghost.Cells)
            {
                if (TryGetCellArea(ghost, cell, out Rectangle area))
                    _painter.Tile(area, ghostColor);
            }

            Piece current = _session.Current;
            foreach (Point cell in current.Cells)
            {
                if (TryGetCellArea(current, cell, out Rectangle area))
                    DrawBlock(area, Theme.Of(current.Shape));
            }
        }

        bool TryGetCellArea(in Piece piece, Point cell, out Rectangle area)
        {
            int row = piece.Position.Y + cell.Y - Board.HiddenRows;
            area = _layout.CellArea(piece.Position.X + cell.X, row);
            return row >= 0;
        }

        void DrawBlock(Rectangle area, Color color)
        {
            _painter.Tile(area, Color.Lerp(color, Color.Black, 0.35f));
            _painter.Tile(new Rectangle(area.X, area.Y, area.Width, area.Height - area.Height / 9), color);
            int inset = area.Width / 4;
            _painter.Tile(new Rectangle(area.X + inset, area.Y + inset - area.Height / 18, area.Width - 2 * inset, area.Height - 2 * inset),
                Color.Lerp(color, Color.White, 0.22f));
        }

        void DrawHoldPanel()
        {
            Rectangle content = DrawPanel(_layout.HoldPanel, "Guardada");
            if (_session.Held != null)
                DrawPreview(_session.Held, content, _session.CanHold ? 1f : 0.4f);
        }

        void DrawNextPanel()
        {
            Rectangle content = DrawPanel(_layout.NextPanel, "Próximas");
            int count = _layout.IsPortrait ? 2 : PieceBag.PreviewCount;
            for (int i = 0; i < count; i++)
            {
                Rectangle slot = _layout.IsPortrait
                    ? new Rectangle(content.X + i * content.Width / count, content.Y, content.Width / count, content.Height)
                    : new Rectangle(content.X, content.Y + i * content.Height / count, content.Width, content.Height / count);
                DrawPreview(_session.Next(i), slot, 1f);
            }
        }

        Rectangle DrawPanel(Rectangle area, string title)
        {
            int header = _layout.IsPortrait ? 30 : 44;
            _painter.FillRounded(area, 12, Theme.Surface);
            _painter.Text(title, new Vector2(area.Center.X, area.Y + header / 2f + 2), _layout.IsPortrait ? 19 : 24, Theme.MutedText, true);
            return new Rectangle(area.X, area.Y + header, area.Width, area.Height - header - 8);
        }

        void DrawPreview(Tetromino shape, Rectangle area, float opacity)
        {
            int size = _layout.IsPortrait ? 16 : 30;
            ReadOnlySpan<Point> cells = shape.CellsAt(0);
            Point min = cells[0];
            Point max = cells[0];
            foreach (Point cell in cells)
            {
                min = new Point(Math.Min(min.X, cell.X), Math.Min(min.Y, cell.Y));
                max = new Point(Math.Max(max.X, cell.X), Math.Max(max.Y, cell.Y));
            }

            int left = area.Center.X - (max.X - min.X + 1) * size / 2;
            int top = area.Center.Y - (max.Y - min.Y + 1) * size / 2;
            Color color = Color.Lerp(Theme.Surface, Theme.Of(shape), opacity);
            foreach (Point cell in cells)
                DrawBlock(new Rectangle(left + (cell.X - min.X) * size, top + (cell.Y - min.Y) * size, size, size), color);
        }

        void DrawStats()
        {
            Rectangle area = _layout.StatsPanel;
            _painter.FillRounded(area, 12, Theme.Surface);
            float x = area.Center.X;

            if (_layout.IsPortrait)
            {
                _painter.Text(_session.Score.ToString(), new Vector2(x, area.Y + 28), 34, Theme.Text, true);
                _painter.Text("Nível " + _session.Level, new Vector2(x, area.Y + 60), 21, Theme.MutedText);
                _painter.Text("Linhas " + _session.Lines, new Vector2(x, area.Y + 83), 21, Theme.MutedText);
                return;
            }

            _painter.Text("Pontos", new Vector2(x, area.Y + 26), 24, Theme.MutedText, true);
            _painter.Text(_session.Score.ToString(), new Vector2(x, area.Y + 64), 46, Theme.Text, true);
            DrawStat("Nível", _session.Level, area, 122);
            DrawStat("Linhas", _session.Lines, area, 164);
            DrawStat("Recorde", Math.Max(_record, _session.Score), area, 206);
        }

        void DrawStat(string label, int value, Rectangle area, int offset)
        {
            _painter.Text(label, new Vector2(area.X + area.Width * 0.28f, area.Y + offset), 23, Theme.MutedText);
            _painter.Text(value.ToString(), new Vector2(area.X + area.Width * 0.72f, area.Y + offset), 26, Theme.Text, true);
        }

        void DrawHelp()
        {
            Rectangle area = _layout.HelpPanel;
            _painter.FillRounded(area, 12, Theme.Surface);
            float step = (area.Height - 24f) / Help.Length;
            float y = area.Y + 12 + step / 2f;
            foreach (string[] line in Help)
            {
                _painter.Text(line[0], new Vector2(area.X + area.Width * 0.24f, y), 20, Theme.Text, true);
                _painter.Text(line[1], new Vector2(area.X + area.Width * 0.69f, y), 20, Theme.MutedText);
                y += step;
            }
        }

        void DrawPauseButton()
        {
            Rectangle area = _layout.PauseButton;
            bool active = _state == GameState.Playing;
            _painter.FillRounded(area, 12, active && area.Contains(_input.Pointer) ? Theme.SurfaceHover : Theme.Surface);
            Color color = active ? Theme.Text : Theme.MutedText;
            _painter.Fill(new Rectangle(area.Center.X - 10, area.Center.Y - 12, 7, 24), color);
            _painter.Fill(new Rectangle(area.Center.X + 3, area.Center.Y - 12, 7, 24), color);
        }

        void DrawPads()
        {
            foreach (Pad pad in _layout.Pads)
            {
                bool held = _state == GameState.Playing && _input.IsHeld(pad.Bounds);
                _painter.FillRounded(pad.Bounds, 14, held ? Theme.Accent : Theme.Surface);
                Vector2 center = pad.Bounds.Center.ToVector2();
                if (pad.Label != null)
                    _painter.Text(pad.Label, center, 28, Theme.Text, true);
                else
                    _painter.Arrow(center, 36, ArrowRotation(pad.Action), Theme.Text);
            }
        }

        static float ArrowRotation(PlayAction action)
        {
            switch (action)
            {
                case PlayAction.Left: return MathHelper.Pi;
                case PlayAction.SoftDrop: return MathHelper.PiOver2;
                default: return 0f;
            }
        }

        void DrawButton(Button button, bool selected)
        {
            bool hovered = button.Contains(_input.Pointer);
            Color fill = selected
                ? (hovered ? Theme.AccentHover : Theme.Accent)
                : (hovered ? Theme.SurfaceHover : Theme.Surface);
            _painter.FillRounded(button.Bounds, 14, fill);
            _painter.Text(button.Label, button.Bounds.Center.ToVector2(), 30, Theme.Text, true);
        }
    }
}
