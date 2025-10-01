
namespace SW25.GUI
{
    partial class VwSystem_Laser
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
            this.pnl_Lsr = new System.Windows.Forms.Panel();
            this.lbl_Stat = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_Close = new System.Windows.Forms.Button();
            this.btn_Open = new System.Windows.Forms.Button();
            this.txt_Ip = new System.Windows.Forms.MaskedTextBox();
            this.label52 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_Port = new SwComponent.ExTextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_Stat2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_Port2 = new SwComponent.ExTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btn_Close2 = new System.Windows.Forms.Button();
            this.btn_Open2 = new System.Windows.Forms.Button();
            this.txt_Ip2 = new System.Windows.Forms.MaskedTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.pnl_Lsr.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Lsr
            // 
            this.pnl_Lsr.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Lsr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_Lsr.Controls.Add(this.lbl_Stat);
            this.pnl_Lsr.Controls.Add(this.label3);
            this.pnl_Lsr.Controls.Add(this.txt_Port);
            this.pnl_Lsr.Controls.Add(this.label1);
            this.pnl_Lsr.Controls.Add(this.btn_Close);
            this.pnl_Lsr.Controls.Add(this.btn_Open);
            this.pnl_Lsr.Controls.Add(this.txt_Ip);
            this.pnl_Lsr.Controls.Add(this.label52);
            this.pnl_Lsr.Controls.Add(this.label2);
            this.pnl_Lsr.Location = new System.Drawing.Point(10, 10);
            this.pnl_Lsr.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.pnl_Lsr.Name = "pnl_Lsr";
            this.pnl_Lsr.Size = new System.Drawing.Size(410, 470);
            this.pnl_Lsr.TabIndex = 340;
            // 
            // lbl_Stat
            // 
            this.lbl_Stat.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Stat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Stat.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stat.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Stat.Location = new System.Drawing.Point(225, 40);
            this.lbl_Stat.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.lbl_Stat.Name = "lbl_Stat";
            this.lbl_Stat.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Stat.Size = new System.Drawing.Size(170, 30);
            this.lbl_Stat.TabIndex = 399;
            this.lbl_Stat.Text = "IP";
            this.lbl_Stat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(10, 40);
            this.label3.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(210, 30);
            this.label3.TabIndex = 398;
            this.label3.Text = "Status";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(10, 120);
            this.label1.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(210, 30);
            this.label1.TabIndex = 341;
            this.label1.Text = "Port";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btn_Close
            // 
            this.btn_Close.BackColor = System.Drawing.Color.LightGray;
            this.btn_Close.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Close.FlatAppearance.BorderSize = 2;
            this.btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Close.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Close.ForeColor = System.Drawing.Color.Black;
            this.btn_Close.Location = new System.Drawing.Point(210, 160);
            this.btn_Close.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(185, 90);
            this.btn_Close.TabIndex = 336;
            this.btn_Close.Text = "DISCONNECT";
            this.btn_Close.UseVisualStyleBackColor = false;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // btn_Open
            // 
            this.btn_Open.BackColor = System.Drawing.Color.LightGray;
            this.btn_Open.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Open.FlatAppearance.BorderSize = 2;
            this.btn_Open.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Open.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Open.ForeColor = System.Drawing.Color.Black;
            this.btn_Open.Location = new System.Drawing.Point(15, 160);
            this.btn_Open.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Open.Name = "btn_Open";
            this.btn_Open.Size = new System.Drawing.Size(185, 90);
            this.btn_Open.TabIndex = 335;
            this.btn_Open.Text = "CONNECT";
            this.btn_Open.UseVisualStyleBackColor = false;
            this.btn_Open.Click += new System.EventHandler(this.btn_Open_Click);
            // 
            // txt_Ip
            // 
            this.txt_Ip.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_Ip.Location = new System.Drawing.Point(225, 80);
            this.txt_Ip.Mask = "990.990.990.990";
            this.txt_Ip.Name = "txt_Ip";
            this.txt_Ip.Size = new System.Drawing.Size(170, 30);
            this.txt_Ip.TabIndex = 340;
            this.txt_Ip.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label52
            // 
            this.label52.BackColor = System.Drawing.Color.Transparent;
            this.label52.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label52.ForeColor = System.Drawing.Color.Black;
            this.label52.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label52.Location = new System.Drawing.Point(10, 80);
            this.label52.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label52.Name = "label52";
            this.label52.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label52.Size = new System.Drawing.Size(210, 30);
            this.label52.TabIndex = 338;
            this.label52.Text = "IP";
            this.label52.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(408, 30);
            this.label2.TabIndex = 309;
            this.label2.Text = "LASER #1";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Port
            // 
            this.txt_Port.ExMax = 9999D;
            this.txt_Port.ExMin = 0D;
            this.txt_Port.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Port.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_Port.ExWaterMark = "0";
            this.txt_Port.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_Port.ForeColor = System.Drawing.Color.Black;
            this.txt_Port.IsPadEditing = false;
            this.txt_Port.IsWaterMarkSuppressed = false;
            this.txt_Port.Location = new System.Drawing.Point(225, 120);
            this.txt_Port.Name = "txt_Port";
            this.txt_Port.Size = new System.Drawing.Size(170, 30);
            this.txt_Port.TabIndex = 397;
            this.txt_Port.Text = "0";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lbl_Stat2);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txt_Port2);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.btn_Close2);
            this.panel1.Controls.Add(this.btn_Open2);
            this.panel1.Controls.Add(this.txt_Ip2);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Location = new System.Drawing.Point(432, 10);
            this.panel1.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(410, 470);
            this.panel1.TabIndex = 400;
            // 
            // lbl_Stat2
            // 
            this.lbl_Stat2.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Stat2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Stat2.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stat2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Stat2.Location = new System.Drawing.Point(225, 40);
            this.lbl_Stat2.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.lbl_Stat2.Name = "lbl_Stat2";
            this.lbl_Stat2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Stat2.Size = new System.Drawing.Size(170, 30);
            this.lbl_Stat2.TabIndex = 399;
            this.lbl_Stat2.Text = "IP";
            this.lbl_Stat2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(10, 40);
            this.label5.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label5.Size = new System.Drawing.Size(210, 30);
            this.label5.TabIndex = 398;
            this.label5.Text = "Status";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_Port2
            // 
            this.txt_Port2.ExMax = 9999D;
            this.txt_Port2.ExMin = 0D;
            this.txt_Port2.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Port2.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_Port2.ExWaterMark = "0";
            this.txt_Port2.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_Port2.ForeColor = System.Drawing.Color.Black;
            this.txt_Port2.IsPadEditing = false;
            this.txt_Port2.IsWaterMarkSuppressed = false;
            this.txt_Port2.Location = new System.Drawing.Point(225, 120);
            this.txt_Port2.Name = "txt_Port2";
            this.txt_Port2.Size = new System.Drawing.Size(170, 30);
            this.txt_Port2.TabIndex = 397;
            this.txt_Port2.Text = "0";
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(10, 120);
            this.label6.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label6.Size = new System.Drawing.Size(210, 30);
            this.label6.TabIndex = 341;
            this.label6.Text = "Port";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btn_Close2
            // 
            this.btn_Close2.BackColor = System.Drawing.Color.LightGray;
            this.btn_Close2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Close2.FlatAppearance.BorderSize = 2;
            this.btn_Close2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Close2.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Close2.ForeColor = System.Drawing.Color.Black;
            this.btn_Close2.Location = new System.Drawing.Point(210, 160);
            this.btn_Close2.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Close2.Name = "btn_Close2";
            this.btn_Close2.Size = new System.Drawing.Size(185, 90);
            this.btn_Close2.TabIndex = 336;
            this.btn_Close2.Text = "DISCONNECT";
            this.btn_Close2.UseVisualStyleBackColor = false;
            // 
            // btn_Open2
            // 
            this.btn_Open2.BackColor = System.Drawing.Color.LightGray;
            this.btn_Open2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Open2.FlatAppearance.BorderSize = 2;
            this.btn_Open2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Open2.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Open2.ForeColor = System.Drawing.Color.Black;
            this.btn_Open2.Location = new System.Drawing.Point(15, 160);
            this.btn_Open2.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Open2.Name = "btn_Open2";
            this.btn_Open2.Size = new System.Drawing.Size(185, 90);
            this.btn_Open2.TabIndex = 335;
            this.btn_Open2.Text = "CONNECT";
            this.btn_Open2.UseVisualStyleBackColor = false;
            // 
            // txt_Ip2
            // 
            this.txt_Ip2.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_Ip2.Location = new System.Drawing.Point(225, 80);
            this.txt_Ip2.Mask = "990.990.990.990";
            this.txt_Ip2.Name = "txt_Ip2";
            this.txt_Ip2.Size = new System.Drawing.Size(170, 30);
            this.txt_Ip2.TabIndex = 340;
            this.txt_Ip2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(10, 80);
            this.label7.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label7.Size = new System.Drawing.Size(210, 30);
            this.label7.TabIndex = 338;
            this.label7.Text = "IP";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.DimGray;
            this.label8.Dock = System.Windows.Forms.DockStyle.Top;
            this.label8.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(0, 0);
            this.label8.Name = "label8";
            this.label8.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label8.Size = new System.Drawing.Size(408, 30);
            this.label8.TabIndex = 309;
            this.label8.Text = "LASER #2";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // VwSystem_Laser
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnl_Lsr);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSystem_Laser";
            this.Size = new System.Drawing.Size(1570, 920);
            this.pnl_Lsr.ResumeLayout(false);
            this.pnl_Lsr.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Lsr;
        private System.Windows.Forms.Label lbl_Stat;
        private System.Windows.Forms.Label label3;
        private SwComponent.ExTextBox txt_Port;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Button btn_Open;
        private System.Windows.Forms.MaskedTextBox txt_Ip;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_Stat2;
        private System.Windows.Forms.Label label5;
        private SwComponent.ExTextBox txt_Port2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btn_Close2;
        private System.Windows.Forms.Button btn_Open2;
        private System.Windows.Forms.MaskedTextBox txt_Ip2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}
