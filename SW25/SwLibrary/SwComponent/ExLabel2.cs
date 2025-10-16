namespace SwComponent
{

    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    [DesignerCategory("Code")]
    public class ExLabel2 : Label
    {
        // --- 기존 필드/속성 그대로 ---
        private int cornerRadius = 7;
        private CornerMode cornerMode = CornerMode.Round;
        private CornerOption cornerOption = CornerOption.All;
        private Color borderColor = Color.Black;
        private int borderWidth = 1;
        private bool drawFill = true;

        [Category("Appearance")]
        public int CornerRadius
        {
            get => cornerRadius;
            set { cornerRadius = Math.Max(0, value); UpdateShapeRegion(); Invalidate(); }
        }

        [Category("Appearance")]
        public CornerMode CornerMode
        {
            get => cornerMode;
            set { cornerMode = value; UpdateShapeRegion(); Invalidate(); }
        }

        [Category("Appearance")]
        public CornerOption CornerOption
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


        [DefaultValue(false)]  // 디자이너가 기본값을 false로 인식
        public override bool AutoSize
        {
            get => base.AutoSize;
            set => base.AutoSize = value;
        }

        public ExLabel2()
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

            UpdateShapeRegion();
        }
        private void UpdateShapeRegion()
        {
            if (Width < 2 || Height < 2)
            {
                this.Region = null;
                return;
            }

            // 컨트롤 전체 영역 기준으로 Region 생성
            RectangleF outer = new RectangleF(0, 0, Width - 1f, Height - 1f);

            using (var path = CreatePathSafe(outer, cornerMode, cornerRadius, cornerOption))
            {
                this.Region?.Dispose();
                this.Region = new Region(path);
            }
        }


        private GraphicsPath CreatePathSafe(RectangleF rect, CornerMode mode, int radius, CornerOption options)
        {
            var path = new GraphicsPath();

            float w = rect.Width, h = rect.Height;
            if (w <= 0f || h <= 0f) { path.AddRectangle(rect); return path; }

            float rr = Math.Max(0f, radius);
            float maxR = Math.Min(w, h) / 2f;
            if (rr > maxR) rr = maxR;

            if (mode == CornerMode.None || rr <= 0f || options == CornerOption.None)
            { path.AddRectangle(rect); return path; }

            float L = rect.Left, T = rect.Top, R = rect.Right, B = rect.Bottom;

            bool tl = options.HasFlag(CornerOption.TopLeft);
            bool tr = options.HasFlag(CornerOption.TopRight);
            bool br = options.HasFlag(CornerOption.BottomRight);
            bool bl = options.HasFlag(CornerOption.BottomLeft);

            if (mode == CornerMode.Round)
            {
                float d = 2f * rr;
                if (d > w) d = w;
                if (d > h) d = h;

                if (tl) path.AddArc(L, T, d, d, 180, 90); else path.AddLine(L, T, L, T);
                if (tr) path.AddArc(R - d, T, d, d, 270, 90); else path.AddLine(R, T, R, T);
                if (br) path.AddArc(R - d, B - d, d, d, 0, 90); else path.AddLine(R, B, R, B);
                if (bl) path.AddArc(L, B - d, d, d, 90, 90); else path.AddLine(L, B, L, B);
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


        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateShapeRegion();
        }


        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            //// 투명하게 처리하는 대신 부모 배경을 채우기
            //if (Parent != null)
            //{

            //    using (SolidBrush brush = new SolidBrush(Parent.BackColor))
            //    {
            //        pevent.Graphics.FillRectangle(brush, this.ClientRectangle);
            //    }

            //    //    using (var bmp = new Bitmap(Parent.Width, Parent.Height))
            //    //    {
            //    //        Parent.DrawToBitmap(bmp, Parent.ClientRectangle);
            //    //        pevent.Graphics.DrawImage(bmp, -Left, -Top);
            //    //    }
            //}
            //else
            //{
            //    base.OnPaintBackground(pevent);
            //}
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 2 || Height < 2) return;

            var g = e.Graphics;

            bool crisp1px = borderWidth <= 1;

            if (crisp1px)
            {
                // 1px 보더는 AntiAlias를 끄고 정수 좌표에 그리면 가장 또렷함
                g.SmoothingMode = SmoothingMode.None;
                g.PixelOffsetMode = PixelOffsetMode.Default;
            }
            else
            {
                // 굵은 보더는 AntiAlias 유지
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            }

            // 컨트롤 외곽(Region은 이걸로 만들었음)
            RectangleF outer = new RectangleF(0, 0, Width - 1f, Height - 1f);

            // 보더는 Region 밖으로 튀지 않도록 안쪽으로 살짝 넣어서 그림
            float inset = Math.Max(0f, borderWidth / 2f);
            RectangleF borderRect = RectangleF.Inflate(outer, -inset, -inset);

            // 혹시 아주 작아져서 그릴 수 없을 때 방어
            if (borderRect.Width <= 0f || borderRect.Height <= 0f) return;

            using (var path = CreatePathSafe(borderRect, cornerMode, cornerRadius, cornerOption))
            {
                // 내부 채우기
                if (drawFill)
                {
                    using (Brush b = new SolidBrush(BackColor))
                        g.FillPath(b, path);
                }

                // 외곽선(보더)
                if (borderWidth > 0)
                {
                    using (Pen p = new Pen(borderColor, borderWidth))
                    {
                        p.Alignment = PenAlignment.Inset;   // 경계 밖으로 반 픽셀 나감 방지
                        p.LineJoin = LineJoin.Round;
                        p.StartCap = LineCap.Round;
                        p.EndCap = LineCap.Round;

                        g.DrawPath(p, path);
                    }
                }

                // 텍스트
                DrawLabelText(g, this.ClientRectangle);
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



    
