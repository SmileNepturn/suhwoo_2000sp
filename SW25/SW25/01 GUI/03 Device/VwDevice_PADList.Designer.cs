
namespace SW25.GUI
{
    partial class VwDevice_PADList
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
            this.btn_New = new System.Windows.Forms.Button();
            this.btn_Del = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btn_Apply = new System.Windows.Forms.Button();
            this.lbx_List = new SwComponent.ExListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_Copy = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnl_Summary = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_New
            // 
            this.btn_New.BackColor = System.Drawing.Color.LightGray;
            this.btn_New.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_New.FlatAppearance.BorderSize = 2;
            this.btn_New.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_New.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_New.ForeColor = System.Drawing.Color.Black;
            this.btn_New.Location = new System.Drawing.Point(480, 40);
            this.btn_New.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_New.Name = "btn_New";
            this.btn_New.Size = new System.Drawing.Size(160, 60);
            this.btn_New.TabIndex = 356;
            this.btn_New.Text = "NEW";
            this.btn_New.UseVisualStyleBackColor = false;
            this.btn_New.Click += new System.EventHandler(this.btn_New_Click);
            // 
            // btn_Del
            // 
            this.btn_Del.BackColor = System.Drawing.Color.LightGray;
            this.btn_Del.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Del.FlatAppearance.BorderSize = 2;
            this.btn_Del.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Del.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Del.ForeColor = System.Drawing.Color.Black;
            this.btn_Del.Location = new System.Drawing.Point(480, 180);
            this.btn_Del.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_Del.Name = "btn_Del";
            this.btn_Del.Size = new System.Drawing.Size(160, 60);
            this.btn_Del.TabIndex = 358;
            this.btn_Del.Text = "DELETE";
            this.btn_Del.UseVisualStyleBackColor = false;
            this.btn_Del.Click += new System.EventHandler(this.btn_Del_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.btn_Apply);
            this.panel3.Controls.Add(this.lbx_List);
            this.panel3.Controls.Add(this.btn_New);
            this.panel3.Controls.Add(this.btn_Del);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.btn_Copy);
            this.panel3.Location = new System.Drawing.Point(690, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(650, 890);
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
            // lbx_List
            // 
            this.lbx_List.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbx_List.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbx_List.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbx_List.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lbx_List.ExBorderColor = System.Drawing.Color.Gray;
            this.lbx_List.ExSelectedBackColor = System.Drawing.Color.Lime;
            this.lbx_List.ExSelectedForeColor = System.Drawing.Color.Black;
            this.lbx_List.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbx_List.FormattingEnabled = true;
            this.lbx_List.IntegralHeight = false;
            this.lbx_List.ItemHeight = 50;
            this.lbx_List.Location = new System.Drawing.Point(0, 30);
            this.lbx_List.Name = "lbx_List";
            this.lbx_List.Size = new System.Drawing.Size(467, 858);
            this.lbx_List.TabIndex = 311;
            this.lbx_List.SelectedIndexChanged += new System.EventHandler(this.lbx_List_SelectedIndexChanged);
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
            this.label3.Size = new System.Drawing.Size(648, 30);
            this.label3.TabIndex = 309;
            this.label3.Text = "List";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Copy
            // 
            this.btn_Copy.BackColor = System.Drawing.Color.LightGray;
            this.btn_Copy.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Copy.FlatAppearance.BorderSize = 2;
            this.btn_Copy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Copy.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Copy.ForeColor = System.Drawing.Color.Black;
            this.btn_Copy.Location = new System.Drawing.Point(480, 110);
            this.btn_Copy.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_Copy.Name = "btn_Copy";
            this.btn_Copy.Size = new System.Drawing.Size(160, 60);
            this.btn_Copy.TabIndex = 357;
            this.btn_Copy.Text = "SAVE AS";
            this.btn_Copy.UseVisualStyleBackColor = false;
            this.btn_Copy.Click += new System.EventHandler(this.btn_Copy_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.pnl_Summary);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(680, 890);
            this.panel1.TabIndex = 354;
            // 
            // pnl_Summary
            // 
            this.pnl_Summary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Summary.Location = new System.Drawing.Point(0, 30);
            this.pnl_Summary.Name = "pnl_Summary";
            this.pnl_Summary.Size = new System.Drawing.Size(680, 860);
            this.pnl_Summary.TabIndex = 310;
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
            this.label2.Size = new System.Drawing.Size(680, 30);
            this.label2.TabIndex = 309;
            this.label2.Text = "Summary";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // VwDevice_PADList
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Azure;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwDevice_PADList";
            this.Size = new System.Drawing.Size(1340, 890);
            this.panel3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_New;
        private System.Windows.Forms.Button btn_Del;
        private System.Windows.Forms.Panel panel3;
        private SwComponent.ExListBox lbx_List;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_Copy;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_Apply;
        private System.Windows.Forms.Panel pnl_Summary;
    }
}
