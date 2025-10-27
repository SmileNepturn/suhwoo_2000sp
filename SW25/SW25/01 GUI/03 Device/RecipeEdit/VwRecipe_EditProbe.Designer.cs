
namespace SW25.GUI.RecipeUI
{
    partial class VwRecipe_EditProbe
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
            this.cmb_Src = new System.Windows.Forms.ComboBox();
            this.txt_Bottom = new SwComponent.ExTextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txt_Top = new SwComponent.ExTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_ImgLoad = new System.Windows.Forms.Button();
            this.btn_Copy = new System.Windows.Forms.Button();
            this.cmb_Dst = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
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
            this.label4 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnl_Base = new System.Windows.Forms.Panel();
            this.panel9 = new System.Windows.Forms.Panel();
            this.exFlowLayoutPanel1 = new SwComponent.ExFlowLayoutPanel();
            this.rdb_Stage1 = new System.Windows.Forms.RadioButton();
            this.rdb_Stage2 = new System.Windows.Forms.RadioButton();
            this.panel10 = new System.Windows.Forms.Panel();
            this.lbl_Group = new System.Windows.Forms.Label();
            this.label55 = new System.Windows.Forms.Label();
            this.panel11 = new System.Windows.Forms.Panel();
            this.lbl_Recipe = new System.Windows.Forms.Label();
            this.label56 = new System.Windows.Forms.Label();
            this.pnl_Type.SuspendLayout();
            this.pnl_Align.SuspendLayout();
            this.pnl_1st.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel9.SuspendLayout();
            this.exFlowLayoutPanel1.SuspendLayout();
            this.panel10.SuspendLayout();
            this.panel11.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Type
            // 
            this.pnl_Type.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Type.Controls.Add(this.cmb_Src);
            this.pnl_Type.Controls.Add(this.txt_Bottom);
            this.pnl_Type.Controls.Add(this.label16);
            this.pnl_Type.Controls.Add(this.txt_Top);
            this.pnl_Type.Controls.Add(this.label5);
            this.pnl_Type.Controls.Add(this.btn_ImgLoad);
            this.pnl_Type.Controls.Add(this.btn_Copy);
            this.pnl_Type.Controls.Add(this.cmb_Dst);
            this.pnl_Type.Controls.Add(this.label12);
            this.pnl_Type.Controls.Add(this.label6);
            this.pnl_Type.Controls.Add(this.rdb_Af);
            this.pnl_Type.Controls.Add(this.rdb_Bf);
            this.pnl_Type.Controls.Add(this.label3);
            this.pnl_Type.Location = new System.Drawing.Point(5, 61);
            this.pnl_Type.Name = "pnl_Type";
            this.pnl_Type.Size = new System.Drawing.Size(220, 800);
            this.pnl_Type.TabIndex = 328;
            // 
            // cmb_Src
            // 
            this.cmb_Src.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Src.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.cmb_Src.FormattingEnabled = true;
            this.cmb_Src.Items.AddRange(new object[] {
            "Forward",
            "Backward",
            "Both"});
            this.cmb_Src.Location = new System.Drawing.Point(12, 448);
            this.cmb_Src.Name = "cmb_Src";
            this.cmb_Src.Size = new System.Drawing.Size(190, 40);
            this.cmb_Src.TabIndex = 323;
            // 
            // txt_Bottom
            // 
            this.txt_Bottom.ExMax = 9999D;
            this.txt_Bottom.ExMin = 0D;
            this.txt_Bottom.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Bottom.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_Bottom.ExWaterMark = null;
            this.txt_Bottom.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.txt_Bottom.ForeColor = System.Drawing.SystemColors.GrayText;
            this.txt_Bottom.IsPadEditing = false;
            this.txt_Bottom.IsWaterMarkSuppressed = false;
            this.txt_Bottom.Location = new System.Drawing.Point(12, 382);
            this.txt_Bottom.Name = "txt_Bottom";
            this.txt_Bottom.Size = new System.Drawing.Size(190, 39);
            this.txt_Bottom.TabIndex = 356;
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label16.ForeColor = System.Drawing.Color.Black;
            this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label16.Location = new System.Drawing.Point(12, 347);
            this.label16.Name = "label16";
            this.label16.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label16.Size = new System.Drawing.Size(169, 30);
            this.label16.TabIndex = 357;
            this.label16.Text = "Bottom Count";
            this.label16.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txt_Top
            // 
            this.txt_Top.ExMax = 9999D;
            this.txt_Top.ExMin = 0D;
            this.txt_Top.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Top.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_Top.ExWaterMark = null;
            this.txt_Top.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.txt_Top.ForeColor = System.Drawing.SystemColors.GrayText;
            this.txt_Top.IsPadEditing = false;
            this.txt_Top.IsWaterMarkSuppressed = false;
            this.txt_Top.Location = new System.Drawing.Point(12, 317);
            this.txt_Top.Name = "txt_Top";
            this.txt_Top.Size = new System.Drawing.Size(190, 39);
            this.txt_Top.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(12, 282);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label5.Size = new System.Drawing.Size(169, 30);
            this.label5.TabIndex = 355;
            this.label5.Text = "Top Count";
            this.label5.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // btn_ImgLoad
            // 
            this.btn_ImgLoad.BackColor = System.Drawing.Color.LightGray;
            this.btn_ImgLoad.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_ImgLoad.FlatAppearance.BorderSize = 2;
            this.btn_ImgLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ImgLoad.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_ImgLoad.ForeColor = System.Drawing.Color.Black;
            this.btn_ImgLoad.Location = new System.Drawing.Point(15, 700);
            this.btn_ImgLoad.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_ImgLoad.Name = "btn_ImgLoad";
            this.btn_ImgLoad.Size = new System.Drawing.Size(190, 80);
            this.btn_ImgLoad.TabIndex = 353;
            this.btn_ImgLoad.Text = "IMAGE LOAD";
            this.btn_ImgLoad.UseVisualStyleBackColor = false;
            this.btn_ImgLoad.Click += new System.EventHandler(this.btn_ImgLoad_Click);
            // 
            // btn_Copy
            // 
            this.btn_Copy.BackColor = System.Drawing.Color.LightGray;
            this.btn_Copy.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Copy.FlatAppearance.BorderSize = 2;
            this.btn_Copy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Copy.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Copy.ForeColor = System.Drawing.Color.Black;
            this.btn_Copy.Location = new System.Drawing.Point(15, 590);
            this.btn_Copy.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_Copy.Name = "btn_Copy";
            this.btn_Copy.Size = new System.Drawing.Size(190, 80);
            this.btn_Copy.TabIndex = 354;
            this.btn_Copy.Text = "COPY";
            this.btn_Copy.UseVisualStyleBackColor = false;
            this.btn_Copy.Click += new System.EventHandler(this.btn_Copy_Click);
            // 
            // cmb_Dst
            // 
            this.cmb_Dst.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Dst.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.cmb_Dst.FormattingEnabled = true;
            this.cmb_Dst.Items.AddRange(new object[] {
            "Forward",
            "Backward",
            "Both"});
            this.cmb_Dst.Location = new System.Drawing.Point(12, 513);
            this.cmb_Dst.Name = "cmb_Dst";
            this.cmb_Dst.Size = new System.Drawing.Size(190, 40);
            this.cmb_Dst.TabIndex = 325;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label12.Location = new System.Drawing.Point(12, 478);
            this.label12.Name = "label12";
            this.label12.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label12.Size = new System.Drawing.Size(169, 30);
            this.label12.TabIndex = 324;
            this.label12.Text = "Copy Destination";
            this.label12.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(12, 413);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label6.Size = new System.Drawing.Size(169, 30);
            this.label6.TabIndex = 322;
            this.label6.Text = "Copy Source";
            this.label6.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // rdb_Af
            // 
            this.rdb_Af.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Af.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Af.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Af.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_Af.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Af.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_Af.Location = new System.Drawing.Point(15, 167);
            this.rdb_Af.Name = "rdb_Af";
            this.rdb_Af.Size = new System.Drawing.Size(190, 80);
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
            this.rdb_Bf.Location = new System.Drawing.Point(15, 62);
            this.rdb_Bf.Name = "rdb_Bf";
            this.rdb_Bf.Size = new System.Drawing.Size(190, 80);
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
            this.label3.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(220, 30);
            this.label3.TabIndex = 320;
            this.label3.Text = "SETTING";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_Align
            // 
            this.pnl_Align.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Align.Controls.Add(this.btn_AlignY);
            this.pnl_Align.Controls.Add(this.btn_AlignX);
            this.pnl_Align.Controls.Add(this.lbl_Count);
            this.pnl_Align.Controls.Add(this.label28);
            this.pnl_Align.Controls.Add(this.label29);
            this.pnl_Align.Location = new System.Drawing.Point(1040, 503);
            this.pnl_Align.Name = "pnl_Align";
            this.pnl_Align.Size = new System.Drawing.Size(375, 190);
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
            this.btn_AlignY.Size = new System.Drawing.Size(160, 70);
            this.btn_AlignY.TabIndex = 353;
            this.btn_AlignY.Text = "VERTICAL\r\nALIGNMENT";
            this.btn_AlignY.UseVisualStyleBackColor = false;
            this.btn_AlignY.Click += new System.EventHandler(this.btn_AlignY_Click);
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
            this.btn_AlignX.Size = new System.Drawing.Size(160, 70);
            this.btn_AlignX.TabIndex = 352;
            this.btn_AlignX.Text = "HORIZONTAL\r\nALIGNMENT";
            this.btn_AlignX.UseVisualStyleBackColor = false;
            this.btn_AlignX.Click += new System.EventHandler(this.btn_AlignX_Click);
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
            this.label29.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label29.ForeColor = System.Drawing.Color.White;
            this.label29.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label29.Location = new System.Drawing.Point(0, 0);
            this.label29.Margin = new System.Windows.Forms.Padding(0);
            this.label29.Name = "label29";
            this.label29.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label29.Size = new System.Drawing.Size(375, 30);
            this.label29.TabIndex = 319;
            this.label29.Text = "POINTS ALIGNMENT";
            this.label29.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_1st
            // 
            this.pnl_1st.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_1st.Controls.Add(this.lbl_1stYpos);
            this.pnl_1st.Controls.Add(this.lbl_1stXpos);
            this.pnl_1st.Controls.Add(this.label22);
            this.pnl_1st.Controls.Add(this.label23);
            this.pnl_1st.Controls.Add(this.lbl_1stY);
            this.pnl_1st.Controls.Add(this.lbl_1stX);
            this.pnl_1st.Controls.Add(this.label15);
            this.pnl_1st.Controls.Add(this.label14);
            this.pnl_1st.Controls.Add(this.label11);
            this.pnl_1st.Location = new System.Drawing.Point(1040, 297);
            this.pnl_1st.Name = "pnl_1st";
            this.pnl_1st.Size = new System.Drawing.Size(375, 200);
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
            this.label11.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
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
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(1040, 61);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 10, 5, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(375, 230);
            this.panel1.TabIndex = 331;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(15, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(340, 95);
            this.label4.TabIndex = 321;
            this.label4.Text = "LEFT Click : Create Point\r\nRIGHT Click : Remove Point\r\nDrag : Area Selection\r\nSHI" +
    "FT + Click/Drag : Toggle Selected Point\r\nCTRL + Click : Set Reference Point";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.DimGray;
            this.label13.Dock = System.Windows.Forms.DockStyle.Top;
            this.label13.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label13.Location = new System.Drawing.Point(0, 0);
            this.label13.Margin = new System.Windows.Forms.Padding(0);
            this.label13.Name = "label13";
            this.label13.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label13.Size = new System.Drawing.Size(375, 30);
            this.label13.TabIndex = 320;
            this.label13.Text = "OPERATION DESCRIPTION";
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
            this.label9.Text = "Selected Points";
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
            this.label7.Text = "Reference Point";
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
            this.pnl_Base.Location = new System.Drawing.Point(233, 61);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(800, 800);
            this.pnl_Base.TabIndex = 335;
            // 
            // panel9
            // 
            this.panel9.BackColor = System.Drawing.Color.Azure;
            this.panel9.Controls.Add(this.exFlowLayoutPanel1);
            this.panel9.Controls.Add(this.panel10);
            this.panel9.Controls.Add(this.panel11);
            this.panel9.Location = new System.Drawing.Point(0, 0);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(1418, 55);
            this.panel9.TabIndex = 360;
            // 
            // exFlowLayoutPanel1
            // 
            this.exFlowLayoutPanel1.Controls.Add(this.rdb_Stage1);
            this.exFlowLayoutPanel1.Controls.Add(this.rdb_Stage2);
            this.exFlowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.exFlowLayoutPanel1.Name = "exFlowLayoutPanel1";
            this.exFlowLayoutPanel1.Size = new System.Drawing.Size(480, 55);
            this.exFlowLayoutPanel1.TabIndex = 391;
            // 
            // rdb_Stage1
            // 
            this.rdb_Stage1.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Stage1.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Stage1.Checked = true;
            this.rdb_Stage1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Stage1.FlatAppearance.BorderSize = 0;
            this.rdb_Stage1.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Stage1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Stage1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Stage1.ForeColor = System.Drawing.Color.Black;
            this.rdb_Stage1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Stage1.Location = new System.Drawing.Point(0, 0);
            this.rdb_Stage1.Margin = new System.Windows.Forms.Padding(0, 0, 5, 20);
            this.rdb_Stage1.Name = "rdb_Stage1";
            this.rdb_Stage1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Stage1.Size = new System.Drawing.Size(150, 56);
            this.rdb_Stage1.TabIndex = 369;
            this.rdb_Stage1.TabStop = true;
            this.rdb_Stage1.Tag = "1";
            this.rdb_Stage1.Text = "STAGE #1";
            this.rdb_Stage1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Stage1.UseVisualStyleBackColor = false;
            this.rdb_Stage1.CheckedChanged += new System.EventHandler(this.rdb_Contact_CheckedChanged);
            // 
            // rdb_Stage2
            // 
            this.rdb_Stage2.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Stage2.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Stage2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Stage2.FlatAppearance.BorderSize = 0;
            this.rdb_Stage2.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Stage2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Stage2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Stage2.ForeColor = System.Drawing.Color.Black;
            this.rdb_Stage2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Stage2.Location = new System.Drawing.Point(155, 0);
            this.rdb_Stage2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.rdb_Stage2.Name = "rdb_Stage2";
            this.rdb_Stage2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Stage2.Size = new System.Drawing.Size(150, 56);
            this.rdb_Stage2.TabIndex = 370;
            this.rdb_Stage2.Tag = "1";
            this.rdb_Stage2.Text = "STAGE #2";
            this.rdb_Stage2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Stage2.UseVisualStyleBackColor = false;
            this.rdb_Stage2.CheckedChanged += new System.EventHandler(this.rdb_Contact_CheckedChanged);
            // 
            // panel10
            // 
            this.panel10.BackColor = System.Drawing.Color.LightGray;
            this.panel10.Controls.Add(this.lbl_Group);
            this.panel10.Controls.Add(this.label55);
            this.panel10.Location = new System.Drawing.Point(783, 0);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(315, 56);
            this.panel10.TabIndex = 388;
            // 
            // lbl_Group
            // 
            this.lbl_Group.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_Group.Font = new System.Drawing.Font("Arial", 12F);
            this.lbl_Group.ForeColor = System.Drawing.Color.Black;
            this.lbl_Group.Location = new System.Drawing.Point(110, 5);
            this.lbl_Group.Name = "lbl_Group";
            this.lbl_Group.Size = new System.Drawing.Size(197, 46);
            this.lbl_Group.TabIndex = 1;
            this.lbl_Group.Text = "Group";
            this.lbl_Group.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label55
            // 
            this.label55.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.label55.ForeColor = System.Drawing.Color.Black;
            this.label55.Location = new System.Drawing.Point(3, 5);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(97, 46);
            this.label55.TabIndex = 0;
            this.label55.Text = "Group";
            this.label55.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel11
            // 
            this.panel11.BackColor = System.Drawing.Color.LightGray;
            this.panel11.Controls.Add(this.lbl_Recipe);
            this.panel11.Controls.Add(this.label56);
            this.panel11.Location = new System.Drawing.Point(1103, 0);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(315, 56);
            this.panel11.TabIndex = 387;
            // 
            // lbl_Recipe
            // 
            this.lbl_Recipe.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_Recipe.Font = new System.Drawing.Font("Arial", 12F);
            this.lbl_Recipe.ForeColor = System.Drawing.Color.Black;
            this.lbl_Recipe.Location = new System.Drawing.Point(106, 5);
            this.lbl_Recipe.Name = "lbl_Recipe";
            this.lbl_Recipe.Size = new System.Drawing.Size(197, 46);
            this.lbl_Recipe.TabIndex = 1;
            this.lbl_Recipe.Text = "Recipe";
            this.lbl_Recipe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label56
            // 
            this.label56.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.label56.ForeColor = System.Drawing.Color.Black;
            this.label56.Location = new System.Drawing.Point(3, 5);
            this.label56.Name = "label56";
            this.label56.Size = new System.Drawing.Size(97, 46);
            this.label56.TabIndex = 0;
            this.label56.Text = "Name";
            this.label56.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // VwRecipe_EditProbe
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.LightGray;
            this.Controls.Add(this.panel9);
            this.Controls.Add(this.pnl_Base);
            this.Controls.Add(this.pnl_Align);
            this.Controls.Add(this.pnl_1st);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnl_Type);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwRecipe_EditProbe";
            this.Size = new System.Drawing.Size(1418, 899);
            this.pnl_Type.ResumeLayout(false);
            this.pnl_Type.PerformLayout();
            this.pnl_Align.ResumeLayout(false);
            this.pnl_1st.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel9.ResumeLayout(false);
            this.exFlowLayoutPanel1.ResumeLayout(false);
            this.panel10.ResumeLayout(false);
            this.panel11.ResumeLayout(false);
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
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_ImgLoad;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btn_Copy;
        private System.Windows.Forms.ComboBox cmb_Dst;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cmb_Src;
        private SwComponent.ExTextBox txt_Top;
        private System.Windows.Forms.Label label5;
        private SwComponent.ExTextBox txt_Bottom;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Label lbl_Group;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Label lbl_Recipe;
        private System.Windows.Forms.Label label56;
        private SwComponent.ExFlowLayoutPanel exFlowLayoutPanel1;
        private System.Windows.Forms.RadioButton rdb_Stage1;
        private System.Windows.Forms.RadioButton rdb_Stage2;
    }
}
