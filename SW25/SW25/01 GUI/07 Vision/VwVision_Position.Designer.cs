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
            this.groupBox_StepConfig = new System.Windows.Forms.GroupBox();
            this.num_StepCount = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.pictureBox_Position = new System.Windows.Forms.PictureBox();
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
            this.lbl_X_Header = new SwComponent.ExLabel();
            this.lbl_Y_Header = new SwComponent.ExLabel();
            this.lbl_StepCount = new SwComponent.ExLabel();
            this.btn_ApplySteps = new SwComponent.ExButton();
            this.groupBox_StepConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_StepCount)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Position)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox_StepConfig
            // 
            this.groupBox_StepConfig.Controls.Add(this.lbl_StepCount);
            this.groupBox_StepConfig.Controls.Add(this.num_StepCount);
            this.groupBox_StepConfig.Controls.Add(this.btn_ApplySteps);
            this.groupBox_StepConfig.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox_StepConfig.Location = new System.Drawing.Point(1048, 10);
            this.groupBox_StepConfig.Name = "groupBox_StepConfig";
            this.groupBox_StepConfig.Size = new System.Drawing.Size(500, 60);
            this.groupBox_StepConfig.TabIndex = 3;
            this.groupBox_StepConfig.TabStop = false;
            this.groupBox_StepConfig.Text = "Step Configuration";
            // 
            // num_StepCount
            // 
            this.num_StepCount.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.num_StepCount.Location = new System.Drawing.Point(130, 25);
            this.num_StepCount.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.num_StepCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.num_StepCount.Name = "num_StepCount";
            this.num_StepCount.Size = new System.Drawing.Size(60, 21);
            this.num_StepCount.TabIndex = 1;
            this.num_StepCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.num_StepCount.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbl_X_Header);
            this.groupBox1.Controls.Add(this.lbl_Y_Header);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(1048, 80);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(500, 540);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Step Position Control";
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
            this.groupBox2.Location = new System.Drawing.Point(1048, 626);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(500, 291);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "ROI Setting";
            // 
            // pictureBox_Position
            // 
            this.pictureBox_Position.BackColor = System.Drawing.Color.Gray;
            this.pictureBox_Position.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_Position.Location = new System.Drawing.Point(10, 10);
            this.pictureBox_Position.Name = "pictureBox_Position";
            this.pictureBox_Position.Size = new System.Drawing.Size(950, 648);
            this.pictureBox_Position.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Position.TabIndex = 0;
            this.pictureBox_Position.TabStop = false;
            // 
            // lbl_ROI_Title
            // 
            this.lbl_ROI_Title.BackColor = System.Drawing.Color.LightYellow;
            this.lbl_ROI_Title.BorderColor = System.Drawing.Color.Black;
            this.lbl_ROI_Title.BorderWidth = 1;
            this.lbl_ROI_Title.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_ROI_Title.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_ROI_Title.CornerRadius = 7;
            this.lbl_ROI_Title.DrawFill = true;
            this.lbl_ROI_Title.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_ROI_Title.ForeColor = System.Drawing.Color.Black;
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
            this.txt_ROI_X.ExMax = 9999D;
            this.txt_ROI_X.ExMin = 0D;
            this.txt_ROI_X.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_ROI_X.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_ROI_X.ExWaterMark = null;
            this.txt_ROI_X.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_ROI_X.IsPadEditing = false;
            this.txt_ROI_X.IsWaterMarkSuppressed = false;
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
            this.txt_ROI_Y.ExMax = 9999D;
            this.txt_ROI_Y.ExMin = 0D;
            this.txt_ROI_Y.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_ROI_Y.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_ROI_Y.ExWaterMark = null;
            this.txt_ROI_Y.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_ROI_Y.IsPadEditing = false;
            this.txt_ROI_Y.IsWaterMarkSuppressed = false;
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
            this.txt_ROI_Width.ExMax = 9999D;
            this.txt_ROI_Width.ExMin = 0D;
            this.txt_ROI_Width.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_ROI_Width.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_ROI_Width.ExWaterMark = null;
            this.txt_ROI_Width.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_ROI_Width.IsPadEditing = false;
            this.txt_ROI_Width.IsWaterMarkSuppressed = false;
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
            this.txt_ROI_Height.ExMax = 9999D;
            this.txt_ROI_Height.ExMin = 0D;
            this.txt_ROI_Height.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_ROI_Height.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_ROI_Height.ExWaterMark = null;
            this.txt_ROI_Height.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txt_ROI_Height.IsPadEditing = false;
            this.txt_ROI_Height.IsWaterMarkSuppressed = false;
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
            this.lbl_ROI_X.BorderColor = System.Drawing.Color.Black;
            this.lbl_ROI_X.BorderWidth = 1;
            this.lbl_ROI_X.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_ROI_X.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_ROI_X.CornerRadius = 7;
            this.lbl_ROI_X.DrawFill = true;
            this.lbl_ROI_X.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_ROI_X.ForeColor = System.Drawing.Color.Black;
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
            this.lbl_ROI_Y.BorderColor = System.Drawing.Color.Black;
            this.lbl_ROI_Y.BorderWidth = 1;
            this.lbl_ROI_Y.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_ROI_Y.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_ROI_Y.CornerRadius = 7;
            this.lbl_ROI_Y.DrawFill = true;
            this.lbl_ROI_Y.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_ROI_Y.ForeColor = System.Drawing.Color.Black;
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
            this.lbl_ROI_Width.BorderColor = System.Drawing.Color.Black;
            this.lbl_ROI_Width.BorderWidth = 1;
            this.lbl_ROI_Width.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_ROI_Width.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_ROI_Width.CornerRadius = 7;
            this.lbl_ROI_Width.DrawFill = true;
            this.lbl_ROI_Width.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_ROI_Width.ForeColor = System.Drawing.Color.Black;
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
            this.lbl_ROI_Height.BorderColor = System.Drawing.Color.Black;
            this.lbl_ROI_Height.BorderWidth = 1;
            this.lbl_ROI_Height.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_ROI_Height.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_ROI_Height.CornerRadius = 7;
            this.lbl_ROI_Height.DrawFill = true;
            this.lbl_ROI_Height.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_ROI_Height.ForeColor = System.Drawing.Color.Black;
            this.lbl_ROI_Height.Location = new System.Drawing.Point(260, 120);
            this.lbl_ROI_Height.Name = "lbl_ROI_Height";
            this.lbl_ROI_Height.Size = new System.Drawing.Size(70, 23);
            this.lbl_ROI_Height.TabIndex = 8;
            this.lbl_ROI_Height.Text = "Height";
            this.lbl_ROI_Height.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_SetROI
            // 
            this.btn_SetROI.BackColor = System.Drawing.Color.White;
            this.btn_SetROI.BorderColor = System.Drawing.Color.Black;
            this.btn_SetROI.BorderWidth = 0;
            this.btn_SetROI.CornerMode = SwComponent.CornerMode.Round;
            this.btn_SetROI.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_SetROI.CornerRadius = 5;
            this.btn_SetROI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SetROI.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_SetROI.ForeColor = System.Drawing.Color.Black;
            this.btn_SetROI.Location = new System.Drawing.Point(200, 180);
            this.btn_SetROI.Name = "btn_SetROI";
            this.btn_SetROI.PressColor = System.Drawing.Color.DarkGray;
            this.btn_SetROI.Size = new System.Drawing.Size(140, 40);
            this.btn_SetROI.TabIndex = 9;
            this.btn_SetROI.Text = "Set ROI";
            this.btn_SetROI.UseVisualStyleBackColor = false;
            // 
            // lbl_X_Header
            // 
            this.lbl_X_Header.BackColor = System.Drawing.Color.DarkGray;
            this.lbl_X_Header.BorderColor = System.Drawing.Color.Black;
            this.lbl_X_Header.BorderWidth = 1;
            this.lbl_X_Header.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_X_Header.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_X_Header.CornerRadius = 7;
            this.lbl_X_Header.DrawFill = true;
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
            this.lbl_Y_Header.BorderColor = System.Drawing.Color.Black;
            this.lbl_Y_Header.BorderWidth = 1;
            this.lbl_Y_Header.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Y_Header.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Y_Header.CornerRadius = 7;
            this.lbl_Y_Header.DrawFill = true;
            this.lbl_Y_Header.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Y_Header.ForeColor = System.Drawing.Color.White;
            this.lbl_Y_Header.Location = new System.Drawing.Point(190, 25);
            this.lbl_Y_Header.Name = "lbl_Y_Header";
            this.lbl_Y_Header.Size = new System.Drawing.Size(80, 30);
            this.lbl_Y_Header.TabIndex = 1;
            this.lbl_Y_Header.Text = "Y (mm)";
            this.lbl_Y_Header.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_StepCount
            // 
            this.lbl_StepCount.BackColor = System.Drawing.Color.LightGray;
            this.lbl_StepCount.BorderColor = System.Drawing.Color.Black;
            this.lbl_StepCount.BorderWidth = 1;
            this.lbl_StepCount.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_StepCount.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_StepCount.CornerRadius = 7;
            this.lbl_StepCount.DrawFill = true;
            this.lbl_StepCount.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_StepCount.ForeColor = System.Drawing.Color.Black;
            this.lbl_StepCount.Location = new System.Drawing.Point(20, 25);
            this.lbl_StepCount.Name = "lbl_StepCount";
            this.lbl_StepCount.Size = new System.Drawing.Size(100, 23);
            this.lbl_StepCount.TabIndex = 0;
            this.lbl_StepCount.Text = "Step Count:";
            this.lbl_StepCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_ApplySteps
            // 
            this.btn_ApplySteps.BackColor = System.Drawing.Color.White;
            this.btn_ApplySteps.BorderColor = System.Drawing.Color.Black;
            this.btn_ApplySteps.BorderWidth = 0;
            this.btn_ApplySteps.CornerMode = SwComponent.CornerMode.Round;
            this.btn_ApplySteps.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_ApplySteps.CornerRadius = 5;
            this.btn_ApplySteps.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ApplySteps.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold);
            this.btn_ApplySteps.ForeColor = System.Drawing.Color.Black;
            this.btn_ApplySteps.Location = new System.Drawing.Point(200, 22);
            this.btn_ApplySteps.Name = "btn_ApplySteps";
            this.btn_ApplySteps.PressColor = System.Drawing.Color.DarkGray;
            this.btn_ApplySteps.Size = new System.Drawing.Size(80, 28);
            this.btn_ApplySteps.TabIndex = 2;
            this.btn_ApplySteps.Text = "APPLY";
            this.btn_ApplySteps.UseVisualStyleBackColor = false;
            // 
            // VwVision_Position
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox_StepConfig);
            this.Controls.Add(this.pictureBox_Position);
            this.Name = "VwVision_Position";
            this.Size = new System.Drawing.Size(1570, 920);
            this.groupBox_StepConfig.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.num_StepCount)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Position)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private SwComponent.ExLabel lbl_X_Header;
        private SwComponent.ExLabel lbl_Y_Header;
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
        private System.Windows.Forms.GroupBox groupBox_StepConfig;
        private SwComponent.ExLabel lbl_StepCount;
        private System.Windows.Forms.NumericUpDown num_StepCount;
        private SwComponent.ExButton btn_ApplySteps;
        private System.Windows.Forms.PictureBox pictureBox_Position;
    }
}