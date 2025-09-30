namespace SW25.GUI
{
    partial class VwVision_Lighting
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
            this.pictureBox_Lighting = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbl_Ch1_Title = new SwComponent.ExLabel();
            this.trackBar_Ch1 = new System.Windows.Forms.TrackBar();
            this.txt_Ch1_Value = new SwComponent.ExTextBox();
            this.lbl_Ch2_Title = new SwComponent.ExLabel();
            this.trackBar_Ch2 = new System.Windows.Forms.TrackBar();
            this.txt_Ch2_Value = new SwComponent.ExTextBox();
            this.lbl_Ch3_Title = new SwComponent.ExLabel();
            this.trackBar_Ch3 = new System.Windows.Forms.TrackBar();
            this.txt_Ch3_Value = new SwComponent.ExTextBox();
            this.lbl_Ch4_Title = new SwComponent.ExLabel();
            this.trackBar_Ch4 = new System.Windows.Forms.TrackBar();
            this.txt_Ch4_Value = new SwComponent.ExTextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_AllOn = new SwComponent.ExButton();
            this.btn_AllOff = new SwComponent.ExButton();
            this.btn_SavePattern = new SwComponent.ExButton();
            this.btn_LoadPattern = new SwComponent.ExButton();
            this.comboBox_Pattern = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Lighting)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_Ch1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_Ch2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_Ch3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_Ch4)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox_Lighting
            // 
            this.pictureBox_Lighting.BackColor = System.Drawing.Color.White;
            this.pictureBox_Lighting.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_Lighting.Location = new System.Drawing.Point(10, 10);
            this.pictureBox_Lighting.Name = "pictureBox_Lighting";
            this.pictureBox_Lighting.Size = new System.Drawing.Size(1200, 840);
            this.pictureBox_Lighting.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Lighting.TabIndex = 0;
            this.pictureBox_Lighting.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbl_Ch1_Title);
            this.groupBox1.Controls.Add(this.trackBar_Ch1);
            this.groupBox1.Controls.Add(this.txt_Ch1_Value);
            // Ch2, Ch3, Ch4는 White 조명 단일 채널로 변경으로 인해 숨김
            this.lbl_Ch2_Title.Visible = false;
            this.trackBar_Ch2.Visible = false;
            this.txt_Ch2_Value.Visible = false;
            this.lbl_Ch3_Title.Visible = false;
            this.trackBar_Ch3.Visible = false;
            this.txt_Ch3_Value.Visible = false;
            this.lbl_Ch4_Title.Visible = false;
            this.trackBar_Ch4.Visible = false;
            this.txt_Ch4_Value.Visible = false;
            this.groupBox1.Controls.Add(this.lbl_Ch2_Title);
            this.groupBox1.Controls.Add(this.trackBar_Ch2);
            this.groupBox1.Controls.Add(this.txt_Ch2_Value);
            this.groupBox1.Controls.Add(this.lbl_Ch3_Title);
            this.groupBox1.Controls.Add(this.trackBar_Ch3);
            this.groupBox1.Controls.Add(this.txt_Ch3_Value);
            this.groupBox1.Controls.Add(this.lbl_Ch4_Title);
            this.groupBox1.Controls.Add(this.trackBar_Ch4);
            this.groupBox1.Controls.Add(this.txt_Ch4_Value);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(1220, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(500, 150);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "White Lighting Control";
            // 
            // lbl_Ch1_Title
            // 
            this.lbl_Ch1_Title.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Ch1_Title.BorderColor = System.Drawing.Color.Black;
            this.lbl_Ch1_Title.BorderWidth = 1;
            this.lbl_Ch1_Title.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Ch1_Title.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Ch1_Title.CornerRadius = 7;
            this.lbl_Ch1_Title.DrawFill = true;
            this.lbl_Ch1_Title.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Ch1_Title.ForeColor = System.Drawing.Color.White;
            this.lbl_Ch1_Title.Location = new System.Drawing.Point(20, 40);
            this.lbl_Ch1_Title.Name = "lbl_Ch1_Title";
            this.lbl_Ch1_Title.Size = new System.Drawing.Size(80, 30);
            this.lbl_Ch1_Title.TabIndex = 0;
            this.lbl_Ch1_Title.Text = "WHITE";
            this.lbl_Ch1_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trackBar_Ch1
            // 
            this.trackBar_Ch1.Location = new System.Drawing.Point(120, 40);
            this.trackBar_Ch1.Maximum = 255;
            this.trackBar_Ch1.Name = "trackBar_Ch1";
            this.trackBar_Ch1.Size = new System.Drawing.Size(280, 45);
            this.trackBar_Ch1.TabIndex = 1;
            this.trackBar_Ch1.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // txt_Ch1_Value
            // 
            this.txt_Ch1_Value.BackColor = System.Drawing.Color.White;
            this.txt_Ch1_Value.ExMax = 9999D;
            this.txt_Ch1_Value.ExMin = 0D;
            this.txt_Ch1_Value.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Ch1_Value.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_Ch1_Value.ExWaterMark = null;
            this.txt_Ch1_Value.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_Ch1_Value.IsPadEditing = false;
            this.txt_Ch1_Value.IsWaterMarkSuppressed = false;
            this.txt_Ch1_Value.Location = new System.Drawing.Point(420, 45);
            this.txt_Ch1_Value.Name = "txt_Ch1_Value";
            this.txt_Ch1_Value.Size = new System.Drawing.Size(60, 26);
            this.txt_Ch1_Value.TabIndex = 2;
            this.txt_Ch1_Value.Text = "0";
            this.txt_Ch1_Value.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Ch2_Title
            // 
            this.lbl_Ch2_Title.BackColor = System.Drawing.Color.Green;
            this.lbl_Ch2_Title.BorderColor = System.Drawing.Color.Black;
            this.lbl_Ch2_Title.BorderWidth = 1;
            this.lbl_Ch2_Title.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Ch2_Title.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Ch2_Title.CornerRadius = 7;
            this.lbl_Ch2_Title.DrawFill = true;
            this.lbl_Ch2_Title.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Ch2_Title.ForeColor = System.Drawing.Color.White;
            this.lbl_Ch2_Title.Location = new System.Drawing.Point(20, 120);
            this.lbl_Ch2_Title.Name = "lbl_Ch2_Title";
            this.lbl_Ch2_Title.Size = new System.Drawing.Size(80, 30);
            this.lbl_Ch2_Title.TabIndex = 3;
            this.lbl_Ch2_Title.Text = "CH2 - GRN";
            this.lbl_Ch2_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trackBar_Ch2
            // 
            this.trackBar_Ch2.Location = new System.Drawing.Point(120, 120);
            this.trackBar_Ch2.Maximum = 255;
            this.trackBar_Ch2.Name = "trackBar_Ch2";
            this.trackBar_Ch2.Size = new System.Drawing.Size(280, 45);
            this.trackBar_Ch2.TabIndex = 4;
            this.trackBar_Ch2.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // txt_Ch2_Value
            // 
            this.txt_Ch2_Value.BackColor = System.Drawing.Color.White;
            this.txt_Ch2_Value.ExMax = 9999D;
            this.txt_Ch2_Value.ExMin = 0D;
            this.txt_Ch2_Value.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Ch2_Value.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_Ch2_Value.ExWaterMark = null;
            this.txt_Ch2_Value.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_Ch2_Value.IsPadEditing = false;
            this.txt_Ch2_Value.IsWaterMarkSuppressed = false;
            this.txt_Ch2_Value.Location = new System.Drawing.Point(420, 125);
            this.txt_Ch2_Value.Name = "txt_Ch2_Value";
            this.txt_Ch2_Value.Size = new System.Drawing.Size(60, 26);
            this.txt_Ch2_Value.TabIndex = 5;
            this.txt_Ch2_Value.Text = "0";
            this.txt_Ch2_Value.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Ch3_Title
            // 
            this.lbl_Ch3_Title.BackColor = System.Drawing.Color.Blue;
            this.lbl_Ch3_Title.BorderColor = System.Drawing.Color.Black;
            this.lbl_Ch3_Title.BorderWidth = 1;
            this.lbl_Ch3_Title.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Ch3_Title.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Ch3_Title.CornerRadius = 7;
            this.lbl_Ch3_Title.DrawFill = true;
            this.lbl_Ch3_Title.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Ch3_Title.ForeColor = System.Drawing.Color.White;
            this.lbl_Ch3_Title.Location = new System.Drawing.Point(20, 200);
            this.lbl_Ch3_Title.Name = "lbl_Ch3_Title";
            this.lbl_Ch3_Title.Size = new System.Drawing.Size(80, 30);
            this.lbl_Ch3_Title.TabIndex = 6;
            this.lbl_Ch3_Title.Text = "CH3 - BLUE";
            this.lbl_Ch3_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trackBar_Ch3
            // 
            this.trackBar_Ch3.Location = new System.Drawing.Point(120, 200);
            this.trackBar_Ch3.Maximum = 255;
            this.trackBar_Ch3.Name = "trackBar_Ch3";
            this.trackBar_Ch3.Size = new System.Drawing.Size(280, 45);
            this.trackBar_Ch3.TabIndex = 7;
            this.trackBar_Ch3.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // txt_Ch3_Value
            // 
            this.txt_Ch3_Value.BackColor = System.Drawing.Color.White;
            this.txt_Ch3_Value.ExMax = 9999D;
            this.txt_Ch3_Value.ExMin = 0D;
            this.txt_Ch3_Value.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Ch3_Value.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_Ch3_Value.ExWaterMark = null;
            this.txt_Ch3_Value.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_Ch3_Value.IsPadEditing = false;
            this.txt_Ch3_Value.IsWaterMarkSuppressed = false;
            this.txt_Ch3_Value.Location = new System.Drawing.Point(420, 205);
            this.txt_Ch3_Value.Name = "txt_Ch3_Value";
            this.txt_Ch3_Value.Size = new System.Drawing.Size(60, 26);
            this.txt_Ch3_Value.TabIndex = 8;
            this.txt_Ch3_Value.Text = "0";
            this.txt_Ch3_Value.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Ch4_Title
            // 
            this.lbl_Ch4_Title.BackColor = System.Drawing.Color.White;
            this.lbl_Ch4_Title.BorderColor = System.Drawing.Color.Black;
            this.lbl_Ch4_Title.BorderWidth = 1;
            this.lbl_Ch4_Title.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Ch4_Title.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Ch4_Title.CornerRadius = 7;
            this.lbl_Ch4_Title.DrawFill = true;
            this.lbl_Ch4_Title.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Ch4_Title.ForeColor = System.Drawing.Color.Black;
            this.lbl_Ch4_Title.Location = new System.Drawing.Point(20, 280);
            this.lbl_Ch4_Title.Name = "lbl_Ch4_Title";
            this.lbl_Ch4_Title.Size = new System.Drawing.Size(80, 30);
            this.lbl_Ch4_Title.TabIndex = 9;
            this.lbl_Ch4_Title.Text = "CH4 - WHT";
            this.lbl_Ch4_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trackBar_Ch4
            // 
            this.trackBar_Ch4.Location = new System.Drawing.Point(120, 280);
            this.trackBar_Ch4.Maximum = 255;
            this.trackBar_Ch4.Name = "trackBar_Ch4";
            this.trackBar_Ch4.Size = new System.Drawing.Size(280, 45);
            this.trackBar_Ch4.TabIndex = 10;
            this.trackBar_Ch4.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // txt_Ch4_Value
            // 
            this.txt_Ch4_Value.BackColor = System.Drawing.Color.White;
            this.txt_Ch4_Value.ExMax = 9999D;
            this.txt_Ch4_Value.ExMin = 0D;
            this.txt_Ch4_Value.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Ch4_Value.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_Ch4_Value.ExWaterMark = null;
            this.txt_Ch4_Value.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_Ch4_Value.IsPadEditing = false;
            this.txt_Ch4_Value.IsWaterMarkSuppressed = false;
            this.txt_Ch4_Value.Location = new System.Drawing.Point(420, 285);
            this.txt_Ch4_Value.Name = "txt_Ch4_Value";
            this.txt_Ch4_Value.Size = new System.Drawing.Size(60, 26);
            this.txt_Ch4_Value.TabIndex = 11;
            this.txt_Ch4_Value.Text = "0";
            this.txt_Ch4_Value.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_AllOn);
            this.groupBox2.Controls.Add(this.btn_AllOff);
            this.groupBox2.Controls.Add(this.btn_SavePattern);
            this.groupBox2.Controls.Add(this.btn_LoadPattern);
            this.groupBox2.Controls.Add(this.comboBox_Pattern);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(1220, 170);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(500, 200);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Pattern Control";
            // 
            // btn_AllOn
            // 
            this.btn_AllOn.BackColor = System.Drawing.Color.LightGreen;
            this.btn_AllOn.BorderColor = System.Drawing.Color.Black;
            this.btn_AllOn.BorderWidth = 1;
            this.btn_AllOn.CornerMode = SwComponent.CornerMode.Round;
            this.btn_AllOn.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_AllOn.CornerRadius = 5;
            this.btn_AllOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AllOn.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btn_AllOn.Location = new System.Drawing.Point(20, 40);
            this.btn_AllOn.Name = "btn_AllOn";
            this.btn_AllOn.PressColor = System.Drawing.Color.DarkGray;
            this.btn_AllOn.Size = new System.Drawing.Size(100, 40);
            this.btn_AllOn.TabIndex = 0;
            this.btn_AllOn.Text = "Light On";
            this.btn_AllOn.UseVisualStyleBackColor = false;
            // 
            // btn_AllOff
            // 
            this.btn_AllOff.BackColor = System.Drawing.Color.LightCoral;
            this.btn_AllOff.BorderColor = System.Drawing.Color.Black;
            this.btn_AllOff.BorderWidth = 1;
            this.btn_AllOff.CornerMode = SwComponent.CornerMode.Round;
            this.btn_AllOff.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_AllOff.CornerRadius = 5;
            this.btn_AllOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AllOff.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btn_AllOff.Location = new System.Drawing.Point(140, 40);
            this.btn_AllOff.Name = "btn_AllOff";
            this.btn_AllOff.PressColor = System.Drawing.Color.DarkGray;
            this.btn_AllOff.Size = new System.Drawing.Size(100, 40);
            this.btn_AllOff.TabIndex = 1;
            this.btn_AllOff.Text = "Light Off";
            this.btn_AllOff.UseVisualStyleBackColor = false;
            // 
            // btn_SavePattern
            // 
            this.btn_SavePattern.BackColor = System.Drawing.Color.LightBlue;
            this.btn_SavePattern.BorderColor = System.Drawing.Color.Black;
            this.btn_SavePattern.BorderWidth = 1;
            this.btn_SavePattern.CornerMode = SwComponent.CornerMode.Round;
            this.btn_SavePattern.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_SavePattern.CornerRadius = 5;
            this.btn_SavePattern.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SavePattern.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btn_SavePattern.Location = new System.Drawing.Point(20, 140);
            this.btn_SavePattern.Name = "btn_SavePattern";
            this.btn_SavePattern.PressColor = System.Drawing.Color.DarkGray;
            this.btn_SavePattern.Size = new System.Drawing.Size(120, 40);
            this.btn_SavePattern.TabIndex = 2;
            this.btn_SavePattern.Text = "Save Pattern";
            this.btn_SavePattern.UseVisualStyleBackColor = false;
            // 
            // btn_LoadPattern
            // 
            this.btn_LoadPattern.BackColor = System.Drawing.Color.Orange;
            this.btn_LoadPattern.BorderColor = System.Drawing.Color.Black;
            this.btn_LoadPattern.BorderWidth = 1;
            this.btn_LoadPattern.CornerMode = SwComponent.CornerMode.Round;
            this.btn_LoadPattern.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_LoadPattern.CornerRadius = 5;
            this.btn_LoadPattern.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LoadPattern.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btn_LoadPattern.Location = new System.Drawing.Point(160, 140);
            this.btn_LoadPattern.Name = "btn_LoadPattern";
            this.btn_LoadPattern.PressColor = System.Drawing.Color.DarkGray;
            this.btn_LoadPattern.Size = new System.Drawing.Size(120, 40);
            this.btn_LoadPattern.TabIndex = 3;
            this.btn_LoadPattern.Text = "Load Pattern";
            this.btn_LoadPattern.UseVisualStyleBackColor = false;
            // 
            // comboBox_Pattern
            // 
            this.comboBox_Pattern.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.comboBox_Pattern.FormattingEnabled = true;
            this.comboBox_Pattern.Items.AddRange(new object[] {
            "Full Bright",
            "High Bright",
            "Medium Bright",
            "Low Bright",
            "Very Low",
            "Off"});
            this.comboBox_Pattern.Location = new System.Drawing.Point(20, 90);
            this.comboBox_Pattern.Name = "comboBox_Pattern";
            this.comboBox_Pattern.Size = new System.Drawing.Size(260, 24);
            this.comboBox_Pattern.TabIndex = 4;
            // 
            // VwVision_Lighting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictureBox_Lighting);
            this.Name = "VwVision_Lighting";
            this.Size = new System.Drawing.Size(1730, 860);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Lighting)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_Ch1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_Ch2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_Ch3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_Ch4)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_Lighting;
        private System.Windows.Forms.GroupBox groupBox1;
        private SwComponent.ExLabel lbl_Ch1_Title;
        private System.Windows.Forms.TrackBar trackBar_Ch1;
        private SwComponent.ExTextBox txt_Ch1_Value;
        private SwComponent.ExLabel lbl_Ch2_Title;
        private System.Windows.Forms.TrackBar trackBar_Ch2;
        private SwComponent.ExTextBox txt_Ch2_Value;
        private SwComponent.ExLabel lbl_Ch3_Title;
        private System.Windows.Forms.TrackBar trackBar_Ch3;
        private SwComponent.ExTextBox txt_Ch3_Value;
        private SwComponent.ExLabel lbl_Ch4_Title;
        private System.Windows.Forms.TrackBar trackBar_Ch4;
        private SwComponent.ExTextBox txt_Ch4_Value;
        private System.Windows.Forms.GroupBox groupBox2;
        private SwComponent.ExButton btn_AllOn;
        private SwComponent.ExButton btn_AllOff;
        private SwComponent.ExButton btn_SavePattern;
        private SwComponent.ExButton btn_LoadPattern;
        private System.Windows.Forms.ComboBox comboBox_Pattern;
    }
}