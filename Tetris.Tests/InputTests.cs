using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Tetris.Input;

namespace Tetris.Tests;

public class InputTests
{
    static readonly Rectangle Area = new Rectangle(0, 0, 50, 50);

    readonly InputState _input = new InputState();
    readonly AutoRepeat _repeat = new AutoRepeat();

    void Frame(bool mouseDown = false, params Keys[] keys) =>
        _input.Update(new KeyboardState(keys),
            new MouseState(10, 20, 0, mouseDown ? ButtonState.Pressed : ButtonState.Released, ButtonState.Released,
                ButtonState.Released, ButtonState.Released, ButtonState.Released),
            point => point);

    [Fact]
    public void MouseSeguradoContaUmCliqueEContinuaSegurado()
    {
        Frame(mouseDown: true);
        Assert.True(_input.WasPressed(Area));
        Frame(mouseDown: true);
        Assert.False(_input.WasPressed(Area));
        Assert.True(_input.IsHeld(Area));
        Frame();
        Assert.False(_input.IsHeld(Area));
    }

    [Fact]
    public void ToqueRapidoEntreQuadrosNaoSePerde()
    {
        _input.UsesExternalPointer = true;
        _input.PressPointer(1, new Vector2(5, 5));
        _input.ReleasePointer(1);
        Frame();
        Assert.True(_input.WasPressed(Area));
        Assert.False(_input.IsHeld(Area));
        Frame();
        Assert.False(_input.WasPressed(Area));
    }

    [Fact]
    public void DoisDedosFuncionamAoMesmoTempo()
    {
        var other = new Rectangle(100, 0, 50, 50);
        _input.UsesExternalPointer = true;
        _input.PressPointer(1, new Vector2(5, 5));
        _input.PressPointer(2, new Vector2(110, 5));
        Frame();
        Assert.True(_input.IsHeld(Area) && _input.IsHeld(other));

        _input.ReleasePointer(2);
        Frame();
        Assert.True(_input.IsHeld(Area));
        Assert.False(_input.IsHeld(other));

        _input.MovePointer(1, new Vector2(110, 5));
        Frame();
        Assert.False(_input.IsHeld(Area));
        Assert.True(_input.IsHeld(other));
    }

    [Fact]
    public void TeclaRapidaEntreQuadrosNaoSePerde()
    {
        _input.QueueKeyPress(Keys.Space);
        Frame();
        Assert.True(_input.WasPressed(Keys.Space));
        Frame();
        Assert.False(_input.WasPressed(Keys.Space));
    }

    [Fact]
    public void TeclaSeguradaContaUmaVez()
    {
        Frame(keys: Keys.Up);
        Assert.True(_input.WasPressed(Keys.Up));
        _input.QueueKeyPress(Keys.Up);
        Frame(keys: Keys.Up);
        Assert.False(_input.WasPressed(Keys.Up));
        Assert.True(_input.IsDown(Keys.Up));
    }

    [Fact]
    public void RepeticaoEsperaAntesDeAcelerar()
    {
        Assert.Equal(-1, _repeat.Update(true, false, true, false, 0.01));
        Assert.Equal(0, _repeat.Update(true, false, false, false, 0.1));
        Assert.Equal(-1, _repeat.Update(true, false, false, false, 0.08));
        Assert.Equal(-2, _repeat.Update(true, false, false, false, AutoRepeat.Interval * 2));
        Assert.Equal(0, _repeat.Update(false, false, false, false, 1));
    }

    [Fact]
    public void ComOsDoisLadosValeOUltimoApertado()
    {
        Assert.Equal(-1, _repeat.Update(true, false, true, false, 0.01));
        Assert.Equal(1, _repeat.Update(true, true, false, true, 0.01));
        Assert.Equal(1, _repeat.Update(true, true, false, false, AutoRepeat.Delay));
        Assert.Equal(-1, _repeat.Update(true, false, false, false, 0.01));
    }
}
