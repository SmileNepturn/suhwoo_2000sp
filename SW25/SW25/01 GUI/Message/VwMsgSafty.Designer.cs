
namespace SW25.MessageUI
{
    partial class VwMsgSafty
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
            this.btn_Ok = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_Key = new System.Windows.Forms.Label();
            this.lbl_Auto = new System.Windows.Forms.Label();
            this.ckb_Lock5 = new System.Windows.Forms.CheckBox();
            this.lbl_Lock5 = new System.Windows.Forms.Label();
            this.btn_AllUnlock = new System.Windows.Forms.Button();
            this.btn_AllLock = new System.Windows.Forms.Button();
            this.lbl_Jig1 = new System.Windows.Forms.Label();
            this.lbl_Jig2 = new System.Windows.Forms.Label();
            this.lbl_CoverR = new System.Windows.Forms.Label();
            this.lbl_CoverL = new System.Windows.Forms.Label();
            this.ckb_Lock4 = new System.Windows.Forms.CheckBox();
            this.lbl_Lock4 = new System.Windows.Forms.Label();
            this.ckb_Lock3 = new System.Windows.Forms.CheckBox();
            this.lbl_Lock3 = new System.Windows.Forms.Label();
            this.ckb_Lock2 = new System.Windows.Forms.CheckBox();
            this.lbl_Lock2 = new System.Windows.Forms.Label();
            this.ckb_Lock1 = new System.Windows.Forms.CheckBox();
            this.lbl_Lock1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Ok
            // 
            this.btn_Ok.BackColor = System.Drawing.Color.DimGray;
            this.btn_Ok.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Ok.FlatAppearance.BorderSize = 2;
            this.btn_Ok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Ok.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Ok.ForeColor = System.Drawing.Color.White;
            this.btn_Ok.Location = new System.Drawing.Point(1330, 790);
            this.btn_Ok.Margin = new System.Windows.Forms.Padding(20);
            this.btn_Ok.Name = "btn_Ok";
            this.btn_Ok.Size = new System.Drawing.Size(150, 90);
            this.btn_Ok.TabIndex = 313;
            this.btn_Ok.Text = "CLOSE";
            this.btn_Ok.UseVisualStyleBackColor = false;
            this.btn_Ok.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BackgroundImage = global::SW25.Properties.Resources.Safty;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel1.Controls.Add(this.lbl_Key);
            this.panel1.Controls.Add(this.lbl_Auto);
            this.panel1.Controls.Add(this.ckb_Lock5);
            this.panel1.Controls.Add(this.lbl_Lock5);
            this.panel1.Controls.Add(this.btn_AllUnlock);
            this.panel1.Controls.Add(this.btn_AllLock);
            this.panel1.Controls.Add(this.lbl_Jig1);
            this.panel1.Controls.Add(this.lbl_Jig2);
            this.panel1.Controls.Add(this.lbl_CoverR);
            this.panel1.Controls.Add(this.lbl_CoverL);
            this.panel1.Controls.Add(this.ckb_Lock4);
            this.panel1.Controls.Add(this.lbl_Lock4);
            this.panel1.Controls.Add(this.ckb_Lock3);
            this.panel1.Controls.Add(this.lbl_Lock3);
            this.panel1.Controls.Add(this.ckb_Lock2);
            this.panel1.Controls.Add(this.lbl_Lock2);
            this.panel1.Controls.Add(this.ckb_Lock1);
            this.panel1.Controls.Add(this.lbl_Lock1);
            this.panel1.Location = new System.Drawing.Point(20, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1460, 750);
            this.panel1.TabIndex = 314;
            // 
            // lbl_Key
            // 
            this.lbl_Key.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Key.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Key.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_Key.ForeColor = System.Drawing.Color.Black;
            this.lbl_Key.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Key.Location = new System.Drawing.Point(350, 403);
            this.lbl_Key.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Key.Name = "lbl_Key";
            this.lbl_Key.Size = new System.Drawing.Size(100, 50);
            this.lbl_Key.TabIndex = 396;
            this.lbl_Key.Text = "AUTO";
            this.lbl_Key.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Key.Click += new System.EventHandler(this.lbl_Key_Click);
            // 
            // lbl_Auto
            // 
            this.lbl_Auto.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Auto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Auto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Auto.ForeColor = System.Drawing.Color.Black;
            this.lbl_Auto.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Auto.Location = new System.Drawing.Point(760, 78);
            this.lbl_Auto.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lbl_Auto.Name = "lbl_Auto";
            this.lbl_Auto.Size = new System.Drawing.Size(157, 100);
            this.lbl_Auto.TabIndex = 395;
            this.lbl_Auto.Text = "AUTO MODE\r\nNOT ALLOWED";
            this.lbl_Auto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ckb_Lock5
            // 
            this.ckb_Lock5.Appearance = System.Windows.Forms.Appearance.Button;
            this.ckb_Lock5.BackColor = System.Drawing.Color.LightGray;
            this.ckb_Lock5.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.ckb_Lock5.FlatAppearance.BorderSize = 2;
            this.ckb_Lock5.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.ckb_Lock5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ckb_Lock5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.ckb_Lock5.Location = new System.Drawing.Point(570, 401);
            this.ckb_Lock5.Margin = new System.Windows.Forms.Padding(10, 20, 0, 0);
            this.ckb_Lock5.Name = "ckb_Lock5";
            this.ckb_Lock5.Size = new System.Drawing.Size(100, 64);
            this.ckb_Lock5.TabIndex = 394;
            this.ckb_Lock5.Tag = "5";
            this.ckb_Lock5.Text = "DOOR #5\r\nLOCK";
            this.ckb_Lock5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ckb_Lock5.UseVisualStyleBackColor = false;
            this.ckb_Lock5.Click += new System.EventHandler(this.ckb_Lock_Click);
            // 
            // lbl_Lock5
            // 
            this.lbl_Lock5.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Lock5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Lock5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_Lock5.ForeColor = System.Drawing.Color.Black;
            this.lbl_Lock5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Lock5.Location = new System.Drawing.Point(570, 470);
            this.lbl_Lock5.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Lock5.Name = "lbl_Lock5";
            this.lbl_Lock5.Size = new System.Drawing.Size(100, 50);
            this.lbl_Lock5.TabIndex = 393;
            this.lbl_Lock5.Text = "DOOR #5\r\nLOCK";
            this.lbl_Lock5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_AllUnlock
            // 
            this.btn_AllUnlock.BackColor = System.Drawing.Color.DimGray;
            this.btn_AllUnlock.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_AllUnlock.FlatAppearance.BorderSize = 0;
            this.btn_AllUnlock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AllUnlock.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_AllUnlock.ForeColor = System.Drawing.Color.White;
            this.btn_AllUnlock.Location = new System.Drawing.Point(620, 78);
            this.btn_AllUnlock.Margin = new System.Windows.Forms.Padding(20);
            this.btn_AllUnlock.Name = "btn_AllUnlock";
            this.btn_AllUnlock.Size = new System.Drawing.Size(100, 100);
            this.btn_AllUnlock.TabIndex = 392;
            this.btn_AllUnlock.Text = "ALL\r\nUNLOCK";
            this.btn_AllUnlock.UseVisualStyleBackColor = false;
            this.btn_AllUnlock.Click += new System.EventHandler(this.btn_AllUnlock_Click);
            // 
            // btn_AllLock
            // 
            this.btn_AllLock.BackColor = System.Drawing.Color.DimGray;
            this.btn_AllLock.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_AllLock.FlatAppearance.BorderSize = 0;
            this.btn_AllLock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AllLock.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_AllLock.ForeColor = System.Drawing.Color.White;
            this.btn_AllLock.Location = new System.Drawing.Point(480, 78);
            this.btn_AllLock.Margin = new System.Windows.Forms.Padding(20);
            this.btn_AllLock.Name = "btn_AllLock";
            this.btn_AllLock.Size = new System.Drawing.Size(100, 100);
            this.btn_AllLock.TabIndex = 391;
            this.btn_AllLock.Text = "ALL\r\nLOCK";
            this.btn_AllLock.UseVisualStyleBackColor = false;
            this.btn_AllLock.Click += new System.EventHandler(this.btn_AllLock_Click);
            // 
            // lbl_Jig1
            // 
            this.lbl_Jig1.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Jig1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Jig1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_Jig1.ForeColor = System.Drawing.Color.Black;
            this.lbl_Jig1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Jig1.Location = new System.Drawing.Point(5, 267);
            this.lbl_Jig1.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Jig1.Name = "lbl_Jig1";
            this.lbl_Jig1.Size = new System.Drawing.Size(100, 50);
            this.lbl_Jig1.TabIndex = 390;
            this.lbl_Jig1.Text = "JIG #1\r\nDETECT";
            this.lbl_Jig1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Jig2
            // 
            this.lbl_Jig2.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Jig2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Jig2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_Jig2.ForeColor = System.Drawing.Color.Black;
            this.lbl_Jig2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Jig2.Location = new System.Drawing.Point(68, 384);
            this.lbl_Jig2.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Jig2.Name = "lbl_Jig2";
            this.lbl_Jig2.Size = new System.Drawing.Size(100, 50);
            this.lbl_Jig2.TabIndex = 389;
            this.lbl_Jig2.Text = "JIG #2\r\nDETECT";
            this.lbl_Jig2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_CoverR
            // 
            this.lbl_CoverR.BackColor = System.Drawing.Color.LightGray;
            this.lbl_CoverR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_CoverR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_CoverR.ForeColor = System.Drawing.Color.Black;
            this.lbl_CoverR.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_CoverR.Location = new System.Drawing.Point(1310, 267);
            this.lbl_CoverR.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_CoverR.Name = "lbl_CoverR";
            this.lbl_CoverR.Size = new System.Drawing.Size(100, 50);
            this.lbl_CoverR.TabIndex = 388;
            this.lbl_CoverR.Text = "RIGHT COVER\r\nCLOSE";
            this.lbl_CoverR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_CoverL
            // 
            this.lbl_CoverL.BackColor = System.Drawing.Color.LightGray;
            this.lbl_CoverL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_CoverL.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_CoverL.ForeColor = System.Drawing.Color.Black;
            this.lbl_CoverL.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_CoverL.Location = new System.Drawing.Point(1036, 408);
            this.lbl_CoverL.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_CoverL.Name = "lbl_CoverL";
            this.lbl_CoverL.Size = new System.Drawing.Size(100, 50);
            this.lbl_CoverL.TabIndex = 387;
            this.lbl_CoverL.Text = "LEFT COVER\r\nCLOSE";
            this.lbl_CoverL.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ckb_Lock4
            // 
            this.ckb_Lock4.Appearance = System.Windows.Forms.Appearance.Button;
            this.ckb_Lock4.BackColor = System.Drawing.Color.LightGray;
            this.ckb_Lock4.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.ckb_Lock4.FlatAppearance.BorderSize = 2;
            this.ckb_Lock4.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.ckb_Lock4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ckb_Lock4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.ckb_Lock4.Location = new System.Drawing.Point(460, 279);
            this.ckb_Lock4.Margin = new System.Windows.Forms.Padding(10, 20, 0, 0);
            this.ckb_Lock4.Name = "ckb_Lock4";
            this.ckb_Lock4.Size = new System.Drawing.Size(100, 64);
            this.ckb_Lock4.TabIndex = 386;
            this.ckb_Lock4.Tag = "4";
            this.ckb_Lock4.Text = "DOOR #4\r\nLOCK";
            this.ckb_Lock4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ckb_Lock4.UseVisualStyleBackColor = false;
            this.ckb_Lock4.Click += new System.EventHandler(this.ckb_Lock_Click);
            // 
            // lbl_Lock4
            // 
            this.lbl_Lock4.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Lock4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Lock4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_Lock4.ForeColor = System.Drawing.Color.Black;
            this.lbl_Lock4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Lock4.Location = new System.Drawing.Point(460, 348);
            this.lbl_Lock4.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Lock4.Name = "lbl_Lock4";
            this.lbl_Lock4.Size = new System.Drawing.Size(100, 50);
            this.lbl_Lock4.TabIndex = 385;
            this.lbl_Lock4.Text = "DOOR #4\r\nLOCK";
            this.lbl_Lock4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ckb_Lock3
            // 
            this.ckb_Lock3.Appearance = System.Windows.Forms.Appearance.Button;
            this.ckb_Lock3.BackColor = System.Drawing.Color.LightGray;
            this.ckb_Lock3.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.ckb_Lock3.FlatAppearance.BorderSize = 2;
            this.ckb_Lock3.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.ckb_Lock3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ckb_Lock3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.ckb_Lock3.Location = new System.Drawing.Point(350, 279);
            this.ckb_Lock3.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.ckb_Lock3.Name = "ckb_Lock3";
            this.ckb_Lock3.Size = new System.Drawing.Size(100, 64);
            this.ckb_Lock3.TabIndex = 384;
            this.ckb_Lock3.Tag = "3";
            this.ckb_Lock3.Text = "DOOR #3\r\nLOCK";
            this.ckb_Lock3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ckb_Lock3.UseVisualStyleBackColor = false;
            this.ckb_Lock3.Click += new System.EventHandler(this.ckb_Lock_Click);
            // 
            // lbl_Lock3
            // 
            this.lbl_Lock3.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Lock3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Lock3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_Lock3.ForeColor = System.Drawing.Color.Black;
            this.lbl_Lock3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Lock3.Location = new System.Drawing.Point(350, 348);
            this.lbl_Lock3.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Lock3.Name = "lbl_Lock3";
            this.lbl_Lock3.Size = new System.Drawing.Size(100, 50);
            this.lbl_Lock3.TabIndex = 383;
            this.lbl_Lock3.Text = "DOOR #3 \r\nLOCK";
            this.lbl_Lock3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ckb_Lock2
            // 
            this.ckb_Lock2.Appearance = System.Windows.Forms.Appearance.Button;
            this.ckb_Lock2.BackColor = System.Drawing.Color.LightGray;
            this.ckb_Lock2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.ckb_Lock2.FlatAppearance.BorderSize = 2;
            this.ckb_Lock2.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.ckb_Lock2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ckb_Lock2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.ckb_Lock2.Location = new System.Drawing.Point(313, 143);
            this.ckb_Lock2.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.ckb_Lock2.Name = "ckb_Lock2";
            this.ckb_Lock2.Size = new System.Drawing.Size(100, 64);
            this.ckb_Lock2.TabIndex = 382;
            this.ckb_Lock2.Tag = "2";
            this.ckb_Lock2.Text = "DOOR #2\r\nLOCK";
            this.ckb_Lock2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ckb_Lock2.UseVisualStyleBackColor = false;
            this.ckb_Lock2.Click += new System.EventHandler(this.ckb_Lock_Click);
            // 
            // lbl_Lock2
            // 
            this.lbl_Lock2.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Lock2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Lock2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_Lock2.ForeColor = System.Drawing.Color.Black;
            this.lbl_Lock2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Lock2.Location = new System.Drawing.Point(313, 212);
            this.lbl_Lock2.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Lock2.Name = "lbl_Lock2";
            this.lbl_Lock2.Size = new System.Drawing.Size(100, 50);
            this.lbl_Lock2.TabIndex = 381;
            this.lbl_Lock2.Text = "DOOR #2\r\nLOCK";
            this.lbl_Lock2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ckb_Lock1
            // 
            this.ckb_Lock1.Appearance = System.Windows.Forms.Appearance.Button;
            this.ckb_Lock1.BackColor = System.Drawing.Color.LightGray;
            this.ckb_Lock1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.ckb_Lock1.FlatAppearance.BorderSize = 2;
            this.ckb_Lock1.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.ckb_Lock1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ckb_Lock1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.ckb_Lock1.Location = new System.Drawing.Point(193, 143);
            this.ckb_Lock1.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.ckb_Lock1.Name = "ckb_Lock1";
            this.ckb_Lock1.Size = new System.Drawing.Size(100, 64);
            this.ckb_Lock1.TabIndex = 380;
            this.ckb_Lock1.Tag = "1";
            this.ckb_Lock1.Text = "DOOR #1\r\nLOCK";
            this.ckb_Lock1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ckb_Lock1.UseVisualStyleBackColor = false;
            this.ckb_Lock1.Click += new System.EventHandler(this.ckb_Lock_Click);
            // 
            // lbl_Lock1
            // 
            this.lbl_Lock1.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Lock1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Lock1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_Lock1.ForeColor = System.Drawing.Color.Black;
            this.lbl_Lock1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Lock1.Location = new System.Drawing.Point(193, 212);
            this.lbl_Lock1.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Lock1.Name = "lbl_Lock1";
            this.lbl_Lock1.Size = new System.Drawing.Size(100, 50);
            this.lbl_Lock1.TabIndex = 379;
            this.lbl_Lock1.Text = "DOOR #1\r\nLOCK";
            this.lbl_Lock1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // VwMsgSafty
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_Ok);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "VwMsgSafty";
            this.Size = new System.Drawing.Size(1500, 900);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_Ok;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox ckb_Lock1;
        private System.Windows.Forms.Label lbl_Lock1;
        private System.Windows.Forms.Label lbl_Jig1;
        private System.Windows.Forms.Label lbl_Jig2;
        private System.Windows.Forms.Label lbl_CoverR;
        private System.Windows.Forms.Label lbl_CoverL;
        private System.Windows.Forms.CheckBox ckb_Lock4;
        private System.Windows.Forms.Label lbl_Lock4;
        private System.Windows.Forms.CheckBox ckb_Lock3;
        private System.Windows.Forms.Label lbl_Lock3;
        private System.Windows.Forms.CheckBox ckb_Lock2;
        private System.Windows.Forms.Label lbl_Lock2;
        private System.Windows.Forms.Button btn_AllUnlock;
        private System.Windows.Forms.Button btn_AllLock;
        private System.Windows.Forms.CheckBox ckb_Lock5;
        private System.Windows.Forms.Label lbl_Lock5;
        private System.Windows.Forms.Label lbl_Auto;
        private System.Windows.Forms.Label lbl_Key;
    }
}
