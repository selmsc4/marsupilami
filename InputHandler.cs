// Turns the keyboard, the mouse and the gamepad into two answers: action and back.

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

public class InputHandler
{
    public bool ActionPressed { get; private set; }
    public bool BackPressed { get; private set; }
    bool actionWasDown;
    bool backWasDown;
    bool mouseWasDown;

    public void Update(bool isWindowActive, Rectangle windowArea)
    {
        KeyboardState keyboard = Keyboard.GetState();
        MouseState mouse = Mouse.GetState();
        GamePadState gamepad = GamePad.GetState(0);

        bool actionIsDown = keyboard.IsKeyDown(Keys.Space)
                         || keyboard.IsKeyDown(Keys.Up)
                         || keyboard.IsKeyDown(Keys.Enter)
                         || gamepad.Buttons.A == ButtonState.Pressed;

        bool backIsDown = keyboard.IsKeyDown(Keys.Escape)
                       || gamepad.Buttons.Back == ButtonState.Pressed;

        // Pressed means: down now, but not down in the last update. So holding the
        // button does not make the cat jump again and again.
        bool keyPressed = actionIsDown && actionWasDown == false;
        bool backPressed = backIsDown && backWasDown == false;

        bool mouseIsDown = mouse.LeftButton == ButtonState.Pressed;
        bool isMouseInside = windowArea.Contains(mouse.Position);
        bool mouseClicked = mouseIsDown && mouseWasDown == false && isMouseInside;

        ActionPressed = isWindowActive && (keyPressed || mouseClicked);
        BackPressed = isWindowActive && backPressed;
        actionWasDown = actionIsDown;
        backWasDown = backIsDown;
        mouseWasDown = mouseIsDown;
    }
}
