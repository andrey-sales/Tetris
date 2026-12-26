using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Tetris.Input
{
    public sealed class InputState
    {
        const long MousePointer = long.MinValue;

        readonly HashSet<Keys> _queuedKeys = new HashSet<Keys>();
        readonly HashSet<Keys> _activeKeys = new HashSet<Keys>();
        readonly List<Vector2> _queuedPresses = new List<Vector2>();
        readonly List<Vector2> _presses = new List<Vector2>();
        readonly List<Vector2> _heldPoints = new List<Vector2>();
        readonly Dictionary<long, Vector2> _pointers = new Dictionary<long, Vector2>();

        KeyboardState _previousKeyboard;
        KeyboardState _keyboard;
        ButtonState _mouseButton;
        Vector2 _pointer = new Vector2(-1);

        public bool UsesExternalPointer { get; set; }

        public Vector2 Pointer { get; private set; }

        public IReadOnlyList<Vector2> Presses => _presses;

        public void QueueKeyPress(Keys key)
        {
            if (!_keyboard.IsKeyDown(key))
                _queuedKeys.Add(key);
        }

        public void PressPointer(long id, Vector2 screenPosition)
        {
            _pointer = screenPosition;
            _pointers[id] = screenPosition;
            _queuedPresses.Add(screenPosition);
        }

        public void MovePointer(long id, Vector2 screenPosition)
        {
            _pointer = screenPosition;
            if (_pointers.ContainsKey(id))
                _pointers[id] = screenPosition;
        }

        public void ReleasePointer(long id) => _pointers.Remove(id);

        public void Clear()
        {
            _queuedKeys.Clear();
            _queuedPresses.Clear();
            _pointers.Clear();
        }

        public void Update(KeyboardState keyboard, MouseState mouse, Func<Vector2, Vector2> toVirtual)
        {
            _previousKeyboard = _keyboard;
            _keyboard = keyboard;
            _activeKeys.Clear();
            _activeKeys.UnionWith(_queuedKeys);
            _queuedKeys.Clear();

            if (!UsesExternalPointer)
                TrackMouse(mouse);

            Pointer = toVirtual(_pointer);
            Convert(_queuedPresses, _presses, toVirtual);
            Convert(_pointers.Values, _heldPoints, toVirtual);
            _queuedPresses.Clear();
        }

        public bool IsDown(Keys key) => _keyboard.IsKeyDown(key);

        public bool WasPressed(Keys key) =>
            _activeKeys.Contains(key) || (_keyboard.IsKeyDown(key) && _previousKeyboard.IsKeyUp(key));

        public bool IsHeld(Rectangle area) => ContainsAny(area, _heldPoints);

        public bool WasPressed(Rectangle area) => ContainsAny(area, _presses);

        void TrackMouse(MouseState mouse)
        {
            var position = new Vector2(mouse.X, mouse.Y);
            bool wasDown = _mouseButton == ButtonState.Pressed;
            _mouseButton = mouse.LeftButton;

            if (_mouseButton != ButtonState.Pressed)
                ReleasePointer(MousePointer);
            else if (!wasDown)
                PressPointer(MousePointer, position);

            MovePointer(MousePointer, position);
        }

        static void Convert(IEnumerable<Vector2> source, List<Vector2> target, Func<Vector2, Vector2> toVirtual)
        {
            target.Clear();
            foreach (Vector2 point in source)
                target.Add(toVirtual(point));
        }

        static bool ContainsAny(Rectangle area, List<Vector2> points)
        {
            foreach (Vector2 point in points)
            {
                if (area.Contains(point))
                    return true;
            }
            return false;
        }
    }
}
