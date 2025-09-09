
namespace SW25.MessageUI
{
    partial class VwMsgNotice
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
            this.lbl_Title = new System.Windows.Forms.Label();
            this.lbl_Note = new System.Windows.Forms.Label();
            this.btn_Ok = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_Title
            // 
            this.lbl_Title.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Title.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.lbl_Title.ForeColor = System.Drawing.Color.Black;
            this.lbl_Title.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Title.Location = new System.Drawing.Point(10, 10);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Title.Size = new System.Drawing.Size(400, 50);
            this.lbl_Title.TabIndex = 311;
            this.lbl_Title.Text = "Target Reference";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Note
            // 
            this.lbl_Note.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Note.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbl_Note.ForeColor = System.Drawing.Color.Black;
            this.lbl_Note.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Note.Location = new System.Drawing.Point(10, 80);
            this.lbl_Note.Name = "lbl_Note";
            this.lbl_Note.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Note.Size = new System.Drawing.Size(780, 400);
            this.lbl_Note.TabIndex = 312;
            this.lbl_Note.Text = "Target Reference";
            this.lbl_Note.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Ok
            // 
            this.btn_Ok.BackColor = System.Drawing.Color.DimGray;
            this.btn_Ok.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Ok.FlatAppearance.BorderSize = 2;
            this.btn_Ok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Ok.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Ok.ForeColor = System.Drawing.Color.White;
            this.btn_Ok.Location = new System.Drawing.Point(640, 500);
            this.btn_Ok.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Ok.Name = "btn_Ok";
            this.btn_Ok.Size = new System.Drawing.Size(150, 90);
            this.btn_Ok.TabIndex = 313;
            this.btn_Ok.Text = "CLOSE";
            this.btn_Ok.UseVisualStyleBackColor = false;
            this.btn_Ok.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // VwMsgNotice
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Firebrick;
            this.Controls.Add(this.btn_Ok);
            this.Controls.Add(this.lbl_Note);
            this.Controls.Add(this.lbl_Title);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "VwMsgNotice";
            this.Size = new System.Drawing.Size(800, 600);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.Label lbl_Note;
        private System.Windows.Forms.Button btn_Ok;
    }
}
