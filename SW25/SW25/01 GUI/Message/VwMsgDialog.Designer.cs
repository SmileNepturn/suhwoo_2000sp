
namespace SW25.MessageUI
{
    partial class VwMsgDialog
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
            this.lbl_Note = new System.Windows.Forms.Label();
            this.btn_Yes = new System.Windows.Forms.Button();
            this.btn_No = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_Note
            // 
            this.lbl_Note.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Note.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbl_Note.ForeColor = System.Drawing.Color.Black;
            this.lbl_Note.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Note.Location = new System.Drawing.Point(10, 20);
            this.lbl_Note.Name = "lbl_Note";
            this.lbl_Note.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbl_Note.Size = new System.Drawing.Size(780, 160);
            this.lbl_Note.TabIndex = 321;
            this.lbl_Note.Text = "Target Reference";
            this.lbl_Note.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Yes
            // 
            this.btn_Yes.BackColor = System.Drawing.Color.DimGray;
            this.btn_Yes.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Yes.FlatAppearance.BorderSize = 2;
            this.btn_Yes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Yes.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Yes.ForeColor = System.Drawing.Color.White;
            this.btn_Yes.Location = new System.Drawing.Point(470, 220);
            this.btn_Yes.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Yes.Name = "btn_Yes";
            this.btn_Yes.Size = new System.Drawing.Size(150, 90);
            this.btn_Yes.TabIndex = 320;
            this.btn_Yes.Text = "YES";
            this.btn_Yes.UseVisualStyleBackColor = false;
            this.btn_Yes.Click += new System.EventHandler(this.btn_Yes_Click);
            // 
            // btn_No
            // 
            this.btn_No.BackColor = System.Drawing.Color.DimGray;
            this.btn_No.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_No.FlatAppearance.BorderSize = 2;
            this.btn_No.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_No.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_No.ForeColor = System.Drawing.Color.White;
            this.btn_No.Location = new System.Drawing.Point(640, 220);
            this.btn_No.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_No.Name = "btn_No";
            this.btn_No.Size = new System.Drawing.Size(150, 90);
            this.btn_No.TabIndex = 319;
            this.btn_No.Text = "NO";
            this.btn_No.UseVisualStyleBackColor = false;
            this.btn_No.Click += new System.EventHandler(this.btn_No_Click);
            // 
            // VwMsgDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.lbl_Note);
            this.Controls.Add(this.btn_Yes);
            this.Controls.Add(this.btn_No);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "VwMsgDialog";
            this.Size = new System.Drawing.Size(800, 330);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_Note;
        private System.Windows.Forms.Button btn_Yes;
        private System.Windows.Forms.Button btn_No;
    }
}
