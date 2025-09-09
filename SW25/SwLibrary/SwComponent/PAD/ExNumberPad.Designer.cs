
namespace SwComponent
{
    partial class ExNumberPad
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
            this.btn_1 = new System.Windows.Forms.Button();
            this.btn_2 = new System.Windows.Forms.Button();
            this.btn_3 = new System.Windows.Forms.Button();
            this.btn_backspace = new System.Windows.Forms.Button();
            this.btn_4 = new System.Windows.Forms.Button();
            this.btn_5 = new System.Windows.Forms.Button();
            this.btn_6 = new System.Windows.Forms.Button();
            this.btn_minus = new System.Windows.Forms.Button();
            this.btn_7 = new System.Windows.Forms.Button();
            this.btn_8 = new System.Windows.Forms.Button();
            this.btn_9 = new System.Windows.Forms.Button();
            this.btn_dot = new System.Windows.Forms.Button();
            this.btn_0 = new System.Windows.Forms.Button();
            this.btn_OK = new System.Windows.Forms.Button();
            this.btn_Clear = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_Error = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_Min = new System.Windows.Forms.Label();
            this.lbl_Max = new System.Windows.Forms.Label();
            this.txt_Score = new SwComponent.ExTextBox();
            this.SuspendLayout();
            // 
            // btn_1
            // 
            this.btn_1.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_1.Location = new System.Drawing.Point(7, 60);
            this.btn_1.Name = "btn_1";
            this.btn_1.Size = new System.Drawing.Size(80, 80);
            this.btn_1.TabIndex = 328;
            this.btn_1.Text = "1";
            this.btn_1.UseVisualStyleBackColor = true;
            this.btn_1.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_2
            // 
            this.btn_2.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_2.Location = new System.Drawing.Point(93, 60);
            this.btn_2.Name = "btn_2";
            this.btn_2.Size = new System.Drawing.Size(80, 80);
            this.btn_2.TabIndex = 329;
            this.btn_2.Text = "2";
            this.btn_2.UseVisualStyleBackColor = true;
            this.btn_2.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_3
            // 
            this.btn_3.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_3.Location = new System.Drawing.Point(179, 60);
            this.btn_3.Name = "btn_3";
            this.btn_3.Size = new System.Drawing.Size(80, 80);
            this.btn_3.TabIndex = 330;
            this.btn_3.Text = "3";
            this.btn_3.UseVisualStyleBackColor = true;
            this.btn_3.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_backspace
            // 
            this.btn_backspace.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_backspace.Location = new System.Drawing.Point(265, 60);
            this.btn_backspace.Name = "btn_backspace";
            this.btn_backspace.Size = new System.Drawing.Size(80, 80);
            this.btn_backspace.TabIndex = 331;
            this.btn_backspace.Text = "<";
            this.btn_backspace.UseVisualStyleBackColor = true;
            this.btn_backspace.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_4
            // 
            this.btn_4.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_4.Location = new System.Drawing.Point(7, 146);
            this.btn_4.Name = "btn_4";
            this.btn_4.Size = new System.Drawing.Size(80, 80);
            this.btn_4.TabIndex = 332;
            this.btn_4.Text = "4";
            this.btn_4.UseVisualStyleBackColor = true;
            this.btn_4.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_5
            // 
            this.btn_5.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_5.Location = new System.Drawing.Point(93, 146);
            this.btn_5.Name = "btn_5";
            this.btn_5.Size = new System.Drawing.Size(80, 80);
            this.btn_5.TabIndex = 333;
            this.btn_5.Text = "5";
            this.btn_5.UseVisualStyleBackColor = true;
            this.btn_5.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_6
            // 
            this.btn_6.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_6.Location = new System.Drawing.Point(179, 146);
            this.btn_6.Name = "btn_6";
            this.btn_6.Size = new System.Drawing.Size(80, 80);
            this.btn_6.TabIndex = 334;
            this.btn_6.Text = "6";
            this.btn_6.UseVisualStyleBackColor = true;
            this.btn_6.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_minus
            // 
            this.btn_minus.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_minus.Location = new System.Drawing.Point(265, 146);
            this.btn_minus.Name = "btn_minus";
            this.btn_minus.Size = new System.Drawing.Size(80, 80);
            this.btn_minus.TabIndex = 335;
            this.btn_minus.Text = "-";
            this.btn_minus.UseVisualStyleBackColor = true;
            this.btn_minus.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_7
            // 
            this.btn_7.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_7.Location = new System.Drawing.Point(7, 232);
            this.btn_7.Name = "btn_7";
            this.btn_7.Size = new System.Drawing.Size(80, 80);
            this.btn_7.TabIndex = 336;
            this.btn_7.Text = "7";
            this.btn_7.UseVisualStyleBackColor = true;
            this.btn_7.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_8
            // 
            this.btn_8.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_8.Location = new System.Drawing.Point(93, 232);
            this.btn_8.Name = "btn_8";
            this.btn_8.Size = new System.Drawing.Size(80, 80);
            this.btn_8.TabIndex = 337;
            this.btn_8.Text = "8";
            this.btn_8.UseVisualStyleBackColor = true;
            this.btn_8.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_9
            // 
            this.btn_9.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_9.Location = new System.Drawing.Point(179, 232);
            this.btn_9.Name = "btn_9";
            this.btn_9.Size = new System.Drawing.Size(80, 80);
            this.btn_9.TabIndex = 338;
            this.btn_9.Text = "9";
            this.btn_9.UseVisualStyleBackColor = true;
            this.btn_9.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_dot
            // 
            this.btn_dot.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_dot.Location = new System.Drawing.Point(179, 318);
            this.btn_dot.Name = "btn_dot";
            this.btn_dot.Size = new System.Drawing.Size(80, 80);
            this.btn_dot.TabIndex = 339;
            this.btn_dot.Text = ".";
            this.btn_dot.UseVisualStyleBackColor = true;
            this.btn_dot.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_0
            // 
            this.btn_0.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_0.Location = new System.Drawing.Point(93, 318);
            this.btn_0.Name = "btn_0";
            this.btn_0.Size = new System.Drawing.Size(80, 80);
            this.btn_0.TabIndex = 340;
            this.btn_0.Text = "0";
            this.btn_0.UseVisualStyleBackColor = true;
            this.btn_0.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // btn_OK
            // 
            this.btn_OK.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_OK.Location = new System.Drawing.Point(265, 318);
            this.btn_OK.Name = "btn_OK";
            this.btn_OK.Size = new System.Drawing.Size(80, 80);
            this.btn_OK.TabIndex = 341;
            this.btn_OK.Text = "OK";
            this.btn_OK.UseVisualStyleBackColor = true;
            this.btn_OK.Click += new System.EventHandler(this.button10_Click);
            // 
            // btn_Clear
            // 
            this.btn_Clear.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Clear.Location = new System.Drawing.Point(7, 318);
            this.btn_Clear.Margin = new System.Windows.Forms.Padding(10, 3, 3, 10);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(80, 80);
            this.btn_Clear.TabIndex = 342;
            this.btn_Clear.Text = "C";
            this.btn_Clear.UseVisualStyleBackColor = true;
            this.btn_Clear.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label1.Location = new System.Drawing.Point(265, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 17);
            this.label1.TabIndex = 344;
            this.label1.Text = "MAX";
            // 
            // lbl_Error
            // 
            this.lbl_Error.AutoSize = true;
            this.lbl_Error.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Error.ForeColor = System.Drawing.Color.Red;
            this.lbl_Error.Location = new System.Drawing.Point(7, 403);
            this.lbl_Error.Name = "lbl_Error";
            this.lbl_Error.Size = new System.Drawing.Size(45, 17);
            this.lbl_Error.TabIndex = 345;
            this.lbl_Error.Text = "Error";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label5.Location = new System.Drawing.Point(265, 36);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 17);
            this.label5.TabIndex = 346;
            this.label5.Text = "MIN";
            // 
            // lbl_Min
            // 
            this.lbl_Min.AutoSize = true;
            this.lbl_Min.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Min.Location = new System.Drawing.Point(309, 36);
            this.lbl_Min.Name = "lbl_Min";
            this.lbl_Min.Size = new System.Drawing.Size(44, 17);
            this.lbl_Min.TabIndex = 347;
            this.lbl_Min.Text = "0000";
            // 
            // lbl_Max
            // 
            this.lbl_Max.AutoSize = true;
            this.lbl_Max.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Max.Location = new System.Drawing.Point(309, 14);
            this.lbl_Max.Name = "lbl_Max";
            this.lbl_Max.Size = new System.Drawing.Size(44, 17);
            this.lbl_Max.TabIndex = 348;
            this.lbl_Max.Text = "0000";
            // 
            // txt_Score
            // 
            this.txt_Score.ExMax = 9999D;
            this.txt_Score.ExMin = -9999D;
            this.txt_Score.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Score.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_Score.ExWaterMark = null;
            this.txt_Score.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.txt_Score.ForeColor = System.Drawing.SystemColors.Desktop;
            this.txt_Score.IsPadEditing = false;
            this.txt_Score.IsWaterMarkSuppressed = false;
            this.txt_Score.Location = new System.Drawing.Point(10, 15);
            this.txt_Score.Name = "txt_Score";
            this.txt_Score.Size = new System.Drawing.Size(249, 38);
            this.txt_Score.TabIndex = 343;
            this.txt_Score.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // ExNumberPad
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.Controls.Add(this.lbl_Max);
            this.Controls.Add(this.lbl_Min);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lbl_Error);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_Score);
            this.Controls.Add(this.btn_Clear);
            this.Controls.Add(this.btn_OK);
            this.Controls.Add(this.btn_0);
            this.Controls.Add(this.btn_1);
            this.Controls.Add(this.btn_dot);
            this.Controls.Add(this.btn_9);
            this.Controls.Add(this.btn_8);
            this.Controls.Add(this.btn_7);
            this.Controls.Add(this.btn_minus);
            this.Controls.Add(this.btn_6);
            this.Controls.Add(this.btn_5);
            this.Controls.Add(this.btn_4);
            this.Controls.Add(this.btn_backspace);
            this.Controls.Add(this.btn_3);
            this.Controls.Add(this.btn_2);
            this.Name = "ExNumberPad";
            this.Size = new System.Drawing.Size(360, 430);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btn_1;
        private System.Windows.Forms.Button btn_2;
        private System.Windows.Forms.Button btn_3;
        private System.Windows.Forms.Button btn_backspace;
        private System.Windows.Forms.Button btn_4;
        private System.Windows.Forms.Button btn_5;
        private System.Windows.Forms.Button btn_6;
        private System.Windows.Forms.Button btn_minus;
        private System.Windows.Forms.Button btn_7;
        private System.Windows.Forms.Button btn_8;
        private System.Windows.Forms.Button btn_9;
        private System.Windows.Forms.Button btn_dot;
        private System.Windows.Forms.Button btn_0;
        private System.Windows.Forms.Button btn_OK;
        private System.Windows.Forms.Button btn_Clear;
        private ExTextBox txt_Score;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_Error;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbl_Min;
        private System.Windows.Forms.Label lbl_Max;
    }
}
