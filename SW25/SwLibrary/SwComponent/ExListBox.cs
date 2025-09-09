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
    public class ExListBox : ListBox
    {
        private Color _selectedBackColor = Color.Lime;
        private Color _selectedForeColor = Color.Black;
        private Color _borderColor = Color.Gray;

        [Browsable(true)]
        [Category("Ex Appearance")]
        [Description("선택된 항목의 배경색을 설정합니다.")]
        public Color ExSelectedBackColor
        {
            get => _selectedBackColor;
            set { _selectedBackColor = value; this.Invalidate(); }
        }

        [Browsable(true)]
        [Category("Ex Appearance")]
        [Description("선택된 항목의 텍스트 색상을 설정합니다.")]
        public Color ExSelectedForeColor
        {
            get => _selectedForeColor;
            set { _selectedForeColor = value; this.Invalidate(); }
        }

        [Browsable(true)]
        [Category("Ex Appearance")]
        [Description("항목 테두리의 색상을 설정합니다.")]
        public Color ExBorderColor
        {
            get => _borderColor;
            set { _borderColor = value; this.Invalidate(); }
        }

        public ExListBox()
        {
            if (!this.DesignMode)
            {
                this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
                this.UpdateStyles();
            }

            this.DrawMode = DrawMode.OwnerDrawFixed;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.DrawItem += _DrawItem;
        }

        private void _DrawItem(object sender, DrawItemEventArgs e)
        {
            if (this.DesignMode || e.Index < 0 || e.Index >= this.Items.Count)
                return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            int x = e.Bounds.X + 10;
            int y = e.Bounds.Y + ((ItemHeight / 2) - (e.Font.Height / 2));     

            e.DrawBackground();

            using (Brush backBrush = new SolidBrush(selected ? _selectedBackColor : this.BackColor))
            using (Brush textBrush = new SolidBrush(selected ? _selectedForeColor : this.ForeColor))
            using (Pen borderPen = new Pen(Color.Gray))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
                e.Graphics.DrawString(this.Items[e.Index].ToString(), e.Font, textBrush, x, y);

                Rectangle borderRect = new Rectangle(e.Bounds.X, e.Bounds.Y, e.Bounds.Width - 1, e.Bounds.Height - 1);
                //e.Graphics.DrawRectangle(borderPen, borderRect);
                e.Graphics.DrawLine(borderPen, e.Bounds.Left + 10, e.Bounds.Bottom - 1, e.Bounds.Right - 10, e.Bounds.Bottom - 1);
            }

            e.DrawFocusRectangle();
        }
    }
}
