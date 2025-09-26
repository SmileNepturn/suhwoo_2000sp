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
            this.pictureBox_Position = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbl_Step1 = new SwComponent.ExLabel();
            this.txt_Step1_X = new SwComponent.ExTextBox();
            this.txt_Step1_Y = new SwComponent.ExTextBox();
            this.btn_Step1_Set = new SwComponent.ExButton();
            this.btn_Step1_Move = new SwComponent.ExButton();
            this.lbl_Step2 = new SwComponent.ExLabel();
            this.txt_Step2_X = new SwComponent.ExTextBox();
            this.txt_Step2_Y = new SwComponent.ExTextBox();
            this.btn_Step2_Set = new SwComponent.ExButton();
            this.btn_Step2_Move = new SwComponent.ExButton();
            this.lbl_Step3 = new SwComponent.ExLabel();
            this.txt_Step3_X = new SwComponent.ExTextBox();
            this.txt_Step3_Y = new SwComponent.ExTextBox();
            this.btn_Step3_Set = new SwComponent.ExButton();
            this.btn_Step3_Move = new SwComponent.ExButton();
            this.lbl_Step4 = new SwComponent.ExLabel();
            this.txt_Step4_X = new SwComponent.ExTextBox();
            this.txt_Step4_Y = new SwComponent.ExTextBox();
            this.btn_Step4_Set = new SwComponent.ExButton();
            this.btn_Step4_Move = new SwComponent.ExButton();
            this.lbl_X_Header = new SwComponent.ExLabel();
            this.lbl_Y_Header = new SwComponent.ExLabel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lbl_ROI_Title = new SwComponent.ExLabel();
            this.txt_ROI_X = new SwComponent.ExTextBox();
            this.txt_ROI_Y = new SwComponent.ExTextBox();
            this.txt_ROI_Width = new SwComponent.ExTextBox();
            this.txt_ROI_Height = new SwComponent.ExTextBox();
            this.lbl_ROI_X = new SwComponent.ExLabel();
            this.lbl_ROI_Y = new SwComponent.ExLabel();
            this.lbl_ROI_Width = new SwComponent.ExLabel();
            this.lbl_ROI_Height = new SwComponent.ExLabel();
            this.btn_SetROI = new SwComponent.ExButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Position)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            //
            // pictureBox_Position
            //
            this.pictureBox_Position.BackColor = System.Drawing.Color.Black;
            this.pictureBox_Position.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_Position.Location = new System.Drawing.Point(10, 10);
            this.pictureBox_Position.Name = "pictureBox_Position";
            this.pictureBox_Position.Size = new System.Drawing.Size(1200, 840);
            this.pictureBox_Position.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Position.TabIndex = 0;
            this.pictureBox_Position.TabStop = false;
            //
            // groupBox1
            //
            this.groupBox1.Controls.Add(this.lbl_X_Header);
            this.groupBox1.Controls.Add(this.lbl_Y_Header);
            this.groupBox1.Controls.Add(this.lbl_Step1);
            this.groupBox1.Controls.Add(this.txt_Step1_X);
            this.groupBox1.Controls.Add(this.txt_Step1_Y);
            this.groupBox1.Controls.Add(this.btn_Step1_Set);
            this.groupBox1.Controls.Add(this.btn_Step1_Move);
            this.groupBox1.Controls.Add(this.lbl_Step2);
            this.groupBox1.Controls.Add(this.txt_Step2_X);
            this.groupBox1.Controls.Add(this.txt_Step2_Y);
            this.groupBox1.Controls.Add(this.btn_Step2_Set);
            this.groupBox1.Controls.Add(this.btn_Step2_Move);
            this.groupBox1.Controls.Add(this.lbl_Step3);
            this.groupBox1.Controls.Add(this.txt_Step3_X);
            this.groupBox1.Controls.Add(this.txt_Step3_Y);
            this.groupBox1.Controls.Add(this.btn_Step3_Set);
            this.groupBox1.Controls.Add(this.btn_Step3_Move);
            this.groupBox1.Controls.Add(this.lbl_Step4);
            this.groupBox1.Controls.Add(this.txt_Step4_X);
            this.groupBox1.Controls.Add(this.txt_Step4_Y);
            this.groupBox1.Controls.Add(this.btn_Step4_Set);
            this.groupBox1.Controls.Add(this.btn_Step4_Move);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(1220, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(500, 540);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "4-Step Position Control";
            //
            // lbl_X_Header
            //
            this.lbl_X_Header.BackColor = System.Drawing.Color.DarkGray;
            this.lbl_X_Header.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_X_Header.ForeColor = System.Drawing.Color.White;
            this.lbl_X_Header.Location = new System.Drawing.Point(100, 25);
            this.lbl_X_Header.Name = "lbl_X_Header";
            this.lbl_X_Header.Size = new System.Drawing.Size(80, 30);
            this.lbl_X_Header.TabIndex = 0;
            this.lbl_X_Header.Text = "X (mm)";
            this.lbl_X_Header.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lbl_Y_Header
            //
            this.lbl_Y_Header.BackColor = System.Drawing.Color.DarkGray;
            this.lbl_Y_Header.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Y_Header.ForeColor = System.Drawing.Color.White;
            this.lbl_Y_Header.Location = new System.Drawing.Point(190, 25);
            this.lbl_Y_Header.Name = "lbl_Y_Header";
            this.lbl_Y_Header.Size = new System.Drawing.Size(80, 30);
            this.lbl_Y_Header.TabIndex = 1;
            this.lbl_Y_Header.Text = "Y (mm)";
            this.lbl_Y_Header.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lbl_Step1
            //
            this.lbl_Step1.BackColor = System.Drawing.Color.LightBlue;
            this.lbl_Step1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Step1.Location = new System.Drawing.Point(20, 65);
            this.lbl_Step1.Name = "lbl_Step1";
            this.lbl_Step1.Size = new System.Drawing.Size(70, 30);
            this.lbl_Step1.TabIndex = 2;
            this.lbl_Step1.Text = "STEP 1";
            this.lbl_Step1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // txt_Step1_X
            //
            this.txt_Step1_X.BackColor = System.Drawing.Color.White;
            this.txt_Step1_X.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_Step1_X.Location = new System.Drawing.Point(100, 68);
            this.txt_Step1_X.Name = "txt_Step1_X";
            this.txt_Step1_X.Size = new System.Drawing.Size(80, 23);
            this.txt_Step1_X.TabIndex = 3;
            this.txt_Step1_X.Text = "0.000";
            this.txt_Step1_X.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // txt_Step1_Y
            //
            this.txt_Step1_Y.BackColor = System.Drawing.Color.White;
            this.txt_Step1_Y.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_Step1_Y.Location = new System.Drawing.Point(190, 68);
            this.txt_Step1_Y.Name = "txt_Step1_Y";
            this.txt_Step1_Y.Size = new System.Drawing.Size(80, 23);
            this.txt_Step1_Y.TabIndex = 4;
            this.txt_Step1_Y.Text = "0.000";
            this.txt_Step1_Y.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // btn_Step1_Set
            //
            this.btn_Step1_Set.BackColor = System.Drawing.Color.Orange;
            this.btn_Step1_Set.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Step1_Set.Location = new System.Drawing.Point(280, 65);
            this.btn_Step1_Set.Name = "btn_Step1_Set";
            this.btn_Step1_Set.Size = new System.Drawing.Size(50, 30);
            this.btn_Step1_Set.TabIndex = 5;
            this.btn_Step1_Set.Text = "SET";
            this.btn_Step1_Set.UseVisualStyleBackColor = false;
            //
            // btn_Step1_Move
            //
            this.btn_Step1_Move.BackColor = System.Drawing.Color.LightGreen;
            this.btn_Step1_Move.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Step1_Move.Location = new System.Drawing.Point(340, 65);
            this.btn_Step1_Move.Name = "btn_Step1_Move";
            this.btn_Step1_Move.Size = new System.Drawing.Size(50, 30);
            this.btn_Step1_Move.TabIndex = 6;
            this.btn_Step1_Move.Text = "MOVE";
            this.btn_Step1_Move.UseVisualStyleBackColor = false;
            //
            // lbl_Step2
            //
            this.lbl_Step2.BackColor = System.Drawing.Color.LightBlue;
            this.lbl_Step2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Step2.Location = new System.Drawing.Point(20, 105);
            this.lbl_Step2.Name = "lbl_Step2";
            this.lbl_Step2.Size = new System.Drawing.Size(70, 30);
            this.lbl_Step2.TabIndex = 7;
            this.lbl_Step2.Text = "STEP 2";
            this.lbl_Step2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // txt_Step2_X
            //
            this.txt_Step2_X.BackColor = System.Drawing.Color.White;
            this.txt_Step2_X.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_Step2_X.Location = new System.Drawing.Point(100, 108);
            this.txt_Step2_X.Name = "txt_Step2_X";
            this.txt_Step2_X.Size = new System.Drawing.Size(80, 23);
            this.txt_Step2_X.TabIndex = 8;
            this.txt_Step2_X.Text = "0.000";
            this.txt_Step2_X.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // txt_Step2_Y
            //
            this.txt_Step2_Y.BackColor = System.Drawing.Color.White;
            this.txt_Step2_Y.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_Step2_Y.Location = new System.Drawing.Point(190, 108);
            this.txt_Step2_Y.Name = "txt_Step2_Y";
            this.txt_Step2_Y.Size = new System.Drawing.Size(80, 23);
            this.txt_Step2_Y.TabIndex = 9;
            this.txt_Step2_Y.Text = "0.000";
            this.txt_Step2_Y.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // btn_Step2_Set
            //
            this.btn_Step2_Set.BackColor = System.Drawing.Color.Orange;
            this.btn_Step2_Set.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Step2_Set.Location = new System.Drawing.Point(280, 105);
            this.btn_Step2_Set.Name = "btn_Step2_Set";
            this.btn_Step2_Set.Size = new System.Drawing.Size(50, 30);
            this.btn_Step2_Set.TabIndex = 10;
            this.btn_Step2_Set.Text = "SET";
            this.btn_Step2_Set.UseVisualStyleBackColor = false;
            //
            // btn_Step2_Move
            //
            this.btn_Step2_Move.BackColor = System.Drawing.Color.LightGreen;
            this.btn_Step2_Move.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Step2_Move.Location = new System.Drawing.Point(340, 105);
            this.btn_Step2_Move.Name = "btn_Step2_Move";
            this.btn_Step2_Move.Size = new System.Drawing.Size(50, 30);
            this.btn_Step2_Move.TabIndex = 11;
            this.btn_Step2_Move.Text = "MOVE";
            this.btn_Step2_Move.UseVisualStyleBackColor = false;
            //
            // lbl_Step3
            //
            this.lbl_Step3.BackColor = System.Drawing.Color.LightBlue;
            this.lbl_Step3.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Step3.Location = new System.Drawing.Point(20, 145);
            this.lbl_Step3.Name = "lbl_Step3";
            this.lbl_Step3.Size = new System.Drawing.Size(70, 30);
            this.lbl_Step3.TabIndex = 12;
            this.lbl_Step3.Text = "STEP 3";
            this.lbl_Step3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // txt_Step3_X
            //
            this.txt_Step3_X.BackColor = System.Drawing.Color.White;
            this.txt_Step3_X.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_Step3_X.Location = new System.Drawing.Point(100, 148);
            this.txt_Step3_X.Name = "txt_Step3_X";
            this.txt_Step3_X.Size = new System.Drawing.Size(80, 23);
            this.txt_Step3_X.TabIndex = 13;
            this.txt_Step3_X.Text = "0.000";
            this.txt_Step3_X.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // txt_Step3_Y
            //
            this.txt_Step3_Y.BackColor = System.Drawing.Color.White;
            this.txt_Step3_Y.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_Step3_Y.Location = new System.Drawing.Point(190, 148);
            this.txt_Step3_Y.Name = "txt_Step3_Y";
            this.txt_Step3_Y.Size = new System.Drawing.Size(80, 23);
            this.txt_Step3_Y.TabIndex = 14;
            this.txt_Step3_Y.Text = "0.000";
            this.txt_Step3_Y.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // btn_Step3_Set
            //
            this.btn_Step3_Set.BackColor = System.Drawing.Color.Orange;
            this.btn_Step3_Set.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Step3_Set.Location = new System.Drawing.Point(280, 145);
            this.btn_Step3_Set.Name = "btn_Step3_Set";
            this.btn_Step3_Set.Size = new System.Drawing.Size(50, 30);
            this.btn_Step3_Set.TabIndex = 15;
            this.btn_Step3_Set.Text = "SET";
            this.btn_Step3_Set.UseVisualStyleBackColor = false;
            //
            // btn_Step3_Move
            //
            this.btn_Step3_Move.BackColor = System.Drawing.Color.LightGreen;
            this.btn_Step3_Move.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Step3_Move.Location = new System.Drawing.Point(340, 145);
            this.btn_Step3_Move.Name = "btn_Step3_Move";
            this.btn_Step3_Move.Size = new System.Drawing.Size(50, 30);
            this.btn_Step3_Move.TabIndex = 16;
            this.btn_Step3_Move.Text = "MOVE";
            this.btn_Step3_Move.UseVisualStyleBackColor = false;
            //
            // lbl_Step4
            //
            this.lbl_Step4.BackColor = System.Drawing.Color.LightBlue;
            this.lbl_Step4.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Step4.Location = new System.Drawing.Point(20, 185);
            this.lbl_Step4.Name = "lbl_Step4";
            this.lbl_Step4.Size = new System.Drawing.Size(70, 30);
            this.lbl_Step4.TabIndex = 17;
            this.lbl_Step4.Text = "STEP 4";
            this.lbl_Step4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // txt_Step4_X
            //
            this.txt_Step4_X.BackColor = System.Drawing.Color.White;
            this.txt_Step4_X.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_Step4_X.Location = new System.Drawing.Point(100, 188);
            this.txt_Step4_X.Name = "txt_Step4_X";
            this.txt_Step4_X.Size = new System.Drawing.Size(80, 23);
            this.txt_Step4_X.TabIndex = 18;
            this.txt_Step4_X.Text = "0.000";
            this.txt_Step4_X.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // txt_Step4_Y
            //
            this.txt_Step4_Y.BackColor = System.Drawing.Color.White;
            this.txt_Step4_Y.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_Step4_Y.Location = new System.Drawing.Point(190, 188);
            this.txt_Step4_Y.Name = "txt_Step4_Y";
            this.txt_Step4_Y.Size = new System.Drawing.Size(80, 23);
            this.txt_Step4_Y.TabIndex = 19;
            this.txt_Step4_Y.Text = "0.000";
            this.txt_Step4_Y.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // btn_Step4_Set
            //
            this.btn_Step4_Set.BackColor = System.Drawing.Color.Orange;
            this.btn_Step4_Set.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Step4_Set.Location = new System.Drawing.Point(280, 185);
            this.btn_Step4_Set.Name = "btn_Step4_Set";
            this.btn_Step4_Set.Size = new System.Drawing.Size(50, 30);
            this.btn_Step4_Set.TabIndex = 20;
            this.btn_Step4_Set.Text = "SET";
            this.btn_Step4_Set.UseVisualStyleBackColor = false;
            //
            // btn_Step4_Move
            //
            this.btn_Step4_Move.BackColor = System.Drawing.Color.LightGreen;
            this.btn_Step4_Move.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            this.btn_Step4_Move.Location = new System.Drawing.Point(340, 185);
            this.btn_Step4_Move.Name = "btn_Step4_Move";
            this.btn_Step4_Move.Size = new System.Drawing.Size(50, 30);
            this.btn_Step4_Move.TabIndex = 21;
            this.btn_Step4_Move.Text = "MOVE";
            this.btn_Step4_Move.UseVisualStyleBackColor = false;
            //
            // groupBox2
            //
            this.groupBox2.Controls.Add(this.lbl_ROI_Title);
            this.groupBox2.Controls.Add(this.txt_ROI_X);
            this.groupBox2.Controls.Add(this.txt_ROI_Y);
            this.groupBox2.Controls.Add(this.txt_ROI_Width);
            this.groupBox2.Controls.Add(this.txt_ROI_Height);
            this.groupBox2.Controls.Add(this.lbl_ROI_X);
            this.groupBox2.Controls.Add(this.lbl_ROI_Y);
            this.groupBox2.Controls.Add(this.lbl_ROI_Width);
            this.groupBox2.Controls.Add(this.lbl_ROI_Height);
            this.groupBox2.Controls.Add(this.btn_SetROI);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(1220, 560);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(500, 300);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "ROI Setting";
            //
            // lbl_ROI_Title
            //
            this.lbl_ROI_Title.BackColor = System.Drawing.Color.LightYellow;
            this.lbl_ROI_Title.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_ROI_Title.Location = new System.Drawing.Point(20, 30);
            this.lbl_ROI_Title.Name = "lbl_ROI_Title";
            this.lbl_ROI_Title.Size = new System.Drawing.Size(460, 30);
            this.lbl_ROI_Title.TabIndex = 0;
            this.lbl_ROI_Title.Text = "Region of Interest";
            this.lbl_ROI_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // txt_ROI_X
            //
            this.txt_ROI_X.BackColor = System.Drawing.Color.White;
            this.txt_ROI_X.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_ROI_X.Location = new System.Drawing.Point(80, 80);
            this.txt_ROI_X.Name = "txt_ROI_X";
            this.txt_ROI_X.Size = new System.Drawing.Size(100, 23);
            this.txt_ROI_X.TabIndex = 1;
            this.txt_ROI_X.Text = "0";
            this.txt_ROI_X.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // txt_ROI_Y
            //
            this.txt_ROI_Y.BackColor = System.Drawing.Color.White;
            this.txt_ROI_Y.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_ROI_Y.Location = new System.Drawing.Point(80, 120);
            this.txt_ROI_Y.Name = "txt_ROI_Y";
            this.txt_ROI_Y.Size = new System.Drawing.Size(100, 23);
            this.txt_ROI_Y.TabIndex = 2;
            this.txt_ROI_Y.Text = "0";
            this.txt_ROI_Y.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // txt_ROI_Width
            //
            this.txt_ROI_Width.BackColor = System.Drawing.Color.White;
            this.txt_ROI_Width.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_ROI_Width.Location = new System.Drawing.Point(340, 80);
            this.txt_ROI_Width.Name = "txt_ROI_Width";
            this.txt_ROI_Width.Size = new System.Drawing.Size(100, 23);
            this.txt_ROI_Width.TabIndex = 3;
            this.txt_ROI_Width.Text = "100";
            this.txt_ROI_Width.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // txt_ROI_Height
            //
            this.txt_ROI_Height.BackColor = System.Drawing.Color.White;
            this.txt_ROI_Height.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_ROI_Height.Location = new System.Drawing.Point(340, 120);
            this.txt_ROI_Height.Name = "txt_ROI_Height";
            this.txt_ROI_Height.Size = new System.Drawing.Size(100, 23);
            this.txt_ROI_Height.TabIndex = 4;
            this.txt_ROI_Height.Text = "100";
            this.txt_ROI_Height.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // lbl_ROI_X
            //
            this.lbl_ROI_X.BackColor = System.Drawing.Color.LightGray;
            this.lbl_ROI_X.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_ROI_X.Location = new System.Drawing.Point(20, 80);
            this.lbl_ROI_X.Name = "lbl_ROI_X";
            this.lbl_ROI_X.Size = new System.Drawing.Size(50, 23);
            this.lbl_ROI_X.TabIndex = 5;
            this.lbl_ROI_X.Text = "X";
            this.lbl_ROI_X.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lbl_ROI_Y
            //
            this.lbl_ROI_Y.BackColor = System.Drawing.Color.LightGray;
            this.lbl_ROI_Y.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_ROI_Y.Location = new System.Drawing.Point(20, 120);
            this.lbl_ROI_Y.Name = "lbl_ROI_Y";
            this.lbl_ROI_Y.Size = new System.Drawing.Size(50, 23);
            this.lbl_ROI_Y.TabIndex = 6;
            this.lbl_ROI_Y.Text = "Y";
            this.lbl_ROI_Y.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lbl_ROI_Width
            //
            this.lbl_ROI_Width.BackColor = System.Drawing.Color.LightGray;
            this.lbl_ROI_Width.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_ROI_Width.Location = new System.Drawing.Point(260, 80);
            this.lbl_ROI_Width.Name = "lbl_ROI_Width";
            this.lbl_ROI_Width.Size = new System.Drawing.Size(70, 23);
            this.lbl_ROI_Width.TabIndex = 7;
            this.lbl_ROI_Width.Text = "Width";
            this.lbl_ROI_Width.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lbl_ROI_Height
            //
            this.lbl_ROI_Height.BackColor = System.Drawing.Color.LightGray;
            this.lbl_ROI_Height.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_ROI_Height.Location = new System.Drawing.Point(260, 120);
            this.lbl_ROI_Height.Name = "lbl_ROI_Height";
            this.lbl_ROI_Height.Size = new System.Drawing.Size(70, 23);
            this.lbl_ROI_Height.TabIndex = 8;
            this.lbl_ROI_Height.Text = "Height";
            this.lbl_ROI_Height.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btn_SetROI
            //
            this.btn_SetROI.BackColor = System.Drawing.Color.Orange;
            this.btn_SetROI.BorderColor = System.Drawing.Color.Black;
            this.btn_SetROI.BorderWidth = 1;
            this.btn_SetROI.CornerMode = SwComponent.CornerMode.Round;
            this.btn_SetROI.CornerRadius = 5;
            this.btn_SetROI.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btn_SetROI.Location = new System.Drawing.Point(200, 180);
            this.btn_SetROI.Name = "btn_SetROI";
            this.btn_SetROI.Size = new System.Drawing.Size(140, 40);
            this.btn_SetROI.TabIndex = 9;
            this.btn_SetROI.Text = "Set ROI";
            this.btn_SetROI.UseVisualStyleBackColor = false;
            //
            // VwVision_Position
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictureBox_Position);
            this.Name = "VwVision_Position";
            this.Size = new System.Drawing.Size(1730, 860);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Position)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_Position;
        private System.Windows.Forms.GroupBox groupBox1;
        private SwComponent.ExLabel lbl_X_Header;
        private SwComponent.ExLabel lbl_Y_Header;
        private SwComponent.ExLabel lbl_Step1;
        private SwComponent.ExTextBox txt_Step1_X;
        private SwComponent.ExTextBox txt_Step1_Y;
        private SwComponent.ExButton btn_Step1_Set;
        private SwComponent.ExButton btn_Step1_Move;
        private SwComponent.ExLabel lbl_Step2;
        private SwComponent.ExTextBox txt_Step2_X;
        private SwComponent.ExTextBox txt_Step2_Y;
        private SwComponent.ExButton btn_Step2_Set;
        private SwComponent.ExButton btn_Step2_Move;
        private SwComponent.ExLabel lbl_Step3;
        private SwComponent.ExTextBox txt_Step3_X;
        private SwComponent.ExTextBox txt_Step3_Y;
        private SwComponent.ExButton btn_Step3_Set;
        private SwComponent.ExButton btn_Step3_Move;
        private SwComponent.ExLabel lbl_Step4;
        private SwComponent.ExTextBox txt_Step4_X;
        private SwComponent.ExTextBox txt_Step4_Y;
        private SwComponent.ExButton btn_Step4_Set;
        private SwComponent.ExButton btn_Step4_Move;
        private System.Windows.Forms.GroupBox groupBox2;
        private SwComponent.ExLabel lbl_ROI_Title;
        private SwComponent.ExTextBox txt_ROI_X;
        private SwComponent.ExTextBox txt_ROI_Y;
        private SwComponent.ExTextBox txt_ROI_Width;
        private SwComponent.ExTextBox txt_ROI_Height;
        private SwComponent.ExLabel lbl_ROI_X;
        private SwComponent.ExLabel lbl_ROI_Y;
        private SwComponent.ExLabel lbl_ROI_Width;
        private SwComponent.ExLabel lbl_ROI_Height;
        private SwComponent.ExButton btn_SetROI;
    }
}