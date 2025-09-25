
namespace SW25.GUI
{
    partial class VwSystem_IODigital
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
            this.pnl_Out = new System.Windows.Forms.Panel();
            this.pnl_In = new System.Windows.Forms.Panel();
            this.exLabel1 = new SwComponent.ExLabel();
            this.exLabel2 = new SwComponent.ExLabel();
            this.SuspendLayout();
            // 
            // pnl_Out
            // 
            this.pnl_Out.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Out.Location = new System.Drawing.Point(790, 40);
            this.pnl_Out.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnl_Out.Name = "pnl_Out";
            this.pnl_Out.Size = new System.Drawing.Size(760, 850);
            this.pnl_Out.TabIndex = 189;
            // 
            // pnl_In
            // 
            this.pnl_In.BackColor = System.Drawing.Color.Transparent;
            this.pnl_In.Location = new System.Drawing.Point(10, 40);
            this.pnl_In.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnl_In.Name = "pnl_In";
            this.pnl_In.Size = new System.Drawing.Size(760, 850);
            this.pnl_In.TabIndex = 188;
            // 
            // exLabel1
            // 
            this.exLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.exLabel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.exLabel1.BorderWidth = 1;
            this.exLabel1.CornerMode = SwComponent.CornerMode.Bevel;
            this.exLabel1.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exLabel1.CornerRadius = 7;
            this.exLabel1.DrawFill = true;
            this.exLabel1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.exLabel1.ForeColor = System.Drawing.Color.Black;
            this.exLabel1.Location = new System.Drawing.Point(10, 10);
            this.exLabel1.Name = "exLabel1";
            this.exLabel1.Size = new System.Drawing.Size(636, 30);
            this.exLabel1.TabIndex = 192;
            this.exLabel1.Text = "INPUT";
            this.exLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // exLabel2
            // 
            this.exLabel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.exLabel2.BorderColor = System.Drawing.Color.Red;
            this.exLabel2.BorderWidth = 1;
            this.exLabel2.CornerMode = SwComponent.CornerMode.Bevel;
            this.exLabel2.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exLabel2.CornerRadius = 7;
            this.exLabel2.DrawFill = true;
            this.exLabel2.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.exLabel2.ForeColor = System.Drawing.Color.Black;
            this.exLabel2.Location = new System.Drawing.Point(790, 10);
            this.exLabel2.Name = "exLabel2";
            this.exLabel2.Size = new System.Drawing.Size(636, 30);
            this.exLabel2.TabIndex = 193;
            this.exLabel2.Text = "OUTPUT";
            this.exLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // VwSystem_IODigital
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.exLabel2);
            this.Controls.Add(this.exLabel1);
            this.Controls.Add(this.pnl_Out);
            this.Controls.Add(this.pnl_In);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSystem_IODigital";
            this.Size = new System.Drawing.Size(1570, 920);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnl_Out;
        private System.Windows.Forms.Panel pnl_In;
        private SwComponent.ExLabel exLabel1;
        private SwComponent.ExLabel exLabel2;
    }
}
