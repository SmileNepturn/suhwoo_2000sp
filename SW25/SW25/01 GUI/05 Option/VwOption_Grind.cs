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
using SwComponent.PAD;

namespace SW25.GUI.OptionUI
{
    public partial class VwOption_Grind : UserControl, IViewControl
    {
        private int _num;

        private ExNumberPadHelper _padHelper;

        public VwOption_Grind(int num)
        {
            InitializeComponent();

            _num = num;

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
        }

        public void Open()
        {
            Set();
        }

        public void Close()
        {

        }

        public void Release()
        {

        }

        public void OnTick()
        {

        }

        public void Get()
        {
            int.TryParse(txt_TcSpongeCnt.Text, out Option.Grinds[_num].CleanTbl_SpongeCount);
            double.TryParse(txt_TcSpongeVel.Text, out Option.Grinds[_num].CleanTbl_SpongeSpeed);
            int.TryParse(txt_TcWknifeCnt.Text, out Option.Grinds[_num].CleanTbl_WKnifeCount);
            double.TryParse(txt_TcWknifeVel.Text, out Option.Grinds[_num].CleanTbl_WKnifeSpeed);
            int.TryParse(txt_TcAknifeCnt.Text, out Option.Grinds[_num].CleanTbl_AKnifeCount);
            double.TryParse(txt_TcAknifeVel.Text, out Option.Grinds[_num].CleanTbl_AKnifeSpeed);

            int.TryParse(txt_ScWknifeCnt.Text, out Option.Grinds[_num].CleanStr_WKnifeCount);
            double.TryParse(txt_ScWknifeVel.Text, out Option.Grinds[_num].CleanStr_WKnifeSpeed);
            int.TryParse(txt_ScAknifeCnt.Text, out Option.Grinds[_num].CleanStr_AKnifeCount);
            double.TryParse(txt_ScAknifeVel.Text, out Option.Grinds[_num].CleanStr_AKnifeSpeed);

            int.TryParse(txt_WhlCleanTime.Text, out Option.Grinds[_num].WheelCleanTime);
        }

        public void Set()
        {
            txt_TcSpongeCnt.Text = Option.Grinds[_num].CleanTbl_SpongeCount.ToString();
            txt_TcSpongeVel.Text = Option.Grinds[_num].CleanTbl_SpongeSpeed.ToString();
            txt_TcWknifeCnt.Text = Option.Grinds[_num].CleanTbl_WKnifeCount.ToString();
            txt_TcWknifeVel.Text = Option.Grinds[_num].CleanTbl_WKnifeSpeed.ToString();
            txt_TcAknifeCnt.Text = Option.Grinds[_num].CleanTbl_AKnifeCount.ToString();
            txt_TcAknifeVel.Text = Option.Grinds[_num].CleanTbl_AKnifeSpeed.ToString();

            txt_ScWknifeCnt.Text = Option.Grinds[_num].CleanStr_WKnifeCount.ToString();
            txt_ScWknifeVel.Text = Option.Grinds[_num].CleanStr_WKnifeSpeed.ToString();
            txt_ScAknifeCnt.Text = Option.Grinds[_num].CleanStr_AKnifeCount.ToString();
            txt_ScAknifeVel.Text = Option.Grinds[_num].CleanStr_AKnifeSpeed.ToString();

            txt_WhlCleanTime.Text = Option.Grinds[_num].WheelCleanTime.ToString();
        }
    }
}
