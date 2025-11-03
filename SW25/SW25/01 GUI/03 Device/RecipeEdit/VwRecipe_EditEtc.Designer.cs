
namespace SW25.GUI.RecipeUI
{
    partial class VwRecipe_EditEtc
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.rdb_WhlLossEnable = new System.Windows.Forms.RadioButton();
            this.rdb_WhlLossDisable = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rdb_Laser = new System.Windows.Forms.RadioButton();
            this.rdb_Probe = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel9 = new System.Windows.Forms.Panel();
            this.panel10 = new System.Windows.Forms.Panel();
            this.lbl_Group = new System.Windows.Forms.Label();
            this.label55 = new System.Windows.Forms.Label();
            this.panel11 = new System.Windows.Forms.Panel();
            this.lbl_Recipe = new System.Windows.Forms.Label();
            this.label56 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel9.SuspendLayout();
            this.panel10.SuspendLayout();
            this.panel11.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(5, 61);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(760, 251);
            this.panel1.TabIndex = 326;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.rdb_WhlLossEnable);
            this.panel2.Controls.Add(this.rdb_WhlLossDisable);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(0, 130);
            this.panel2.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(760, 100);
            this.panel2.TabIndex = 321;
            // 
            // rdb_WhlLossEnable
            // 
            this.rdb_WhlLossEnable.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_WhlLossEnable.BackColor = System.Drawing.Color.LightGray;
            this.rdb_WhlLossEnable.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_WhlLossEnable.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGreen;
            this.rdb_WhlLossEnable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_WhlLossEnable.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_WhlLossEnable.Location = new System.Drawing.Point(655, 40);
            this.rdb_WhlLossEnable.Name = "rdb_WhlLossEnable";
            this.rdb_WhlLossEnable.Size = new System.Drawing.Size(95, 50);
            this.rdb_WhlLossEnable.TabIndex = 314;
            this.rdb_WhlLossEnable.Text = "Enable";
            this.rdb_WhlLossEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_WhlLossEnable.UseVisualStyleBackColor = false;
            // 
            // rdb_WhlLossDisable
            // 
            this.rdb_WhlLossDisable.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_WhlLossDisable.BackColor = System.Drawing.Color.LightGray;
            this.rdb_WhlLossDisable.Checked = true;
            this.rdb_WhlLossDisable.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_WhlLossDisable.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightCoral;
            this.rdb_WhlLossDisable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_WhlLossDisable.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_WhlLossDisable.Location = new System.Drawing.Point(550, 40);
            this.rdb_WhlLossDisable.Name = "rdb_WhlLossDisable";
            this.rdb_WhlLossDisable.Size = new System.Drawing.Size(95, 50);
            this.rdb_WhlLossDisable.TabIndex = 313;
            this.rdb_WhlLossDisable.TabStop = true;
            this.rdb_WhlLossDisable.Text = "Disable";
            this.rdb_WhlLossDisable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_WhlLossDisable.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(10, 40);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(535, 50);
            this.label3.TabIndex = 312;
            this.label3.Text = "Determines whether to apply the wheel loss generated after grinding to the calcul" +
    "ation of the starting height.";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(10, 10);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label5.Size = new System.Drawing.Size(200, 30);
            this.label5.TabIndex = 310;
            this.label5.Text = "Apply Wheel Loss";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.rdb_Laser);
            this.panel3.Controls.Add(this.rdb_Probe);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Location = new System.Drawing.Point(0, 30);
            this.panel3.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(760, 100);
            this.panel3.TabIndex = 320;
            // 
            // rdb_Laser
            // 
            this.rdb_Laser.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Laser.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Laser.Checked = true;
            this.rdb_Laser.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Laser.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGreen;
            this.rdb_Laser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Laser.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_Laser.Location = new System.Drawing.Point(655, 40);
            this.rdb_Laser.Name = "rdb_Laser";
            this.rdb_Laser.Size = new System.Drawing.Size(95, 50);
            this.rdb_Laser.TabIndex = 314;
            this.rdb_Laser.TabStop = true;
            this.rdb_Laser.Text = "Laser";
            this.rdb_Laser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Laser.UseVisualStyleBackColor = false;
            // 
            // rdb_Probe
            // 
            this.rdb_Probe.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Probe.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Probe.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Probe.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGreen;
            this.rdb_Probe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Probe.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_Probe.Location = new System.Drawing.Point(550, 40);
            this.rdb_Probe.Name = "rdb_Probe";
            this.rdb_Probe.Size = new System.Drawing.Size(95, 50);
            this.rdb_Probe.TabIndex = 313;
            this.rdb_Probe.Text = "Probe";
            this.rdb_Probe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Probe.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(10, 40);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(535, 50);
            this.label1.TabIndex = 312;
            this.label1.Text = "reference measuring instrument used to calculate the grinding start height.";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(10, 10);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(200, 30);
            this.label2.TabIndex = 310;
            this.label2.Text = "Reference Standard";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DimGray;
            this.label4.Dock = System.Windows.Forms.DockStyle.Top;
            this.label4.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label4.Size = new System.Drawing.Size(760, 30);
            this.label4.TabIndex = 318;
            this.label4.Text = "MEASURE OPTION";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel9
            // 
            this.panel9.BackColor = System.Drawing.Color.Azure;
            this.panel9.Controls.Add(this.panel10);
            this.panel9.Controls.Add(this.panel11);
            this.panel9.Location = new System.Drawing.Point(0, 0);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(1418, 55);
            this.panel9.TabIndex = 362;
            // 
            // panel10
            // 
            this.panel10.BackColor = System.Drawing.Color.LightGray;
            this.panel10.Controls.Add(this.lbl_Group);
            this.panel10.Controls.Add(this.label55);
            this.panel10.Location = new System.Drawing.Point(783, 0);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(315, 56);
            this.panel10.TabIndex = 388;
            // 
            // lbl_Group
            // 
            this.lbl_Group.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_Group.Font = new System.Drawing.Font("Arial", 12F);
            this.lbl_Group.ForeColor = System.Drawing.Color.Black;
            this.lbl_Group.Location = new System.Drawing.Point(110, 5);
            this.lbl_Group.Name = "lbl_Group";
            this.lbl_Group.Size = new System.Drawing.Size(197, 46);
            this.lbl_Group.TabIndex = 1;
            this.lbl_Group.Text = "Group";
            this.lbl_Group.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label55
            // 
            this.label55.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.label55.ForeColor = System.Drawing.Color.Black;
            this.label55.Location = new System.Drawing.Point(3, 5);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(97, 46);
            this.label55.TabIndex = 0;
            this.label55.Text = "Group";
            this.label55.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel11
            // 
            this.panel11.BackColor = System.Drawing.Color.LightGray;
            this.panel11.Controls.Add(this.lbl_Recipe);
            this.panel11.Controls.Add(this.label56);
            this.panel11.Location = new System.Drawing.Point(1103, 0);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(315, 56);
            this.panel11.TabIndex = 387;
            // 
            // lbl_Recipe
            // 
            this.lbl_Recipe.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_Recipe.Font = new System.Drawing.Font("Arial", 12F);
            this.lbl_Recipe.ForeColor = System.Drawing.Color.Black;
            this.lbl_Recipe.Location = new System.Drawing.Point(106, 5);
            this.lbl_Recipe.Name = "lbl_Recipe";
            this.lbl_Recipe.Size = new System.Drawing.Size(197, 46);
            this.lbl_Recipe.TabIndex = 1;
            this.lbl_Recipe.Text = "Recipe";
            this.lbl_Recipe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label56
            // 
            this.label56.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.label56.ForeColor = System.Drawing.Color.Black;
            this.label56.Location = new System.Drawing.Point(3, 5);
            this.label56.Name = "label56";
            this.label56.Size = new System.Drawing.Size(97, 46);
            this.label56.TabIndex = 0;
            this.label56.Text = "Name";
            this.label56.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // VwRecipe_EditEtc
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.LightGray;
            this.Controls.Add(this.panel9);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwRecipe_EditEtc";
            this.Size = new System.Drawing.Size(1418, 899);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel9.ResumeLayout(false);
            this.panel10.ResumeLayout(false);
            this.panel11.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rdb_Laser;
        private System.Windows.Forms.RadioButton rdb_Probe;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rdb_WhlLossEnable;
        private System.Windows.Forms.RadioButton rdb_WhlLossDisable;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Label lbl_Group;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Label lbl_Recipe;
        private System.Windows.Forms.Label label56;
    }
}
