
namespace SW25.PosUI
{
    partial class VwPosItem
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
            this.lbl_Label = new System.Windows.Forms.Label();
            this.btn_Get = new System.Windows.Forms.Button();
            this.btn_Mv = new System.Windows.Forms.Button();
            this.txt_Pos = new SwComponent.ExTextBox();
            this.SuspendLayout();
            // 
            // lbl_Label
            // 
            this.lbl_Label.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Label.ForeColor = System.Drawing.Color.Black;
            this.lbl_Label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Label.Location = new System.Drawing.Point(0, 0);
            this.lbl_Label.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_Label.Name = "lbl_Label";
            this.lbl_Label.Size = new System.Drawing.Size(300, 30);
            this.lbl_Label.TabIndex = 449;
            this.lbl_Label.Text = "Tool Setter Meets Probe";
            this.lbl_Label.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btn_Get
            // 
            this.btn_Get.BackColor = System.Drawing.Color.LightGray;
            this.btn_Get.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Get.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Get.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Get.ForeColor = System.Drawing.Color.Black;
            this.btn_Get.Location = new System.Drawing.Point(430, 0);
            this.btn_Get.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btn_Get.Name = "btn_Get";
            this.btn_Get.Size = new System.Drawing.Size(120, 30);
            this.btn_Get.TabIndex = 451;
            this.btn_Get.Text = "GET";
            this.btn_Get.UseVisualStyleBackColor = false;
            this.btn_Get.Click += new System.EventHandler(this.btn_Get_Click);
            // 
            // btn_Mv
            // 
            this.btn_Mv.BackColor = System.Drawing.Color.LightGray;
            this.btn_Mv.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Mv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Mv.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Mv.ForeColor = System.Drawing.Color.Black;
            this.btn_Mv.Location = new System.Drawing.Point(560, 0);
            this.btn_Mv.Margin = new System.Windows.Forms.Padding(0);
            this.btn_Mv.Name = "btn_Mv";
            this.btn_Mv.Size = new System.Drawing.Size(120, 30);
            this.btn_Mv.TabIndex = 452;
            this.btn_Mv.Text = "MOVE";
            this.btn_Mv.UseVisualStyleBackColor = false;
            this.btn_Mv.Click += new System.EventHandler(this.btn_Mv_Click);
            // 
            // txt_Pos
            // 
            this.txt_Pos.ExMax = 9999D;
            this.txt_Pos.ExMin = 0D;
            this.txt_Pos.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Pos.ExType = SwComponent.ExTextBoxType.DOUBLE;
            this.txt_Pos.ExWaterMark = null;
            this.txt_Pos.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.txt_Pos.ForeColor = System.Drawing.SystemColors.GrayText;
            this.txt_Pos.IsPadEditing = false;
            this.txt_Pos.IsWaterMarkSuppressed = false;
            this.txt_Pos.Location = new System.Drawing.Point(300, 0);
            this.txt_Pos.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txt_Pos.Name = "txt_Pos";
            this.txt_Pos.Size = new System.Drawing.Size(120, 30);
            this.txt_Pos.TabIndex = 450;
            this.txt_Pos.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // VwPosItem
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.lbl_Label);
            this.Controls.Add(this.txt_Pos);
            this.Controls.Add(this.btn_Get);
            this.Controls.Add(this.btn_Mv);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "VwPosItem";
            this.Size = new System.Drawing.Size(685, 40);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Label;
        private SwComponent.ExTextBox txt_Pos;
        private System.Windows.Forms.Button btn_Get;
        private System.Windows.Forms.Button btn_Mv;
    }
}
