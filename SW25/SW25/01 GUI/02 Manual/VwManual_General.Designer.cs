
namespace SW25.GUI
{
    partial class VwManual_General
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
            this.pnl_Base = new System.Windows.Forms.Panel();
            this.pnl_View = new System.Windows.Forms.Panel();
            this.exButton1 = new SwComponent.ExButton();
            this.exRadioButton2 = new SwComponent.ExRadioButton();
            this.exPanel1 = new SwComponent.ExPanel();
            this.exLabel1 = new SwComponent.ExLabel();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.pnl_Base.SuspendLayout();
            this.pnl_View.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.AntiqueWhite;
            this.pnl_Base.Controls.Add(this.pnl_View);
            this.pnl_Base.Location = new System.Drawing.Point(10, 10);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(1710, 920);
            this.pnl_Base.TabIndex = 0;
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.White;
            this.pnl_View.Controls.Add(this.exButton1);
            this.pnl_View.Controls.Add(this.exRadioButton2);
            this.pnl_View.Controls.Add(this.exPanel1);
            this.pnl_View.Controls.Add(this.exLabel1);
            this.pnl_View.Controls.Add(this.lbl_Name);
            this.pnl_View.Location = new System.Drawing.Point(0, 0);
            this.pnl_View.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1700, 920);
            this.pnl_View.TabIndex = 189;
            // 
            // exButton1
            // 
            this.exButton1.BackColor = System.Drawing.Color.LightGray;
            this.exButton1.BorderColor = System.Drawing.Color.DarkGray;
            this.exButton1.BorderWidth = 1;
            this.exButton1.CornerMode = SwComponent.CornerMode.Round;
            this.exButton1.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exButton1.CornerRadius = 7;
            this.exButton1.FlatAppearance.BorderSize = 0;
            this.exButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exButton1.Location = new System.Drawing.Point(21, 92);
            this.exButton1.Name = "exButton1";
            this.exButton1.PressColor = System.Drawing.Color.DarkGray;
            this.exButton1.Size = new System.Drawing.Size(182, 104);
            this.exButton1.TabIndex = 457;
            this.exButton1.Text = "exButton1";
            this.exButton1.UseVisualStyleBackColor = false;
            this.exButton1.Visible = false;
            // 
            // exRadioButton2
            // 
            this.exRadioButton2.Appearance = System.Windows.Forms.Appearance.Button;
            this.exRadioButton2.BackColor = System.Drawing.Color.Gainsboro;
            this.exRadioButton2.BorderColor = System.Drawing.Color.DarkGray;
            this.exRadioButton2.BorderWidth = 1;
            this.exRadioButton2.CornerMode = SwComponent.CornerMode.Round;
            this.exRadioButton2.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exRadioButton2.CornerRadius = 7;
            this.exRadioButton2.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.exRadioButton2.FlatAppearance.BorderSize = 0;
            this.exRadioButton2.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.exRadioButton2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.exRadioButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exRadioButton2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.exRadioButton2.ForeColor = System.Drawing.Color.Black;
            this.exRadioButton2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.exRadioButton2.Location = new System.Drawing.Point(47, 574);
            this.exRadioButton2.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.exRadioButton2.Name = "exRadioButton2";
            this.exRadioButton2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.exRadioButton2.ShowCheckMark = false;
            this.exRadioButton2.Size = new System.Drawing.Size(150, 78);
            this.exRadioButton2.TabIndex = 456;
            this.exRadioButton2.Text = "MASTER";
            this.exRadioButton2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.exRadioButton2.UseVisualStyleBackColor = false;
            this.exRadioButton2.Visible = false;
            // 
            // exPanel1
            // 
            this.exPanel1.BackColor = System.Drawing.SystemColors.Control;
            this.exPanel1.BorderColor = System.Drawing.Color.Black;
            this.exPanel1.BorderWidth = 1;
            this.exPanel1.CornerMode = SwComponent.CornerMode.Round;
            this.exPanel1.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exPanel1.CornerRadius = 12;
            this.exPanel1.DrawFill = true;
            this.exPanel1.ForeColor = System.Drawing.Color.Black;
            this.exPanel1.Location = new System.Drawing.Point(28, 342);
            this.exPanel1.Name = "exPanel1";
            this.exPanel1.Size = new System.Drawing.Size(175, 196);
            this.exPanel1.TabIndex = 454;
            this.exPanel1.Visible = false;
            // 
            // exLabel1
            // 
            this.exLabel1.BackColor = System.Drawing.SystemColors.Control;
            this.exLabel1.BorderColor = System.Drawing.Color.Black;
            this.exLabel1.BorderWidth = 1;
            this.exLabel1.CornerMode = SwComponent.CornerMode.Round;
            this.exLabel1.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exLabel1.CornerRadius = 7;
            this.exLabel1.DrawFill = true;
            this.exLabel1.ForeColor = System.Drawing.Color.Black;
            this.exLabel1.Location = new System.Drawing.Point(45, 222);
            this.exLabel1.Name = "exLabel1";
            this.exLabel1.Size = new System.Drawing.Size(100, 103);
            this.exLabel1.TabIndex = 453;
            this.exLabel1.Text = "exLabel1";
            this.exLabel1.Visible = false;
            // 
            // lbl_Name
            // 
            this.lbl_Name.BackColor = System.Drawing.Color.DarkOrange;
            this.lbl_Name.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Name.ForeColor = System.Drawing.Color.Black;
            this.lbl_Name.Location = new System.Drawing.Point(17, 9);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(200, 60);
            this.lbl_Name.TabIndex = 452;
            this.lbl_Name.Text = "General";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // VwManual_General
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnl_Base);
            this.DoubleBuffered = true;
            this.Name = "VwManual_General";
            this.Size = new System.Drawing.Size(1720, 920);
            this.pnl_Base.ResumeLayout(false);
            this.pnl_View.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.Label lbl_Name;
        private SwComponent.ExLabel exLabel1;
        private SwComponent.ExPanel exPanel1;
        private SwComponent.ExRadioButton exRadioButton2;
        private SwComponent.ExButton exButton1;
    }
}
