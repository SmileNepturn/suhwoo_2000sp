
namespace SW25.MessageUI
{
    partial class VwMsgInput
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
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.btn_Ok = new System.Windows.Forms.Button();
            this.lbl_Title1 = new System.Windows.Forms.Label();
            this.txt_Input1 = new System.Windows.Forms.TextBox();
            this.lbl_Title2 = new System.Windows.Forms.Label();
            this.txt_Input2 = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.Color.DimGray;
            this.btn_Cancel.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Cancel.FlatAppearance.BorderSize = 2;
            this.btn_Cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cancel.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Cancel.ForeColor = System.Drawing.Color.White;
            this.btn_Cancel.Location = new System.Drawing.Point(640, 250);
            this.btn_Cancel.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(150, 90);
            this.btn_Cancel.TabIndex = 313;
            this.btn_Cancel.Text = "CANCEL";
            this.btn_Cancel.UseVisualStyleBackColor = false;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // btn_Ok
            // 
            this.btn_Ok.BackColor = System.Drawing.Color.DimGray;
            this.btn_Ok.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Ok.FlatAppearance.BorderSize = 2;
            this.btn_Ok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Ok.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Ok.ForeColor = System.Drawing.Color.White;
            this.btn_Ok.Location = new System.Drawing.Point(470, 250);
            this.btn_Ok.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Ok.Name = "btn_Ok";
            this.btn_Ok.Size = new System.Drawing.Size(150, 90);
            this.btn_Ok.TabIndex = 317;
            this.btn_Ok.Text = "OK";
            this.btn_Ok.UseVisualStyleBackColor = false;
            this.btn_Ok.Click += new System.EventHandler(this.btn_Ok_Click);
            // 
            // lbl_Title1
            // 
            this.lbl_Title1.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Title1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Title1.ForeColor = System.Drawing.Color.Black;
            this.lbl_Title1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Title1.Location = new System.Drawing.Point(20, 20);
            this.lbl_Title1.Name = "lbl_Title1";
            this.lbl_Title1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Title1.Size = new System.Drawing.Size(400, 30);
            this.lbl_Title1.TabIndex = 311;
            this.lbl_Title1.Text = "Target Reference";
            this.lbl_Title1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Input1
            // 
            this.txt_Input1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txt_Input1.Location = new System.Drawing.Point(25, 50);
            this.txt_Input1.Name = "txt_Input1";
            this.txt_Input1.Size = new System.Drawing.Size(730, 38);
            this.txt_Input1.TabIndex = 314;
            // 
            // lbl_Title2
            // 
            this.lbl_Title2.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Title2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Title2.ForeColor = System.Drawing.Color.Black;
            this.lbl_Title2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Title2.Location = new System.Drawing.Point(20, 110);
            this.lbl_Title2.Name = "lbl_Title2";
            this.lbl_Title2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Title2.Size = new System.Drawing.Size(400, 30);
            this.lbl_Title2.TabIndex = 315;
            this.lbl_Title2.Text = "Target Reference";
            this.lbl_Title2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Input2
            // 
            this.txt_Input2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txt_Input2.Location = new System.Drawing.Point(25, 140);
            this.txt_Input2.Name = "txt_Input2";
            this.txt_Input2.Size = new System.Drawing.Size(730, 38);
            this.txt_Input2.TabIndex = 316;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.lbl_Title1);
            this.panel1.Controls.Add(this.txt_Input1);
            this.panel1.Controls.Add(this.txt_Input2);
            this.panel1.Controls.Add(this.lbl_Title2);
            this.panel1.Location = new System.Drawing.Point(10, 30);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(780, 200);
            this.panel1.TabIndex = 318;
            // 
            // VwMsgInput
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_Ok);
            this.Controls.Add(this.btn_Cancel);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "VwMsgInput";
            this.Size = new System.Drawing.Size(800, 350);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.Button btn_Ok;
        private System.Windows.Forms.Label lbl_Title1;
        private System.Windows.Forms.TextBox txt_Input1;
        private System.Windows.Forms.Label lbl_Title2;
        private System.Windows.Forms.TextBox txt_Input2;
        private System.Windows.Forms.Panel panel1;
    }
}
