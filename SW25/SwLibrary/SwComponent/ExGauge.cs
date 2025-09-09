using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SwComponent
{
    [DefaultEvent("ValueChanged")]
    public partial class ExGauge : UserControl
    {
        private float _value = 0;
        private float _targetValue = 0;
        private float _displayValue = 0;

        private Timer _animTimer = new Timer();

        public ExGauge()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            _animTimer.Interval = 20;
            _animTimer.Tick += AnimTick;
            this.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.ForeColor = Color.White;
            this.BackColor = Color.Black;
        }

        private void AnimTick(object sender, EventArgs e)
        {
            float delta = (_targetValue - _displayValue) * 0.1f;
            if (Math.Abs(delta) < 0.5f)
            {
                _displayValue = _targetValue;
                _animTimer.Stop();
            }
            else
            {
                _displayValue += delta;
            }
            Invalidate();
        }

        [Category("Gauge"), Description("게이지 값")]
        public float ExValue
        {
            get => _value;
            set
            {
                _value = Math.Max(ExMin, Math.Min(ExMax, value));
                _targetValue = _value;
                _animTimer.Start();
                Invalidate();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Category("Gauge"), Description("최소값")]
        public float ExMin { get; set; } = 0;

        [Category("Gauge"), Description("최대값")]
        public float ExMax { get; set; } = 180;

        [Category("Gauge"), Description("정상범위 시작")]
        public float ExOkStart { get; set; } = 0;

        [Category("Gauge"), Description("정상범위 끝")]
        public float ExOkEnd { get; set; } = 60;

        [Category("Gauge"), Description("경고범위 시작")]
        public float ExWarningStart { get; set; } = 60;

        [Category("Gauge"), Description("경고범위 끝")]
        public float ExWarningEnd { get; set; } = 120;

        [Category("Gauge"), Description("위험범위 시작")]
        public float ExDangerStart { get; set; } = 120;

        [Category("Gauge"), Description("위험범위 끝")]
        public float ExDangerEnd { get; set; } = 180;

        [Category("Gauge"), Description("단위")]
        public string ExUnit { get; set; } = "rpm";

        public event EventHandler ValueChanged;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int cx = Width / 2;
            int cy = Height - 10;
            int radius = Math.Min(Width, Height * 2) / 2 - 10;
            Rectangle rect = new Rectangle(cx - radius, cy - radius, radius * 2, radius * 2);

            float sweep = 180f * (_displayValue - ExMin) / (ExMax - ExMin);
            float angle = 180 + sweep;

            // 배경 전체
            using (Pen basePen = new Pen(Color.DimGray, 20)) g.DrawArc(basePen, rect, 180, 180);

            // 범위별 색상
            DrawColorRange(g, rect, ExOkStart, ExOkEnd, Color.Lime);
            DrawColorRange(g, rect, ExWarningStart, ExWarningEnd, Color.Gold);
            DrawColorRange(g, rect, ExDangerStart, ExDangerEnd, Color.Red);

            // 바늘
            double rad = Math.PI * angle / 180.0;
            int len = radius - 15;
            PointF end = new PointF(cx + (float)(len * Math.Cos(rad)), cy + (float)(len * Math.Sin(rad)));
            using (Pen needlePen = new Pen(Color.Red, 4)) g.DrawLine(needlePen, new PointF(cx, cy), end);

            // 중심
            g.FillEllipse(Brushes.Black, cx - 5, cy - 5, 10, 10);

            // 텍스트
            string text = $"{_displayValue:0} {ExUnit}";
            SizeF sz = g.MeasureString(text, Font);
            g.DrawString(text, Font, new SolidBrush(ForeColor), cx - sz.Width / 2, cy - radius / 2);
        }

        private void DrawColorRange(Graphics g, Rectangle rect, float fromVal, float toVal, Color color)
        {
            float fromAngle = 180f * (fromVal - ExMin) / (ExMax - ExMin);
            float sweep = 180f * (toVal - fromVal) / (ExMax - ExMin);
            using (Pen pen = new Pen(color, 20))
            {
                g.DrawArc(pen, rect, 180 + fromAngle, sweep);
            }
        }

        private PointF GetPointOnArc(Rectangle rect, float angle)
        {
            float radius = rect.Width / 2f;
            double rad = Math.PI * angle / 180.0;
            float cx = rect.X + rect.Width / 2;
            float cy = rect.Y + rect.Height;
            return new PointF(
                cx + (float)(radius * Math.Cos(rad)),
                cy + (float)(radius * Math.Sin(rad))
            );
        }
    }
}
