
namespace SW25.GUI
{
    partial class VwDevice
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
            this.pnl_View = new System.Windows.Forms.Panel();
            this.pnl_SubMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.rdb_Recipe = new SwComponent.ExRadioButton();
            this.rdb_Pad = new SwComponent.ExRadioButton();
            this.rdb_SystemPos = new SwComponent.ExRadioButton();
            this.rdb_BasePos = new SwComponent.ExRadioButton();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.pnl_SubMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.White;
            this.pnl_View.Location = new System.Drawing.Point(160, 0);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1700, 920);
            this.pnl_View.TabIndex = 195;
            // 
            // pnl_SubMenu
            // 
            this.pnl_SubMenu.BackColor = System.Drawing.Color.Transparent;
            this.pnl_SubMenu.Controls.Add(this.lbl_Name);
            this.pnl_SubMenu.Controls.Add(this.rdb_Recipe);
            this.pnl_SubMenu.Controls.Add(this.rdb_Pad);
            this.pnl_SubMenu.Controls.Add(this.rdb_SystemPos);
            this.pnl_SubMenu.Controls.Add(this.rdb_BasePos);
            this.pnl_SubMenu.Location = new System.Drawing.Point(10, 10);
            this.pnl_SubMenu.Name = "pnl_SubMenu";
            this.pnl_SubMenu.Size = new System.Drawing.Size(150, 920);
            this.pnl_SubMenu.TabIndex = 194;
            // 
            // lbl_Name
            // 
            this.lbl_Name.BackColor = System.Drawing.Color.DarkOrange;
            this.lbl_Name.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Name.ForeColor = System.Drawing.Color.Black;
            this.lbl_Name.Location = new System.Drawing.Point(3, 0);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(139, 40);
            this.lbl_Name.TabIndex = 453;
            this.lbl_Name.Text = "DEVICE";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rdb_Recipe
            // 
            this.rdb_Recipe.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Recipe.BackColor = System.Drawing.Color.Gray;
            this.rdb_Recipe.BorderColor = System.Drawing.Color.Black;
            this.rdb_Recipe.BorderWidth = 0;
            this.rdb_Recipe.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Recipe.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Recipe.CornerRadius = 5;
            this.rdb_Recipe.FlatAppearance.BorderSize = 0;
            this.rdb_Recipe.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Recipe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Recipe.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Recipe.ForeColor = System.Drawing.Color.Black;
            this.rdb_Recipe.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Recipe.Location = new System.Drawing.Point(0, 50);
            this.rdb_Recipe.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Recipe.Name = "rdb_Recipe";
            this.rdb_Recipe.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Recipe.Size = new System.Drawing.Size(150, 60);
            this.rdb_Recipe.TabIndex = 187;
            this.rdb_Recipe.TabStop = true;
            this.rdb_Recipe.Text = "RECIPE";
            this.rdb_Recipe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Recipe.UseVisualStyleBackColor = false;
            this.rdb_Recipe.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Pad
            // 
            this.rdb_Pad.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Pad.BackColor = System.Drawing.Color.Gray;
            this.rdb_Pad.BorderColor = System.Drawing.Color.Black;
            this.rdb_Pad.BorderWidth = 0;
            this.rdb_Pad.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Pad.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Pad.CornerRadius = 5;
            this.rdb_Pad.FlatAppearance.BorderSize = 0;
            this.rdb_Pad.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Pad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Pad.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Pad.ForeColor = System.Drawing.Color.Black;
            this.rdb_Pad.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Pad.Location = new System.Drawing.Point(0, 120);
            this.rdb_Pad.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Pad.Name = "rdb_Pad";
            this.rdb_Pad.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Pad.Size = new System.Drawing.Size(150, 60);
            this.rdb_Pad.TabIndex = 188;
            this.rdb_Pad.TabStop = true;
            this.rdb_Pad.Text = "PAD";
            this.rdb_Pad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Pad.UseVisualStyleBackColor = false;
            this.rdb_Pad.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_SystemPos
            // 
            this.rdb_SystemPos.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_SystemPos.BackColor = System.Drawing.Color.Gray;
            this.rdb_SystemPos.BorderColor = System.Drawing.Color.Black;
            this.rdb_SystemPos.BorderWidth = 0;
            this.rdb_SystemPos.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_SystemPos.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_SystemPos.CornerRadius = 5;
            this.rdb_SystemPos.FlatAppearance.BorderSize = 0;
            this.rdb_SystemPos.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_SystemPos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_SystemPos.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_SystemPos.ForeColor = System.Drawing.Color.Black;
            this.rdb_SystemPos.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_SystemPos.Location = new System.Drawing.Point(0, 190);
            this.rdb_SystemPos.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_SystemPos.Name = "rdb_SystemPos";
            this.rdb_SystemPos.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_SystemPos.Size = new System.Drawing.Size(150, 60);
            this.rdb_SystemPos.TabIndex = 455;
            this.rdb_SystemPos.TabStop = true;
            this.rdb_SystemPos.Text = "SYSTEM POS";
            this.rdb_SystemPos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_SystemPos.UseVisualStyleBackColor = false;
            this.rdb_SystemPos.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_BasePos
            // 
            this.rdb_BasePos.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_BasePos.BackColor = System.Drawing.Color.Gray;
            this.rdb_BasePos.BorderColor = System.Drawing.Color.Black;
            this.rdb_BasePos.BorderWidth = 0;
            this.rdb_BasePos.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_BasePos.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_BasePos.CornerRadius = 5;
            this.rdb_BasePos.FlatAppearance.BorderSize = 0;
            this.rdb_BasePos.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_BasePos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_BasePos.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_BasePos.ForeColor = System.Drawing.Color.Black;
            this.rdb_BasePos.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_BasePos.Location = new System.Drawing.Point(0, 260);
            this.rdb_BasePos.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_BasePos.Name = "rdb_BasePos";
            this.rdb_BasePos.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_BasePos.Size = new System.Drawing.Size(150, 60);
            this.rdb_BasePos.TabIndex = 456;
            this.rdb_BasePos.TabStop = true;
            this.rdb_BasePos.Text = "BASE POS";
            this.rdb_BasePos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_BasePos.UseVisualStyleBackColor = false;
            this.rdb_BasePos.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // VwDevice
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DimGray;
            this.Controls.Add(this.pnl_View);
            this.Controls.Add(this.pnl_SubMenu);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwDevice";
            this.Size = new System.Drawing.Size(1730, 920);
            this.pnl_SubMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.FlowLayoutPanel pnl_SubMenu;
        private SwComponent.ExRadioButton rdb_Recipe;
        private SwComponent.ExRadioButton rdb_Pad;
        private System.Windows.Forms.Label lbl_Name;
        private SwComponent.ExRadioButton rdb_SystemPos;
        private SwComponent.ExRadioButton rdb_BasePos;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
    }
}
