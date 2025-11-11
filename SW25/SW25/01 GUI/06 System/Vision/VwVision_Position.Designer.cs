namespace SW25.GUI
{
    partial class VwVision_Position
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.label12 = new System.Windows.Forms.Label();
            this.pnl_StepPosition = new System.Windows.Forms.Panel();
            this.lbl_StepPositionHeader = new System.Windows.Forms.Label();
            this.lbl_StepSelect = new System.Windows.Forms.Label();
            this.cmb_StepSelect = new System.Windows.Forms.ComboBox();
            this.lbl_MoveAmount = new System.Windows.Forms.Label();
            this.lbl_XControl = new System.Windows.Forms.Label();
            this.lbl_YControl = new System.Windows.Forms.Label();
            this.pnl_Stat = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Move001 = new SwComponent.ExButton();
            this.btn_Move01 = new SwComponent.ExButton();
            this.btn_Move1 = new SwComponent.ExButton();
            this.btn_XRight = new SwComponent.ExButton();
            this.btn_XLeft = new SwComponent.ExButton();
            this.btn_YUp = new SwComponent.ExButton();
            this.btn_YDown = new SwComponent.ExButton();
            this.lbl_X_Header = new SwComponent.ExLabel();
            this.lbl_Y_Header = new SwComponent.ExLabel();
            this.txt_StepCount = new SwComponent.ExTextBox();
            this.pnl_StepPosition.SuspendLayout();
            this.pnl_Stat.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label12.Location = new System.Drawing.Point(25, 46);
            this.label12.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label12.Name = "label12";
            this.label12.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label12.Size = new System.Drawing.Size(104, 30);
            this.label12.TabIndex = 323;
            this.label12.Text = "Step Count";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnl_StepPosition
            // 
            this.pnl_StepPosition.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_StepPosition.Controls.Add(this.lbl_StepPositionHeader);
            this.pnl_StepPosition.Controls.Add(this.lbl_X_Header);
            this.pnl_StepPosition.Controls.Add(this.lbl_Y_Header);
            this.pnl_StepPosition.Location = new System.Drawing.Point(28, 131);
            this.pnl_StepPosition.Name = "pnl_StepPosition";
            this.pnl_StepPosition.Size = new System.Drawing.Size(537, 398);
            this.pnl_StepPosition.TabIndex = 1;
            // 
            // lbl_StepPositionHeader
            // 
            this.lbl_StepPositionHeader.BackColor = System.Drawing.Color.DimGray;
            this.lbl_StepPositionHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_StepPositionHeader.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_StepPositionHeader.ForeColor = System.Drawing.Color.White;
            this.lbl_StepPositionHeader.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_StepPositionHeader.Location = new System.Drawing.Point(0, 0);
            this.lbl_StepPositionHeader.Name = "lbl_StepPositionHeader";
            this.lbl_StepPositionHeader.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lbl_StepPositionHeader.Size = new System.Drawing.Size(537, 30);
            this.lbl_StepPositionHeader.TabIndex = 0;
            this.lbl_StepPositionHeader.Text = "STEP POSITION CONTROL";
            this.lbl_StepPositionHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_StepSelect
            // 
            this.lbl_StepSelect.BackColor = System.Drawing.Color.LightGray;
            this.lbl_StepSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_StepSelect.ForeColor = System.Drawing.Color.Black;
            this.lbl_StepSelect.Location = new System.Drawing.Point(19, 55);
            this.lbl_StepSelect.Name = "lbl_StepSelect";
            this.lbl_StepSelect.Size = new System.Drawing.Size(104, 39);
            this.lbl_StepSelect.TabIndex = 3;
            this.lbl_StepSelect.Text = "STEP:";
            this.lbl_StepSelect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmb_StepSelect
            // 
            this.cmb_StepSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_StepSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.cmb_StepSelect.FormattingEnabled = true;
            this.cmb_StepSelect.Location = new System.Drawing.Point(128, 55);
            this.cmb_StepSelect.Name = "cmb_StepSelect";
            this.cmb_StepSelect.Size = new System.Drawing.Size(155, 39);
            this.cmb_StepSelect.TabIndex = 4;
            this.cmb_StepSelect.SelectedIndexChanged += new System.EventHandler(this.cmb_StepSelect_SelectedIndexChanged);
            // 
            // lbl_MoveAmount
            // 
            this.lbl_MoveAmount.BackColor = System.Drawing.Color.LightGray;
            this.lbl_MoveAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_MoveAmount.ForeColor = System.Drawing.Color.Black;
            this.lbl_MoveAmount.Location = new System.Drawing.Point(318, 55);
            this.lbl_MoveAmount.Name = "lbl_MoveAmount";
            this.lbl_MoveAmount.Size = new System.Drawing.Size(120, 39);
            this.lbl_MoveAmount.TabIndex = 5;
            this.lbl_MoveAmount.Text = "Move Step:";
            this.lbl_MoveAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_XControl
            // 
            this.lbl_XControl.BackColor = System.Drawing.Color.LightGray;
            this.lbl_XControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_XControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_XControl.ForeColor = System.Drawing.Color.Black;
            this.lbl_XControl.Location = new System.Drawing.Point(22, 130);
            this.lbl_XControl.Name = "lbl_XControl";
            this.lbl_XControl.Size = new System.Drawing.Size(90, 90);
            this.lbl_XControl.TabIndex = 7;
            this.lbl_XControl.Text = "X AXIS:";
            this.lbl_XControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_YControl
            // 
            this.lbl_YControl.BackColor = System.Drawing.Color.LightGray;
            this.lbl_YControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_YControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_YControl.ForeColor = System.Drawing.Color.Black;
            this.lbl_YControl.Location = new System.Drawing.Point(348, 129);
            this.lbl_YControl.Name = "lbl_YControl";
            this.lbl_YControl.Size = new System.Drawing.Size(90, 90);
            this.lbl_YControl.TabIndex = 11;
            this.lbl_YControl.Text = "Y AXIS:";
            this.lbl_YControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_Stat
            // 
            this.pnl_Stat.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Stat.Controls.Add(this.txt_StepCount);
            this.pnl_Stat.Controls.Add(this.label1);
            this.pnl_Stat.Controls.Add(this.label12);
            this.pnl_Stat.Location = new System.Drawing.Point(28, 10);
            this.pnl_Stat.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.pnl_Stat.Name = "pnl_Stat";
            this.pnl_Stat.Size = new System.Drawing.Size(537, 95);
            this.pnl_Stat.TabIndex = 311;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(537, 30);
            this.label1.TabIndex = 309;
            this.label1.Text = "STEP CONFIGRATION";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lbl_StepSelect);
            this.panel1.Controls.Add(this.cmb_StepSelect);
            this.panel1.Controls.Add(this.btn_Move001);
            this.panel1.Controls.Add(this.btn_Move01);
            this.panel1.Controls.Add(this.btn_Move1);
            this.panel1.Controls.Add(this.btn_XRight);
            this.panel1.Controls.Add(this.lbl_XControl);
            this.panel1.Controls.Add(this.btn_XLeft);
            this.panel1.Controls.Add(this.lbl_MoveAmount);
            this.panel1.Controls.Add(this.lbl_YControl);
            this.panel1.Controls.Add(this.btn_YUp);
            this.panel1.Controls.Add(this.btn_YDown);
            this.panel1.Location = new System.Drawing.Point(593, 131);
            this.panel1.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(728, 255);
            this.panel1.TabIndex = 324;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(728, 37);
            this.label2.TabIndex = 309;
            this.label2.Text = "JOG CONTROL - Select Step and Move Motor";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Move001
            // 
            this.btn_Move001.BackColor = System.Drawing.Color.LightGray;
            this.btn_Move001.BorderColor = System.Drawing.Color.Black;
            this.btn_Move001.BorderWidth = 1;
            this.btn_Move001.CornerMode = SwComponent.CornerMode.None;
            this.btn_Move001.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_Move001.CornerRadius = 5;
            this.btn_Move001.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move001.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btn_Move001.ForeColor = System.Drawing.Color.Black;
            this.btn_Move001.Location = new System.Drawing.Point(444, 55);
            this.btn_Move001.Name = "btn_Move001";
            this.btn_Move001.PressColor = System.Drawing.Color.DarkGray;
            this.btn_Move001.Size = new System.Drawing.Size(87, 39);
            this.btn_Move001.TabIndex = 15;
            this.btn_Move001.Tag = "0.01";
            this.btn_Move001.Text = "0.01 mm";
            this.btn_Move001.UseVisualStyleBackColor = false;
            this.btn_Move001.Click += new System.EventHandler(this.btn_MoveAmount_Click);
            // 
            // btn_Move01
            // 
            this.btn_Move01.BackColor = System.Drawing.Color.LightGray;
            this.btn_Move01.BorderColor = System.Drawing.Color.Black;
            this.btn_Move01.BorderWidth = 1;
            this.btn_Move01.CornerMode = SwComponent.CornerMode.None;
            this.btn_Move01.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_Move01.CornerRadius = 5;
            this.btn_Move01.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move01.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btn_Move01.ForeColor = System.Drawing.Color.Black;
            this.btn_Move01.Location = new System.Drawing.Point(537, 55);
            this.btn_Move01.Name = "btn_Move01";
            this.btn_Move01.PressColor = System.Drawing.Color.DarkGray;
            this.btn_Move01.Size = new System.Drawing.Size(90, 39);
            this.btn_Move01.TabIndex = 16;
            this.btn_Move01.Tag = "0.1";
            this.btn_Move01.Text = "0.1 mm";
            this.btn_Move01.UseVisualStyleBackColor = false;
            this.btn_Move01.Click += new System.EventHandler(this.btn_MoveAmount_Click);
            // 
            // btn_Move1
            // 
            this.btn_Move1.BackColor = System.Drawing.Color.DarkGray;
            this.btn_Move1.BorderColor = System.Drawing.Color.Black;
            this.btn_Move1.BorderWidth = 1;
            this.btn_Move1.CornerMode = SwComponent.CornerMode.None;
            this.btn_Move1.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_Move1.CornerRadius = 5;
            this.btn_Move1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btn_Move1.ForeColor = System.Drawing.Color.White;
            this.btn_Move1.Location = new System.Drawing.Point(633, 55);
            this.btn_Move1.Name = "btn_Move1";
            this.btn_Move1.PressColor = System.Drawing.Color.Black;
            this.btn_Move1.Size = new System.Drawing.Size(92, 39);
            this.btn_Move1.TabIndex = 17;
            this.btn_Move1.Tag = "1";
            this.btn_Move1.Text = "1 mm";
            this.btn_Move1.UseVisualStyleBackColor = false;
            this.btn_Move1.Click += new System.EventHandler(this.btn_MoveAmount_Click);
            // 
            // btn_XRight
            // 
            this.btn_XRight.BackColor = System.Drawing.Color.LightGray;
            this.btn_XRight.BorderColor = System.Drawing.Color.Black;
            this.btn_XRight.BorderWidth = 1;
            this.btn_XRight.CornerMode = SwComponent.CornerMode.Round;
            this.btn_XRight.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_XRight.CornerRadius = 10;
            this.btn_XRight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_XRight.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btn_XRight.ForeColor = System.Drawing.Color.Black;
            this.btn_XRight.Location = new System.Drawing.Point(227, 129);
            this.btn_XRight.Name = "btn_XRight";
            this.btn_XRight.PressColor = System.Drawing.Color.DarkGray;
            this.btn_XRight.Size = new System.Drawing.Size(90, 90);
            this.btn_XRight.TabIndex = 9;
            this.btn_XRight.Text = "▶";
            this.btn_XRight.UseVisualStyleBackColor = false;
            this.btn_XRight.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_XRight_MouseDown);
            this.btn_XRight.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_XRight_MouseUp);
            // 
            // btn_XLeft
            // 
            this.btn_XLeft.BackColor = System.Drawing.Color.LightGray;
            this.btn_XLeft.BorderColor = System.Drawing.Color.Black;
            this.btn_XLeft.BorderWidth = 1;
            this.btn_XLeft.CornerMode = SwComponent.CornerMode.Round;
            this.btn_XLeft.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_XLeft.CornerRadius = 10;
            this.btn_XLeft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_XLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btn_XLeft.ForeColor = System.Drawing.Color.Black;
            this.btn_XLeft.Location = new System.Drawing.Point(128, 130);
            this.btn_XLeft.Name = "btn_XLeft";
            this.btn_XLeft.PressColor = System.Drawing.Color.DarkGray;
            this.btn_XLeft.Size = new System.Drawing.Size(90, 90);
            this.btn_XLeft.TabIndex = 8;
            this.btn_XLeft.Text = "◀";
            this.btn_XLeft.UseVisualStyleBackColor = false;
            this.btn_XLeft.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_XLeft_MouseDown);
            this.btn_XLeft.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_XLeft_MouseUp);
            // 
            // btn_YUp
            // 
            this.btn_YUp.BackColor = System.Drawing.Color.LightGray;
            this.btn_YUp.BorderColor = System.Drawing.Color.Black;
            this.btn_YUp.BorderWidth = 1;
            this.btn_YUp.CornerMode = SwComponent.CornerMode.Round;
            this.btn_YUp.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_YUp.CornerRadius = 10;
            this.btn_YUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_YUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btn_YUp.ForeColor = System.Drawing.Color.Black;
            this.btn_YUp.Location = new System.Drawing.Point(455, 130);
            this.btn_YUp.Name = "btn_YUp";
            this.btn_YUp.PressColor = System.Drawing.Color.DarkGray;
            this.btn_YUp.Size = new System.Drawing.Size(90, 90);
            this.btn_YUp.TabIndex = 12;
            this.btn_YUp.Text = "▲";
            this.btn_YUp.UseVisualStyleBackColor = false;
            this.btn_YUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_YUp_MouseDown);
            this.btn_YUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_YUp_MouseUp);
            // 
            // btn_YDown
            // 
            this.btn_YDown.BackColor = System.Drawing.Color.LightGray;
            this.btn_YDown.BorderColor = System.Drawing.Color.Black;
            this.btn_YDown.BorderWidth = 1;
            this.btn_YDown.CornerMode = SwComponent.CornerMode.Round;
            this.btn_YDown.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_YDown.CornerRadius = 10;
            this.btn_YDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_YDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btn_YDown.ForeColor = System.Drawing.Color.Black;
            this.btn_YDown.Location = new System.Drawing.Point(551, 130);
            this.btn_YDown.Name = "btn_YDown";
            this.btn_YDown.PressColor = System.Drawing.Color.DarkGray;
            this.btn_YDown.Size = new System.Drawing.Size(90, 90);
            this.btn_YDown.TabIndex = 13;
            this.btn_YDown.Text = "▼";
            this.btn_YDown.UseVisualStyleBackColor = false;
            this.btn_YDown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_YDown_MouseDown);
            this.btn_YDown.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_YDown_MouseUp);
            // 
            // lbl_X_Header
            // 
            this.lbl_X_Header.BackColor = System.Drawing.Color.DarkGray;
            this.lbl_X_Header.BorderColor = System.Drawing.Color.Black;
            this.lbl_X_Header.BorderWidth = 1;
            this.lbl_X_Header.CornerMode = SwComponent.CornerMode.None;
            this.lbl_X_Header.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_X_Header.CornerRadius = 7;
            this.lbl_X_Header.DrawFill = true;
            this.lbl_X_Header.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_X_Header.ForeColor = System.Drawing.Color.White;
            this.lbl_X_Header.Location = new System.Drawing.Point(100, 55);
            this.lbl_X_Header.Name = "lbl_X_Header";
            this.lbl_X_Header.Size = new System.Drawing.Size(123, 30);
            this.lbl_X_Header.TabIndex = 0;
            this.lbl_X_Header.Text = "X (mm)";
            this.lbl_X_Header.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Y_Header
            // 
            this.lbl_Y_Header.BackColor = System.Drawing.Color.DarkGray;
            this.lbl_Y_Header.BorderColor = System.Drawing.Color.Black;
            this.lbl_Y_Header.BorderWidth = 1;
            this.lbl_Y_Header.CornerMode = SwComponent.CornerMode.None;
            this.lbl_Y_Header.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Y_Header.CornerRadius = 7;
            this.lbl_Y_Header.DrawFill = true;
            this.lbl_Y_Header.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Y_Header.ForeColor = System.Drawing.Color.White;
            this.lbl_Y_Header.Location = new System.Drawing.Point(229, 55);
            this.lbl_Y_Header.Name = "lbl_Y_Header";
            this.lbl_Y_Header.Size = new System.Drawing.Size(123, 30);
            this.lbl_Y_Header.TabIndex = 1;
            this.lbl_Y_Header.Text = "Y (mm)";
            this.lbl_Y_Header.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_StepCount
            // 
            this.txt_StepCount.ExMax = 10D;
            this.txt_StepCount.ExMin = 1D;
            this.txt_StepCount.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_StepCount.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_StepCount.ExWaterMark = "4";
            this.txt_StepCount.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_StepCount.ForeColor = System.Drawing.Color.Black;
            this.txt_StepCount.IsPadEditing = false;
            this.txt_StepCount.IsWaterMarkSuppressed = false;
            this.txt_StepCount.Location = new System.Drawing.Point(140, 46);
            this.txt_StepCount.Name = "txt_StepCount";
            this.txt_StepCount.Size = new System.Drawing.Size(55, 30);
            this.txt_StepCount.TabIndex = 1;
            this.txt_StepCount.Text = "4";
            this.txt_StepCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // VwVision_Position
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnl_StepPosition);
            this.Controls.Add(this.pnl_Stat);
            this.Name = "VwVision_Position";
            this.Size = new System.Drawing.Size(1410, 880);
            this.pnl_StepPosition.ResumeLayout(false);
            this.pnl_Stat.ResumeLayout(false);
            this.pnl_Stat.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnl_StepPosition;
        private System.Windows.Forms.Label lbl_StepPositionHeader;
        private SwComponent.ExLabel lbl_X_Header;
        private SwComponent.ExLabel lbl_Y_Header;
        private System.Windows.Forms.Label label12;
        private SwComponent.ExTextBox txt_StepCount;
        private System.Windows.Forms.Panel pnl_Stat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_StepSelect;
        private System.Windows.Forms.ComboBox cmb_StepSelect;
        private System.Windows.Forms.Label lbl_XControl;
        private SwComponent.ExButton btn_XLeft;
        private SwComponent.ExButton btn_XRight;
        private System.Windows.Forms.Label lbl_YControl;
        private SwComponent.ExButton btn_YUp;
        private SwComponent.ExButton btn_YDown;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_MoveAmount;
        private SwComponent.ExButton btn_Move001;
        private SwComponent.ExButton btn_Move01;
        private SwComponent.ExButton btn_Move1;
    }
}