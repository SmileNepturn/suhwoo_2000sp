
namespace SW25.GUI
{
    partial class VwDevice_PosBase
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.rdb_Dim1 = new System.Windows.Forms.RadioButton();
            this.rdb_Stage1 = new System.Windows.Forms.RadioButton();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_Save = new System.Windows.Forms.Button();
            this.rdb_Stage2 = new System.Windows.Forms.RadioButton();
            this.panel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.Transparent;
            this.pnl_View.Location = new System.Drawing.Point(10, 10);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1410, 880);
            this.pnl_View.TabIndex = 192;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.pnl_View);
            this.panel1.Location = new System.Drawing.Point(130, 10);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 3, 10, 10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1430, 900);
            this.panel1.TabIndex = 193;
            // 
            // rdb_Dim1
            // 
            this.rdb_Dim1.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Dim1.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Dim1.Checked = true;
            this.rdb_Dim1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Dim1.FlatAppearance.BorderSize = 0;
            this.rdb_Dim1.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Dim1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Dim1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Dim1.ForeColor = System.Drawing.Color.Black;
            this.rdb_Dim1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Dim1.Location = new System.Drawing.Point(0, 0);
            this.rdb_Dim1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.rdb_Dim1.Name = "rdb_Dim1";
            this.rdb_Dim1.Size = new System.Drawing.Size(120, 85);
            this.rdb_Dim1.TabIndex = 192;
            this.rdb_Dim1.TabStop = true;
            this.rdb_Dim1.Tag = "1";
            this.rdb_Dim1.Text = "Dimension";
            this.rdb_Dim1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Dim1.UseVisualStyleBackColor = false;
            this.rdb_Dim1.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Stage1
            // 
            this.rdb_Stage1.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Stage1.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Stage1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Stage1.FlatAppearance.BorderSize = 0;
            this.rdb_Stage1.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Stage1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Stage1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Stage1.ForeColor = System.Drawing.Color.Black;
            this.rdb_Stage1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Stage1.Location = new System.Drawing.Point(0, 90);
            this.rdb_Stage1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.rdb_Stage1.Name = "rdb_Stage1";
            this.rdb_Stage1.Size = new System.Drawing.Size(120, 85);
            this.rdb_Stage1.TabIndex = 353;
            this.rdb_Stage1.Tag = "1";
            this.rdb_Stage1.Text = "Stage 1";
            this.rdb_Stage1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Stage1.UseVisualStyleBackColor = false;
            this.rdb_Stage1.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.rdb_Dim1);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Stage1);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Stage2);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(120, 800);
            this.flowLayoutPanel1.TabIndex = 194;
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Save.FlatAppearance.BorderSize = 2;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.btn_Save.ForeColor = System.Drawing.Color.Black;
            this.btn_Save.Location = new System.Drawing.Point(10, 815);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(117, 85);
            this.btn_Save.TabIndex = 352;
            this.btn_Save.Text = "SAVE";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // rdb_Stage2
            // 
            this.rdb_Stage2.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Stage2.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Stage2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Stage2.FlatAppearance.BorderSize = 0;
            this.rdb_Stage2.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Stage2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Stage2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Stage2.ForeColor = System.Drawing.Color.Black;
            this.rdb_Stage2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Stage2.Location = new System.Drawing.Point(0, 180);
            this.rdb_Stage2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.rdb_Stage2.Name = "rdb_Stage2";
            this.rdb_Stage2.Size = new System.Drawing.Size(120, 85);
            this.rdb_Stage2.TabIndex = 354;
            this.rdb_Stage2.Tag = "1";
            this.rdb_Stage2.Text = "Stage 2";
            this.rdb_Stage2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Stage2.UseVisualStyleBackColor = false;
            this.rdb_Stage2.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // VwDevice_PosBase
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwDevice_PosBase";
            this.Size = new System.Drawing.Size(1570, 920);
            this.panel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rdb_Dim1;
        private System.Windows.Forms.RadioButton rdb_Stage1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.RadioButton rdb_Stage2;
    }
}
