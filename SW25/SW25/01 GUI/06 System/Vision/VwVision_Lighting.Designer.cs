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
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbl_Ch1_Title = new SwComponent.ExLabel();
            this.trackBar_Ch1 = new System.Windows.Forms.TrackBar();
            this.txt_Ch1_Value = new SwComponent.ExTextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_AllOn = new SwComponent.ExButton();
            this.btn_AllOff = new SwComponent.ExButton();
            this.btn_SavePattern = new SwComponent.ExButton();
            this.btn_LoadPattern = new SwComponent.ExButton();
            this.comboBox_Pattern = new System.Windows.Forms.ComboBox();
            this.pictureBox_Lighting = new System.Windows.Forms.PictureBox();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.serialPort2 = new System.IO.Ports.SerialPort(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_Ch1)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Lighting)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.lbl_Ch1_Title);
            this.groupBox1.Controls.Add(this.trackBar_Ch1);
            this.groupBox1.Controls.Add(this.txt_Ch1_Value);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(910, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(500, 122);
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
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox2.Controls.Add(this.btn_AllOn);
            this.groupBox2.Controls.Add(this.btn_AllOff);
            this.groupBox2.Controls.Add(this.btn_SavePattern);
            this.groupBox2.Controls.Add(this.btn_LoadPattern);
            this.groupBox2.Controls.Add(this.comboBox_Pattern);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(910, 155);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(500, 200);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Pattern Control";
            // 
            // btn_AllOn
            // 
            this.btn_AllOn.BackColor = System.Drawing.Color.White;
            this.btn_AllOn.BorderColor = System.Drawing.Color.Black;
            this.btn_AllOn.BorderWidth = 0;
            this.btn_AllOn.CornerMode = SwComponent.CornerMode.Round;
            this.btn_AllOn.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_AllOn.CornerRadius = 5;
            this.btn_AllOn.FlatAppearance.BorderSize = 0;
            this.btn_AllOn.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btn_AllOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AllOn.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_AllOn.ForeColor = System.Drawing.Color.Black;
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
            this.btn_AllOff.BackColor = System.Drawing.Color.White;
            this.btn_AllOff.BorderColor = System.Drawing.Color.Black;
            this.btn_AllOff.BorderWidth = 0;
            this.btn_AllOff.CornerMode = SwComponent.CornerMode.Round;
            this.btn_AllOff.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_AllOff.CornerRadius = 5;
            this.btn_AllOff.FlatAppearance.BorderSize = 0;
            this.btn_AllOff.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btn_AllOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AllOff.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_AllOff.ForeColor = System.Drawing.Color.Black;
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
            this.btn_SavePattern.BackColor = System.Drawing.Color.White;
            this.btn_SavePattern.BorderColor = System.Drawing.Color.Black;
            this.btn_SavePattern.BorderWidth = 0;
            this.btn_SavePattern.CornerMode = SwComponent.CornerMode.Round;
            this.btn_SavePattern.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_SavePattern.CornerRadius = 5;
            this.btn_SavePattern.FlatAppearance.BorderSize = 0;
            this.btn_SavePattern.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btn_SavePattern.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SavePattern.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_SavePattern.ForeColor = System.Drawing.Color.Black;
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
            this.btn_LoadPattern.BackColor = System.Drawing.Color.White;
            this.btn_LoadPattern.BorderColor = System.Drawing.Color.Black;
            this.btn_LoadPattern.BorderWidth = 0;
            this.btn_LoadPattern.CornerMode = SwComponent.CornerMode.Round;
            this.btn_LoadPattern.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_LoadPattern.CornerRadius = 5;
            this.btn_LoadPattern.FlatAppearance.BorderSize = 0;
            this.btn_LoadPattern.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btn_LoadPattern.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LoadPattern.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_LoadPattern.ForeColor = System.Drawing.Color.Black;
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
            // pictureBox_Lighting
            // 
            this.pictureBox_Lighting.BackColor = System.Drawing.Color.White;
            this.pictureBox_Lighting.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_Lighting.Location = new System.Drawing.Point(10, 10);
            this.pictureBox_Lighting.Name = "pictureBox_Lighting";
            this.pictureBox_Lighting.Size = new System.Drawing.Size(890, 840);
            this.pictureBox_Lighting.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Lighting.TabIndex = 0;
            this.pictureBox_Lighting.TabStop = false;
            // 
            // VwVision_Lighting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictureBox_Lighting);
            this.Name = "VwVision_Lighting";
            this.Size = new System.Drawing.Size(1410, 880);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_Ch1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Lighting)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_Lighting;
        private System.Windows.Forms.GroupBox groupBox1;
        private SwComponent.ExLabel lbl_Ch1_Title;
        private System.Windows.Forms.TrackBar trackBar_Ch1;
        private SwComponent.ExTextBox txt_Ch1_Value;
        private System.Windows.Forms.GroupBox groupBox2;
        private SwComponent.ExButton btn_AllOn;
        private SwComponent.ExButton btn_AllOff;
        private SwComponent.ExButton btn_SavePattern;
        private SwComponent.ExButton btn_LoadPattern;
        private System.Windows.Forms.ComboBox comboBox_Pattern;
        private System.IO.Ports.SerialPort serialPort1;
        private System.IO.Ports.SerialPort serialPort2;
    }
}