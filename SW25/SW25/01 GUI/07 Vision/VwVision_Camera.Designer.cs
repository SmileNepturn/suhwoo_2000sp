namespace SW25.GUI
{
    partial class VwVision_Camera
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
            this.pictureBox_Camera = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_LiveStart = new SwComponent.ExButton();
            this.btn_LiveStop = new SwComponent.ExButton();
            this.btn_Capture = new SwComponent.ExButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lbl_Status = new SwComponent.ExLabel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Camera)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            //
            // pictureBox_Camera
            //
            this.pictureBox_Camera.BackColor = System.Drawing.Color.Black;
            this.pictureBox_Camera.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_Camera.Location = new System.Drawing.Point(10, 10);
            this.pictureBox_Camera.Name = "pictureBox_Camera";
            this.pictureBox_Camera.Size = new System.Drawing.Size(1200, 840);
            this.pictureBox_Camera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Camera.TabIndex = 0;
            this.pictureBox_Camera.TabStop = false;
            //
            // groupBox1
            //
            this.groupBox1.Controls.Add(this.btn_LiveStart);
            this.groupBox1.Controls.Add(this.btn_LiveStop);
            this.groupBox1.Controls.Add(this.btn_Capture);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(1220, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(500, 200);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Camera Control";
            //
            // btn_LiveStart
            //
            this.btn_LiveStart.BackColor = System.Drawing.Color.LightGreen;
            this.btn_LiveStart.BorderColor = System.Drawing.Color.Black;
            this.btn_LiveStart.BorderWidth = 1;
            this.btn_LiveStart.CornerMode = SwComponent.CornerMode.Round;
            this.btn_LiveStart.CornerRadius = 5;
            this.btn_LiveStart.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btn_LiveStart.Location = new System.Drawing.Point(20, 30);
            this.btn_LiveStart.Name = "btn_LiveStart";
            this.btn_LiveStart.Size = new System.Drawing.Size(140, 40);
            this.btn_LiveStart.TabIndex = 0;
            this.btn_LiveStart.Text = "Live Start";
            this.btn_LiveStart.UseVisualStyleBackColor = false;
            //
            // btn_LiveStop
            //
            this.btn_LiveStop.BackColor = System.Drawing.Color.LightCoral;
            this.btn_LiveStop.BorderColor = System.Drawing.Color.Black;
            this.btn_LiveStop.BorderWidth = 1;
            this.btn_LiveStop.CornerMode = SwComponent.CornerMode.Round;
            this.btn_LiveStop.CornerRadius = 5;
            this.btn_LiveStop.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btn_LiveStop.Location = new System.Drawing.Point(180, 30);
            this.btn_LiveStop.Name = "btn_LiveStop";
            this.btn_LiveStop.Size = new System.Drawing.Size(140, 40);
            this.btn_LiveStop.TabIndex = 1;
            this.btn_LiveStop.Text = "Live Stop";
            this.btn_LiveStop.UseVisualStyleBackColor = false;
            //
            // btn_Capture
            //
            this.btn_Capture.BackColor = System.Drawing.Color.LightBlue;
            this.btn_Capture.BorderColor = System.Drawing.Color.Black;
            this.btn_Capture.BorderWidth = 1;
            this.btn_Capture.CornerMode = SwComponent.CornerMode.Round;
            this.btn_Capture.CornerRadius = 5;
            this.btn_Capture.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Capture.Location = new System.Drawing.Point(20, 90);
            this.btn_Capture.Name = "btn_Capture";
            this.btn_Capture.Size = new System.Drawing.Size(140, 40);
            this.btn_Capture.TabIndex = 2;
            this.btn_Capture.Text = "Capture";
            this.btn_Capture.UseVisualStyleBackColor = false;
            //
            // groupBox2
            //
            this.groupBox2.Controls.Add(this.lbl_Status);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(1220, 220);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(500, 100);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Status";
            //
            // lbl_Status
            //
            this.lbl_Status.BackColor = System.Drawing.Color.White;
            this.lbl_Status.BorderColor = System.Drawing.Color.Black;
            this.lbl_Status.BorderWidth = 1;
            this.lbl_Status.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Status.CornerRadius = 5;
            this.lbl_Status.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Status.Location = new System.Drawing.Point(20, 30);
            this.lbl_Status.Name = "lbl_Status";
            this.lbl_Status.Size = new System.Drawing.Size(460, 40);
            this.lbl_Status.TabIndex = 0;
            this.lbl_Status.Text = "Camera Disconnected";
            this.lbl_Status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // VwVision_Camera
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictureBox_Camera);
            this.Name = "VwVision_Camera";
            this.Size = new System.Drawing.Size(1730, 860);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Camera)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_Camera;
        private System.Windows.Forms.GroupBox groupBox1;
        private SwComponent.ExButton btn_LiveStart;
        private SwComponent.ExButton btn_LiveStop;
        private SwComponent.ExButton btn_Capture;
        private System.Windows.Forms.GroupBox groupBox2;
        private SwComponent.ExLabel lbl_Status;
    }
}