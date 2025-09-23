
namespace SW25.GUI
{
    partial class VwMain_GrdPrb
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
            this.btn_Mea = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pnl_Key = new System.Windows.Forms.FlowLayoutPanel();
            this.label48 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbl_Ttv = new System.Windows.Forms.Label();
            this.lbl_Avg = new System.Windows.Forms.Label();
            this.lbl_Max = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lbl_Min = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.pnl_Point = new SwComponent.ExMeasurePanel();
            this.lbl_Tact = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Mea
            // 
            this.btn_Mea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btn_Mea.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Mea.FlatAppearance.BorderSize = 0;
            this.btn_Mea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Mea.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Mea.ForeColor = System.Drawing.Color.White;
            this.btn_Mea.Image = global::SW25.Properties.Resources.strip_measure;
            this.btn_Mea.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Mea.Location = new System.Drawing.Point(1360, 10);
            this.btn_Mea.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Mea.Name = "btn_Mea";
            this.btn_Mea.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Mea.Size = new System.Drawing.Size(190, 120);
            this.btn_Mea.TabIndex = 374;
            this.btn_Mea.Text = "MEASURE STRIP";
            this.btn_Mea.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Mea.UseVisualStyleBackColor = false;
            this.btn_Mea.Click += new System.EventHandler(this.btn_Mea_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.pnl_Key);
            this.panel2.Controls.Add(this.label48);
            this.panel2.Location = new System.Drawing.Point(1045, 10);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(300, 570);
            this.panel2.TabIndex = 377;
            // 
            // pnl_Key
            // 
            this.pnl_Key.AutoScroll = true;
            this.pnl_Key.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Key.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.pnl_Key.Location = new System.Drawing.Point(0, 30);
            this.pnl_Key.Name = "pnl_Key";
            this.pnl_Key.Size = new System.Drawing.Size(300, 540);
            this.pnl_Key.TabIndex = 312;
            // 
            // label48
            // 
            this.label48.BackColor = System.Drawing.Color.DimGray;
            this.label48.Dock = System.Windows.Forms.DockStyle.Top;
            this.label48.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label48.ForeColor = System.Drawing.Color.White;
            this.label48.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label48.Location = new System.Drawing.Point(0, 0);
            this.label48.Name = "label48";
            this.label48.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label48.Size = new System.Drawing.Size(300, 30);
            this.label48.TabIndex = 311;
            this.label48.Text = "LIST";
            this.label48.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.lbl_Tact);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.lbl_Ttv);
            this.panel3.Controls.Add(this.lbl_Avg);
            this.panel3.Controls.Add(this.lbl_Max);
            this.panel3.Controls.Add(this.label14);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.lbl_Min);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.label38);
            this.panel3.Location = new System.Drawing.Point(1045, 595);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(300, 220);
            this.panel3.TabIndex = 380;
            // 
            // lbl_Ttv
            // 
            this.lbl_Ttv.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Ttv.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Ttv.ForeColor = System.Drawing.Color.Black;
            this.lbl_Ttv.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Ttv.Location = new System.Drawing.Point(150, 145);
            this.lbl_Ttv.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Ttv.Name = "lbl_Ttv";
            this.lbl_Ttv.Size = new System.Drawing.Size(135, 30);
            this.lbl_Ttv.TabIndex = 342;
            this.lbl_Ttv.Text = "-";
            this.lbl_Ttv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Avg
            // 
            this.lbl_Avg.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Avg.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Avg.ForeColor = System.Drawing.Color.Black;
            this.lbl_Avg.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Avg.Location = new System.Drawing.Point(150, 110);
            this.lbl_Avg.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Avg.Name = "lbl_Avg";
            this.lbl_Avg.Size = new System.Drawing.Size(135, 30);
            this.lbl_Avg.TabIndex = 340;
            this.lbl_Avg.Text = "-";
            this.lbl_Avg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Max
            // 
            this.lbl_Max.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Max.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Max.ForeColor = System.Drawing.Color.Black;
            this.lbl_Max.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Max.Location = new System.Drawing.Point(150, 40);
            this.lbl_Max.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Max.Name = "lbl_Max";
            this.lbl_Max.Size = new System.Drawing.Size(135, 30);
            this.lbl_Max.TabIndex = 338;
            this.lbl_Max.Text = "-";
            this.lbl_Max.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.DarkGray;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label14.Location = new System.Drawing.Point(10, 145);
            this.label14.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label14.Name = "label14";
            this.label14.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label14.Size = new System.Drawing.Size(135, 30);
            this.label14.TabIndex = 336;
            this.label14.Text = "TTV";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.DarkGray;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label12.Location = new System.Drawing.Point(10, 110);
            this.label12.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label12.Name = "label12";
            this.label12.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label12.Size = new System.Drawing.Size(135, 30);
            this.label12.TabIndex = 335;
            this.label12.Text = "Avg";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.LightGreen;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label11.Location = new System.Drawing.Point(10, 40);
            this.label11.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label11.Name = "label11";
            this.label11.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label11.Size = new System.Drawing.Size(135, 30);
            this.label11.TabIndex = 334;
            this.label11.Text = "Max";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Min
            // 
            this.lbl_Min.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Min.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Min.ForeColor = System.Drawing.Color.Black;
            this.lbl_Min.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Min.Location = new System.Drawing.Point(150, 75);
            this.lbl_Min.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Min.Name = "lbl_Min";
            this.lbl_Min.Size = new System.Drawing.Size(135, 30);
            this.lbl_Min.TabIndex = 333;
            this.lbl_Min.Text = "-";
            this.lbl_Min.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Orange;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label9.Location = new System.Drawing.Point(10, 75);
            this.label9.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label9.Name = "label9";
            this.label9.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label9.Size = new System.Drawing.Size(135, 30);
            this.label9.TabIndex = 331;
            this.label9.Text = "Min";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label38
            // 
            this.label38.BackColor = System.Drawing.Color.DimGray;
            this.label38.Dock = System.Windows.Forms.DockStyle.Top;
            this.label38.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label38.ForeColor = System.Drawing.Color.White;
            this.label38.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label38.Location = new System.Drawing.Point(0, 0);
            this.label38.Name = "label38";
            this.label38.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label38.Size = new System.Drawing.Size(300, 30);
            this.label38.TabIndex = 311;
            this.label38.Text = "RESULT";
            this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_Point
            // 
            this.pnl_Point.BackColor = System.Drawing.Color.White;
            this.pnl_Point.Cursor = System.Windows.Forms.Cursors.Cross;
            this.pnl_Point.ExAntiAlias = true;
            this.pnl_Point.ExLabelFormat = "{0:0.###}";
            this.pnl_Point.ExLabelOffsetX = 8;
            this.pnl_Point.ExLabelOffsetY = -8;
            this.pnl_Point.ExReadOnly = true;
            this.pnl_Point.ExShowLabels = true;
            this.pnl_Point.Location = new System.Drawing.Point(230, 15);
            this.pnl_Point.Name = "pnl_Point";
            this.pnl_Point.Size = new System.Drawing.Size(800, 800);
            this.pnl_Point.TabIndex = 375;
            // 
            // lbl_Tact
            // 
            this.lbl_Tact.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Tact.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Tact.ForeColor = System.Drawing.Color.Black;
            this.lbl_Tact.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Tact.Location = new System.Drawing.Point(150, 180);
            this.lbl_Tact.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Tact.Name = "lbl_Tact";
            this.lbl_Tact.Size = new System.Drawing.Size(135, 30);
            this.lbl_Tact.TabIndex = 344;
            this.lbl_Tact.Text = "-";
            this.lbl_Tact.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DarkGray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(10, 180);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label2.Size = new System.Drawing.Size(135, 30);
            this.label2.TabIndex = 343;
            this.label2.Text = "Tact Time";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // VwMain_GrdPrb
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnl_Point);
            this.Controls.Add(this.btn_Mea);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwMain_GrdPrb";
            this.Size = new System.Drawing.Size(1560, 830);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_Mea;
        private SwComponent.ExMeasurePanel pnl_Point;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.FlowLayoutPanel pnl_Key;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbl_Ttv;
        private System.Windows.Forms.Label lbl_Avg;
        private System.Windows.Forms.Label lbl_Max;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lbl_Min;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Label lbl_Tact;
        private System.Windows.Forms.Label label2;
    }
}
