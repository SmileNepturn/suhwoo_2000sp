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
    public class ExButton : Button
    {
        private int cornerRadius = 12;
        private CornerMode cornerMode = CornerMode.Round;
        private CornerOption cornerOption = CornerOption.All;
        private Color borderColor = Color.Black;
        private Color pressColor = Color.DarkGray;
        private int borderWidth = 1;

        [Category("Appearance")]
        public int CornerRadius { get => cornerRadius; set { cornerRadius = Math.Max(0, value); UpdateRegion(); Invalidate(); } }

        [Category("Appearance")]
        public CornerMode CornerMode { get => cornerMode; set { cornerMode = value; UpdateRegion(); Invalidate(); } }

        [Category("Appearance")]
        public CornerOption CornerOption { get => cornerOption; set { cornerOption = value; UpdateRegion(); Invalidate(); } }

        [Category("Appearance")]
        public Color BorderColor { get => borderColor; set { borderColor = value; Invalidate(); } }

        [Category("Appearance")]
        public Color PressColor { get => pressColor; set { pressColor = value; Invalidate(); } }

        [Category("Appearance")]
        public int BorderWidth { get => borderWidth; set { borderWidth = Math.Max(0, value); UpdateRegion(); Invalidate(); } }

        public ExButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0; // 시스템 기본 테두리 제거
            AutoSize = false;
        }

        protected override bool ShowFocusCues => false; // 포커스 테두리 제거

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using (var path = CreatePath(new RectangleF(0, 0, Width , Height), cornerMode, cornerRadius, cornerOption))
            {
                Region = new Region(path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF rect = new RectangleF(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = CreatePath(rect, cornerMode, cornerRadius, cornerOption))
            {
                // 1) 배경 채우기 (눌림/마우스 오버 처리 포함)
                Color fill = BackColor;
                if (!Enabled)
                    fill = SystemColors.ControlDark;
                else if (MouseButtons == MouseButtons.Left && ClientRectangle.Contains(PointToClient(Cursor.Position)))
                    fill = ControlPaint.Dark(pressColor, 0.2f); // Pressed 색상
                else if (ClientRectangle.Contains(PointToClient(Cursor.Position)))
                    fill = ControlPaint.Light(BackColor, 0.2f); // Hot 색상

                using (Brush b = new SolidBrush(fill))
                    g.FillPath(b, path);

                //// 2) 외곽선
                //if (borderWidth > 0)
                //{
                //    using (Pen p = new Pen(borderColor, borderWidth))
                //    {
                //        p.Alignment = PenAlignment.Inset;
                //        p.LineJoin = LineJoin.Round;
                //        g.DrawPath(p, path);
                //    }
                //}


                //// 2) 외곽선
                //if (borderWidth > 0)
                //{
                //    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                //    // 펜 위치 보정
                //    float offset = (borderWidth % 2 == 1) ? 0.5f : 0f;
                //    rect = new RectangleF(offset, offset, Width - 1 - 2 * offset, Height - 1 - 2 * offset);

                //    using (GraphicsPath path2 = CreatePath(rect, cornerMode, cornerRadius, cornerOption))
                //    using (Pen p = new Pen(borderColor, borderWidth))
                //    {
                //        p.Alignment = PenAlignment.Center; // 중앙 정렬
                //        p.LineJoin = LineJoin.Round;
                //        e.Graphics.DrawPath(p, path2);
                //    }
                //}


                if (borderWidth > 0)
                {
                    // 픽셀 정확도를 위해 보정
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;       // 곡선은 부드럽게
                    e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality; // 픽셀 위치 보정
                                                                              // e.Graphics.PixelOffsetMode = PixelOffsetMode.Half; // 픽셀 정렬 보정


                    float offset = borderWidth / 2f;
                    rect = new RectangleF(
                        offset, // + 0.5f,
                        offset, // + 0.5f,
                        Width - borderWidth ,
                        Height - borderWidth );



                    using (GraphicsPath path2 = CreatePath(rect, cornerMode, cornerRadius, cornerOption))
                    using (Pen p = new Pen(borderColor, borderWidth))
                    {
                        p.Alignment = PenAlignment.Center; // 가운데 정렬
                        // p.Alignment = PenAlignment.Inset; // ✅ 경계선 안쪽으로만 그리기
                        p.LineJoin = LineJoin.Round;   // 모서리 부드럽게
                        e.Graphics.DrawPath(p, path2);
                    }

                    // 다시 안티앨리어싱 복원
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.PixelOffsetMode = PixelOffsetMode.Default;
                }


                //if (borderWidth > 0)
                //{
                //    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;       // 곡선은 부드럽게
                //    e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality; // 픽셀 위치 보정

                //    float offset = borderWidth / 2f;
                //    RectangleF rect = new RectangleF(
                //        offset,
                //        offset,
                //        Width - borderWidth,
                //        Height - borderWidth);

                //    using (GraphicsPath path = CreatePath(rect, cornerMode, cornerRadius, cornerOption))
                //    using (Pen p = new Pen(borderColor, borderWidth))
                //    {
                //        p.Alignment = PenAlignment.Center;
                //        p.LineJoin = LineJoin.Round;   // 모서리 부드럽게
                //        e.Graphics.DrawPath(p, path);
                //    }
                //}


                // 3) 텍스트 그리기
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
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
                if (tl) path.AddArc(left, top, 2 * rr, 2 * rr, 180, 90); else path.AddLine(left, top, left, top);
                // if (tl) path.AddArc(left, top, 2 * rr, 2 * rr, 180, 90); else path.AddLine(left, top, left, top);
                if (tr) path.AddArc(right - 2 * rr, top, 2 * rr, 2 * rr, 270, 90); else path.AddLine(right, top, right, top);
                //? if (br) path.AddArc(right - 2 * rr, bottom - 2 * rr, 2 * rr, 0, 90); else path.AddLine(right, bottom, right, bottom);
                if (br) path.AddArc(right - 2 * rr, bottom - 2 * rr, 2 * rr, 2 * rr, 0, 90); else path.AddLine(right, bottom, right, bottom);

                if (bl) path.AddArc(left, bottom - 2 * rr, 2 * rr, 2 * rr, 90, 90); else path.AddLine(left, bottom, left, bottom);
                path.CloseFigure();
            }
            else // Bevel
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

    /*
            [DesignerCategory("Code")]
            public class ExButton : Button
            {
                private int cornerRadius = 7;
                private CornerMode cornerMode = CornerMode.Round;
                private CornerOption cornerOption = CornerOption.All;
                private Color borderColor = Color.Black;
                private int borderWidth = 1;

                [Category("Appearance")]
                public int CornerRadius
                {
                    get => cornerRadius;
                    set { cornerRadius = Math.Max(0, value); UpdateRegion(); Invalidate(); }
                }

                [Category("Appearance")]
                public CornerMode CornerMode
                {
                    get => cornerMode;
                    set { cornerMode = value; UpdateRegion(); Invalidate(); }
                }

                [Category("Appearance")]
                public CornerOption CornerOption
                {
                    get => cornerOption;
                    set { cornerOption = value; UpdateRegion(); Invalidate(); }
                }

                [Category("Appearance")]
                public Color BorderColor
                {
                    get => borderColor;
                    set { borderColor = value; Invalidate(); }
                }

                [Category("Appearance")]
                public int BorderWidth
                {
                    get => borderWidth;
                    set { borderWidth = Math.Max(0, value); UpdateRegion(); Invalidate(); }
                }

                protected override bool ShowFocusCues => false;

                public ExButton()
                {
                    AutoSize = false;
                    // UserPaint 스타일은 켜지지 않음 → 표준 버튼의 시스템 렌더링 유지
                }

                protected override void OnResize(EventArgs e)
                {
                    base.OnResize(e);
                    UpdateRegion();
                }

                private void UpdateRegion()
                {
                    if (Width <= 0 || Height <= 0) return;

                    using (var path = CreatePath(new RectangleF(0, 0, Width - 1, Height - 1),
                                                 cornerMode, cornerRadius, cornerOption))
                    {
                        this.Region = new Region(path);
                    }
                }

            //protected override void OnPaint(PaintEventArgs e)
            //{
            //    // 1) 기본 버튼 렌더링 (시스템/테마)
            //    base.OnPaint(e);

            //    // 2) 외곽선만 커스텀으로 덧그리기
            //    if (borderWidth > 0)
            //    {
            //        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            //        using (var path = CreatePath(new RectangleF(0, 0, Width - 1, Height - 1),
            //                                     cornerMode, cornerRadius, cornerOption))
            //        using (var pen = new Pen(borderColor, borderWidth))
            //        {
            //            pen.Alignment = PenAlignment.Inset;
            //            pen.LineJoin = LineJoin.Round;
            //            e.Graphics.DrawPath(pen, path);
            //        }
            //    }
            //}


            protected override void OnPaint(PaintEventArgs e)
            {
                // 1) 기본 버튼 렌더링
                base.OnPaint(e);

                // 2) 외곽선만 커스텀으로 덧그리기
                if (borderWidth > 0)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var path = CreatePath(new RectangleF(0, 0, Width - 2, Height - 2),
                                                 cornerMode, cornerRadius, cornerOption))
                    using (var pen = new Pen(borderColor, borderWidth))
                    {
                        pen.Alignment = PenAlignment.Inset;
                        pen.LineJoin = LineJoin.Round;
                        e.Graphics.DrawPath(pen, path);
                    }
                }

                // 3) 포커스 표시: 모서리를 따라 점선으로 그리기
                if (Focused && ShowFocusCues)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    RectangleF focusRect = new RectangleF(3, 3, Width - 7, Height - 7);

                    using (var path = CreatePath(focusRect, cornerMode, cornerRadius, cornerOption))
                    using (var pen = new Pen(ForeColor, 1))
                    {
                        pen.DashStyle = DashStyle.Dot;   // 점선 스타일
                        pen.Alignment = PenAlignment.Inset;
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            }


            //protected override void OnPaint(PaintEventArgs e)
            //{
            //    // 1) 기본 버튼 렌더링
            //    base.OnPaint(e);

            //    // 2) 외곽선만 커스텀으로 덧그리기
            //    if (borderWidth > 0)
            //    {
            //        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            //        using (var path = CreatePath(new RectangleF(0, 0, Width - 1, Height - 1),
            //                                     cornerMode, cornerRadius, cornerOption))
            //        using (var pen = new Pen(borderColor, borderWidth))
            //        {
            //            pen.Alignment = PenAlignment.Inset;
            //            pen.LineJoin = LineJoin.Round;
            //            e.Graphics.DrawPath(pen, path);
            //        }
            //    }

            //    // 👉 포커스 표시 부분은 완전히 제거
            //}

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
                        if (tl) path.AddArc(left, top, 2 * rr, 2 * rr, 180, 90); else path.AddLine(left, top, left, top);
                        if (tr) path.AddArc(right - 2 * rr, top, 2 * rr, 2 * rr, 270, 90); else path.AddLine(right, top, right, top);
                        if (br) path.AddArc(right - 2 * rr, bottom - 2 * rr, 2 * rr, 2 * rr, 0, 90); else path.AddLine(right, bottom, right, bottom);
                        if (bl) path.AddArc(left, bottom - 2 * rr, 2 * rr, 2 * rr, 90, 90); else path.AddLine(left, bottom, left, bottom);
                        path.CloseFigure();
                    }
                    else // Bevel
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


    */






    /*
        using System;
        using System.ComponentModel;
        using System.Drawing;
        using System.Drawing.Drawing2D;
        using System.Windows.Forms;
        using System.Windows.Forms.VisualStyles;


            [DesignerCategory("Code")]
            public class ExButton : Button
            {
                private int cornerRadius = 12;
                private CornerMode cornerMode = CornerMode.Round;
                private CornerOption cornerOption = CornerOption.All;
                private Color borderColor = Color.Black;
                private int borderWidth = 1;

                [Category("Appearance")]
                public int CornerRadius
                {
                    get => cornerRadius;
                    set { cornerRadius = Math.Max(0, value); UpdateRegion(); Invalidate(); }
                }

                [Category("Appearance")]
                public CornerMode CornerMode
                {
                    get => cornerMode;
                    set { cornerMode = value; UpdateRegion(); Invalidate(); }
                }

                [Category("Appearance")]
                public CornerOption CornerOption
                {
                    get => cornerOption;
                    set { cornerOption = value; UpdateRegion(); Invalidate(); }
                }

                [Category("Appearance")]
                public Color BorderColor
                {
                    get => borderColor;
                    set { borderColor = value; Invalidate(); }
                }

                [Category("Appearance")]
                public int BorderWidth
                {
                    get => borderWidth;
                    set { borderWidth = Math.Max(0, value); Invalidate(); }
                }

                public ExButton()
                {
                    // 기본 Button 동작을 해치지 않기 위해 UserPaint 스타일을 켜지 않습니다.
                    // 기본 FlatStyle은 디자이너에서 조절 가능합니다.
                    AutoSize = false;
                }

                protected override void OnHandleCreated(EventArgs e)
                {
                    base.OnHandleCreated(e);
                    UpdateRegion();
                }

                protected override void OnResize(EventArgs e)
                {
                    base.OnResize(e);
                    UpdateRegion();
                }

                private void UpdateRegion()
                {
                    if (Width <= 0 || Height <= 0) return;

                    // Region 계산시 외곽선의 두께를 고려해서 약간 내부 패딩을 줄 수 있습니다.
                    float shrink = Math.Max(0, borderWidth / 2f);
                    using (var path = CreatePath(new RectangleF(shrink, shrink, Width - 1 - 2 * shrink, Height - 1 - 2 * shrink),
                                                cornerMode, cornerRadius, cornerOption))
                    {
                        this.Region = new Region(path);
                    }
                }

                protected override void OnPaint(PaintEventArgs pe)
                {
                    pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // PushButtonState 결정 (간단히 마우스 캡쳐로 클릭 상태를 판별)
                    PushButtonState state;
                    if (!Enabled) state = PushButtonState.Disabled;
                    else
                    {
                        bool isPressed = Capture && ClientRectangle.Contains(PointToClient(Cursor.Position));
                        if (isPressed) state = PushButtonState.Pressed;
                        else state = PushButtonState.Normal;
                    }

                    // Visual Styles 지원하면 ButtonRenderer 로 내부(배경, 하이라이트, 텍스트 일부)를 그림
                    //if (ButtonRenderer.RenderMatchingApplicationState)
                    //{
                    //    // **중요**: DrawButton(…, bool drawFocus, PushButtonState state) 형식을 사용합니다.
                    //    ButtonRenderer.DrawButton(pe.Graphics, ClientRectangle, Text, Font, this.Focused, state);
                    //}
                    //else
                    {
                        // VisualStyle 미지원 환경에 대한 폴백(기본 그리기)
                        base.OnPaint(pe);
                    }

                    // 커스텀 외곽선만 오버레이. 경계가 겹치지 않도록 내부로 약간 줄인 패스 사용.
                    if (borderWidth > 0)
                    {
                        float halfPen = borderWidth / 2f;
                        using (var path = CreatePath(new RectangleF(halfPen, halfPen, Width - 1 - 2 * halfPen, Height - 1 - 2 * halfPen),
                                                    cornerMode, cornerRadius, cornerOption))
                        using (var pen = new Pen(borderColor, borderWidth))
                        {
                            pen.LineJoin = LineJoin.Round;
                            pe.Graphics.DrawPath(pen, path);
                        }
                    }

                    // (참고) 포커스 사각형/키보드 반응 등은 ButtonRenderer가 처리하므로 별도 처리 불필요
                }

                // ExLabel과 동일한 CreatePath 구현 (Round / Bevel / None 지원)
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
                        if (tl) path.AddArc(left, top, 2 * rr, 2 * rr, 180, 90); else path.AddLine(left, top, left, top);
                        if (tr) path.AddArc(right - 2 * rr, top, 2 * rr, 2 * rr, 270, 90); else path.AddLine(right, top, right, top);
                        if (br) path.AddArc(right - 2 * rr, bottom - 2 * rr, 2 * rr, 2 * rr, 0, 90); else path.AddLine(right, bottom, right, bottom);
                        if (bl) path.AddArc(left, bottom - 2 * rr, 2 * rr, 2 * rr, 90, 90); else path.AddLine(left, bottom, left, bottom);
                        path.CloseFigure();
                    }
                    else // Bevel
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

        */


    //using System;
    //using System.ComponentModel;
    //using System.Drawing;
    //using System.Drawing.Drawing2D;
    //using System.Windows.Forms;
    //using System.Windows.Forms.VisualStyles;

    //[DesignerCategory("Code")]
    //public class ExButton : Button
    //{
    //    private int cornerRadius = 12;
    //    private CornerMode cornerMode = CornerMode.Round;
    //    private CornerOption cornerOption = CornerOption.All;
    //    private Color borderColor = Color.Black;
    //    private int borderWidth = 1;

    //    [Category("Appearance")]
    //    public int CornerRadius
    //    {
    //        get => cornerRadius;
    //        set { cornerRadius = Math.Max(0, value); UpdateRegion(); Invalidate(); }
    //    }

    //    [Category("Appearance")]
    //    public CornerMode CornerMode
    //    {
    //        get => cornerMode;
    //        set { cornerMode = value; UpdateRegion(); Invalidate(); }
    //    }

    //    [Category("Appearance")]
    //    public CornerOption CornerOption
    //    {
    //        get => cornerOption;
    //        set { cornerOption = value; UpdateRegion(); Invalidate(); }
    //    }

    //    [Category("Appearance")]
    //    public Color BorderColor
    //    {
    //        get => borderColor;
    //        set { borderColor = value; Invalidate(); }
    //    }

    //    [Category("Appearance")]
    //    public int BorderWidth
    //    {
    //        get => borderWidth;
    //        set { borderWidth = Math.Max(0, value); Invalidate(); }
    //    }

    //    public ExButton()
    //    {
    //        // 표준 버튼의 기본 렌더링과 동작을 유지하기 위해
    //        // ControlStyles.UserPaint 를 설정하지 않습니다.
    //        // FlatStyle 기본(standard/system) 그대로 사용하면 됩니다.
    //        // 필요시 디자이너에서 FlatStyle을 바꿔도 동작은 유지됩니다.
    //        AutoSize = false;
    //    }

    //    protected override void OnHandleCreated(EventArgs e)
    //    {
    //        base.OnHandleCreated(e);
    //        UpdateRegion();
    //    }

    //    protected override void OnResize(EventArgs e)
    //    {
    //        base.OnResize(e);
    //        UpdateRegion();
    //    }

    //    private void UpdateRegion()
    //    {
    //        if (Width <= 0 || Height <= 0) return;

    //        using (var path = CreatePath(new RectangleF(0, 0, Width-1 , Height-1), cornerMode, cornerRadius, cornerOption))
    //        {
    //            // Region을 새로 할당하면 클릭 영역 및 마우스 이벤트 범위도 함께 변경됩니다.
    //            this.Region = new Region(path);
    //        }
    //    }

    //    protected override void OnPaint(PaintEventArgs pe)
    //    {
    //        // 표준 버튼 그리기(테마/시스템 렌더링 유지)
    //        // base.OnPaint(pe);

    //        pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

    //        // 표준 버튼 내부는 ButtonRenderer 사용
    //        PushButtonState state = Enabled ?
    //            (Capture && ClientRectangle.Contains(PointToClient(Cursor.Position)) ? PushButtonState.Pressed : PushButtonState.Normal)
    //            : PushButtonState.Disabled;

    //        ButtonRenderer.DrawButton(pe.Graphics, ClientRectangle, Text, Font, Focused, state == PushButtonState.Pressed, null);


    //        // 그 위에 커스텀 테두리(있는 경우)만 오버레이
    //        if (borderWidth > 0)
    //        {
    //            pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
    //            //using (var path = CreatePath(new RectangleF(0, 0, Width - 1, Height - 1), cornerMode, cornerRadius, cornerOption))
    //            using (var path = CreatePath(new RectangleF(0, 0, Width-2, Height-2), cornerMode, cornerRadius, cornerOption))
    //            using (var pen = new Pen(borderColor, borderWidth))
    //            {
    //                pen.LineJoin = LineJoin.Round;
    //                // 중심 선을 정확히 보이게 하기 위해 펜의 캡은 기본으로 둠
    //                pe.Graphics.DrawPath(pen, path);
    //            }
    //        }
    //    }

    //    // ExLabel과 동일한 로직의 CreatePath (Round / Bevel / None 지원)
    //    private GraphicsPath CreatePath(RectangleF rect, CornerMode mode, int r, CornerOption options)
    //    {
    //        GraphicsPath path = new GraphicsPath();

    //        if (mode == CornerMode.None || r <= 0 || options == CornerOption.None)
    //        {
    //            path.AddRectangle(rect);
    //            path.CloseFigure();
    //            return path;
    //        }

    //        float maxR = Math.Min(rect.Width, rect.Height) / 2f;
    //        float rr = Math.Min(r, (int)maxR);

    //        float left = rect.Left, top = rect.Top, right = rect.Right, bottom = rect.Bottom;

    //        bool tl = options.HasFlag(CornerOption.TopLeft);
    //        bool tr = options.HasFlag(CornerOption.TopRight);
    //        bool br = options.HasFlag(CornerOption.BottomRight);
    //        bool bl = options.HasFlag(CornerOption.BottomLeft);

    //        if (mode == CornerMode.Round)
    //        {
    //            if (tl) path.AddArc(left, top, 2 * rr, 2 * rr, 180, 90); else path.AddLine(left, top, left, top);
    //            if (tr) path.AddArc(right - 2 * rr, top, 2 * rr, 2 * rr, 270, 90); else path.AddLine(right, top, right, top);
    //            if (br) path.AddArc(right - 2 * rr, bottom - 2 * rr, 2 * rr, 2 * rr, 0, 90); else path.AddLine(right, bottom, right, bottom);
    //            if (bl) path.AddArc(left, bottom - 2 * rr, 2 * rr, 2 * rr, 90, 90); else path.AddLine(left, bottom, left, bottom);
    //            path.CloseFigure();
    //        }
    //        else // Bevel
    //        {
    //            PointF p1 = new PointF(left + (tl ? rr : 0), top);
    //            PointF p2 = new PointF(right - (tr ? rr : 0), top);
    //            PointF p3 = new PointF(right, top + (tr ? rr : 0));
    //            PointF p4 = new PointF(right, bottom - (br ? rr : 0));
    //            PointF p5 = new PointF(right - (br ? rr : 0), bottom);
    //            PointF p6 = new PointF(left + (bl ? rr : 0), bottom);
    //            PointF p7 = new PointF(left, bottom - (bl ? rr : 0));
    //            PointF p8 = new PointF(left, top + (tl ? rr : 0));

    //            path.AddLines(new[] { p1, p2, p3, p4, p5, p6, p7, p8 });
    //            path.CloseFigure();
    //        }

    //        return path;
    //    }
    //}

}

