using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Tetris.Graphics
{
    public readonly struct Glyph
    {
        public Glyph(SpriteFont font, string text, float scale)
        {
            Font = font;
            Text = text;
            Scale = scale;
            HalfSize = font.MeasureString(text) * scale / 2f;
        }

        public SpriteFont Font { get; }

        public string Text { get; }

        public float Scale { get; }

        public Vector2 HalfSize { get; }
    }

    public sealed class Painter
    {
        const int MinCornerRadius = 3;
        const int ArrowSize = 64;

        static readonly int[] FontSizes = { 12, 18, 28, 44 };

        readonly GraphicsDevice _device;
        readonly SpriteBatch _batch;
        readonly SpriteFont[] _medium;
        readonly SpriteFont[] _bold;
        readonly Texture2D _pixel;
        readonly Dictionary<int, Texture2D> _circles = new Dictionary<int, Texture2D>();
        readonly Dictionary<int, Texture2D> _tiles = new Dictionary<int, Texture2D>();
        readonly Texture2D _arrow;

        float _scale = 1f;
        Vector2 _offset;

        public Painter(GraphicsDevice device, ContentManager content)
        {
            _device = device;
            _batch = new SpriteBatch(device);
            _pixel = new Texture2D(device, 1, 1);
            _pixel.SetData(new[] { Color.White });
            _arrow = CreateArrow();
            _medium = LoadFonts(content, "Medium");
            _bold = LoadFonts(content, "Bold");
        }

        public void SetTransform(float scale, Vector2 offset)
        {
            _offset = offset;
            if (_scale == scale)
                return;

            _scale = scale;
            DisposeAll(_circles);
            DisposeAll(_tiles);
        }

        public Vector2 ToVirtual(Vector2 screen) => (screen - _offset) / _scale;

        public void Begin() => _batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
            DepthStencilState.None, RasterizerState.CullNone);

        public void End() => _batch.End();

        public void FillRounded(Rectangle area, int radius, Color color)
        {
            Rectangle target = ToScreen(area);
            int r = Math.Min((int)Math.Round(radius * _scale), Math.Min(target.Width, target.Height) / 2);
            if (r < MinCornerRadius)
            {
                _batch.Draw(_pixel, target, color);
                return;
            }

            Texture2D circle = Circle(r);
            var solid = new Rectangle(r - 1, r - 1, 2, 2);
            int innerWidth = target.Width - 2 * r;
            int innerHeight = target.Height - 2 * r;
            _batch.Draw(circle, new Rectangle(target.Left, target.Top, r, r), new Rectangle(0, 0, r, r), color);
            _batch.Draw(circle, new Rectangle(target.Right - r, target.Top, r, r), new Rectangle(r, 0, r, r), color);
            _batch.Draw(circle, new Rectangle(target.Left, target.Bottom - r, r, r), new Rectangle(0, r, r, r), color);
            _batch.Draw(circle, new Rectangle(target.Right - r, target.Bottom - r, r, r), new Rectangle(r, r, r, r), color);
            _batch.Draw(circle, new Rectangle(target.Left + r, target.Top, innerWidth, target.Height), solid, color);
            _batch.Draw(circle, new Rectangle(target.Left, target.Top + r, r, innerHeight), solid, color);
            _batch.Draw(circle, new Rectangle(target.Right - r, target.Top + r, r, innerHeight), solid, color);
        }

        public void Fill(Rectangle area, Color color) => _batch.Draw(_pixel, ToScreen(area), color);

        public void Tile(Rectangle area, Color color)
        {
            Rectangle target = ToScreen(area);
            _batch.Draw(TileTexture(Math.Max(4, target.Width)), target, color);
        }

        public void Arrow(Vector2 center, float size, float rotation, Color color) =>
            _batch.Draw(_arrow, ToScreen(center), null, color, rotation, new Vector2(ArrowSize / 2f),
                size * _scale / ArrowSize, SpriteEffects.None, 0f);

        public Glyph Prepare(string text, float size, bool bold)
        {
            SpriteFont[] fonts = bold ? _bold : _medium;
            float target = size * _scale;
            SpriteFont chosen = fonts[fonts.Length - 1];
            foreach (SpriteFont font in fonts)
            {
                if (font.LineSpacing >= target)
                {
                    chosen = font;
                    break;
                }
            }
            return new Glyph(chosen, text, target / chosen.LineSpacing);
        }

        public void Draw(in Glyph glyph, Vector2 center, Color color)
        {
            Vector2 position = ToScreen(center) - glyph.HalfSize;
            position = new Vector2((float)Math.Round(position.X), (float)Math.Round(position.Y));
            _batch.DrawString(glyph.Font, glyph.Text, position, color, 0f, Vector2.Zero, glyph.Scale, SpriteEffects.None, 0f);
        }

        public void Text(string text, Vector2 center, float size, Color color, bool bold = false) =>
            Draw(Prepare(text, size, bold), center, color);

        Vector2 ToScreen(Vector2 point) => point * _scale + _offset;

        Rectangle ToScreen(Rectangle area)
        {
            int left = (int)Math.Round(area.Left * _scale + _offset.X);
            int top = (int)Math.Round(area.Top * _scale + _offset.Y);
            int right = (int)Math.Round(area.Right * _scale + _offset.X);
            int bottom = (int)Math.Round(area.Bottom * _scale + _offset.Y);
            return new Rectangle(left, top, right - left, bottom - top);
        }

        Texture2D Circle(int radius)
        {
            if (!_circles.TryGetValue(radius, out Texture2D circle))
            {
                circle = CreateRounded(radius * 2, radius, 0f);
                _circles[radius] = circle;
            }
            return circle;
        }

        Texture2D CreateRounded(int size, float radius, float margin)
        {
            var pixels = new Color[size * size];
            float half = size / 2f;
            float inner = half - margin - radius;
            for (int y = 0; y < size; y++)
            {
                float dy = Math.Max(Math.Abs(y + 0.5f - half) - inner, 0f);
                for (int x = 0; x < size; x++)
                {
                    float dx = Math.Max(Math.Abs(x + 0.5f - half) - inner, 0f);
                    float distance = (float)Math.Sqrt(dx * dx + dy * dy);
                    pixels[y * size + x] = Color.White * MathHelper.Clamp(radius - distance + 0.5f, 0f, 1f);
                }
            }

            var texture = new Texture2D(_device, size, size);
            texture.SetData(pixels);
            return texture;
        }

        Texture2D TileTexture(int size)
        {
            if (!_tiles.TryGetValue(size, out Texture2D tile))
            {
                tile = CreateRounded(size, size * 0.16f, Math.Max(0.5f, size * 0.03f));
                _tiles[size] = tile;
            }
            return tile;
        }

        Texture2D CreateArrow()
        {
            var pixels = new Color[ArrowSize * ArrowSize];
            for (int y = 0; y < ArrowSize; y++)
            {
                float reach = (ArrowSize - 8) * (1f - Math.Abs(y + 0.5f - ArrowSize / 2f) / (ArrowSize / 2f - 4f));
                for (int x = 0; x < ArrowSize; x++)
                    pixels[y * ArrowSize + x] = Color.White * MathHelper.Clamp(Math.Min(x - 3.5f, 4f + reach - x), 0f, 1f);
            }

            var texture = new Texture2D(_device, ArrowSize, ArrowSize);
            texture.SetData(pixels);
            return texture;
        }

        static void DisposeAll(Dictionary<int, Texture2D> textures)
        {
            foreach (Texture2D texture in textures.Values)
                texture.Dispose();
            textures.Clear();
        }

        static SpriteFont[] LoadFonts(ContentManager content, string weight)
        {
            var fonts = new SpriteFont[FontSizes.Length];
            for (int i = 0; i < fonts.Length; i++)
                fonts[i] = content.Load<SpriteFont>("Fonts/" + weight + FontSizes[i]);
            return fonts;
        }
    }
}
