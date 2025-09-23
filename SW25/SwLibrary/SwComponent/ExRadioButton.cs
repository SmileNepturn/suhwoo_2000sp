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
    public class ExRadioButton : RadioButton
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

        [Category("Appearance")]
        [DefaultValue(true)]
        public bool ShowCheckMark { get; set; } = true;

        public ExRadioButton()
        {
            AutoSize = false;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;

            using (var path = CreatePath(new RectangleF(0, 0, Width, Height),
                                         cornerMode, cornerRadius, cornerOption))
            {
                this.Region = new Region(path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // 1) 표준 라디오 버튼 전체 그리기
            base.OnPaint(e);

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 2) 외곽선(모서리)
            if (borderWidth > 0)
            {
                float half = borderWidth / 2f;
                RectangleF rectBorder = new RectangleF(
                    half,
                    half,
                    Width - borderWidth - 1,
                    Height - borderWidth - 1);

                using (GraphicsPath path = CreatePath(rectBorder, cornerMode, cornerRadius, cornerOption))
                using (Pen p = new Pen(borderColor, borderWidth))
                {
                    p.Alignment = PenAlignment.Center;
                    p.LineJoin = LineJoin.Round;
                    g.DrawPath(p, path);
                }
            }

            //// 3) 체크 마크/라디오 원 숨김 처리
            //if (!ShowCheckMark)
            //{
            //    Rectangle checkRect = GetCheckRect();

            //    // 배경으로 덮어씌움 → 원과 체크 모두 제거
            //    using (Brush b = new SolidBrush(BackColor))
            //        g.FillRectangle(b, checkRect);

            //    // 텍스트 다시 그려서 겹침 방지
            //    TextRenderer.DrawText(g, Text, Font,
            //        new Rectangle(checkRect.Right + 2, 0, Width - checkRect.Right - 2, Height),
            //        ForeColor,
            //        TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            //}
        }

        private Rectangle GetCheckRect()
        {
            // 표준 RadioButton 체크박스 위치 추정 (OS 테마에 따라 다를 수 있음)
            int checkSize = 13;
            int y = (Height - checkSize) / 2;
            return new Rectangle(1, y, checkSize, checkSize);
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

}
