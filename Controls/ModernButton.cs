using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

using GBE_Fork_Manager;

namespace GBE_Fork_Manager.Controls;

public class ModernButton : Control, IButtonControl
{
    public string Text { get; set; } = string.Empty;
    public Color FillColor { get; set; } = Theme.Accent;
    public Color HoverColor { get; set; } = Color.FromArgb(90, 150, 255);
    public Color PressedColor { get; set; } = Color.FromArgb(60, 120, 230);
    public Color TextColor { get; set; } = Theme.PrimaryText;
    public int CornerRadius { get; set; } = 8;
    public bool IsPrimary { get; set; } = true;
    public ContentAlignment TextAlign { get; set; } = ContentAlignment.MiddleCenter;
    public int PaddingLeft { get; set; } = 0;
    public Image? ButtonImage { get; set; }
    public int ImageSize { get; set; } = 20;
    public DialogResult DialogResult { get; set; } = DialogResult.None;

    private bool _hover;
    private bool _pressed;

    public ModernButton()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = new Size(120, 36);
        Cursor = Cursors.Hand;
    }

    public void NotifyDefault(bool value) { }
    public void PerformClick() { OnClick(EventArgs.Empty); }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _pressed = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = RoundedRect(rect, CornerRadius);
        Color fill = _pressed ? PressedColor : (_hover ? HoverColor : FillColor);
        if (!IsPrimary)
        {
            fill = _hover ? Theme.SecondaryPanel : Theme.Card;
        }
        using (var brush = new SolidBrush(fill))
            e.Graphics.FillPath(brush, path);
        if (!IsPrimary)
        {
            using var pen = new Pen(Theme.Border, 1);
            e.Graphics.DrawPath(pen, path);
        }

        int imgOffset = 8;
        if (ButtonImage != null)
        {
            float scale = Math.Min(28f / ButtonImage.Width, 28f / ButtonImage.Height);
            int iw = (int)(ButtonImage.Width * scale);
            int ih = (int)(ButtonImage.Height * scale);
            int ix = 8;
            int iy = (Height - ih) / 2;
            using var ia = new ImageAttributes();
            ia.SetWrapMode(WrapMode.TileFlipXY);
            var dest = new Rectangle(ix, iy, iw, ih);
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawImage(ButtonImage, dest, 0, 0, ButtonImage.Width, ButtonImage.Height, GraphicsUnit.Pixel, ia);
            imgOffset = ix + iw + 6;
        }

        var flags = TextFormatFlags.VerticalCenter;
        if (TextAlign == ContentAlignment.MiddleLeft) flags |= TextFormatFlags.Left;
        else flags |= TextFormatFlags.HorizontalCenter;
        var textRect = new Rectangle(rect.X + imgOffset, rect.Y, rect.Width - imgOffset - 4, rect.Height);
        TextRenderer.DrawText(e.Graphics, Text, Theme.BodyFont, textRect, TextColor, flags);
    }

    private static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

