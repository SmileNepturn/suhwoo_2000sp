
namespace SW25
{
    partial class FmMain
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

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FmMain));
            this.pnl_Top = new System.Windows.Forms.Panel();
            this.lbl_StateStandAlone = new SwComponent.ExLabel();
            this.lbl_StateVirtualGrind = new SwComponent.ExLabel();
            this.lbl_StateDryrun = new SwComponent.ExLabel();
            this.lbl_StateVirtualMachine = new SwComponent.ExLabel();
            this.lbl_Gem_Connection = new System.Windows.Forms.Label();
            this.lbl_Gem_Control = new System.Windows.Forms.Label();
            this.lbl_Sub = new System.Windows.Forms.Label();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.lbl_Ver = new System.Windows.Forms.Label();
            this.lbl_State = new System.Windows.Forms.Label();
            this.lbl_Level = new System.Windows.Forms.Label();
            this.rdb_Sett = new System.Windows.Forms.RadioButton();
            this.rdb_Main = new System.Windows.Forms.RadioButton();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.pnl_Base = new System.Windows.Forms.Panel();
            this.tmrShutdown = new System.Windows.Forms.Timer(this.components);
            this.tmrUpdate = new System.Windows.Forms.Timer(this.components);
            this.btn_Login = new System.Windows.Forms.Button();
            this.lbl_MainLogo = new System.Windows.Forms.Label();
            this.pnl_Top.SuspendLayout();
            this.pnl_Base.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Top
            // 
            this.pnl_Top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.pnl_Top.Controls.Add(this.lbl_StateStandAlone);
            this.pnl_Top.Controls.Add(this.lbl_StateVirtualGrind);
            this.pnl_Top.Controls.Add(this.lbl_StateDryrun);
            this.pnl_Top.Controls.Add(this.lbl_StateVirtualMachine);
            this.pnl_Top.Controls.Add(this.lbl_Gem_Connection);
            this.pnl_Top.Controls.Add(this.lbl_Gem_Control);
            this.pnl_Top.Controls.Add(this.lbl_Sub);
            this.pnl_Top.Controls.Add(this.lbl_Date);
            this.pnl_Top.Controls.Add(this.lbl_Ver);
            this.pnl_Top.Controls.Add(this.btn_Login);
            this.pnl_Top.Controls.Add(this.lbl_MainLogo);
            this.pnl_Top.Controls.Add(this.lbl_State);
            this.pnl_Top.Location = new System.Drawing.Point(10, 10);
            this.pnl_Top.Name = "pnl_Top";
            this.pnl_Top.Size = new System.Drawing.Size(1900, 110);
            this.pnl_Top.TabIndex = 1;
            // 
            // lbl_StateStandAlone
            // 
            this.lbl_StateStandAlone.BackColor = System.Drawing.Color.Aqua;
            this.lbl_StateStandAlone.BorderColor = System.Drawing.Color.Maroon;
            this.lbl_StateStandAlone.BorderWidth = 1;
            this.lbl_StateStandAlone.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_StateStandAlone.CornerOption = SwComponent.CornerOption.TopLeft;
            this.lbl_StateStandAlone.CornerRadius = 5;
            this.lbl_StateStandAlone.DrawFill = true;
            this.lbl_StateStandAlone.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_StateStandAlone.ForeColor = System.Drawing.Color.Black;
            this.lbl_StateStandAlone.Location = new System.Drawing.Point(216, 55);
            this.lbl_StateStandAlone.Name = "lbl_StateStandAlone";
            this.lbl_StateStandAlone.Size = new System.Drawing.Size(150, 25);
            this.lbl_StateStandAlone.TabIndex = 13;
            this.lbl_StateStandAlone.Text = "Stand Alone";
            this.lbl_StateStandAlone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_StateVirtualGrind
            // 
            this.lbl_StateVirtualGrind.BackColor = System.Drawing.Color.Aqua;
            this.lbl_StateVirtualGrind.BorderColor = System.Drawing.Color.Maroon;
            this.lbl_StateVirtualGrind.BorderWidth = 1;
            this.lbl_StateVirtualGrind.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_StateVirtualGrind.CornerOption = SwComponent.CornerOption.TopLeft;
            this.lbl_StateVirtualGrind.CornerRadius = 5;
            this.lbl_StateVirtualGrind.DrawFill = true;
            this.lbl_StateVirtualGrind.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_StateVirtualGrind.ForeColor = System.Drawing.Color.Black;
            this.lbl_StateVirtualGrind.Location = new System.Drawing.Point(216, 29);
            this.lbl_StateVirtualGrind.Name = "lbl_StateVirtualGrind";
            this.lbl_StateVirtualGrind.Size = new System.Drawing.Size(150, 25);
            this.lbl_StateVirtualGrind.TabIndex = 12;
            this.lbl_StateVirtualGrind.Text = "Virtual Grinding";
            this.lbl_StateVirtualGrind.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_StateDryrun
            // 
            this.lbl_StateDryrun.BackColor = System.Drawing.Color.Aqua;
            this.lbl_StateDryrun.BorderColor = System.Drawing.Color.Maroon;
            this.lbl_StateDryrun.BorderWidth = 1;
            this.lbl_StateDryrun.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_StateDryrun.CornerOption = SwComponent.CornerOption.TopLeft;
            this.lbl_StateDryrun.CornerRadius = 5;
            this.lbl_StateDryrun.DrawFill = true;
            this.lbl_StateDryrun.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_StateDryrun.ForeColor = System.Drawing.Color.Black;
            this.lbl_StateDryrun.Location = new System.Drawing.Point(216, 3);
            this.lbl_StateDryrun.Name = "lbl_StateDryrun";
            this.lbl_StateDryrun.Size = new System.Drawing.Size(150, 25);
            this.lbl_StateDryrun.TabIndex = 11;
            this.lbl_StateDryrun.Text = "Dry-Run Mode";
            this.lbl_StateDryrun.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_StateVirtualMachine
            // 
            this.lbl_StateVirtualMachine.BackColor = System.Drawing.Color.Aqua;
            this.lbl_StateVirtualMachine.BorderColor = System.Drawing.Color.Maroon;
            this.lbl_StateVirtualMachine.BorderWidth = 1;
            this.lbl_StateVirtualMachine.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_StateVirtualMachine.CornerOption = SwComponent.CornerOption.TopLeft;
            this.lbl_StateVirtualMachine.CornerRadius = 5;
            this.lbl_StateVirtualMachine.DrawFill = true;
            this.lbl_StateVirtualMachine.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_StateVirtualMachine.ForeColor = System.Drawing.Color.Black;
            this.lbl_StateVirtualMachine.Location = new System.Drawing.Point(216, 81);
            this.lbl_StateVirtualMachine.Name = "lbl_StateVirtualMachine";
            this.lbl_StateVirtualMachine.Size = new System.Drawing.Size(150, 25);
            this.lbl_StateVirtualMachine.TabIndex = 10;
            this.lbl_StateVirtualMachine.Text = "Virtual Machine";
            this.lbl_StateVirtualMachine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Gem_Connection
            // 
            this.lbl_Gem_Connection.BackColor = System.Drawing.Color.LightCoral;
            this.lbl_Gem_Connection.Font = new System.Drawing.Font("Arial Black", 9F);
            this.lbl_Gem_Connection.Location = new System.Drawing.Point(1536, 72);
            this.lbl_Gem_Connection.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lbl_Gem_Connection.Name = "lbl_Gem_Connection";
            this.lbl_Gem_Connection.Size = new System.Drawing.Size(149, 28);
            this.lbl_Gem_Connection.TabIndex = 8;
            this.lbl_Gem_Connection.Text = "Disconnected";
            this.lbl_Gem_Connection.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Gem_Control
            // 
            this.lbl_Gem_Control.BackColor = System.Drawing.Color.LightCoral;
            this.lbl_Gem_Control.Font = new System.Drawing.Font("Arial Black", 9F);
            this.lbl_Gem_Control.Location = new System.Drawing.Point(1536, 41);
            this.lbl_Gem_Control.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lbl_Gem_Control.Name = "lbl_Gem_Control";
            this.lbl_Gem_Control.Size = new System.Drawing.Size(149, 28);
            this.lbl_Gem_Control.TabIndex = 9;
            this.lbl_Gem_Control.Text = "Offline";
            this.lbl_Gem_Control.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Sub
            // 
            this.lbl_Sub.BackColor = System.Drawing.Color.Orange;
            this.lbl_Sub.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Sub.ForeColor = System.Drawing.Color.Black;
            this.lbl_Sub.Location = new System.Drawing.Point(710, 80);
            this.lbl_Sub.Name = "lbl_Sub";
            this.lbl_Sub.Size = new System.Drawing.Size(500, 20);
            this.lbl_Sub.TabIndex = 7;
            this.lbl_Sub.Text = "IDLE";
            this.lbl_Sub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Date
            // 
            this.lbl_Date.BackColor = System.Drawing.Color.White;
            this.lbl_Date.Font = new System.Drawing.Font("Arial Black", 9F);
            this.lbl_Date.Location = new System.Drawing.Point(1536, 10);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(149, 28);
            this.lbl_Date.TabIndex = 0;
            this.lbl_Date.Text = "2025-04-02 16:12:00";
            this.lbl_Date.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Ver
            // 
            this.lbl_Ver.BackColor = System.Drawing.Color.Black;
            this.lbl_Ver.Font = new System.Drawing.Font("Arial Black", 9F);
            this.lbl_Ver.ForeColor = System.Drawing.Color.White;
            this.lbl_Ver.Location = new System.Drawing.Point(93, 76);
            this.lbl_Ver.Name = "lbl_Ver";
            this.lbl_Ver.Size = new System.Drawing.Size(106, 19);
            this.lbl_Ver.TabIndex = 5;
            this.lbl_Ver.Text = "ver 1.0";
            this.lbl_Ver.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_State
            // 
            this.lbl_State.BackColor = System.Drawing.Color.Gray;
            this.lbl_State.Font = new System.Drawing.Font("Arial Black", 40F, System.Drawing.FontStyle.Bold);
            this.lbl_State.ForeColor = System.Drawing.Color.White;
            this.lbl_State.Location = new System.Drawing.Point(710, 10);
            this.lbl_State.Name = "lbl_State";
            this.lbl_State.Size = new System.Drawing.Size(500, 70);
            this.lbl_State.TabIndex = 0;
            this.lbl_State.Text = "IDLE";
            this.lbl_State.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Level
            // 
            this.lbl_Level.BackColor = System.Drawing.Color.White;
            this.lbl_Level.Font = new System.Drawing.Font("Arial Black", 9F);
            this.lbl_Level.Location = new System.Drawing.Point(1503, 115);
            this.lbl_Level.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lbl_Level.Name = "lbl_Level";
            this.lbl_Level.Size = new System.Drawing.Size(200, 20);
            this.lbl_Level.TabIndex = 4;
            this.lbl_Level.Text = "Operator";
            this.lbl_Level.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Level.Visible = false;
            // 
            // rdb_Sett
            // 
            this.rdb_Sett.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Sett.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Sett.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.rdb_Sett.FlatAppearance.BorderSize = 2;
            this.rdb_Sett.FlatAppearance.CheckedBackColor = System.Drawing.Color.SteelBlue;
            this.rdb_Sett.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Sett.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Sett.Location = new System.Drawing.Point(1633, 19);
            this.rdb_Sett.Name = "rdb_Sett";
            this.rdb_Sett.Size = new System.Drawing.Size(110, 90);
            this.rdb_Sett.TabIndex = 2;
            this.rdb_Sett.Text = "SETTING";
            this.rdb_Sett.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdb_Sett.UseVisualStyleBackColor = false;
            this.rdb_Sett.Visible = false;
            this.rdb_Sett.Click += new System.EventHandler(this.rdb_Menu_Click);
            // 
            // rdb_Main
            // 
            this.rdb_Main.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Main.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Main.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.rdb_Main.FlatAppearance.BorderSize = 2;
            this.rdb_Main.FlatAppearance.CheckedBackColor = System.Drawing.Color.SteelBlue;
            this.rdb_Main.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Main.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Main.Location = new System.Drawing.Point(1506, 19);
            this.rdb_Main.Name = "rdb_Main";
            this.rdb_Main.Size = new System.Drawing.Size(110, 90);
            this.rdb_Main.TabIndex = 0;
            this.rdb_Main.Text = "MAIN";
            this.rdb_Main.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdb_Main.UseVisualStyleBackColor = false;
            this.rdb_Main.Visible = false;
            this.rdb_Main.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // btn_Exit
            // 
            this.btn_Exit.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Exit.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Exit.FlatAppearance.BorderSize = 2;
            this.btn_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Exit.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.btn_Exit.ForeColor = System.Drawing.Color.White;
            this.btn_Exit.Location = new System.Drawing.Point(214, 19);
            this.btn_Exit.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(110, 90);
            this.btn_Exit.TabIndex = 6;
            this.btn_Exit.Text = "EXIT";
            this.btn_Exit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Exit.UseVisualStyleBackColor = false;
            this.btn_Exit.Visible = false;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.pnl_Base.Controls.Add(this.rdb_Main);
            this.pnl_Base.Controls.Add(this.btn_Exit);
            this.pnl_Base.Controls.Add(this.rdb_Sett);
            this.pnl_Base.Controls.Add(this.lbl_Level);
            this.pnl_Base.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.pnl_Base.Location = new System.Drawing.Point(10, 130);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(1900, 940);
            this.pnl_Base.TabIndex = 2;
            // 
            // tmrShutdown
            // 
            this.tmrShutdown.Tick += new System.EventHandler(this.tmrShutdown_Tick);
            // 
            // tmrUpdate
            // 
            this.tmrUpdate.Interval = 1000;
            this.tmrUpdate.Tick += new System.EventHandler(this.tmrUpdate_Tick);
            // 
            // btn_Login
            // 
            this.btn_Login.BackColor = System.Drawing.Color.Gainsboro;
            this.btn_Login.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Login.FlatAppearance.BorderSize = 2;
            this.btn_Login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Login.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Login.ForeColor = System.Drawing.Color.Black;
            this.btn_Login.Image = ((System.Drawing.Image)(resources.GetObject("btn_Login.Image")));
            this.btn_Login.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Login.Location = new System.Drawing.Point(1692, 10);
            this.btn_Login.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Login.Name = "btn_Login";
            this.btn_Login.Size = new System.Drawing.Size(196, 90);
            this.btn_Login.TabIndex = 0;
            this.btn_Login.Text = "Operator";
            this.btn_Login.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_Login.UseVisualStyleBackColor = false;
            this.btn_Login.Click += new System.EventHandler(this.btn_Login_Click);
            // 
            // lbl_MainLogo
            // 
            this.lbl_MainLogo.BackColor = System.Drawing.Color.White;
            this.lbl_MainLogo.Font = new System.Drawing.Font("Arial Black", 10F);
            this.lbl_MainLogo.Image = ((System.Drawing.Image)(resources.GetObject("lbl_MainLogo.Image")));
            this.lbl_MainLogo.Location = new System.Drawing.Point(10, 10);
            this.lbl_MainLogo.Name = "lbl_MainLogo";
            this.lbl_MainLogo.Size = new System.Drawing.Size(200, 90);
            this.lbl_MainLogo.TabIndex = 0;
            this.lbl_MainLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FmMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.ControlBox = false;
            this.Controls.Add(this.pnl_Base);
            this.Controls.Add(this.pnl_Top);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FmMain";
            this.ShowIcon = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FmMain_FormClosing);
            this.pnl_Top.ResumeLayout(false);
            this.pnl_Base.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Top;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.Label lbl_Ver;
        private System.Windows.Forms.Label lbl_Level;
        private System.Windows.Forms.Button btn_Login;
        private System.Windows.Forms.Label lbl_MainLogo;
        private System.Windows.Forms.Label lbl_State;
        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.RadioButton rdb_Sett;
        private System.Windows.Forms.RadioButton rdb_Main;
        private System.Windows.Forms.Label lbl_Sub;
        private System.Windows.Forms.Timer tmrShutdown;
        private System.Windows.Forms.Label lbl_Gem_Control;
        private System.Windows.Forms.Label lbl_Gem_Connection;
        private SwComponent.ExLabel lbl_StateStandAlone;
        private SwComponent.ExLabel lbl_StateVirtualGrind;
        private SwComponent.ExLabel lbl_StateDryrun;
        private SwComponent.ExLabel lbl_StateVirtualMachine;
        private System.Windows.Forms.Timer tmrUpdate;
    }
}

