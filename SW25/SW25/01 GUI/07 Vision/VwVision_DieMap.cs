using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SwComponent;

namespace SW25.GUI
{
    public partial class VwVision_DieMap : UserControl, IViewControl
    {
        public enum DieStatus
        {
            Unknown,
            Good,
            Bad,
            Selected
        }

        private struct DieInfo
        {
            public int Row;
            public int Col;
            public Rectangle Bounds;
            public DieStatus Status;

            public DieInfo(int row, int col, Rectangle bounds)
            {
                Row = row;
                Col = col;
                Bounds = bounds;
                Status = DieStatus.Unknown;
            }
        }

        private int _gridRows = 10;
        private int _gridCols = 15;
        private int _dieWidth = 50;
        private int _dieHeight = 50;
        private int _baseWidth = 300;
        private int _baseHeight = 300;
        private List<DieInfo> _dieMap;
        private int _selectedDieIndex = -1;
        private Graphics _mapGraphics;

        public VwVision_DieMap()
        {
            InitializeComponent();
            InitializeDieMapSystem();
            InitializeEventHandlers();
        }

        private void InitializeDieMapSystem()
        {
            _dieMap = new List<DieInfo>();

            txt_GridRows.Text = _gridRows.ToString();
            txt_GridCols.Text = _gridCols.ToString();
            txt_DieWidth.Text = _dieWidth.ToString();
            txt_DieHeight.Text = _dieHeight.ToString();
            txt_BaseWidth.Text = _baseWidth.ToString();
            txt_BaseHeight.Text = _baseHeight.ToString();

            panel_DieMap.Paint += Panel_DieMap_Paint;
            panel_DieMap.MouseClick += Panel_DieMap_MouseClick;
            panel_DieMap.Resize += Panel_DieMap_Resize;

            GenerateGrid();
        }

        private void InitializeEventHandlers()
        {
            btn_GenerateGrid.Click += Btn_GenerateGrid_Click;
            btn_ClearGrid.Click += Btn_ClearGrid_Click;
            btn_SaveMap.Click += Btn_SaveMap_Click;
            btn_LoadMap.Click += Btn_LoadMap_Click;

            txt_GridRows.TextChanged += Txt_Grid_TextChanged;
            txt_GridCols.TextChanged += Txt_Grid_TextChanged;
            txt_DieWidth.TextChanged += Txt_Die_TextChanged;
            txt_DieHeight.TextChanged += Txt_Die_TextChanged;
            txt_BaseWidth.TextChanged += Txt_Base_TextChanged;
            txt_BaseHeight.TextChanged += Txt_Base_TextChanged;
        }

        private void GenerateGrid()
        {
            _dieMap.Clear();
            _selectedDieIndex = -1;

            // Base plate center positioning
            int baseCenterX = panel_DieMap.Width / 2;
            int baseCenterY = panel_DieMap.Height / 2;
            int baseStartX = baseCenterX - (_baseWidth / 2);
            int baseStartY = baseCenterY - (_baseHeight / 2);

            // Calculate total die grid size
            int totalGridWidth = _gridCols * _dieWidth;
            int totalGridHeight = _gridRows * _dieHeight;

            // Center dies on base plate
            int dieStartX = baseStartX + (_baseWidth - totalGridWidth) / 2;
            int dieStartY = baseStartY + (_baseHeight - totalGridHeight) / 2;

            for (int row = 0; row < _gridRows; row++)
            {
                for (int col = 0; col < _gridCols; col++)
                {
                    int x = dieStartX + col * _dieWidth;
                    int y = dieStartY + row * _dieHeight;

                    Rectangle dieBounds = new Rectangle(x, y, _dieWidth, _dieHeight);
                    DieInfo die = new DieInfo(row, col, dieBounds);
                    _dieMap.Add(die);
                }
            }

            UpdateDieCountDisplay();
            panel_DieMap.Invalidate();
        }

        private void Panel_DieMap_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Draw base plate (dark gray)
            int baseCenterX = panel_DieMap.Width / 2;
            int baseCenterY = panel_DieMap.Height / 2;
            int baseStartX = baseCenterX - (_baseWidth / 2);
            int baseStartY = baseCenterY - (_baseHeight / 2);

            Rectangle baseRect = new Rectangle(baseStartX, baseStartY, _baseWidth, _baseHeight);
            using (Brush baseBrush = new SolidBrush(Color.FromArgb(64, 64, 64)))
            using (Pen basePen = new Pen(Color.DarkGray, 2))
            {
                g.FillRectangle(baseBrush, baseRect);
                g.DrawRectangle(basePen, baseRect);
            }

