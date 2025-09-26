
namespace SW25.GUI
{
    partial class VwOption_Measure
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
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.txt_WhlCnt = new SwComponent.ExTextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_WhlVel = new SwComponent.ExTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_WhlDelay = new SwComponent.ExTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label15);
            this.panel1.Controls.Add(this.label16);
            this.panel1.Controls.Add(this.label17);
            this.panel1.Controls.Add(this.txt_WhlCnt);
            this.panel1.Controls.Add(this.label18);
            this.panel1.Location = new System.Drawing.Point(10, 10);
            this.panel1.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(750, 80);
            this.panel1.TabIndex = 317;
            // 
            // label15
            // 
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label15.ForeColor = System.Drawing.Color.Red;
            this.label15.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label15.Location = new System.Drawing.Point(530, 10);
            this.label15.Name = "label15";
            this.label15.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label15.Size = new System.Drawing.Size(150, 20);
            this.label15.TabIndex = 315;
            this.label15.Text = "max:20";
            this.label15.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label16.ForeColor = System.Drawing.Color.DimGray;
            this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label16.Location = new System.Drawing.Point(680, 40);
            this.label16.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(50, 30);
            this.label16.TabIndex = 313;
            this.label16.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label17
            // 
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label17.ForeColor = System.Drawing.Color.DimGray;
            this.label17.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label17.Location = new System.Drawing.Point(10, 40);
            this.label17.Name = "label17";
            this.label17.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label17.Size = new System.Drawing.Size(500, 30);
            this.label17.TabIndex = 312;
            this.label17.Text = "The table speed used during laser measurement in the manual.";
            this.label17.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txt_WhlCnt
            // 
            this.txt_WhlCnt.ExMax = 20D;
            this.txt_WhlCnt.ExMin = 0D;
            this.txt_WhlCnt.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_WhlCnt.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_WhlCnt.ExWaterMark = "0";
            this.txt_WhlCnt.Font = new System.Drawing.Font("Arial", 21F);
            this.txt_WhlCnt.ForeColor = System.Drawing.Color.Black;
            this.txt_WhlCnt.IsPadEditing = false;
            this.txt_WhlCnt.IsWaterMarkSuppressed = false;
            this.txt_WhlCnt.Location = new System.Drawing.Point(530, 30);
            this.txt_WhlCnt.Name = "txt_WhlCnt";
            this.txt_WhlCnt.Size = new System.Drawing.Size(150, 40);
            this.txt_WhlCnt.TabIndex = 311;
            this.txt_WhlCnt.Text = "0";
            this.txt_WhlCnt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label18
            // 
            this.label18.BackColor = System.Drawing.Color.Transparent;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label18.ForeColor = System.Drawing.Color.Black;
            this.label18.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label18.Location = new System.Drawing.Point(10, 10);
            this.label18.Name = "label18";
            this.label18.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label18.Size = new System.Drawing.Size(450, 30);
            this.label18.TabIndex = 310;
            this.label18.Text = "Wheel Measure Count";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.txt_WhlVel);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(10, 100);
            this.panel2.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(750, 80);
            this.panel2.TabIndex = 318;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(530, 10);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(150, 20);
            this.label1.TabIndex = 315;
            this.label1.Text = "max:500";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(680, 40);
            this.label2.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 30);
            this.label2.TabIndex = 313;
            this.label2.Text = "rpm";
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
            this.label3.Size = new System.Drawing.Size(500, 30);
            this.label3.TabIndex = 312;
            this.label3.Text = "The table speed used during laser measurement in the manual.";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txt_WhlVel
            // 
            this.txt_WhlVel.ExMax = 500D;
            this.txt_WhlVel.ExMin = 0D;
            this.txt_WhlVel.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_WhlVel.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_WhlVel.ExWaterMark = "0";
            this.txt_WhlVel.Font = new System.Drawing.Font("Arial", 21F);
            this.txt_WhlVel.ForeColor = System.Drawing.Color.Black;
            this.txt_WhlVel.IsPadEditing = false;
            this.txt_WhlVel.IsWaterMarkSuppressed = false;
            this.txt_WhlVel.Location = new System.Drawing.Point(530, 30);
            this.txt_WhlVel.Name = "txt_WhlVel";
            this.txt_WhlVel.Size = new System.Drawing.Size(150, 40);
            this.txt_WhlVel.TabIndex = 311;
            this.txt_WhlVel.Text = "0";
            this.txt_WhlVel.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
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
            this.label4.Text = "Wheel Measure Spindle Speed";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.txt_WhlDelay);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Location = new System.Drawing.Point(10, 190);
            this.panel3.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(750, 80);
            this.panel3.TabIndex = 319;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(530, 10);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label5.Size = new System.Drawing.Size(150, 20);
            this.label5.TabIndex = 315;
            this.label5.Text = "max:10000";
            this.label5.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.DimGray;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(680, 40);
            this.label6.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(50, 30);
            this.label6.TabIndex = 313;
            this.label6.Text = "ms";
            this.label6.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.DimGray;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(10, 40);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label7.Size = new System.Drawing.Size(500, 30);
            this.label7.TabIndex = 312;
            this.label7.Text = "The table speed used during laser measurement in the manual.";
            this.label7.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txt_WhlDelay
            // 
            this.txt_WhlDelay.ExMax = 10000D;
            this.txt_WhlDelay.ExMin = 0D;
            this.txt_WhlDelay.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_WhlDelay.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_WhlDelay.ExWaterMark = "0";
            this.txt_WhlDelay.Font = new System.Drawing.Font("Arial", 21F);
            this.txt_WhlDelay.ForeColor = System.Drawing.Color.Black;
            this.txt_WhlDelay.IsPadEditing = false;
            this.txt_WhlDelay.IsWaterMarkSuppressed = false;
            this.txt_WhlDelay.Location = new System.Drawing.Point(530, 30);
            this.txt_WhlDelay.Name = "txt_WhlDelay";
            this.txt_WhlDelay.Size = new System.Drawing.Size(150, 40);
            this.txt_WhlDelay.TabIndex = 311;
            this.txt_WhlDelay.Text = "0";
            this.txt_WhlDelay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(10, 10);
            this.label8.Name = "label8";
            this.label8.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label8.Size = new System.Drawing.Size(450, 30);
            this.label8.TabIndex = 310;
            this.label8.Text = "Wheel Measure Delay Time";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // VwOption_Measure
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwOption_Measure";
            this.Size = new System.Drawing.Size(1520, 880);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private SwComponent.ExTextBox txt_WhlCnt;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private SwComponent.ExTextBox txt_WhlVel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private SwComponent.ExTextBox txt_WhlDelay;
        private System.Windows.Forms.Label label8;
    }
}
