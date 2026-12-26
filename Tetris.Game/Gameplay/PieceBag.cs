using System;
using System.Collections.Generic;

namespace Tetris.Gameplay
{
    public sealed class PieceBag
    {
        public const int PreviewCount = 3;

        readonly Random _random;
        readonly List<Tetromino> _pieces = new List<Tetromino>();

        public PieceBag(Random random = null)
        {
            _random = random ?? new Random();
            Refill();
        }

        public Tetromino Peek(int index) => _pieces[index];

        public Tetromino Take()
        {
            Tetromino next = _pieces[0];
            _pieces.RemoveAt(0);
            Refill();
            return next;
        }

        void Refill()
        {
            while (_pieces.Count < PreviewCount)
            {
                var bag = (Tetromino[])Tetromino.All.Clone();
                for (int i = bag.Length - 1; i > 0; i--)
                {
                    int other = _random.Next(i + 1);
                    (bag[i], bag[other]) = (bag[other], bag[i]);
                }
                _pieces.AddRange(bag);
            }
        }
    }
}
