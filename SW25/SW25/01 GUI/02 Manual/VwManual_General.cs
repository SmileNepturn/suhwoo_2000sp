using SW25.GUI.IoUI;
using SwComponent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW25.GUI
{
    
    public partial class VwManual_General : UserControl, IViewControl
    {

        public VwManual_General() : base()
        {
            InitializeComponent();
            
            //pnl 버퍼 문제 대처
            this.HandleCreated += (s, e) =>
                this.BeginInvoke((Action)(async () => await WarmStartImagesAsync()));


        }

        public void Open()
        {

        }

        public void Close()
        {
           
        }

        public void Release()
        {
            
        }

        public void OnTick()
        {
            bool isEnable = Data.IsRunAllow && Data.IsEnable;
            //btn_WhlReplace.Enabled = isEnable;
            //btn_DrsReplace.Enabled = isEnable;

            //ckb_AllWater.Enabled = Data.IsEnable;
            //ckb_AirPurge.Enabled = Data.IsEnable;
        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void btn_WarmUp_Click(object sender, EventArgs e)
        {
            MessageManager.ShowWarm();
        }

        private void btn_Safety_Click(object sender, EventArgs e)
        {
            MessageManager.ShowSafty();
        }

        //private void ckb_Lamp_Click(object sender, EventArgs e)
        //{
        //    Io.Set(EIo.Y_MAIN_ROOM_LAMP, ckb_Lamp.Checked);
        //}

        private async Task WarmStartImagesAsync() // pnl 버퍼 걸리고 사진이 바로 안뜨는 것을 잡아주는 함수
        {
            //사진이 많아 버퍼링 걸리는걸 줄이기 위해 사용
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            var res = new ComponentResourceManager(typeof(VwManual_General));

            var panels = new[] { pnl_All, pnl_InConv, pnl_InRail, pnl_Picker1, pnl_Stage1, pnl_Stage2, pnl_Picker2, pnl_Dryer, pnl_OutConv };
            var panelKeys = new string[] {
        "pnl_All.BackgroundImage","pnl_InConv.BackgroundImage","pnl_InRail.BackgroundImage",
        "pnl_Picker1.BackgroundImage","pnl_Stage1.BackgroundImage","pnl_Stage2.BackgroundImage",
        "pnl_Picker2.BackgroundImage","pnl_Dryer.BackgroundImage","pnl_OutConv.BackgroundImage"
    };
            // 1) 무거운 처리(디코딩 + 리사이즈)를 백그라운드에서 병렬 실행
            var panelTasks = panels.Select((p, i) => Task.Run(() =>
            {
                var key = panelKeys[i];
                var src = (Image)Properties.Resources.ResourceManager.GetObject(key) ?? (Image)res.GetObject(key);
                if (src == null) return (panel: p, bmp: (Bitmap)null);

                var target = p.ClientSize;
                if (target.Width <= 0 || target.Height <= 0) target = p.Size;
                if (target.Width <= 0 || target.Height <= 0) return (panel: p, bmp: new Bitmap(src)); // 안전망

                var bmp = new Bitmap(target.Width, target.Height);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    g.DrawImage(src, new Rectangle(Point.Empty, target));
                }
                return (panel: p, bmp);
            })).ToArray();
            foreach (var t in panelTasks)
            {
                var (panel, bmp) = await t;
                if (panel == null || bmp == null) continue;

                panel.BackgroundImageLayout = ImageLayout.None; // 실시간 스케일 비용 제거
                var old = panel.BackgroundImage;
                panel.BackgroundImage = bmp;
                old?.Dispose();
            }
        }
    }
}
