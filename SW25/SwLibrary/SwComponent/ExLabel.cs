using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace SwComponent
{

    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

        [DesignerCategory("Code")]
        public class ExLabel : Label
        {
            // --- 기존 필드/속성 그대로 ---
            private int cornerRadius = 7;
            private CornerMode cornerMode = CornerMode.Round;
            private CornerOption cornerOption = CornerOption.All;
            private Color borderColor = Color.Black;
            private int borderWidth = 1;
            private bool drawFill = true;

            [Category("Appearance")]
            public int CornerRadius { get => cornerRadius; set { cornerRadius = Math.Max(0, value); Invalidate(); } }

            [Category("Appearance")]
            public CornerMode CornerMode { get => cornerMode; set { cornerMode = value; Invalidate(); } }

            [Category("Appearance")]
            public CornerOption CornerOption { get => cornerOption; set { cornerOption = value; Invalidate(); } }

            [Category("Appearance")]
            public Color BorderColor { get => borderColor; set { borderColor = value; Invalidate(); } }

            [Category("Appearance")]
            public int BorderWidth { get => borderWidth; set { borderWidth = Math.Max(0, value); Invalidate(); } }

            [Category("Appearance")]
            public bool DrawFill { get => drawFill; set { drawFill = value; Invalidate(); } }


            [DefaultValue(false)]  // 디자이너가 기본값을 false로 인식
            public override bool AutoSize
            {
                get => base.AutoSize;
                set => base.AutoSize = value;
            }

            public ExLabel()
                {
                    SetStyle(ControlStyles.UserPaint |
                             ControlStyles.AllPaintingInWmPaint |
                             ControlStyles.OptimizedDoubleBuffer |
                             ControlStyles.ResizeRedraw |
                             ControlStyles.SupportsTransparentBackColor, true);

                    // 디자인 타임에서 잘 보이도록 기본 BackColor 설정
                    BackColor = SystemColors.Control;
                    ForeColor = Color.Black;
                AutoSize = false; // 기본값 강제
            }


            protected override void OnPaintBackground(PaintEventArgs pevent)
            {
                // 투명하게 처리하는 대신 부모 배경을 채우기
                if (Parent != null)
                {

                    using (SolidBrush brush = new SolidBrush(Parent.BackColor))
                    {
                        pevent.Graphics.FillRectangle(brush, this.ClientRectangle);
                    }

                //    using (var bmp = new Bitmap(Parent.Width, Parent.Height))
                //    {
                //        Parent.DrawToBitmap(bmp, Parent.ClientRectangle);
                //        pevent.Graphics.DrawImage(bmp, -Left, -Top);
                //    }
            }
                else
                {
                    base.OnPaintBackground(pevent);
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = ClientRectangle;
                RectangleF inner = new RectangleF(rect.X, rect.Y, rect.Width - 1, rect.Height - 1);

                using (GraphicsPath path = CreatePath(inner, cornerMode, cornerRadius, cornerOption))
                {
                    // 배경 채우기
                    if (drawFill || DesignMode)
                    {
                        using (Brush b = new SolidBrush(BackColor))
                            g.FillPath(b, path);
                    }

                    // 외곽선 그리기
                    if (borderWidth > 0)
                    {
                        using (Pen p = new Pen(borderColor, borderWidth))
                        {
                            p.LineJoin = LineJoin.Round;   // 꺾임 부드럽게
                            p.StartCap = LineCap.Round;    // 시작점 둥글게
                            p.EndCap = LineCap.Round;      // 끝점 둥글게
                            g.DrawPath(p, path);
                        }
                    }

                    // 텍스트 출력
                    DrawLabelText(g, rect);
                }
            }

            // --- DrawLabelText, CreatePath 등은 이전 코드 그대로 ---
            private void DrawLabelText(Graphics g, Rectangle rect)
            {
                Rectangle textRect = new Rectangle(rect.X + Padding.Left, rect.Y + Padding.Top,
                                                   Math.Max(0, rect.Width - Padding.Left - Padding.Right),
                                                   Math.Max(0, rect.Height - Padding.Top - Padding.Bottom));

                TextFormatFlags flags = TextFormatFlags.EndEllipsis;

                switch (this.TextAlign)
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

                TextRenderer.DrawText(g, this.Text, this.Font, textRect, this.ForeColor, flags);
            }

            private GraphicsPath CreatePath(RectangleF rect, CornerMode mode, int r, CornerOption options)
            {
                GraphicsPath path = new GraphicsPath();

                if (mode == CornerMode.None || r <= 0 || options == CornerOption.None)
                {
                    path.AddRectangle(rect);
                    path.CloseFigure();
                    return path;
                }

                float maxR = Math.Min(rect.Width, rect.Height) / 2f;
                float rr = Math.Min(r, (int)maxR);

                float left = rect.Left, top = rect.Top, right = rect.Right, bottom = rect.Bottom;

                bool tl = options.HasFlag(CornerOption.TopLeft);
                bool tr = options.HasFlag(CornerOption.TopRight);
                bool br = options.HasFlag(CornerOption.BottomRight);
                bool bl = options.HasFlag(CornerOption.BottomLeft);

                if (mode == CornerMode.Round)
                {
                    if (tl) path.AddArc(left, top, 2 * rr, 2 * rr, 180, 90);
                    else path.AddLine(left, top, left, top);

                    if (tr) path.AddArc(right - 2 * rr, top, 2 * rr, 2 * rr, 270, 90);
                    else path.AddLine(right, top, right, top);

                    if (br) path.AddArc(right - 2 * rr, bottom - 2 * rr, 2 * rr, 2 * rr, 0, 90);
                    else path.AddLine(right, bottom, right, bottom);

                    if (bl) path.AddArc(left, bottom - 2 * rr, 2 * rr, 2 * rr, 90, 90);
                    else path.AddLine(left, bottom, left, bottom);

                    path.CloseFigure();
                }
                else if (mode == CornerMode.Bevel)
                {
                    PointF p1 = new PointF(left + (tl ? rr : 0), top);
                    PointF p2 = new PointF(right - (tr ? rr : 0), top);
                    PointF p3 = new PointF(right, top + (tr ? rr : 0));
                    PointF p4 = new PointF(right, bottom - (br ? rr : 0));
                    PointF p5 = new PointF(right - (br ? rr : 0), bottom);
                    PointF p6 = new PointF(left + (bl ? rr : 0), bottom);
                    PointF p7 = new PointF(left, bottom - (bl ? rr : 0));
                    PointF p8 = new PointF(left, top + (tl ? rr : 0));

                    path.AddLines(new[] { p1, p2, p3, p4, p5, p6, p7, p8 });
                    path.CloseFigure();
                }

                return path;
            }
        }

        //[Flags]
        //public enum CornerOption
        //{
        //    None = 0,
        //    TopLeft = 1,
        //    TopRight = 2,
        //    BottomRight = 4,
        //    BottomLeft = 8,
        //    All = TopLeft | TopRight | BottomRight | BottomLeft,
        //    Left = TopLeft | BottomLeft,
        //    Right = TopRight | BottomRight,
        //    Top = TopLeft | TopRight,
        //    Bottom = BottomLeft | BottomRight,
        //    TLeft_BRight = TopLeft | BottomRight,
        //    TRight_BLeft = TopRight | BottomLeft,
        //}

        //public enum CornerMode
        //{
        //    None,
        //    Round,
        //    Bevel
        //}
   // }



}
