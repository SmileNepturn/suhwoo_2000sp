
namespace SW25.GUI
{
    partial class VwOption_General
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
            this.pnl_Base = new System.Windows.Forms.FlowLayoutPanel();
            this.pnl_AutoLevel = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_AutoLevel = new SwComponent.ExTextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_DelLog = new SwComponent.ExTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.pnl_Base.SuspendLayout();
            this.pnl_AutoLevel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Base.Controls.Add(this.pnl_AutoLevel);
            this.pnl_Base.Controls.Add(this.panel1);
            this.pnl_Base.Controls.Add(this.panel2);
            this.pnl_Base.Location = new System.Drawing.Point(10, 10);
            this.pnl_Base.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(830, 910);
            this.pnl_Base.TabIndex = 0;
            // 
            // pnl_AutoLevel
            // 
            this.pnl_AutoLevel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_AutoLevel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_AutoLevel.Controls.Add(this.label5);
            this.pnl_AutoLevel.Controls.Add(this.label8);
            this.pnl_AutoLevel.Controls.Add(this.label1);
            this.pnl_AutoLevel.Controls.Add(this.txt_AutoLevel);
            this.pnl_AutoLevel.Controls.Add(this.label12);
            this.pnl_AutoLevel.Location = new System.Drawing.Point(0, 0);
            this.pnl_AutoLevel.Margin = new System.Windows.Forms.Padding(0);
            this.pnl_AutoLevel.Name = "pnl_AutoLevel";
            this.pnl_AutoLevel.Size = new System.Drawing.Size(820, 120);
            this.pnl_AutoLevel.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(600, 50);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label5.Size = new System.Drawing.Size(150, 20);
            this.label5.TabIndex = 314;
            this.label5.Text = "max:10";
            this.label5.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(750, 80);
            this.label8.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 30);
            this.label8.TabIndex = 313;
            this.label8.Text = "min";
            this.label8.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(10, 40);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(570, 70);
            this.label1.TabIndex = 312;
            this.label1.Text = "Time after which the permission level automatically reverts to OPERATOR. \r\nSet to" +
    " 0 to disable.";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txt_AutoLevel
            // 
            this.txt_AutoLevel.ExMax = 10D;
            this.txt_AutoLevel.ExMin = 0D;
            this.txt_AutoLevel.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_AutoLevel.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_AutoLevel.ExWaterMark = "0";
            this.txt_AutoLevel.Font = new System.Drawing.Font("Arial", 21F);
            this.txt_AutoLevel.ForeColor = System.Drawing.Color.Black;
            this.txt_AutoLevel.IsPadEditing = false;
            this.txt_AutoLevel.IsWaterMarkSuppressed = false;
            this.txt_AutoLevel.Location = new System.Drawing.Point(600, 70);
            this.txt_AutoLevel.Name = "txt_AutoLevel";
            this.txt_AutoLevel.Size = new System.Drawing.Size(150, 40);
            this.txt_AutoLevel.TabIndex = 311;
            this.txt_AutoLevel.Text = "0";
            this.txt_AutoLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label12.Location = new System.Drawing.Point(10, 10);
            this.label12.Name = "label12";
            this.label12.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label12.Size = new System.Drawing.Size(450, 30);
            this.label12.TabIndex = 310;
            this.label12.Text = "Auto Level Change";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txt_DelLog);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(0, 130);
            this.panel1.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(820, 120);
            this.panel1.TabIndex = 314;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(600, 50);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label6.Size = new System.Drawing.Size(150, 20);
            this.label6.TabIndex = 315;
            this.label6.Text = "max:60";
            this.label6.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(750, 80);
            this.label2.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 30);
            this.label2.TabIndex = 313;
            this.label2.Text = "day";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(10, 40);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(570, 70);
            this.label3.TabIndex = 312;
            this.label3.Text = "Delete logs older than the specified number of days. \r\nSet to 0 to disable.";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txt_DelLog
            // 
            this.txt_DelLog.ExMax = 60D;
            this.txt_DelLog.ExMin = 0D;
            this.txt_DelLog.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_DelLog.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_DelLog.ExWaterMark = "0";
            this.txt_DelLog.Font = new System.Drawing.Font("Arial", 21F);
            this.txt_DelLog.ForeColor = System.Drawing.Color.Black;
            this.txt_DelLog.IsPadEditing = false;
            this.txt_DelLog.IsWaterMarkSuppressed = false;
            this.txt_DelLog.Location = new System.Drawing.Point(600, 70);
            this.txt_DelLog.Name = "txt_DelLog";
            this.txt_DelLog.Size = new System.Drawing.Size(150, 40);
            this.txt_DelLog.TabIndex = 311;
            this.txt_DelLog.Text = "0";
            this.txt_DelLog.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(10, 10);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label4.Size = new System.Drawing.Size(450, 30);
            this.label4.TabIndex = 310;
            this.label4.Text = "Period of log deletion";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.radioButton2);
            this.panel2.Controls.Add(this.radioButton1);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Location = new System.Drawing.Point(0, 260);
            this.panel2.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(820, 120);
            this.panel2.TabIndex = 315;
            this.panel2.Visible = false;
            // 
            // radioButton2
            // 
            this.radioButton2.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton2.BackColor = System.Drawing.Color.LightGray;
            this.radioButton2.Checked = true;
            this.radioButton2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.radioButton2.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.radioButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioButton2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.radioButton2.Location = new System.Drawing.Point(705, 60);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(95, 50);
            this.radioButton2.TabIndex = 314;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "Enable";
            this.radioButton2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton2.UseVisualStyleBackColor = false;
            // 
            // radioButton1
            // 
            this.radioButton1.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton1.BackColor = System.Drawing.Color.LightGray;
            this.radioButton1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.radioButton1.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.radioButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioButton1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.radioButton1.Location = new System.Drawing.Point(600, 60);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(95, 50);
            this.radioButton1.TabIndex = 313;
            this.radioButton1.Text = "Disable";
            this.radioButton1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton1.UseVisualStyleBackColor = false;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.DimGray;
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(10, 40);
            this.label10.Name = "label10";
            this.label10.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label10.Size = new System.Drawing.Size(570, 70);
            this.label10.TabIndex = 312;
            this.label10.Text = "Determine if the door is closed during operation.\r\nWhen this function is activate" +
    "d, the door must be closed to perform the operation.";
            this.label10.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label11.Location = new System.Drawing.Point(10, 10);
            this.label11.Name = "label11";
            this.label11.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label11.Size = new System.Drawing.Size(450, 30);
            this.label11.TabIndex = 310;
            this.label11.Text = "Check door closing";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(840, 0);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(730, 920);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // VwOption_General
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.pnl_Base);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwOption_General";
            this.Size = new System.Drawing.Size(1570, 920);
            this.pnl_Base.ResumeLayout(false);
            this.pnl_AutoLevel.ResumeLayout(false);
            this.pnl_AutoLevel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnl_Base;
        private System.Windows.Forms.Panel pnl_AutoLevel;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label1;
        private SwComponent.ExTextBox txt_AutoLevel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private SwComponent.ExTextBox txt_DelLog;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
    }
}
