
namespace SW25.GUI
{
    partial class VwSett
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
            this.btn_Recipe = new System.Windows.Forms.Button();
            this.btn_Wheel = new System.Windows.Forms.Button();
            this.btn_Spc = new System.Windows.Forms.Button();
            this.btn_Position = new System.Windows.Forms.Button();
            this.btn_Option = new System.Windows.Forms.Button();
            this.btn_Tool = new System.Windows.Forms.Button();
            this.btn_Io = new System.Windows.Forms.Button();
            this.btn_Master = new System.Windows.Forms.Button();
            this.btn_Error = new System.Windows.Forms.Button();
            this.btn_Table = new System.Windows.Forms.Button();
            this.btn_Mitn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_Recipe
            // 
            this.btn_Recipe.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Recipe.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Recipe.FlatAppearance.BorderSize = 0;
            this.btn_Recipe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Recipe.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Recipe.ForeColor = System.Drawing.Color.White;
            this.btn_Recipe.Location = new System.Drawing.Point(100, 100);
            this.btn_Recipe.Margin = new System.Windows.Forms.Padding(50, 50, 0, 0);
            this.btn_Recipe.Name = "btn_Recipe";
            this.btn_Recipe.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Recipe.Size = new System.Drawing.Size(200, 200);
            this.btn_Recipe.TabIndex = 2;
            this.btn_Recipe.Text = "RECIPE";
            this.btn_Recipe.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Recipe.UseVisualStyleBackColor = false;
            this.btn_Recipe.Click += new System.EventHandler(this.btn_Menu_Click);
            // 
            // btn_Wheel
            // 
            this.btn_Wheel.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Wheel.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Wheel.FlatAppearance.BorderSize = 0;
            this.btn_Wheel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Wheel.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Wheel.ForeColor = System.Drawing.Color.White;
            this.btn_Wheel.Location = new System.Drawing.Point(350, 100);
            this.btn_Wheel.Margin = new System.Windows.Forms.Padding(50, 50, 0, 0);
            this.btn_Wheel.Name = "btn_Wheel";
            this.btn_Wheel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Wheel.Size = new System.Drawing.Size(200, 200);
            this.btn_Wheel.TabIndex = 3;
            this.btn_Wheel.Text = "PAD";
            this.btn_Wheel.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Wheel.UseVisualStyleBackColor = false;
            this.btn_Wheel.Click += new System.EventHandler(this.btn_Menu_Click);
            // 
            // btn_Spc
            // 
            this.btn_Spc.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Spc.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Spc.FlatAppearance.BorderSize = 0;
            this.btn_Spc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Spc.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Spc.ForeColor = System.Drawing.Color.White;
            this.btn_Spc.Location = new System.Drawing.Point(350, 350);
            this.btn_Spc.Margin = new System.Windows.Forms.Padding(50, 50, 0, 0);
            this.btn_Spc.Name = "btn_Spc";
            this.btn_Spc.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Spc.Size = new System.Drawing.Size(200, 200);
            this.btn_Spc.TabIndex = 4;
            this.btn_Spc.Text = "SPC";
            this.btn_Spc.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Spc.UseVisualStyleBackColor = false;
            this.btn_Spc.Visible = false;
            this.btn_Spc.Click += new System.EventHandler(this.btn_Menu_Click);
            // 
            // btn_Position
            // 
            this.btn_Position.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_Position.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Position.FlatAppearance.BorderSize = 0;
            this.btn_Position.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Position.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Position.Location = new System.Drawing.Point(850, 350);
            this.btn_Position.Margin = new System.Windows.Forms.Padding(50, 50, 0, 0);
            this.btn_Position.Name = "btn_Position";
            this.btn_Position.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Position.Size = new System.Drawing.Size(200, 200);
            this.btn_Position.TabIndex = 6;
            this.btn_Position.Text = "POSITION";
            this.btn_Position.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Position.UseVisualStyleBackColor = false;
            this.btn_Position.Click += new System.EventHandler(this.btn_Menu_Click);
            // 
            // btn_Option
            // 
            this.btn_Option.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_Option.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Option.FlatAppearance.BorderSize = 0;
            this.btn_Option.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Option.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Option.Location = new System.Drawing.Point(850, 100);
            this.btn_Option.Margin = new System.Windows.Forms.Padding(50, 50, 0, 0);
            this.btn_Option.Name = "btn_Option";
            this.btn_Option.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Option.Size = new System.Drawing.Size(200, 200);
            this.btn_Option.TabIndex = 7;
            this.btn_Option.Text = "OPTIONS";
            this.btn_Option.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Option.UseVisualStyleBackColor = false;
            this.btn_Option.Click += new System.EventHandler(this.btn_Menu_Click);
            // 
            // btn_Tool
            // 
            this.btn_Tool.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_Tool.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Tool.FlatAppearance.BorderSize = 0;
            this.btn_Tool.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Tool.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Tool.Location = new System.Drawing.Point(1350, 350);
            this.btn_Tool.Margin = new System.Windows.Forms.Padding(50, 50, 0, 0);
            this.btn_Tool.Name = "btn_Tool";
            this.btn_Tool.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Tool.Size = new System.Drawing.Size(200, 200);
            this.btn_Tool.TabIndex = 8;
            this.btn_Tool.Text = "TOOLS";
            this.btn_Tool.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Tool.UseVisualStyleBackColor = false;
            this.btn_Tool.Click += new System.EventHandler(this.btn_Menu_Click);
            // 
            // btn_Io
            // 
            this.btn_Io.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_Io.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Io.FlatAppearance.BorderSize = 0;
            this.btn_Io.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Io.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Io.Location = new System.Drawing.Point(1600, 350);
            this.btn_Io.Margin = new System.Windows.Forms.Padding(50, 50, 0, 0);
            this.btn_Io.Name = "btn_Io";
            this.btn_Io.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Io.Size = new System.Drawing.Size(200, 200);
            this.btn_Io.TabIndex = 9;
            this.btn_Io.Text = "IO";
            this.btn_Io.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Io.UseVisualStyleBackColor = false;
            this.btn_Io.Click += new System.EventHandler(this.btn_Menu_Click);
            // 
            // btn_Master
            // 
            this.btn_Master.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Master.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Master.FlatAppearance.BorderSize = 0;
            this.btn_Master.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Master.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Master.ForeColor = System.Drawing.Color.White;
            this.btn_Master.Location = new System.Drawing.Point(100, 700);
            this.btn_Master.Margin = new System.Windows.Forms.Padding(50, 50, 0, 0);
            this.btn_Master.Name = "btn_Master";
            this.btn_Master.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Master.Size = new System.Drawing.Size(200, 200);
            this.btn_Master.TabIndex = 11;
            this.btn_Master.Text = "MASTER";
            this.btn_Master.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Master.UseVisualStyleBackColor = false;
            this.btn_Master.Click += new System.EventHandler(this.btn_Menu_Click);
            // 
            // btn_Error
            // 
            this.btn_Error.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_Error.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Error.FlatAppearance.BorderSize = 0;
            this.btn_Error.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Error.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Error.Location = new System.Drawing.Point(1100, 100);
            this.btn_Error.Margin = new System.Windows.Forms.Padding(50, 50, 0, 0);
            this.btn_Error.Name = "btn_Error";
            this.btn_Error.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Error.Size = new System.Drawing.Size(200, 200);
            this.btn_Error.TabIndex = 13;
            this.btn_Error.Text = "ERROR";
            this.btn_Error.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Error.UseVisualStyleBackColor = false;
            this.btn_Error.Click += new System.EventHandler(this.btn_Menu_Click);
            // 
            // btn_Table
            // 
            this.btn_Table.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_Table.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Table.FlatAppearance.BorderSize = 0;
            this.btn_Table.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Table.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Table.Location = new System.Drawing.Point(1100, 350);
            this.btn_Table.Margin = new System.Windows.Forms.Padding(50, 50, 0, 0);
            this.btn_Table.Name = "btn_Table";
            this.btn_Table.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Table.Size = new System.Drawing.Size(200, 200);
            this.btn_Table.TabIndex = 14;
            this.btn_Table.Text = "TABLE";
            this.btn_Table.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Table.UseVisualStyleBackColor = false;
            this.btn_Table.Click += new System.EventHandler(this.btn_Menu_Click);
            // 
            // btn_Mitn
            // 
            this.btn_Mitn.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_Mitn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Mitn.FlatAppearance.BorderSize = 0;
            this.btn_Mitn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Mitn.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Mitn.Location = new System.Drawing.Point(1600, 600);
            this.btn_Mitn.Margin = new System.Windows.Forms.Padding(50, 50, 0, 0);
            this.btn_Mitn.Name = "btn_Mitn";
            this.btn_Mitn.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Mitn.Size = new System.Drawing.Size(200, 200);
            this.btn_Mitn.TabIndex = 15;
            this.btn_Mitn.Text = "MAINTENANCE";
            this.btn_Mitn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Mitn.UseVisualStyleBackColor = false;
            this.btn_Mitn.Click += new System.EventHandler(this.btn_Menu_Click);
            // 
            // VwSett
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.btn_Mitn);
            this.Controls.Add(this.btn_Table);
            this.Controls.Add(this.btn_Error);
            this.Controls.Add(this.btn_Master);
            this.Controls.Add(this.btn_Io);
            this.Controls.Add(this.btn_Tool);
            this.Controls.Add(this.btn_Option);
            this.Controls.Add(this.btn_Position);
            this.Controls.Add(this.btn_Spc);
            this.Controls.Add(this.btn_Wheel);
            this.Controls.Add(this.btn_Recipe);
            this.DoubleBuffered = true;
            this.Name = "VwSett";
            this.Size = new System.Drawing.Size(1900, 940);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_Recipe;
        private System.Windows.Forms.Button btn_Wheel;
        private System.Windows.Forms.Button btn_Spc;
        private System.Windows.Forms.Button btn_Position;
        private System.Windows.Forms.Button btn_Option;
        private System.Windows.Forms.Button btn_Tool;
        private System.Windows.Forms.Button btn_Io;
        private System.Windows.Forms.Button btn_Master;
        private System.Windows.Forms.Button btn_Error;
        private System.Windows.Forms.Button btn_Table;
        private System.Windows.Forms.Button btn_Mitn;
    }
}
