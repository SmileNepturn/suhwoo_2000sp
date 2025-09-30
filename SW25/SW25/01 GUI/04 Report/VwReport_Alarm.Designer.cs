
namespace SW25.GUI
{
    partial class VwReport_Alarm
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
            this.pnl_Standby = new System.Windows.Forms.Panel();
            this.btn_Search = new SwComponent.ExButton();
            this.plt_Count = new ScottPlot.FormsPlot();
            this.dgv_View = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.dt_End = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.dt_Start = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.pnl_Standby.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_View)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_Standby
            // 
            this.pnl_Standby.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Standby.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_Standby.Controls.Add(this.btn_Search);
            this.pnl_Standby.Controls.Add(this.plt_Count);
            this.pnl_Standby.Controls.Add(this.dgv_View);
            this.pnl_Standby.Controls.Add(this.label1);
            this.pnl_Standby.Controls.Add(this.dt_End);
            this.pnl_Standby.Controls.Add(this.label4);
            this.pnl_Standby.Controls.Add(this.dt_Start);
            this.pnl_Standby.Controls.Add(this.label5);
            this.pnl_Standby.Location = new System.Drawing.Point(0, 0);
            this.pnl_Standby.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.pnl_Standby.Name = "pnl_Standby";
            this.pnl_Standby.Size = new System.Drawing.Size(1570, 920);
            this.pnl_Standby.TabIndex = 366;
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btn_Search.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Search.BorderWidth = 1;
            this.btn_Search.CornerMode = SwComponent.CornerMode.Round;
            this.btn_Search.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_Search.CornerRadius = 7;
            this.btn_Search.FlatAppearance.BorderSize = 0;
            this.btn_Search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Search.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Search.ForeColor = System.Drawing.Color.White;
            this.btn_Search.Location = new System.Drawing.Point(626, 10);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.PressColor = System.Drawing.Color.DarkGray;
            this.btn_Search.Size = new System.Drawing.Size(150, 75);
            this.btn_Search.TabIndex = 459;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // plt_Count
            // 
            this.plt_Count.Location = new System.Drawing.Point(1030, 100);
            this.plt_Count.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.plt_Count.Name = "plt_Count";
            this.plt_Count.Size = new System.Drawing.Size(539, 790);
            this.plt_Count.TabIndex = 371;
            // 
            // dgv_View
            // 
            this.dgv_View.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_View.Location = new System.Drawing.Point(10, 100);
            this.dgv_View.Name = "dgv_View";
            this.dgv_View.RowTemplate.Height = 23;
            this.dgv_View.Size = new System.Drawing.Size(1000, 790);
            this.dgv_View.TabIndex = 370;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(350, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(200, 20);
            this.label1.TabIndex = 369;
            this.label1.Text = "End Date";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // dt_End
            // 
            this.dt_End.CustomFormat = "yyyy-MM-dd";
            this.dt_End.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.dt_End.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_End.Location = new System.Drawing.Point(350, 55);
            this.dt_End.Name = "dt_End";
            this.dt_End.Size = new System.Drawing.Size(250, 30);
            this.dt_End.TabIndex = 368;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(70, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(200, 20);
            this.label4.TabIndex = 367;
            this.label4.Text = "Start Date";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // dt_Start
            // 
            this.dt_Start.CustomFormat = "yyyy-MM-dd";
            this.dt_Start.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.dt_Start.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_Start.Location = new System.Drawing.Point(70, 55);
            this.dt_Start.Name = "dt_Start";
            this.dt_Start.Size = new System.Drawing.Size(250, 30);
            this.dt_Start.TabIndex = 311;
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
            this.label5.Size = new System.Drawing.Size(450, 30);
            this.label5.TabIndex = 310;
            this.label5.Text = "Date";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // VwReport_Alarm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.pnl_Standby);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "VwReport_Alarm";
            this.Size = new System.Drawing.Size(1570, 920);
            this.pnl_Standby.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_View)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnl_Standby;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dt_Start;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dt_End;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgv_View;
        private ScottPlot.FormsPlot plt_Count;
        private SwComponent.ExButton btn_Search;
    }
}
