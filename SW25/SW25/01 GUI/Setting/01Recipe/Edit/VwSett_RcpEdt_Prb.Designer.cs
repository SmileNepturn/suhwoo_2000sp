
namespace SW25.GUI.RecipeUI
{
    partial class VwSett_RcpEdt_Prb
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
            Release();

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
            this.pnl_Type = new System.Windows.Forms.Panel();
            this.rdb_Af = new System.Windows.Forms.RadioButton();
            this.rdb_Bf = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.pnl_Align = new System.Windows.Forms.Panel();
            this.btn_AlignY = new System.Windows.Forms.Button();
            this.btn_AlignX = new System.Windows.Forms.Button();
            this.lbl_Count = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.pnl_1st = new System.Windows.Forms.Panel();
            this.lbl_1stYpos = new System.Windows.Forms.Label();
            this.lbl_1stXpos = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.lbl_1stY = new System.Windows.Forms.Label();
            this.lbl_1stX = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnl_Base = new System.Windows.Forms.Panel();
            this.pnl_Type.SuspendLayout();
            this.pnl_Align.SuspendLayout();
            this.pnl_1st.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Type
            // 
            this.pnl_Type.BackColor = System.Drawing.Color.White;
            this.pnl_Type.Controls.Add(this.rdb_Af);
            this.pnl_Type.Controls.Add(this.rdb_Bf);
            this.pnl_Type.Controls.Add(this.label3);
            this.pnl_Type.Location = new System.Drawing.Point(0, 0);
            this.pnl_Type.Name = "pnl_Type";
            this.pnl_Type.Size = new System.Drawing.Size(300, 245);
            this.pnl_Type.TabIndex = 328;
            // 
            // rdb_Af
            // 
            this.rdb_Af.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Af.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Af.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Af.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_Af.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Af.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_Af.Location = new System.Drawing.Point(15, 150);
            this.rdb_Af.Name = "rdb_Af";
            this.rdb_Af.Size = new System.Drawing.Size(270, 80);
            this.rdb_Af.TabIndex = 321;
            this.rdb_Af.Text = "AFTER";
            this.rdb_Af.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Af.UseVisualStyleBackColor = false;
            this.rdb_Af.CheckedChanged += new System.EventHandler(this.rdb_Type_CheckedChanged);
            // 
            // rdb_Bf
            // 
            this.rdb_Bf.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Bf.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Bf.Checked = true;
            this.rdb_Bf.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Bf.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_Bf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Bf.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_Bf.Location = new System.Drawing.Point(15, 45);
            this.rdb_Bf.Name = "rdb_Bf";
            this.rdb_Bf.Size = new System.Drawing.Size(270, 80);
            this.rdb_Bf.TabIndex = 0;
            this.rdb_Bf.TabStop = true;
            this.rdb_Bf.Text = "BEFORE";
            this.rdb_Bf.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Bf.UseVisualStyleBackColor = false;
            this.rdb_Bf.CheckedChanged += new System.EventHandler(this.rdb_Type_CheckedChanged);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(300, 30);
            this.label3.TabIndex = 320;
            this.label3.Text = "TYPE";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_Align
            // 
            this.pnl_Align.BackColor = System.Drawing.Color.White;
            this.pnl_Align.Controls.Add(this.btn_AlignY);
            this.pnl_Align.Controls.Add(this.btn_AlignX);
            this.pnl_Align.Controls.Add(this.lbl_Count);
            this.pnl_Align.Controls.Add(this.label28);
            this.pnl_Align.Controls.Add(this.label29);
            this.pnl_Align.Location = new System.Drawing.Point(1145, 455);
            this.pnl_Align.Name = "pnl_Align";
            this.pnl_Align.Size = new System.Drawing.Size(375, 180);
            this.pnl_Align.TabIndex = 333;
            // 
            // btn_AlignY
            // 
            this.btn_AlignY.BackColor = System.Drawing.Color.LightGray;
            this.btn_AlignY.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_AlignY.FlatAppearance.BorderSize = 2;
            this.btn_AlignY.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AlignY.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_AlignY.ForeColor = System.Drawing.Color.Black;
            this.btn_AlignY.Location = new System.Drawing.Point(196, 100);
            this.btn_AlignY.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_AlignY.Name = "btn_AlignY";
            this.btn_AlignY.Size = new System.Drawing.Size(160, 60);
            this.btn_AlignY.TabIndex = 353;
            this.btn_AlignY.Text = "ALIGN Y";
            this.btn_AlignY.UseVisualStyleBackColor = false;
            // 
            // btn_AlignX
            // 
            this.btn_AlignX.BackColor = System.Drawing.Color.LightGray;
            this.btn_AlignX.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_AlignX.FlatAppearance.BorderSize = 2;
            this.btn_AlignX.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AlignX.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_AlignX.ForeColor = System.Drawing.Color.Black;
            this.btn_AlignX.Location = new System.Drawing.Point(20, 100);
            this.btn_AlignX.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_AlignX.Name = "btn_AlignX";
            this.btn_AlignX.Size = new System.Drawing.Size(160, 60);
            this.btn_AlignX.TabIndex = 352;
            this.btn_AlignX.Text = "ALIGN X";
            this.btn_AlignX.UseVisualStyleBackColor = false;
            // 
            // lbl_Count
            // 
            this.lbl_Count.BackColor = System.Drawing.Color.Gainsboro;
            this.lbl_Count.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Count.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Count.ForeColor = System.Drawing.Color.Black;
            this.lbl_Count.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Count.Location = new System.Drawing.Point(130, 45);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Count.Size = new System.Drawing.Size(100, 30);
            this.lbl_Count.TabIndex = 323;
            this.lbl_Count.Text = "-";
            this.lbl_Count.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label28
            // 
            this.label28.BackColor = System.Drawing.Color.Transparent;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label28.ForeColor = System.Drawing.Color.Black;
            this.label28.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label28.Location = new System.Drawing.Point(10, 45);
            this.label28.Name = "label28";
            this.label28.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label28.Size = new System.Drawing.Size(120, 30);
            this.label28.TabIndex = 321;
            this.label28.Text = "Selected Count";
            this.label28.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label29
            // 
            this.label29.BackColor = System.Drawing.Color.DimGray;
            this.label29.Dock = System.Windows.Forms.DockStyle.Top;
            this.label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label29.ForeColor = System.Drawing.Color.White;
            this.label29.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label29.Location = new System.Drawing.Point(0, 0);
            this.label29.Margin = new System.Windows.Forms.Padding(0);
            this.label29.Name = "label29";
            this.label29.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label29.Size = new System.Drawing.Size(375, 30);
            this.label29.TabIndex = 319;
            this.label29.Text = "POINTS ALIGN";
            this.label29.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_1st
            // 
            this.pnl_1st.BackColor = System.Drawing.Color.White;
            this.pnl_1st.Controls.Add(this.lbl_1stYpos);
            this.pnl_1st.Controls.Add(this.lbl_1stXpos);
            this.pnl_1st.Controls.Add(this.label22);
            this.pnl_1st.Controls.Add(this.label23);
            this.pnl_1st.Controls.Add(this.lbl_1stY);
            this.pnl_1st.Controls.Add(this.lbl_1stX);
            this.pnl_1st.Controls.Add(this.label15);
            this.pnl_1st.Controls.Add(this.label14);
            this.pnl_1st.Controls.Add(this.label11);
            this.pnl_1st.Location = new System.Drawing.Point(1145, 155);
            this.pnl_1st.Name = "pnl_1st";
            this.pnl_1st.Size = new System.Drawing.Size(375, 284);
            this.pnl_1st.TabIndex = 332;
            // 
            // lbl_1stYpos
            // 
            this.lbl_1stYpos.BackColor = System.Drawing.Color.Gainsboro;
            this.lbl_1stYpos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_1stYpos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_1stYpos.ForeColor = System.Drawing.Color.Black;
            this.lbl_1stYpos.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_1stYpos.Location = new System.Drawing.Point(210, 150);
            this.lbl_1stYpos.Name = "lbl_1stYpos";
            this.lbl_1stYpos.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_1stYpos.Size = new System.Drawing.Size(150, 30);
            this.lbl_1stYpos.TabIndex = 328;
            this.lbl_1stYpos.Text = "-";
            this.lbl_1stYpos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_1stXpos
            // 
            this.lbl_1stXpos.BackColor = System.Drawing.Color.Gainsboro;
            this.lbl_1stXpos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_1stXpos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_1stXpos.ForeColor = System.Drawing.Color.Black;
            this.lbl_1stXpos.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_1stXpos.Location = new System.Drawing.Point(210, 115);
            this.lbl_1stXpos.Name = "lbl_1stXpos";
            this.lbl_1stXpos.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_1stXpos.Size = new System.Drawing.Size(150, 30);
            this.lbl_1stXpos.TabIndex = 327;
            this.lbl_1stXpos.Text = "-";
            this.lbl_1stXpos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label22
            // 
            this.label22.BackColor = System.Drawing.Color.Transparent;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label22.ForeColor = System.Drawing.Color.Black;
            this.label22.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label22.Location = new System.Drawing.Point(10, 150);
            this.label22.Name = "label22";
            this.label22.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label22.Size = new System.Drawing.Size(195, 30);
            this.label22.TabIndex = 326;
            this.label22.Text = "Y Offset [mm]";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label23
            // 
            this.label23.BackColor = System.Drawing.Color.Transparent;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label23.ForeColor = System.Drawing.Color.Black;
            this.label23.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label23.Location = new System.Drawing.Point(10, 115);
            this.label23.Name = "label23";
            this.label23.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label23.Size = new System.Drawing.Size(195, 30);
            this.label23.TabIndex = 325;
            this.label23.Text = "X Offset [mm]";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_1stY
            // 
            this.lbl_1stY.BackColor = System.Drawing.Color.Gainsboro;
            this.lbl_1stY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_1stY.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_1stY.ForeColor = System.Drawing.Color.Black;
            this.lbl_1stY.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_1stY.Location = new System.Drawing.Point(210, 80);
            this.lbl_1stY.Name = "lbl_1stY";
            this.lbl_1stY.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_1stY.Size = new System.Drawing.Size(150, 30);
            this.lbl_1stY.TabIndex = 324;
            this.lbl_1stY.Text = "-";
            this.lbl_1stY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_1stX
            // 
            this.lbl_1stX.BackColor = System.Drawing.Color.Gainsboro;
            this.lbl_1stX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_1stX.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_1stX.ForeColor = System.Drawing.Color.Black;
            this.lbl_1stX.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_1stX.Location = new System.Drawing.Point(210, 45);
            this.lbl_1stX.Name = "lbl_1stX";
            this.lbl_1stX.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_1stX.Size = new System.Drawing.Size(150, 30);
            this.lbl_1stX.TabIndex = 323;
            this.lbl_1stX.Text = "-";
            this.lbl_1stX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label15
            // 
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label15.Location = new System.Drawing.Point(10, 80);
            this.label15.Name = "label15";
            this.label15.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label15.Size = new System.Drawing.Size(195, 30);
            this.label15.TabIndex = 322;
            this.label15.Text = "Y Point";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label14.Location = new System.Drawing.Point(10, 45);
            this.label14.Name = "label14";
            this.label14.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label14.Size = new System.Drawing.Size(195, 30);
            this.label14.TabIndex = 321;
            this.label14.Text = "X Point";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.DimGray;
            this.label11.Dock = System.Windows.Forms.DockStyle.Top;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label11.Location = new System.Drawing.Point(0, 0);
            this.label11.Margin = new System.Windows.Forms.Padding(0);
            this.label11.Name = "label11";
            this.label11.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label11.Size = new System.Drawing.Size(375, 30);
            this.label11.TabIndex = 319;
            this.label11.Text = "SELECT POINT";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(1145, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(375, 140);
            this.panel1.TabIndex = 331;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.DimGray;
            this.label13.Dock = System.Windows.Forms.DockStyle.Top;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label13.Location = new System.Drawing.Point(0, 0);
            this.label13.Margin = new System.Windows.Forms.Padding(0);
            this.label13.Name = "label13";
            this.label13.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label13.Size = new System.Drawing.Size(375, 30);
            this.label13.TabIndex = 320;
            this.label13.Text = "COLOR TYPE";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label9.Location = new System.Drawing.Point(225, 77);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(131, 20);
            this.label9.TabIndex = 9;
            this.label9.Text = "Other selected point";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Blue;
            this.label10.Location = new System.Drawing.Point(200, 77);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(20, 20);
            this.label10.TabIndex = 8;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label7.Location = new System.Drawing.Point(225, 47);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(131, 20);
            this.label7.TabIndex = 7;
            this.label7.Text = "1st selected point";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Lime;
            this.label8.Location = new System.Drawing.Point(200, 47);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(20, 20);
            this.label8.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.Location = new System.Drawing.Point(40, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Point";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(15, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 20);
            this.label1.TabIndex = 0;
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.White;
            this.pnl_Base.Location = new System.Drawing.Point(320, 15);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(800, 800);
            this.pnl_Base.TabIndex = 335;
            // 
            // VwSett_RcpEdt_Prb
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.LightGray;
            this.Controls.Add(this.pnl_Base);
            this.Controls.Add(this.pnl_Align);
            this.Controls.Add(this.pnl_1st);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnl_Type);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSett_RcpEdt_Prb";
            this.Size = new System.Drawing.Size(1520, 830);
            this.pnl_Type.ResumeLayout(false);
            this.pnl_Align.ResumeLayout(false);
            this.pnl_1st.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnl_Type;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rdb_Af;
        private System.Windows.Forms.RadioButton rdb_Bf;
        private System.Windows.Forms.Panel pnl_Align;
        private System.Windows.Forms.Button btn_AlignY;
        private System.Windows.Forms.Button btn_AlignX;
        private System.Windows.Forms.Label lbl_Count;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Panel pnl_1st;
        private System.Windows.Forms.Label lbl_1stYpos;
        private System.Windows.Forms.Label lbl_1stXpos;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label lbl_1stY;
        private System.Windows.Forms.Label lbl_1stX;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnl_Base;
    }
}
