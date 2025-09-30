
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
            this.txt_Port = new SwComponent.ExTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_Close = new System.Windows.Forms.Button();
            this.btn_Open = new System.Windows.Forms.Button();
            this.txt_Ip = new System.Windows.Forms.MaskedTextBox();
            this.label52 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnl_Lsr.SuspendLayout();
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
            // VwSystem_Laser
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.pnl_Lsr);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSystem_Laser";
            this.Size = new System.Drawing.Size(1570, 920);
            this.pnl_Lsr.ResumeLayout(false);
            this.pnl_Lsr.PerformLayout();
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
    }
}
