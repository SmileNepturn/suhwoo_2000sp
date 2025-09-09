
namespace SW25.MessageUI
{
    partial class VwMsgError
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
            this.btn_Close = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pib_Image = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbl_How = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lbl_Msg = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbl_Code = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pib_Image)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Close
            // 
            this.btn_Close.BackColor = System.Drawing.Color.DimGray;
            this.btn_Close.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Close.FlatAppearance.BorderSize = 2;
            this.btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Close.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Close.ForeColor = System.Drawing.Color.White;
            this.btn_Close.Location = new System.Drawing.Point(1230, 790);
            this.btn_Close.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(150, 90);
            this.btn_Close.TabIndex = 313;
            this.btn_Close.Text = "CLOSE";
            this.btn_Close.UseVisualStyleBackColor = false;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.pib_Image);
            this.panel1.Location = new System.Drawing.Point(20, 70);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(700, 700);
            this.panel1.TabIndex = 314;
            // 
            // pib_Image
            // 
            this.pib_Image.BackColor = System.Drawing.Color.White;
            this.pib_Image.Location = new System.Drawing.Point(20, 20);
            this.pib_Image.Name = "pib_Image";
            this.pib_Image.Size = new System.Drawing.Size(660, 660);
            this.pib_Image.TabIndex = 0;
            this.pib_Image.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightGray;
            this.panel2.Controls.Add(this.lbl_How);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.lbl_Msg);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.lbl_Name);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.lbl_Code);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(740, 70);
            this.panel2.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(640, 700);
            this.panel2.TabIndex = 315;
            // 
            // lbl_How
            // 
            this.lbl_How.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_How.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_How.ForeColor = System.Drawing.Color.Black;
            this.lbl_How.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_How.Location = new System.Drawing.Point(20, 340);
            this.lbl_How.Margin = new System.Windows.Forms.Padding(5, 0, 0, 10);
            this.lbl_How.Name = "lbl_How";
            this.lbl_How.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_How.Size = new System.Drawing.Size(600, 340);
            this.lbl_How.TabIndex = 329;
            this.lbl_How.Text = "-";
            this.lbl_How.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(20, 310);
            this.label8.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.label8.Name = "label8";
            this.label8.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label8.Size = new System.Drawing.Size(300, 30);
            this.label8.TabIndex = 328;
            this.label8.Text = "How to respond";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Msg
            // 
            this.lbl_Msg.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_Msg.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Msg.ForeColor = System.Drawing.Color.Black;
            this.lbl_Msg.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Msg.Location = new System.Drawing.Point(20, 130);
            this.lbl_Msg.Margin = new System.Windows.Forms.Padding(5, 0, 0, 10);
            this.lbl_Msg.Name = "lbl_Msg";
            this.lbl_Msg.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Msg.Size = new System.Drawing.Size(600, 160);
            this.lbl_Msg.TabIndex = 327;
            this.lbl_Msg.Text = "-";
            this.lbl_Msg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(20, 100);
            this.label2.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(300, 30);
            this.label2.TabIndex = 326;
            this.label2.Text = "Message";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Name
            // 
            this.lbl_Name.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Name.ForeColor = System.Drawing.Color.Black;
            this.lbl_Name.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Name.Location = new System.Drawing.Point(155, 60);
            this.lbl_Name.Margin = new System.Windows.Forms.Padding(5, 10, 0, 0);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Name.Size = new System.Drawing.Size(465, 30);
            this.lbl_Name.TabIndex = 325;
            this.lbl_Name.Text = "-";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(20, 60);
            this.label7.Margin = new System.Windows.Forms.Padding(0);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label7.Size = new System.Drawing.Size(130, 30);
            this.label7.TabIndex = 324;
            this.label7.Text = "Name";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Code
            // 
            this.lbl_Code.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_Code.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Code.ForeColor = System.Drawing.Color.Black;
            this.lbl_Code.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Code.Location = new System.Drawing.Point(155, 20);
            this.lbl_Code.Margin = new System.Windows.Forms.Padding(5, 10, 0, 0);
            this.lbl_Code.Name = "lbl_Code";
            this.lbl_Code.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Code.Size = new System.Drawing.Size(465, 30);
            this.lbl_Code.TabIndex = 323;
            this.lbl_Code.Text = "-";
            this.lbl_Code.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(20, 20);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label5.Size = new System.Drawing.Size(130, 30);
            this.label5.TabIndex = 315;
            this.label5.Text = "Code";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // VwMsgError
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Firebrick;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_Close);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "VwMsgError";
            this.Size = new System.Drawing.Size(1400, 900);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pib_Image)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pib_Image;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbl_How;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbl_Msg;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbl_Code;
        private System.Windows.Forms.Label label5;
    }
}
