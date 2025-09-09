
namespace SW25.GUI.RecipeUI
{
    partial class VwSett_RcpLst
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
            this.btn_RNew = new System.Windows.Forms.Button();
            this.btn_RDel = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btn_Apply = new System.Windows.Forms.Button();
            this.lbx_Recipe = new SwComponent.ExListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_RCopy = new System.Windows.Forms.Button();
            this.btn_GNew = new System.Windows.Forms.Button();
            this.btn_GDel = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbx_Group = new SwComponent.ExListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_GCopy = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pnl_Summary = new System.Windows.Forms.Panel();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_RNew
            // 
            this.btn_RNew.BackColor = System.Drawing.Color.LightGray;
            this.btn_RNew.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_RNew.FlatAppearance.BorderSize = 2;
            this.btn_RNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_RNew.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_RNew.ForeColor = System.Drawing.Color.Black;
            this.btn_RNew.Location = new System.Drawing.Point(480, 40);
            this.btn_RNew.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_RNew.Name = "btn_RNew";
            this.btn_RNew.Size = new System.Drawing.Size(160, 60);
            this.btn_RNew.TabIndex = 356;
            this.btn_RNew.Text = "NEW";
            this.btn_RNew.UseVisualStyleBackColor = false;
            this.btn_RNew.Click += new System.EventHandler(this.btn_RNew_Click);
            // 
            // btn_RDel
            // 
            this.btn_RDel.BackColor = System.Drawing.Color.LightGray;
            this.btn_RDel.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_RDel.FlatAppearance.BorderSize = 2;
            this.btn_RDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_RDel.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_RDel.ForeColor = System.Drawing.Color.Black;
            this.btn_RDel.Location = new System.Drawing.Point(480, 180);
            this.btn_RDel.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_RDel.Name = "btn_RDel";
            this.btn_RDel.Size = new System.Drawing.Size(160, 60);
            this.btn_RDel.TabIndex = 358;
            this.btn_RDel.Text = "DELETE";
            this.btn_RDel.UseVisualStyleBackColor = false;
            this.btn_RDel.Click += new System.EventHandler(this.btn_RDel_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.btn_Apply);
            this.panel3.Controls.Add(this.lbx_Recipe);
            this.panel3.Controls.Add(this.btn_RNew);
            this.panel3.Controls.Add(this.btn_RDel);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.btn_RCopy);
            this.panel3.Location = new System.Drawing.Point(1010, 260);
            this.panel3.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(650, 640);
            this.panel3.TabIndex = 359;
            // 
            // btn_Apply
            // 
            this.btn_Apply.BackColor = System.Drawing.Color.LightGray;
            this.btn_Apply.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Apply.FlatAppearance.BorderSize = 2;
            this.btn_Apply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Apply.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Apply.ForeColor = System.Drawing.Color.Black;
            this.btn_Apply.Location = new System.Drawing.Point(480, 420);
            this.btn_Apply.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_Apply.Name = "btn_Apply";
            this.btn_Apply.Size = new System.Drawing.Size(160, 60);
            this.btn_Apply.TabIndex = 360;
            this.btn_Apply.Text = "APPLY";
            this.btn_Apply.UseVisualStyleBackColor = false;
            this.btn_Apply.Click += new System.EventHandler(this.btn_Apply_Click);
            // 
            // lbx_Recipe
            // 
            this.lbx_Recipe.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbx_Recipe.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbx_Recipe.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbx_Recipe.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lbx_Recipe.ExBorderColor = System.Drawing.Color.Gray;
            this.lbx_Recipe.ExSelectedBackColor = System.Drawing.Color.Lime;
            this.lbx_Recipe.ExSelectedForeColor = System.Drawing.Color.Black;
            this.lbx_Recipe.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbx_Recipe.FormattingEnabled = true;
            this.lbx_Recipe.IntegralHeight = false;
            this.lbx_Recipe.ItemHeight = 50;
            this.lbx_Recipe.Location = new System.Drawing.Point(0, 30);
            this.lbx_Recipe.Name = "lbx_Recipe";
            this.lbx_Recipe.Size = new System.Drawing.Size(467, 610);
            this.lbx_Recipe.TabIndex = 311;
            this.lbx_Recipe.SelectedIndexChanged += new System.EventHandler(this.lbx_Recipe_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(650, 30);
            this.label3.TabIndex = 309;
            this.label3.Text = "Recipe";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_RCopy
            // 
            this.btn_RCopy.BackColor = System.Drawing.Color.LightGray;
            this.btn_RCopy.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_RCopy.FlatAppearance.BorderSize = 2;
            this.btn_RCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_RCopy.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_RCopy.ForeColor = System.Drawing.Color.Black;
            this.btn_RCopy.Location = new System.Drawing.Point(480, 110);
            this.btn_RCopy.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_RCopy.Name = "btn_RCopy";
            this.btn_RCopy.Size = new System.Drawing.Size(160, 60);
            this.btn_RCopy.TabIndex = 357;
            this.btn_RCopy.Text = "SAVE AS";
            this.btn_RCopy.UseVisualStyleBackColor = false;
            this.btn_RCopy.Click += new System.EventHandler(this.btn_RCopy_Click);
            // 
            // btn_GNew
            // 
            this.btn_GNew.BackColor = System.Drawing.Color.LightGray;
            this.btn_GNew.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_GNew.FlatAppearance.BorderSize = 2;
            this.btn_GNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GNew.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_GNew.ForeColor = System.Drawing.Color.Black;
            this.btn_GNew.Location = new System.Drawing.Point(480, 40);
            this.btn_GNew.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_GNew.Name = "btn_GNew";
            this.btn_GNew.Size = new System.Drawing.Size(160, 60);
            this.btn_GNew.TabIndex = 351;
            this.btn_GNew.Text = "NEW";
            this.btn_GNew.UseVisualStyleBackColor = false;
            this.btn_GNew.Click += new System.EventHandler(this.btn_GNew_Click);
            // 
            // btn_GDel
            // 
            this.btn_GDel.BackColor = System.Drawing.Color.LightGray;
            this.btn_GDel.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_GDel.FlatAppearance.BorderSize = 2;
            this.btn_GDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GDel.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_GDel.ForeColor = System.Drawing.Color.Black;
            this.btn_GDel.Location = new System.Drawing.Point(480, 180);
            this.btn_GDel.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_GDel.Name = "btn_GDel";
            this.btn_GDel.Size = new System.Drawing.Size(160, 60);
            this.btn_GDel.TabIndex = 353;
            this.btn_GDel.Text = "DELETE";
            this.btn_GDel.UseVisualStyleBackColor = false;
            this.btn_GDel.Click += new System.EventHandler(this.btn_GDel_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.lbx_Group);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.btn_GNew);
            this.panel2.Controls.Add(this.btn_GCopy);
            this.panel2.Controls.Add(this.btn_GDel);
            this.panel2.Location = new System.Drawing.Point(1010, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(650, 250);
            this.panel2.TabIndex = 355;
            // 
            // lbx_Group
            // 
            this.lbx_Group.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbx_Group.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbx_Group.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbx_Group.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lbx_Group.ExBorderColor = System.Drawing.Color.Gray;
            this.lbx_Group.ExSelectedBackColor = System.Drawing.Color.Lime;
            this.lbx_Group.ExSelectedForeColor = System.Drawing.Color.Black;
            this.lbx_Group.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbx_Group.FormattingEnabled = true;
            this.lbx_Group.IntegralHeight = false;
            this.lbx_Group.ItemHeight = 50;
            this.lbx_Group.Location = new System.Drawing.Point(0, 30);
            this.lbx_Group.Name = "lbx_Group";
            this.lbx_Group.Size = new System.Drawing.Size(467, 220);
            this.lbx_Group.TabIndex = 310;
            this.lbx_Group.SelectedIndexChanged += new System.EventHandler(this.lbx_Group_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(650, 30);
            this.label1.TabIndex = 309;
            this.label1.Text = "Group";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_GCopy
            // 
            this.btn_GCopy.BackColor = System.Drawing.Color.LightGray;
            this.btn_GCopy.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_GCopy.FlatAppearance.BorderSize = 2;
            this.btn_GCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GCopy.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_GCopy.ForeColor = System.Drawing.Color.Black;
            this.btn_GCopy.Location = new System.Drawing.Point(480, 110);
            this.btn_GCopy.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_GCopy.Name = "btn_GCopy";
            this.btn_GCopy.Size = new System.Drawing.Size(160, 60);
            this.btn_GCopy.TabIndex = 352;
            this.btn_GCopy.Text = "SAVE AS";
            this.btn_GCopy.UseVisualStyleBackColor = false;
            this.btn_GCopy.Click += new System.EventHandler(this.btn_GCopy_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.pnl_Summary);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1000, 900);
            this.panel1.TabIndex = 354;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(1000, 30);
            this.label2.TabIndex = 309;
            this.label2.Text = "Summary";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_Summary
            // 
            this.pnl_Summary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Summary.Location = new System.Drawing.Point(0, 30);
            this.pnl_Summary.Name = "pnl_Summary";
            this.pnl_Summary.Size = new System.Drawing.Size(1000, 870);
            this.pnl_Summary.TabIndex = 311;
            // 
            // VwSett_RcpLst
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Azure;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSett_RcpLst";
            this.Size = new System.Drawing.Size(1660, 900);
            this.panel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_RNew;
        private System.Windows.Forms.Button btn_RDel;
        private System.Windows.Forms.Panel panel3;
        private SwComponent.ExListBox lbx_Recipe;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_RCopy;
        private System.Windows.Forms.Button btn_GNew;
        private System.Windows.Forms.Button btn_GDel;
        private System.Windows.Forms.Panel panel2;
        private SwComponent.ExListBox lbx_Group;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_GCopy;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_Apply;
        private System.Windows.Forms.Panel pnl_Summary;
    }
}