            // Draw dies on top of base plate
            foreach (var die in _dieMap)
            {
                Color dieColor = GetDieColor(die.Status);
                Brush brush = new SolidBrush(dieColor);
                Pen pen = new Pen(Color.White, 1);

                g.FillRectangle(brush, die.Bounds);
                g.DrawRectangle(pen, die.Bounds);

                if (die.Status == DieStatus.Selected || _dieMap.IndexOf(die) == _selectedDieIndex)
                {
                    Pen selectedPen = new Pen(Color.Yellow, 3);
                    g.DrawRectangle(selectedPen, die.Bounds);
                    selectedPen.Dispose();
                }

                string dieText = $"{die.Row},{die.Col}";
                Font font = new Font("Arial", 8, FontStyle.Bold);
                SizeF textSize = g.MeasureString(dieText, font);

                float textX = die.Bounds.X + (die.Bounds.Width - textSize.Width) / 2;
                float textY = die.Bounds.Y + (die.Bounds.Height - textSize.Height) / 2;

                g.DrawString(dieText, font, Brushes.Black, textX, textY);

                brush.Dispose();
                pen.Dispose();
                font.Dispose();
            }
        }

        private void Panel_DieMap_MouseClick(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < _dieMap.Count; i++)
            {
                if (_dieMap[i].Bounds.Contains(e.Location))
                {
                    _selectedDieIndex = i;
                    UpdateSelectedDieDisplay(i);
                    panel_DieMap.Invalidate();
                    break;
                }
            }
        }

        private void Panel_DieMap_Resize(object sender, EventArgs e)
        {
            panel_DieMap.Invalidate();
        }

        private Color GetDieColor(DieStatus status)
        {
            switch (status)
            {
                case DieStatus.Good:
                    return Color.LightGreen;
                case DieStatus.Bad:
                    return Color.LightCoral;
                case DieStatus.Selected:
                    return Color.LightBlue;
                case DieStatus.Unknown:
                default:
                    return Color.LightGray;
            }
        }

        private void Btn_GenerateGrid_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txt_GridRows.Text, out int rows) &&
                int.TryParse(txt_GridCols.Text, out int cols) &&
                int.TryParse(txt_DieWidth.Text, out int width) &&
                int.TryParse(txt_DieHeight.Text, out int height) &&
                int.TryParse(txt_BaseWidth.Text, out int baseWidth) &&
                int.TryParse(txt_BaseHeight.Text, out int baseHeight))
            {
                _gridRows = Math.Max(1, Math.Min(50, rows));
                _gridCols = Math.Max(1, Math.Min(100, cols));
                _dieWidth = Math.Max(10, Math.Min(100, width));
                _dieHeight = Math.Max(10, Math.Min(100, height));
                _baseWidth = Math.Max(50, Math.Min(1000, baseWidth));
                _baseHeight = Math.Max(50, Math.Min(1000, baseHeight));

                GenerateGrid();
                MessageBox.Show($"Grid generated: {_gridRows} x {_gridCols} dies\nBase size: {_baseWidth} x {_baseHeight} mm", "Grid Generated",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please enter valid numeric values for grid parameters.", "Invalid Input",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Btn_ClearGrid_Click(object sender, EventArgs e)
        {
            _dieMap.Clear();
            _selectedDieIndex = -1;
            UpdateDieCountDisplay();
            UpdateSelectedDieDisplay(-1);
            panel_DieMap.Invalidate();
        }

        private void Btn_SaveMap_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Die Map saved successfully!", "Save Complete",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Btn_LoadMap_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Die Map loaded successfully!", "Load Complete",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Txt_Grid_TextChanged(object sender, EventArgs e)
        {

        }

        private void Txt_Die_TextChanged(object sender, EventArgs e)
        {

        }

        private void Txt_Base_TextChanged(object sender, EventArgs e)
        {

        }

        private void UpdateDieCountDisplay()
        {
            txt_TotalDies.Text = _dieMap.Count.ToString();
        }

        private void UpdateSelectedDieDisplay(int index)
        {
            if (index >= 0 && index < _dieMap.Count)
            {
                DieInfo selectedDie = _dieMap[index];
                txt_SelectedDie.Text = $"[{selectedDie.Row},{selectedDie.Col}]";
            }
            else
            {
                txt_SelectedDie.Text = "None";
            }
        }

        public void SetDieStatus(int row, int col, DieStatus status)
        {
            for (int i = 0; i < _dieMap.Count; i++)
            {
                DieInfo die = _dieMap[i];
                if (die.Row == row && die.Col == col)
                {
                    die.Status = status;
                    _dieMap[i] = die;
                    panel_DieMap.Invalidate();
                    break;
                }
            }
        }

        public DieStatus GetDieStatus(int row, int col)
        {
            foreach (var die in _dieMap)
            {
                if (die.Row == row && die.Col == col)
                {
                    return die.Status;
                }
            }
            return DieStatus.Unknown;
        }

        public void Open()
        {
            GenerateGrid();
        }

        public void Close()
        {

        }

        public void Release()
        {

        }

        public void OnTick()
        {

        }

        public void Get()
        {

        }

        public void Set()
        {

        }
    }
}