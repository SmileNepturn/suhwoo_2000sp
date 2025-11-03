using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SwComponent
{
    [DesignerCategory("Code")]
    public class ExButton2 : Button
    {
        private int cornerRadius = 7;
        private BtnCornerMode cornerMode = BtnCornerMode.Round;
        private BtnCornerOption cornerOption = BtnCornerOption.All;
        private Color borderColor = Color.Black;
        private int borderWidth = 1;
        private bool drawFill = true;

        private Color backNormal;
        private Color backHover;
        private Color backDown;
        private Color backDisabled = Color.FromArgb(230, 230, 230);

        private bool mouseOver;
        private bool mouseDown;

        public ExButton2()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;

            BackColor = SystemColors.Control;
            ForeColor = Color.Black;

            backNormal = BackColor;
            backHover = Blend(BackColor, Color.White, 0.08f);
            backDown = Blend(BackColor, Color.Black, 0.08f);

            AutoSize = false;
            UpdateShapeRegion();

            MouseEnter += (_, __) => { mouseOver = true; Invalidate(); };
            MouseLeave += (_, __) => { mouseOver = false; Invalidate(); };
            MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) { mouseDown = true; Invalidate(); } };
            MouseUp += (_, __) => { mouseDown = false; Invalidate(); };
            EnabledChanged += (_, __) => Invalidate();
        }

        [Category("Appearance")]
        public int CornerRadius
        {
            get => cornerRadius;
            set { cornerRadius = Math.Max(0, value); UpdateShapeRegion(); Invalidate(); }
        }

        [Category("Appearance")]
        public BtnCornerMode CornerMode
        {
            get => cornerMode;
            set { cornerMode = value; UpdateShapeRegion(); Invalidate(); }
        }

        [Category("Appearance")]
        public BtnCornerOption CornerOption
        {
            get => cornerOption;
            set { cornerOption = value; UpdateShapeRegion(); Invalidate(); }
        }

        [Category("Appearance")]
        public Color BorderColor { get => borderColor; set { borderColor = value; Invalidate(); } }

        [Category("Appearance")]
        public int BorderWidth { get => borderWidth; set { borderWidth = Math.Max(0, value); Invalidate(); } }

        [Category("Appearance")]
        public bool DrawFill { get => drawFill; set { drawFill = value; Invalidate(); } }

        [Category("Appearance")]
        public Color BackColorNormal { get => backNormal; set { backNormal = value; Invalidate(); } }
        [Category("Appearance")]
        public Color BackColorHover { get => backHover; set { backHover = value; Invalidate(); } }
        [Category("Appearance")]
        public Color BackColorDown { get => backDown; set { backDown = value; Invalidate(); } }
        [Category("Appearance")]
        public Color BackColorDisabled { get => backDisabled; set { backDisabled = value; Invalidate(); } }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateShapeRegion();
        }

        private void UpdateShapeRegion()
        {
            if (Width < 2 || Height < 2)
            {
                Region = null;
                return;
            }
            RectangleF outer = new RectangleF(0, 0, Width - 1f, Height - 1f);
            using (var path = CreatePathSafe(outer, cornerMode, cornerRadius, cornerOption))
            {
                Region?.Dispose();
                Region = new Region(path);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs pevent) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 2 || Height < 2) return;
            var g = e.Graphics;

            g.SmoothingMode = borderWidth <= 1 ? SmoothingMode.None : SmoothingMode.AntiAlias;
            g.PixelOffsetMode = borderWidth <= 1 ? PixelOffsetMode.Default : PixelOffsetMode.HighQuality;

            RectangleF outer = new RectangleF(0, 0, Width - 1f, Height - 1f);
            float inset = Math.Max(0f, borderWidth / 2f);
            RectangleF borderRect = RectangleF.Inflate(outer, -inset, -inset);
            if (borderRect.Width <= 0f || borderRect.Height <= 0f) return;

            using (var path = CreatePathSafe(borderRect, cornerMode, cornerRadius, cornerOption))
            {
                if (drawFill)
                {
                    Color bg = backNormal;
                    if (!Enabled) bg = backDisabled;
                    else if (mouseDown) bg = backDown;
                    else if (mouseOver) bg = backHover;
                    using (Brush b = new SolidBrush(bg))
                        g.FillPath(b, path);
                }

                if (borderWidth > 0)
                {
                    using (Pen p = new Pen(borderColor, borderWidth))
                    {
                        p.Alignment = PenAlignment.Inset;
                        p.LineJoin = LineJoin.Round;
                        g.DrawPath(p, path);
                    }
                }

                DrawButtonContent(g, ClientRectangle);
            }

            if (ShowFocusCues && Focused)
                ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -3, -3));
        }

        private void DrawButtonContent(Graphics g, Rectangle rect)
        {
            Rectangle textRect = new Rectangle(rect.X + Padding.Left, rect.Y + Padding.Top,
                                               Math.Max(0, rect.Width - Padding.Left - Padding.Right),
                                               Math.Max(0, rect.Height - Padding.Top - Padding.Bottom));

            if (Image != null)
            {
                Size imgSize = Image.Size;
                Point imgPt = GetAlignedPoint(textRect, imgSize, this.ImageAlign);
                g.DrawImage(Image, new Rectangle(imgPt, imgSize));
            }

            TextFormatFlags flags = TextFormatFlags.EndEllipsis;
            switch (TextAlign)
            {
                case ContentAlignment.TopLeft: flags |= TextFormatFlags.Top | TextFormatFlags.Left; break;
                case ContentAlignment.TopCenter: flags |= TextFormatFlags.Top | TextFormatFlags.HorizontalCenter; break;
                case ContentAlignment.TopRight: flags |= TextFormatFlags.Top | TextFormatFlags.Right; break;
                case ContentAlignment.MiddleLeft: flags |= TextFormatFlags.VerticalCenter | TextFormatFlags.Left; break;
                case ContentAlignment.MiddleCenter: flags |= TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter; break;
                case ContentAlignment.MiddleRight: flags |= TextFormatFlags.VerticalCenter | TextFormatFlags.Right; break;
                case ContentAlignment.BottomLeft: flags |= TextFormatFlags.Bottom | TextFormatFlags.Left; break;
                case ContentAlignment.BottomCenter: flags |= TextFormatFlags.Bottom | TextFormatFlags.HorizontalCenter; break;
                case ContentAlignment.BottomRight: flags |= TextFormatFlags.Bottom | TextFormatFlags.Right; break;
            }

            var offset = mouseDown ? new Point(0, 1) : Point.Empty;
            Rectangle textDrawRect = new Rectangle(textRect.X + offset.X, textRect.Y + offset.Y, textRect.Width, textRect.Height);

            Color textColor = Enabled ? ForeColor : SystemColors.GrayText;
            TextRenderer.DrawText(g, Text, Font, textDrawRect, textColor, flags);
        }

        private static Point GetAlignedPoint(Rectangle bounds, Size size, ContentAlignment align)
        {
            int x = bounds.X, y = bounds.Y;
            switch (align)
            {
                case ContentAlignment.TopLeft: x = bounds.Left; y = bounds.Top; break;
                case ContentAlignment.TopCenter: x = bounds.Left + (bounds.Width - size.Width) / 2; y = bounds.Top; break;
                case ContentAlignment.TopRight: x = bounds.Right - size.Width; y = bounds.Top; break;
                case ContentAlignment.MiddleLeft: x = bounds.Left; y = bounds.Top + (bounds.Height - size.Height) / 2; break;
                case ContentAlignment.MiddleCenter: x = bounds.Left + (bounds.Width - size.Width) / 2; y = bounds.Top + (bounds.Height - size.Height) / 2; break;
                case ContentAlignment.MiddleRight: x = bounds.Right - size.Width; y = bounds.Top + (bounds.Height - size.Height) / 2; break;
                case ContentAlignment.BottomLeft: x = bounds.Left; y = bounds.Bottom - size.Height; break;
                case ContentAlignment.BottomCenter: x = bounds.Left + (bounds.Width - size.Width) / 2; y = bounds.Bottom - size.Height; break;
                case ContentAlignment.BottomRight: x = bounds.Right - size.Width; y = bounds.Bottom - size.Height; break;
            }
            return new Point(x, y);
        }

        private static GraphicsPath CreatePathSafe(RectangleF rect, BtnCornerMode mode, int radius, BtnCornerOption options)
        {
            var path = new GraphicsPath();
            float w = rect.Width, h = rect.Height;
            if (w <= 0f || h <= 0f) { path.AddRectangle(rect); return path; }

            float rr = Math.Max(0f, radius);
            float maxR = Math.Min(w, h) / 2f;
            if (rr > maxR) rr = maxR;

            if (mode == BtnCornerMode.None || rr <= 0f || options == BtnCornerOption.None)
            { path.AddRectangle(rect); return path; }

            float L = rect.Left, T = rect.Top, R = rect.Right, B = rect.Bottom;

            bool tl = options.HasFlag(BtnCornerOption.TopLeft);
            bool tr = options.HasFlag(BtnCornerOption.TopRight);
            bool br = options.HasFlag(BtnCornerOption.BottomRight);
            bool bl = options.HasFlag(BtnCornerOption.BottomLeft);

            if (mode == BtnCornerMode.Round)
            {
                float d = 2f * rr;
                if (d > w) d = w;
                if (d > h) d = h;

                if (tl) path.AddArc(L, T, d, d, 180, 90); else path.AddLine(L, T, L, T);
                if (tr) path.AddArc(R - d, T, d, d, 270, 90); else path.AddLine(R, T, R, T);
                if (br) path.AddArc(R - d, B - d, d, d, 0, 90); else path.AddLine(R, B, R, B);
                if (bl) path.AddArc(L, B - d, d, d, 90, 90); else path.AddLine(L, B, B, B);
                path.CloseFigure();
            }
            else // Bevel
            {
                float r = rr;
                PointF p1 = new PointF(L + (tl ? r : 0), T);
                PointF p2 = new PointF(R - (tr ? r : 0), T);
                PointF p3 = new PointF(R, T + (tr ? r : 0));
                PointF p4 = new PointF(R, B - (br ? r : 0));
                PointF p5 = new PointF(R - (br ? r : 0), B);
                PointF p6 = new PointF(L + (bl ? r : 0), B);
                PointF p7 = new PointF(L, B - (bl ? r : 0));
                PointF p8 = new PointF(L, T + (tl ? r : 0));
                path.AddLines(new[] { p1, p2, p3, p4, p5, p6, p7, p8 });
                path.CloseFigure();
            }
            return path;
        }

        private static Color Blend(Color a, Color b, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }
    }

    [Flags]
    public enum BtnCornerOption
    {
        None = 0,
        TopLeft = 1,
        TopRight = 2,
        BottomRight = 4,
        BottomLeft = 8,
        All = TopLeft | TopRight | BottomRight | BottomLeft,
        Left = TopLeft | BottomLeft,
        Right = TopRight | BottomRight,
        Top = TopLeft | TopRight,
        Bottom = BottomLeft | BottomRight,
        TLeft_BRight = TopLeft | BottomRight,
        TRight_BLeft = TopRight | BottomLeft,
    }

    public enum BtnCornerMode
    {
        None,
        Round,
        Bevel
    }
}
