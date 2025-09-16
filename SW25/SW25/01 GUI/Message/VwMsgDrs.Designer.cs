
namespace SW25.MessageUI
{
    partial class VwMsgDrs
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
            this.btn_Peri = new System.Windows.Forms.Button();
            this.btn_Init = new System.Windows.Forms.Button();
            this.btn_No = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_Peri
            // 
            this.btn_Peri.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Peri.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Peri.FlatAppearance.BorderSize = 2;
            this.btn_Peri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Peri.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Peri.ForeColor = System.Drawing.Color.White;
            this.btn_Peri.Location = new System.Drawing.Point(300, 65);
            this.btn_Peri.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Peri.Name = "btn_Peri";
            this.btn_Peri.Size = new System.Drawing.Size(200, 200);
            this.btn_Peri.TabIndex = 321;
            this.btn_Peri.Text = "PERIODIC\r\nDRESSING";
            this.btn_Peri.UseVisualStyleBackColor = false;
            this.btn_Peri.Click += new System.EventHandler(this.btn_Peri_Click);
            // 
            // btn_Init
            // 
            this.btn_Init.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Init.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Init.FlatAppearance.BorderSize = 2;
            this.btn_Init.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Init.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Init.ForeColor = System.Drawing.Color.White;
            this.btn_Init.Location = new System.Drawing.Point(50, 65);
            this.btn_Init.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Init.Name = "btn_Init";
            this.btn_Init.Size = new System.Drawing.Size(200, 200);
            this.btn_Init.TabIndex = 320;
            this.btn_Init.Text = "INITIAL\r\nDRESSING";
            this.btn_Init.UseVisualStyleBackColor = false;
            this.btn_Init.Click += new System.EventHandler(this.btn_Init_Click);
            // 
            // btn_No
            // 
            this.btn_No.BackColor = System.Drawing.Color.Firebrick;
            this.btn_No.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_No.FlatAppearance.BorderSize = 2;
            this.btn_No.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_No.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_No.ForeColor = System.Drawing.Color.White;
            this.btn_No.Location = new System.Drawing.Point(550, 65);
            this.btn_No.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_No.Name = "btn_No";
            this.btn_No.Size = new System.Drawing.Size(200, 200);
            this.btn_No.TabIndex = 319;
            this.btn_No.Text = "CANCEL";
            this.btn_No.UseVisualStyleBackColor = false;
            this.btn_No.Click += new System.EventHandler(this.btn_No_Click);
            // 
            // VwMsgDrs
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.btn_Peri);
            this.Controls.Add(this.btn_Init);
            this.Controls.Add(this.btn_No);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "VwMsgDrs";
            this.Size = new System.Drawing.Size(800, 330);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_Peri;
        private System.Windows.Forms.Button btn_Init;
        private System.Windows.Forms.Button btn_No;
    }
}
