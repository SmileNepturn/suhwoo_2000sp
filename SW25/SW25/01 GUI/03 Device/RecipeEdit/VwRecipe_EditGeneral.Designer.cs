
namespace SW25.GUI.RecipeUI
{
    partial class VwRecipe_EditGeneral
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
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.txt_Heigth = new SwComponent.ExTextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.txt_Width = new SwComponent.ExTextBox();
            this.panel9 = new System.Windows.Forms.Panel();
            this.panel10 = new System.Windows.Forms.Panel();
            this.lbl_Group = new System.Windows.Forms.Label();
            this.label55 = new System.Windows.Forms.Label();
            this.panel11 = new System.Windows.Forms.Panel();
            this.lbl_Recipe = new System.Windows.Forms.Label();
            this.label56 = new System.Windows.Forms.Label();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel9.SuspendLayout();
            this.panel10.SuspendLayout();
            this.panel11.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.LightGray;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(154, 37);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(157, 30);
            this.label1.TabIndex = 311;
            this.label1.Text = "Name";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel3.Controls.Add(this.panel1);
            this.panel3.Location = new System.Drawing.Point(357, 33);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(670, 513);
            this.panel3.TabIndex = 3;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BackgroundImage = global::SW25.Properties.Resources.Recipe_General;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(10, 10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(654, 497);
            this.panel1.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(590, 181);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(67, 29);
            this.label2.TabIndex = 314;
            this.label2.Text = "Height\r\n";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(249, 443);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(80, 30);
            this.label3.TabIndex = 315;
            this.label3.Text = "Width";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label32);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Location = new System.Drawing.Point(5, 61);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(349, 200);
            this.panel2.TabIndex = 329;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(1, 70);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label4.Size = new System.Drawing.Size(310, 30);
            this.label4.TabIndex = 312;
            this.label4.Text = "The date the file was last saved.";
            // 
            // label32
            // 
            this.label32.BackColor = System.Drawing.Color.DimGray;
            this.label32.Dock = System.Windows.Forms.DockStyle.Top;
            this.label32.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label32.ForeColor = System.Drawing.Color.White;
            this.label32.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label32.Location = new System.Drawing.Point(0, 0);
            this.label32.Margin = new System.Windows.Forms.Padding(0);
            this.label32.Name = "label32";
            this.label32.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label32.Size = new System.Drawing.Size(349, 30);
            this.label32.TabIndex = 319;
            this.label32.Text = "INFORMATION";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(1, 37);
            this.label7.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label7.Size = new System.Drawing.Size(150, 30);
            this.label7.TabIndex = 310;
            this.label7.Text = "Last Modified Date";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel4.Controls.Add(this.label9);
            this.panel4.Controls.Add(this.label10);
            this.panel4.Controls.Add(this.panel3);
            this.panel4.Controls.Add(this.label20);
            this.panel4.Controls.Add(this.label21);
            this.panel4.Controls.Add(this.label22);
            this.panel4.Controls.Add(this.txt_Heigth);
            this.panel4.Controls.Add(this.label23);
            this.panel4.Controls.Add(this.label25);
            this.panel4.Controls.Add(this.txt_Width);
            this.panel4.Location = new System.Drawing.Point(369, 61);
            this.panel4.Margin = new System.Windows.Forms.Padding(0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1065, 642);
            this.panel4.TabIndex = 330;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.DimGray;
            this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label9.Location = new System.Drawing.Point(10, 140);
            this.label9.Margin = new System.Windows.Forms.Padding(0);
            this.label9.Name = "label9";
            this.label9.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label9.Size = new System.Drawing.Size(335, 30);
            this.label9.TabIndex = 320;
            this.label9.Text = "Vertical size based on the front of the equipment.";
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.DimGray;
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(10, 70);
            this.label10.Margin = new System.Windows.Forms.Padding(0);
            this.label10.Name = "label10";
            this.label10.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label10.Size = new System.Drawing.Size(344, 30);
            this.label10.TabIndex = 312;
            this.label10.Text = "Horizontal size based on the front of the equipment.";
            // 
            // label20
            // 
            this.label20.BackColor = System.Drawing.Color.Transparent;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label20.ForeColor = System.Drawing.Color.DimGray;
            this.label20.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label20.Location = new System.Drawing.Point(295, 107);
            this.label20.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(50, 30);
            this.label20.TabIndex = 313;
            this.label20.Text = "mm";
            this.label20.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label21
            // 
            this.label21.BackColor = System.Drawing.Color.Transparent;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label21.ForeColor = System.Drawing.Color.DimGray;
            this.label21.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label21.Location = new System.Drawing.Point(295, 37);
            this.label21.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(50, 30);
            this.label21.TabIndex = 313;
            this.label21.Text = "mm";
            this.label21.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label22
            // 
            this.label22.BackColor = System.Drawing.Color.DimGray;
            this.label22.Dock = System.Windows.Forms.DockStyle.Top;
            this.label22.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label22.ForeColor = System.Drawing.Color.White;
            this.label22.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label22.Location = new System.Drawing.Point(0, 0);
            this.label22.Margin = new System.Windows.Forms.Padding(0);
            this.label22.Name = "label22";
            this.label22.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label22.Size = new System.Drawing.Size(1065, 30);
            this.label22.TabIndex = 319;
            this.label22.Text = "STRIP";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Heigth
            // 
            this.txt_Heigth.ExMax = 250D;
            this.txt_Heigth.ExMin = 0D;
            this.txt_Heigth.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Heigth.ExType = SwComponent.ExTextBoxType.DOUBLE;
            this.txt_Heigth.ExWaterMark = "0";
            this.txt_Heigth.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_Heigth.ForeColor = System.Drawing.Color.Black;
            this.txt_Heigth.IsPadEditing = false;
            this.txt_Heigth.IsWaterMarkSuppressed = false;
            this.txt_Heigth.Location = new System.Drawing.Point(145, 107);
            this.txt_Heigth.Name = "txt_Heigth";
            this.txt_Heigth.Size = new System.Drawing.Size(150, 30);
            this.txt_Heigth.TabIndex = 311;
            this.txt_Heigth.Text = "0";
            this.txt_Heigth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label23
            // 
            this.label23.BackColor = System.Drawing.Color.Transparent;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label23.ForeColor = System.Drawing.Color.Black;
            this.label23.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label23.Location = new System.Drawing.Point(24, 37);
            this.label23.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label23.Name = "label23";
            this.label23.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label23.Size = new System.Drawing.Size(116, 30);
            this.label23.TabIndex = 310;
            this.label23.Text = "Width";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label25
            // 
            this.label25.BackColor = System.Drawing.Color.Transparent;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label25.ForeColor = System.Drawing.Color.Black;
            this.label25.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label25.Location = new System.Drawing.Point(24, 107);
            this.label25.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label25.Name = "label25";
            this.label25.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label25.Size = new System.Drawing.Size(116, 30);
            this.label25.TabIndex = 310;
            this.label25.Text = "Heigth";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_Width
            // 
            this.txt_Width.ExMax = 250D;
            this.txt_Width.ExMin = 0D;
            this.txt_Width.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Width.ExType = SwComponent.ExTextBoxType.DOUBLE;
            this.txt_Width.ExWaterMark = "0";
            this.txt_Width.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_Width.ForeColor = System.Drawing.Color.Black;
            this.txt_Width.IsPadEditing = false;
            this.txt_Width.IsWaterMarkSuppressed = false;
            this.txt_Width.Location = new System.Drawing.Point(145, 37);
            this.txt_Width.Name = "txt_Width";
            this.txt_Width.Size = new System.Drawing.Size(150, 30);
            this.txt_Width.TabIndex = 311;
            this.txt_Width.Text = "0";
            this.txt_Width.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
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
            // VwRecipe_EditGeneral
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.LightGray;
            this.Controls.Add(this.panel9);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel2);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwRecipe_EditGeneral";
            this.Size = new System.Drawing.Size(1440, 865);
            this.panel3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel9.ResumeLayout(false);
            this.panel10.ResumeLayout(false);
            this.panel11.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private SwComponent.ExTextBox txt_Heigth;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label25;
        private SwComponent.ExTextBox txt_Width;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Label lbl_Group;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Label lbl_Recipe;
        private System.Windows.Forms.Label label56;
    }
}
