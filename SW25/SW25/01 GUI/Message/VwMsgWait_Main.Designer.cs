
namespace SW25.MessageUI.Wait
{
    partial class VwMsgWait_Main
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbl_Recipe = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.lbl_Pad = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.lbl_Id = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.btn_Finish = new System.Windows.Forms.Button();
            this.btn_Continue = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.txt_Loop = new SwComponent.ExTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_Spark = new SwComponent.ExTextBox();
            this.label39 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.txt_Depth = new SwComponent.ExTextBox();
            this.label36 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.txt_Tbl = new SwComponent.ExTextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.cmb_Dir = new System.Windows.Forms.ComboBox();
            this.cmb_Target = new System.Windows.Forms.ComboBox();
            this.txt_Spl = new SwComponent.ExTextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.label50 = new System.Windows.Forms.Label();
            this.label51 = new System.Windows.Forms.Label();
            this.label52 = new System.Windows.Forms.Label();
            this.label53 = new System.Windows.Forms.Label();
            this.ckb_Lock1 = new System.Windows.Forms.CheckBox();
            this.lbl_Lock1 = new System.Windows.Forms.Label();
            this.pnl_Safty = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.lbl_Key = new System.Windows.Forms.Label();
            this.lbl_Auto = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel6.SuspendLayout();
            this.pnl_Safty.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.pnl_Safty);
            this.panel1.Controls.Add(this.panel6);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.btn_Finish);
            this.panel1.Controls.Add(this.btn_Continue);
            this.panel1.Location = new System.Drawing.Point(20, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1880, 1040);
            this.panel1.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.lbl_Recipe);
            this.panel3.Controls.Add(this.label27);
            this.panel3.Controls.Add(this.lbl_Pad);
            this.panel3.Controls.Add(this.label25);
            this.panel3.Controls.Add(this.lbl_Id);
            this.panel3.Controls.Add(this.label23);
            this.panel3.Controls.Add(this.label44);
            this.panel3.Location = new System.Drawing.Point(10, 10);
            this.panel3.Margin = new System.Windows.Forms.Padding(10, 10, 10, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(445, 150);
            this.panel3.TabIndex = 372;
            // 
            // lbl_Recipe
            // 
            this.lbl_Recipe.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Recipe.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Recipe.ForeColor = System.Drawing.Color.Black;
            this.lbl_Recipe.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Recipe.Location = new System.Drawing.Point(165, 75);
            this.lbl_Recipe.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Recipe.Name = "lbl_Recipe";
            this.lbl_Recipe.Size = new System.Drawing.Size(270, 30);
            this.lbl_Recipe.TabIndex = 362;
            this.lbl_Recipe.Text = "0.0000";
            this.lbl_Recipe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label27
            // 
            this.label27.BackColor = System.Drawing.Color.DimGray;
            this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label27.ForeColor = System.Drawing.Color.White;
            this.label27.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label27.Location = new System.Drawing.Point(10, 75);
            this.label27.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label27.Name = "label27";
            this.label27.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label27.Size = new System.Drawing.Size(150, 30);
            this.label27.TabIndex = 361;
            this.label27.Text = "Recipe";
            this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pad
            // 
            this.lbl_Pad.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Pad.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Pad.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pad.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Pad.Location = new System.Drawing.Point(165, 110);
            this.lbl_Pad.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Pad.Name = "lbl_Pad";
            this.lbl_Pad.Size = new System.Drawing.Size(270, 30);
            this.lbl_Pad.TabIndex = 360;
            this.lbl_Pad.Text = "0.0000";
            this.lbl_Pad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label25
            // 
            this.label25.BackColor = System.Drawing.Color.DimGray;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label25.ForeColor = System.Drawing.Color.White;
            this.label25.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label25.Location = new System.Drawing.Point(10, 110);
            this.label25.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label25.Name = "label25";
            this.label25.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label25.Size = new System.Drawing.Size(150, 30);
            this.label25.TabIndex = 359;
            this.label25.Text = "PAD";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Id
            // 
            this.lbl_Id.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Id.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Id.ForeColor = System.Drawing.Color.Black;
            this.lbl_Id.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Id.Location = new System.Drawing.Point(165, 40);
            this.lbl_Id.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Id.Name = "lbl_Id";
            this.lbl_Id.Size = new System.Drawing.Size(270, 30);
            this.lbl_Id.TabIndex = 358;
            this.lbl_Id.Text = "0.0000";
            this.lbl_Id.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label23
            // 
            this.label23.BackColor = System.Drawing.Color.DimGray;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label23.ForeColor = System.Drawing.Color.White;
            this.label23.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label23.Location = new System.Drawing.Point(10, 40);
            this.label23.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label23.Name = "label23";
            this.label23.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label23.Size = new System.Drawing.Size(150, 30);
            this.label23.TabIndex = 357;
            this.label23.Text = "ID";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label44
            // 
            this.label44.BackColor = System.Drawing.Color.DimGray;
            this.label44.Dock = System.Windows.Forms.DockStyle.Top;
            this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label44.ForeColor = System.Drawing.Color.White;
            this.label44.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label44.Location = new System.Drawing.Point(0, 0);
            this.label44.Name = "label44";
            this.label44.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label44.Size = new System.Drawing.Size(445, 30);
            this.label44.TabIndex = 312;
            this.label44.Text = "INFORMATION";
            this.label44.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Finish
            // 
            this.btn_Finish.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Finish.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Finish.FlatAppearance.BorderSize = 0;
            this.btn_Finish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Finish.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Finish.ForeColor = System.Drawing.Color.White;
            this.btn_Finish.Location = new System.Drawing.Point(10, 910);
            this.btn_Finish.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Finish.Name = "btn_Finish";
            this.btn_Finish.Size = new System.Drawing.Size(200, 120);
            this.btn_Finish.TabIndex = 368;
            this.btn_Finish.Text = "FINISH";
            this.btn_Finish.UseVisualStyleBackColor = false;
            this.btn_Finish.Click += new System.EventHandler(this.btn_Finish_Click);
            // 
            // btn_Continue
            // 
            this.btn_Continue.BackColor = System.Drawing.Color.RoyalBlue;
            this.btn_Continue.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Continue.FlatAppearance.BorderSize = 0;
            this.btn_Continue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Continue.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Continue.ForeColor = System.Drawing.Color.White;
            this.btn_Continue.Location = new System.Drawing.Point(240, 910);
            this.btn_Continue.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Continue.Name = "btn_Continue";
            this.btn_Continue.Size = new System.Drawing.Size(200, 120);
            this.btn_Continue.TabIndex = 367;
            this.btn_Continue.Text = "CONTINUE";
            this.btn_Continue.UseVisualStyleBackColor = false;
            this.btn_Continue.Click += new System.EventHandler(this.btn_Continue_Click);
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel6.Controls.Add(this.txt_Loop);
            this.panel6.Controls.Add(this.label1);
            this.panel6.Controls.Add(this.label4);
            this.panel6.Controls.Add(this.txt_Spark);
            this.panel6.Controls.Add(this.label39);
            this.panel6.Controls.Add(this.label41);
            this.panel6.Controls.Add(this.txt_Depth);
            this.panel6.Controls.Add(this.label36);
            this.panel6.Controls.Add(this.label37);
            this.panel6.Controls.Add(this.label38);
            this.panel6.Controls.Add(this.txt_Tbl);
            this.panel6.Controls.Add(this.label11);
            this.panel6.Controls.Add(this.label17);
            this.panel6.Controls.Add(this.label35);
            this.panel6.Controls.Add(this.cmb_Dir);
            this.panel6.Controls.Add(this.cmb_Target);
            this.panel6.Controls.Add(this.txt_Spl);
            this.panel6.Controls.Add(this.label16);
            this.panel6.Controls.Add(this.label2);
            this.panel6.Controls.Add(this.label30);
            this.panel6.Controls.Add(this.label47);
            this.panel6.Controls.Add(this.label50);
            this.panel6.Controls.Add(this.label51);
            this.panel6.Controls.Add(this.label52);
            this.panel6.Controls.Add(this.label53);
            this.panel6.Location = new System.Drawing.Point(10, 170);
            this.panel6.Margin = new System.Windows.Forms.Padding(0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(445, 560);
            this.panel6.TabIndex = 373;
            // 
            // txt_Loop
            // 
            this.txt_Loop.ExMax = 9999D;
            this.txt_Loop.ExMin = 1D;
            this.txt_Loop.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Loop.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_Loop.ExWaterMark = "1";
            this.txt_Loop.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_Loop.ForeColor = System.Drawing.Color.Black;
            this.txt_Loop.IsPadEditing = false;
            this.txt_Loop.IsWaterMarkSuppressed = false;
            this.txt_Loop.Location = new System.Drawing.Point(215, 475);
            this.txt_Loop.Name = "txt_Loop";
            this.txt_Loop.Size = new System.Drawing.Size(150, 30);
            this.txt_Loop.TabIndex = 335;
            this.txt_Loop.Text = "0";
            this.txt_Loop.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(10, 505);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(420, 45);
            this.label1.TabIndex = 336;
            this.label1.Text = "Number of repetitions for the entire grinding operation.\r\nMin : 1";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(10, 475);
            this.label4.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label4.Size = new System.Drawing.Size(200, 30);
            this.label4.TabIndex = 334;
            this.label4.Text = "Loop Count";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_Spark
            // 
            this.txt_Spark.ExMax = 100D;
            this.txt_Spark.ExMin = 0D;
            this.txt_Spark.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Spark.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_Spark.ExWaterMark = "0";
            this.txt_Spark.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_Spark.ForeColor = System.Drawing.Color.Black;
            this.txt_Spark.IsPadEditing = false;
            this.txt_Spark.IsWaterMarkSuppressed = false;
            this.txt_Spark.Location = new System.Drawing.Point(215, 390);
            this.txt_Spark.Name = "txt_Spark";
            this.txt_Spark.Size = new System.Drawing.Size(150, 30);
            this.txt_Spark.TabIndex = 331;
            this.txt_Spark.Text = "0";
            this.txt_Spark.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label39
            // 
            this.label39.BackColor = System.Drawing.Color.Transparent;
            this.label39.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label39.ForeColor = System.Drawing.Color.DimGray;
            this.label39.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label39.Location = new System.Drawing.Point(10, 420);
            this.label39.Margin = new System.Windows.Forms.Padding(0);
            this.label39.Name = "label39";
            this.label39.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label39.Size = new System.Drawing.Size(420, 45);
            this.label39.TabIndex = 333;
            this.label39.Text = "Reciprocating motion in place at the final position after grinding ends.\r\nMax : 1" +
    "00";
            // 
            // label41
            // 
            this.label41.BackColor = System.Drawing.Color.Transparent;
            this.label41.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label41.ForeColor = System.Drawing.Color.Black;
            this.label41.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label41.Location = new System.Drawing.Point(10, 390);
            this.label41.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label41.Name = "label41";
            this.label41.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label41.Size = new System.Drawing.Size(200, 30);
            this.label41.TabIndex = 330;
            this.label41.Text = "Spark Out Count";
            this.label41.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_Depth
            // 
            this.txt_Depth.ExMax = 150D;
            this.txt_Depth.ExMin = 0D;
            this.txt_Depth.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Depth.ExType = SwComponent.ExTextBoxType.DOUBLE;
            this.txt_Depth.ExWaterMark = "0";
            this.txt_Depth.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_Depth.ForeColor = System.Drawing.Color.Black;
            this.txt_Depth.IsPadEditing = false;
            this.txt_Depth.IsWaterMarkSuppressed = false;
            this.txt_Depth.Location = new System.Drawing.Point(215, 320);
            this.txt_Depth.Name = "txt_Depth";
            this.txt_Depth.Size = new System.Drawing.Size(150, 30);
            this.txt_Depth.TabIndex = 327;
            this.txt_Depth.Text = "0";
            this.txt_Depth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label36
            // 
            this.label36.BackColor = System.Drawing.Color.Transparent;
            this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label36.ForeColor = System.Drawing.Color.DimGray;
            this.label36.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label36.Location = new System.Drawing.Point(10, 350);
            this.label36.Margin = new System.Windows.Forms.Padding(0);
            this.label36.Name = "label36";
            this.label36.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label36.Size = new System.Drawing.Size(420, 30);
            this.label36.TabIndex = 329;
            this.label36.Text = "The amount of grinding to proceed for the target calculation.\r\nMax : 150mm";
            // 
            // label37
            // 
            this.label37.BackColor = System.Drawing.Color.Transparent;
            this.label37.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label37.ForeColor = System.Drawing.Color.DimGray;
            this.label37.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label37.Location = new System.Drawing.Point(365, 320);
            this.label37.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(50, 30);
            this.label37.TabIndex = 328;
            this.label37.Text = "mm";
            this.label37.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label38
            // 
            this.label38.BackColor = System.Drawing.Color.Transparent;
            this.label38.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label38.ForeColor = System.Drawing.Color.Black;
            this.label38.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label38.Location = new System.Drawing.Point(10, 320);
            this.label38.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label38.Name = "label38";
            this.label38.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label38.Size = new System.Drawing.Size(200, 30);
            this.label38.TabIndex = 326;
            this.label38.Text = "Grinding Depth";
            this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_Tbl
            // 
            this.txt_Tbl.ExMax = 150D;
            this.txt_Tbl.ExMin = 0D;
            this.txt_Tbl.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Tbl.ExType = SwComponent.ExTextBoxType.DOUBLE;
            this.txt_Tbl.ExWaterMark = "0";
            this.txt_Tbl.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_Tbl.ForeColor = System.Drawing.Color.Black;
            this.txt_Tbl.IsPadEditing = false;
            this.txt_Tbl.IsWaterMarkSuppressed = false;
            this.txt_Tbl.Location = new System.Drawing.Point(215, 250);
            this.txt_Tbl.Name = "txt_Tbl";
            this.txt_Tbl.Size = new System.Drawing.Size(150, 30);
            this.txt_Tbl.TabIndex = 323;
            this.txt_Tbl.Text = "0";
            this.txt_Tbl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.DimGray;
            this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label11.Location = new System.Drawing.Point(10, 280);
            this.label11.Margin = new System.Windows.Forms.Padding(0);
            this.label11.Name = "label11";
            this.label11.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label11.Size = new System.Drawing.Size(420, 30);
            this.label11.TabIndex = 325;
            this.label11.Text = "Table speed on grinding.\r\nMax : 150mm/s";
            // 
            // label17
            // 
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label17.ForeColor = System.Drawing.Color.DimGray;
            this.label17.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label17.Location = new System.Drawing.Point(365, 250);
            this.label17.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(50, 30);
            this.label17.TabIndex = 324;
            this.label17.Text = "mm/s";
            this.label17.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label35
            // 
            this.label35.BackColor = System.Drawing.Color.Transparent;
            this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label35.ForeColor = System.Drawing.Color.Black;
            this.label35.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label35.Location = new System.Drawing.Point(10, 250);
            this.label35.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label35.Name = "label35";
            this.label35.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label35.Size = new System.Drawing.Size(200, 30);
            this.label35.TabIndex = 322;
            this.label35.Text = "Table Speed";
            this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmb_Dir
            // 
            this.cmb_Dir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Dir.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.cmb_Dir.FormattingEnabled = true;
            this.cmb_Dir.Items.AddRange(new object[] {
            "Forward",
            "Backward",
            "Both"});
            this.cmb_Dir.Location = new System.Drawing.Point(215, 110);
            this.cmb_Dir.Name = "cmb_Dir";
            this.cmb_Dir.Size = new System.Drawing.Size(200, 30);
            this.cmb_Dir.TabIndex = 313;
            // 
            // cmb_Target
            // 
            this.cmb_Target.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Target.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.cmb_Target.FormattingEnabled = true;
            this.cmb_Target.Items.AddRange(new object[] {
            "MIN",
            "MAX",
            "AVG"});
            this.cmb_Target.Location = new System.Drawing.Point(215, 40);
            this.cmb_Target.Name = "cmb_Target";
            this.cmb_Target.Size = new System.Drawing.Size(200, 30);
            this.cmb_Target.TabIndex = 313;
            // 
            // txt_Spl
            // 
            this.txt_Spl.ExMax = 3000D;
            this.txt_Spl.ExMin = 0D;
            this.txt_Spl.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Spl.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_Spl.ExWaterMark = "0";
            this.txt_Spl.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_Spl.ForeColor = System.Drawing.Color.Black;
            this.txt_Spl.IsPadEditing = false;
            this.txt_Spl.IsWaterMarkSuppressed = false;
            this.txt_Spl.Location = new System.Drawing.Point(215, 180);
            this.txt_Spl.Name = "txt_Spl";
            this.txt_Spl.Size = new System.Drawing.Size(150, 30);
            this.txt_Spl.TabIndex = 311;
            this.txt_Spl.Text = "0";
            this.txt_Spl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label16.ForeColor = System.Drawing.Color.DimGray;
            this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label16.Location = new System.Drawing.Point(10, 210);
            this.label16.Margin = new System.Windows.Forms.Padding(0);
            this.label16.Name = "label16";
            this.label16.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label16.Size = new System.Drawing.Size(420, 30);
            this.label16.TabIndex = 321;
            this.label16.Text = "Spindle speed on grinding.\r\nMax : 3000rpm";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(10, 140);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(420, 30);
            this.label2.TabIndex = 320;
            this.label2.Text = "Grinding operation direction.";
            // 
            // label30
            // 
            this.label30.BackColor = System.Drawing.Color.Transparent;
            this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label30.ForeColor = System.Drawing.Color.DimGray;
            this.label30.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label30.Location = new System.Drawing.Point(10, 70);
            this.label30.Margin = new System.Windows.Forms.Padding(0);
            this.label30.Name = "label30";
            this.label30.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label30.Size = new System.Drawing.Size(420, 30);
            this.label30.TabIndex = 312;
            this.label30.Text = "Reference for selecting the target position.";
            // 
            // label47
            // 
            this.label47.BackColor = System.Drawing.Color.Transparent;
            this.label47.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label47.ForeColor = System.Drawing.Color.DimGray;
            this.label47.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label47.Location = new System.Drawing.Point(365, 180);
            this.label47.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(50, 30);
            this.label47.TabIndex = 313;
            this.label47.Text = "rpm";
            this.label47.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label50
            // 
            this.label50.BackColor = System.Drawing.Color.DimGray;
            this.label50.Dock = System.Windows.Forms.DockStyle.Top;
            this.label50.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label50.ForeColor = System.Drawing.Color.White;
            this.label50.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label50.Location = new System.Drawing.Point(0, 0);
            this.label50.Margin = new System.Windows.Forms.Padding(0);
            this.label50.Name = "label50";
            this.label50.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label50.Size = new System.Drawing.Size(445, 30);
            this.label50.TabIndex = 319;
            this.label50.Text = "PARAMETER";
            this.label50.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label51
            // 
            this.label51.BackColor = System.Drawing.Color.Transparent;
            this.label51.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label51.ForeColor = System.Drawing.Color.Black;
            this.label51.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label51.Location = new System.Drawing.Point(10, 40);
            this.label51.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label51.Name = "label51";
            this.label51.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label51.Size = new System.Drawing.Size(200, 30);
            this.label51.TabIndex = 310;
            this.label51.Text = "Target Type";
            this.label51.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label52
            // 
            this.label52.BackColor = System.Drawing.Color.Transparent;
            this.label52.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label52.ForeColor = System.Drawing.Color.Black;
            this.label52.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label52.Location = new System.Drawing.Point(10, 180);
            this.label52.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label52.Name = "label52";
            this.label52.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label52.Size = new System.Drawing.Size(200, 30);
            this.label52.TabIndex = 310;
            this.label52.Text = "Spindle Speed";
            this.label52.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label53
            // 
            this.label53.BackColor = System.Drawing.Color.Transparent;
            this.label53.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label53.ForeColor = System.Drawing.Color.Black;
            this.label53.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label53.Location = new System.Drawing.Point(10, 110);
            this.label53.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label53.Name = "label53";
            this.label53.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label53.Size = new System.Drawing.Size(200, 30);
            this.label53.TabIndex = 310;
            this.label53.Text = "Direction";
            this.label53.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ckb_Lock1
            // 
            this.ckb_Lock1.Appearance = System.Windows.Forms.Appearance.Button;
            this.ckb_Lock1.BackColor = System.Drawing.Color.LightGray;
            this.ckb_Lock1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.ckb_Lock1.FlatAppearance.BorderSize = 2;
            this.ckb_Lock1.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.ckb_Lock1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ckb_Lock1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.ckb_Lock1.Location = new System.Drawing.Point(10, 40);
            this.ckb_Lock1.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.ckb_Lock1.Name = "ckb_Lock1";
            this.ckb_Lock1.Size = new System.Drawing.Size(100, 100);
            this.ckb_Lock1.TabIndex = 382;
            this.ckb_Lock1.Tag = "1";
            this.ckb_Lock1.Text = "DOOR #1\r\nLOCK";
            this.ckb_Lock1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ckb_Lock1.UseVisualStyleBackColor = false;
            // 
            // lbl_Lock1
            // 
            this.lbl_Lock1.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Lock1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Lock1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_Lock1.ForeColor = System.Drawing.Color.Black;
            this.lbl_Lock1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Lock1.Location = new System.Drawing.Point(115, 40);
            this.lbl_Lock1.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Lock1.Name = "lbl_Lock1";
            this.lbl_Lock1.Size = new System.Drawing.Size(100, 100);
            this.lbl_Lock1.TabIndex = 381;
            this.lbl_Lock1.Text = "DOOR #1\r\nLOCK";
            this.lbl_Lock1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_Safty
            // 
            this.pnl_Safty.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Safty.Controls.Add(this.lbl_Auto);
            this.pnl_Safty.Controls.Add(this.lbl_Key);
            this.pnl_Safty.Controls.Add(this.label10);
            this.pnl_Safty.Controls.Add(this.ckb_Lock1);
            this.pnl_Safty.Controls.Add(this.lbl_Lock1);
            this.pnl_Safty.Location = new System.Drawing.Point(475, 10);
            this.pnl_Safty.Margin = new System.Windows.Forms.Padding(10, 10, 10, 0);
            this.pnl_Safty.Name = "pnl_Safty";
            this.pnl_Safty.Size = new System.Drawing.Size(506, 150);
            this.pnl_Safty.TabIndex = 383;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.DimGray;
            this.label10.Dock = System.Windows.Forms.DockStyle.Top;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(0, 0);
            this.label10.Name = "label10";
            this.label10.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label10.Size = new System.Drawing.Size(506, 30);
            this.label10.TabIndex = 312;
            this.label10.Text = "SAFTY";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Key
            // 
            this.lbl_Key.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Key.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Key.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_Key.ForeColor = System.Drawing.Color.Black;
            this.lbl_Key.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Key.Location = new System.Drawing.Point(220, 40);
            this.lbl_Key.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Key.Name = "lbl_Key";
            this.lbl_Key.Size = new System.Drawing.Size(100, 100);
            this.lbl_Key.TabIndex = 397;
            this.lbl_Key.Text = "AUTO";
            this.lbl_Key.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Auto
            // 
            this.lbl_Auto.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Auto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Auto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Auto.ForeColor = System.Drawing.Color.Black;
            this.lbl_Auto.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Auto.Location = new System.Drawing.Point(340, 40);
            this.lbl_Auto.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lbl_Auto.Name = "lbl_Auto";
            this.lbl_Auto.Size = new System.Drawing.Size(157, 100);
            this.lbl_Auto.TabIndex = 398;
            this.lbl_Auto.Text = "AUTO MODE\r\nNOT ALLOWED";
            this.lbl_Auto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // VwMsgWait_Main
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Name = "VwMsgWait_Main";
            this.Size = new System.Drawing.Size(1920, 1080);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.pnl_Safty.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Continue;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbl_Recipe;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label lbl_Pad;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label lbl_Id;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Button btn_Finish;
        private System.Windows.Forms.Panel panel6;
        private SwComponent.ExTextBox txt_Loop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private SwComponent.ExTextBox txt_Spark;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.Label label41;
        private SwComponent.ExTextBox txt_Depth;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label38;
        private SwComponent.ExTextBox txt_Tbl;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.ComboBox cmb_Dir;
        private System.Windows.Forms.ComboBox cmb_Target;
        private SwComponent.ExTextBox txt_Spl;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Label label50;
        private System.Windows.Forms.Label label51;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.Label label53;
        private System.Windows.Forms.Panel pnl_Safty;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.CheckBox ckb_Lock1;
        private System.Windows.Forms.Label lbl_Lock1;
        private System.Windows.Forms.Label lbl_Key;
        private System.Windows.Forms.Label lbl_Auto;
    }
}
