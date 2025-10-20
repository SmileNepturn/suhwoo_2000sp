
namespace SW25.GUI.RecipeUI
{
    partial class VwRecipe_Edit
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnl_View = new System.Windows.Forms.Panel();
            this.rdb_Gen = new System.Windows.Forms.RadioButton();
            this.rdb_Grd = new System.Windows.Forms.RadioButton();
            this.rdb_Prb = new System.Windows.Forms.RadioButton();
            this.rdb_Etc = new System.Windows.Forms.RadioButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbl_Recipe = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbl_Group = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.rdb_Lsr = new System.Windows.Forms.RadioButton();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.radioButton6 = new System.Windows.Forms.RadioButton();
            this.exFlowLayoutPanel1 = new SwComponent.ExFlowLayoutPanel();
            this.radioButton7 = new System.Windows.Forms.RadioButton();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.exFlowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.pnl_View);
            this.panel1.Location = new System.Drawing.Point(140, 54);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1421, 1046);
            this.panel1.TabIndex = 191;
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.Transparent;
            this.pnl_View.Location = new System.Drawing.Point(0, 1);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1420, 865);
            this.pnl_View.TabIndex = 192;
            // 
            // rdb_Gen
            // 
            this.rdb_Gen.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Gen.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Gen.Checked = true;
            this.rdb_Gen.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Gen.FlatAppearance.BorderSize = 0;
            this.rdb_Gen.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Gen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Gen.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Gen.ForeColor = System.Drawing.Color.Black;
            this.rdb_Gen.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Gen.Location = new System.Drawing.Point(0, 0);
            this.rdb_Gen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.rdb_Gen.Name = "rdb_Gen";
            this.rdb_Gen.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Gen.Size = new System.Drawing.Size(120, 80);
            this.rdb_Gen.TabIndex = 187;
            this.rdb_Gen.TabStop = true;
            this.rdb_Gen.Tag = "1";
            this.rdb_Gen.Text = "GENERAL";
            this.rdb_Gen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Gen.UseVisualStyleBackColor = false;
            this.rdb_Gen.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Grd
            // 
            this.rdb_Grd.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Grd.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Grd.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Grd.FlatAppearance.BorderSize = 0;
            this.rdb_Grd.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Grd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Grd.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Grd.ForeColor = System.Drawing.Color.Black;
            this.rdb_Grd.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Grd.Location = new System.Drawing.Point(0, 100);
            this.rdb_Grd.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.rdb_Grd.Name = "rdb_Grd";
            this.rdb_Grd.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Grd.Size = new System.Drawing.Size(120, 80);
            this.rdb_Grd.TabIndex = 188;
            this.rdb_Grd.Tag = "1";
            this.rdb_Grd.Text = "GRIND";
            this.rdb_Grd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Grd.UseVisualStyleBackColor = false;
            this.rdb_Grd.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Prb
            // 
            this.rdb_Prb.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Prb.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Prb.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Prb.FlatAppearance.BorderSize = 0;
            this.rdb_Prb.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Prb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Prb.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Prb.ForeColor = System.Drawing.Color.Black;
            this.rdb_Prb.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Prb.Location = new System.Drawing.Point(0, 200);
            this.rdb_Prb.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.rdb_Prb.Name = "rdb_Prb";
            this.rdb_Prb.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Prb.Size = new System.Drawing.Size(120, 80);
            this.rdb_Prb.TabIndex = 189;
            this.rdb_Prb.Tag = "1";
            this.rdb_Prb.Text = "MEASURE\r\nPROBE";
            this.rdb_Prb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Prb.UseVisualStyleBackColor = false;
            this.rdb_Prb.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Etc
            // 
            this.rdb_Etc.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Etc.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Etc.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Etc.FlatAppearance.BorderSize = 0;
            this.rdb_Etc.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Etc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Etc.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Etc.ForeColor = System.Drawing.Color.Black;
            this.rdb_Etc.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Etc.Location = new System.Drawing.Point(0, 400);
            this.rdb_Etc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.rdb_Etc.Name = "rdb_Etc";
            this.rdb_Etc.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Etc.Size = new System.Drawing.Size(120, 80);
            this.rdb_Etc.TabIndex = 190;
            this.rdb_Etc.Tag = "1";
            this.rdb_Etc.Text = "ETC";
            this.rdb_Etc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Etc.UseVisualStyleBackColor = false;
            this.rdb_Etc.Visible = false;
            this.rdb_Etc.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightGray;
            this.panel2.Controls.Add(this.lbl_Recipe);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(1003, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(557, 50);
            this.panel2.TabIndex = 192;
            // 
            // lbl_Recipe
            // 
            this.lbl_Recipe.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_Recipe.Font = new System.Drawing.Font("Arial", 12F);
            this.lbl_Recipe.ForeColor = System.Drawing.Color.Black;
            this.lbl_Recipe.Location = new System.Drawing.Point(106, 5);
            this.lbl_Recipe.Name = "lbl_Recipe";
            this.lbl_Recipe.Size = new System.Drawing.Size(442, 40);
            this.lbl_Recipe.TabIndex = 1;
            this.lbl_Recipe.Text = "Recipe";
            this.lbl_Recipe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(0, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LightGray;
            this.panel3.Controls.Add(this.lbl_Group);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Location = new System.Drawing.Point(465, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(520, 50);
            this.panel3.TabIndex = 193;
            // 
            // lbl_Group
            // 
            this.lbl_Group.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_Group.Font = new System.Drawing.Font("Arial", 12F);
            this.lbl_Group.ForeColor = System.Drawing.Color.Black;
            this.lbl_Group.Location = new System.Drawing.Point(110, 5);
            this.lbl_Group.Name = "lbl_Group";
            this.lbl_Group.Size = new System.Drawing.Size(400, 40);
            this.lbl_Group.TabIndex = 1;
            this.lbl_Group.Text = "Group";
            this.lbl_Group.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(0, 5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 40);
            this.label4.TabIndex = 0;
            this.label4.Text = "Group";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // rdb_Lsr
            // 
            this.rdb_Lsr.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Lsr.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Lsr.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Lsr.FlatAppearance.BorderSize = 0;
            this.rdb_Lsr.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Lsr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Lsr.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Lsr.ForeColor = System.Drawing.Color.Black;
            this.rdb_Lsr.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Lsr.Location = new System.Drawing.Point(0, 300);
            this.rdb_Lsr.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.rdb_Lsr.Name = "rdb_Lsr";
            this.rdb_Lsr.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Lsr.Size = new System.Drawing.Size(120, 80);
            this.rdb_Lsr.TabIndex = 194;
            this.rdb_Lsr.Tag = "1";
            this.rdb_Lsr.Text = "MEASURE\r\nLASER";
            this.rdb_Lsr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Lsr.UseVisualStyleBackColor = false;
            this.rdb_Lsr.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.rdb_Gen);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Grd);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Prb);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Lsr);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Etc);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(20, 54);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(120, 393);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // radioButton6
            // 
            this.radioButton6.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton6.BackColor = System.Drawing.Color.DimGray;
            this.radioButton6.Checked = true;
            this.radioButton6.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.radioButton6.FlatAppearance.BorderSize = 0;
            this.radioButton6.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.radioButton6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioButton6.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.radioButton6.ForeColor = System.Drawing.Color.Black;
            this.radioButton6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radioButton6.Location = new System.Drawing.Point(0, 0);
            this.radioButton6.Margin = new System.Windows.Forms.Padding(0, 0, 5, 20);
            this.radioButton6.Name = "radioButton6";
            this.radioButton6.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.radioButton6.Size = new System.Drawing.Size(120, 50);
            this.radioButton6.TabIndex = 369;
            this.radioButton6.TabStop = true;
            this.radioButton6.Tag = "1";
            this.radioButton6.Text = "GENERAL";
            this.radioButton6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton6.UseVisualStyleBackColor = false;
            // 
            // exFlowLayoutPanel1
            // 
            this.exFlowLayoutPanel1.Controls.Add(this.radioButton6);
            this.exFlowLayoutPanel1.Controls.Add(this.radioButton7);
            this.exFlowLayoutPanel1.Location = new System.Drawing.Point(140, 7);
            this.exFlowLayoutPanel1.Name = "exFlowLayoutPanel1";
            this.exFlowLayoutPanel1.Size = new System.Drawing.Size(281, 50);
            this.exFlowLayoutPanel1.TabIndex = 370;
            // 
            // radioButton7
            // 
            this.radioButton7.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton7.BackColor = System.Drawing.Color.DimGray;
            this.radioButton7.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.radioButton7.FlatAppearance.BorderSize = 0;
            this.radioButton7.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.radioButton7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioButton7.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.radioButton7.ForeColor = System.Drawing.Color.Black;
            this.radioButton7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radioButton7.Location = new System.Drawing.Point(125, 0);
            this.radioButton7.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.radioButton7.Name = "radioButton7";
            this.radioButton7.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.radioButton7.Size = new System.Drawing.Size(120, 50);
            this.radioButton7.TabIndex = 370;
            this.radioButton7.Tag = "1";
            this.radioButton7.Text = "GENERAL";
            this.radioButton7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton7.UseVisualStyleBackColor = false;
            // 
            // VwRecipe_Edit
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Azure;
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.exFlowLayoutPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwRecipe_Edit";
            this.Size = new System.Drawing.Size(1570, 920);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.exFlowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RadioButton rdb_Gen;
        private System.Windows.Forms.RadioButton rdb_Grd;
        private System.Windows.Forms.RadioButton rdb_Prb;
        private System.Windows.Forms.RadioButton rdb_Etc;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbl_Recipe;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbl_Group;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton rdb_Lsr;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.RadioButton radioButton6;
        private SwComponent.ExFlowLayoutPanel exFlowLayoutPanel1;
        private System.Windows.Forms.RadioButton radioButton7;
    }
}
