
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnl_Out = new System.Windows.Forms.Panel();
            this.pnl_In = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Red;
            this.label2.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(1450, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(200, 30);
            this.label2.TabIndex = 191;
            this.label2.Text = "OUTPUT";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Lime;
            this.label1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(620, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(200, 30);
            this.label1.TabIndex = 190;
            this.label1.Text = "INPUT";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_Out
            // 
            this.pnl_Out.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Out.Location = new System.Drawing.Point(840, 40);
            this.pnl_Out.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnl_Out.Name = "pnl_Out";
            this.pnl_Out.Size = new System.Drawing.Size(810, 850);
            this.pnl_Out.TabIndex = 189;
            // 
            // pnl_In
            // 
            this.pnl_In.BackColor = System.Drawing.Color.Transparent;
            this.pnl_In.Location = new System.Drawing.Point(10, 40);
            this.pnl_In.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnl_In.Name = "pnl_In";
            this.pnl_In.Size = new System.Drawing.Size(810, 850);
            this.pnl_In.TabIndex = 188;
            // 
            // VwSett_IoIO
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pnl_Out);
            this.Controls.Add(this.pnl_In);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSett_IoIO";
            this.Size = new System.Drawing.Size(1660, 900);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnl_Out;
        private System.Windows.Forms.Panel pnl_In;
    }
}
