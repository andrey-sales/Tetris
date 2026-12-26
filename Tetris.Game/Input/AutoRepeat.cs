namespace Tetris.Input
{
    public sealed class AutoRepeat
    {
        public const double Delay = 0.17;
        public const double Interval = 0.045;

        int _direction;
        double _wait;

        public void Reset() => _direction = 0;

        public int Update(bool leftHeld, bool rightHeld, bool leftPressed, bool rightPressed, double seconds)
        {
            if (leftPressed || rightPressed)
                return Start(rightPressed ? 1 : -1);

            int held = leftHeld && rightHeld ? _direction : leftHeld ? -1 : rightHeld ? 1 : 0;
            if (held == 0)
            {
                _direction = 0;
                return 0;
            }

            if (held != _direction)
                return Start(held);

            int steps = 0;
            for (_wait -= seconds; _wait <= 0; _wait += Interval)
                steps++;
            return held * steps;
        }

        int Start(int direction)
        {
            _direction = direction;
            _wait = Delay;
            return direction;
        }
    }
}
