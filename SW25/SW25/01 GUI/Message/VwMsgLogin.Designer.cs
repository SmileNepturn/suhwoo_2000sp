
namespace SW25.MessageUI
{
    partial class VwMsgLogin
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_Text = new System.Windows.Forms.Label();
            this.btn_Change = new System.Windows.Forms.Button();
            this.txt_New = new System.Windows.Forms.TextBox();
            this.lbl_New = new System.Windows.Forms.Label();
            this.txt_Input = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmb_Level = new System.Windows.Forms.ComboBox();
            this.lbl_Title1 = new System.Windows.Forms.Label();
            this.btn_Login = new System.Windows.Forms.Button();
            this.btn_Ok = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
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
            this.lbl_Title.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbl_Title.Size = new System.Drawing.Size(400, 50);
            this.lbl_Title.TabIndex = 311;
            this.lbl_Title.Text = "LOGIN";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.lbl_Text);
            this.panel1.Controls.Add(this.btn_Change);
            this.panel1.Controls.Add(this.txt_New);
            this.panel1.Controls.Add(this.lbl_New);
            this.panel1.Controls.Add(this.txt_Input);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cmb_Level);
            this.panel1.Controls.Add(this.lbl_Title1);
            this.panel1.Location = new System.Drawing.Point(10, 80);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(780, 400);
            this.panel1.TabIndex = 314;
            // 
            // lbl_Text
            // 
            this.lbl_Text.BackColor = System.Drawing.Color.Red;
            this.lbl_Text.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Text.ForeColor = System.Drawing.Color.White;
            this.lbl_Text.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Text.Location = new System.Drawing.Point(25, 350);
            this.lbl_Text.Name = "lbl_Text";
            this.lbl_Text.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Text.Size = new System.Drawing.Size(730, 30);
            this.lbl_Text.TabIndex = 322;
            this.lbl_Text.Text = "New Passward";
            this.lbl_Text.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Text.Visible = false;
            // 
            // btn_Change
            // 
            this.btn_Change.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Change.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Change.FlatAppearance.BorderSize = 0;
            this.btn_Change.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Change.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Change.ForeColor = System.Drawing.Color.White;
            this.btn_Change.Location = new System.Drawing.Point(25, 280);
            this.btn_Change.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Change.Name = "btn_Change";
            this.btn_Change.Size = new System.Drawing.Size(120, 60);
            this.btn_Change.TabIndex = 321;
            this.btn_Change.Text = "CHANGE";
            this.btn_Change.UseVisualStyleBackColor = false;
            this.btn_Change.Visible = false;
            this.btn_Change.Click += new System.EventHandler(this.btn_Change_Click);
            // 
            // txt_New
            // 
            this.txt_New.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txt_New.Location = new System.Drawing.Point(25, 230);
            this.txt_New.Name = "txt_New";
            this.txt_New.PasswordChar = '*';
            this.txt_New.Size = new System.Drawing.Size(375, 38);
            this.txt_New.TabIndex = 320;
            this.txt_New.Visible = false;
            // 
            // lbl_New
            // 
            this.lbl_New.BackColor = System.Drawing.Color.Transparent;
            this.lbl_New.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_New.ForeColor = System.Drawing.Color.Black;
            this.lbl_New.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_New.Location = new System.Drawing.Point(20, 200);
            this.lbl_New.Name = "lbl_New";
            this.lbl_New.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_New.Size = new System.Drawing.Size(400, 30);
            this.lbl_New.TabIndex = 319;
            this.lbl_New.Text = "New Passward";
            this.lbl_New.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_New.Visible = false;
            // 
            // txt_Input
            // 
            this.txt_Input.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txt_Input.Location = new System.Drawing.Point(25, 150);
            this.txt_Input.Name = "txt_Input";
            this.txt_Input.PasswordChar = '*';
            this.txt_Input.Size = new System.Drawing.Size(375, 38);
            this.txt_Input.TabIndex = 318;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(20, 120);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(400, 30);
            this.label1.TabIndex = 317;
            this.label1.Text = "Passward";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmb_Level
            // 
            this.cmb_Level.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Level.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cmb_Level.FormattingEnabled = true;
            this.cmb_Level.Location = new System.Drawing.Point(25, 50);
            this.cmb_Level.Name = "cmb_Level";
            this.cmb_Level.Size = new System.Drawing.Size(376, 39);
            this.cmb_Level.TabIndex = 316;
            this.cmb_Level.SelectedIndexChanged += new System.EventHandler(this.cmb_Level_SelectedIndexChanged);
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
            this.lbl_Title1.TabIndex = 315;
            this.lbl_Title1.Text = "Access Level";
            this.lbl_Title1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Login
            // 
            this.btn_Login.BackColor = System.Drawing.Color.DimGray;
            this.btn_Login.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Login.FlatAppearance.BorderSize = 2;
            this.btn_Login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Login.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Login.ForeColor = System.Drawing.Color.White;
            this.btn_Login.Location = new System.Drawing.Point(640, 500);
            this.btn_Login.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Login.Name = "btn_Login";
            this.btn_Login.Size = new System.Drawing.Size(150, 90);
            this.btn_Login.TabIndex = 315;
            this.btn_Login.Text = "LOGIN";
            this.btn_Login.UseVisualStyleBackColor = false;
            this.btn_Login.Click += new System.EventHandler(this.btn_Login_Click);
            // 
            // btn_Ok
            // 
            this.btn_Ok.BackColor = System.Drawing.Color.DimGray;
            this.btn_Ok.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Ok.FlatAppearance.BorderSize = 2;
            this.btn_Ok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Ok.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Ok.ForeColor = System.Drawing.Color.White;
            this.btn_Ok.Location = new System.Drawing.Point(470, 500);
            this.btn_Ok.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Ok.Name = "btn_Ok";
            this.btn_Ok.Size = new System.Drawing.Size(150, 90);
            this.btn_Ok.TabIndex = 313;
            this.btn_Ok.Text = "CLOSE";
            this.btn_Ok.UseVisualStyleBackColor = false;
            this.btn_Ok.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // VwMsgLogin
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.btn_Login);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_Ok);
            this.Controls.Add(this.lbl_Title);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "VwMsgLogin";
            this.Size = new System.Drawing.Size(800, 600);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Login;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmb_Level;
        private System.Windows.Forms.Label lbl_Title1;
        private System.Windows.Forms.TextBox txt_Input;
        private System.Windows.Forms.Button btn_Change;
        private System.Windows.Forms.TextBox txt_New;
        private System.Windows.Forms.Label lbl_New;
        private System.Windows.Forms.Label lbl_Text;
        private System.Windows.Forms.Button btn_Ok;
    }
}
