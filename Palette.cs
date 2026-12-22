using Microsoft.Xna.Framework;

// All colors. const works only for simple values like numbers and text, so a Color
// is static readonly: set once and never changed.
public static class Palette
{
    public static readonly Color Paper = new Color(240, 237, 229);
    public static readonly Color Ink = new Color(18, 17, 20);
    public static readonly Color InkLight = new Color(110, 107, 100);   // less important texts and dust
    public static readonly Color BarEmpty = new Color(205, 202, 192);
    public static readonly Color Overlay = Paper * 0.85f;               // see-through paper behind end screens
}
