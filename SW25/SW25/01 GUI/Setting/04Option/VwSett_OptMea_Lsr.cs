using SwComponent;
using SwTools.Laser;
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
using SwUtil;

namespace SW25.GUI.OptionUI
{
    public partial class VwSett_OptMea_Lsr : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;
        public VwSett_OptMea_Lsr() 
        {
            InitializeComponent();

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
            double.TryParse(txt_refNdBinRange.Text, out Option.Measures[0].Laser.Data[0].BinRange);
            Option.Measures[0].Laser.Data[0].BinSelect = (EBinSelection)cmb_refNdBinSelect.SelectedIndex;
            double.TryParse(txt_ref2ndRate.Text, out Option.Measures[0].Laser.Data[0].Bin2ndDataRate);
            double.TryParse(txt_refPreRange1.Text, out Option.Measures[0].Laser.Data[0].PreFilterRange);
            int.TryParse(txt_refPreNum1.Text, out Option.Measures[0].Laser.Data[0].PreFilterNumber);
            double.TryParse(txt_refPreRange2.Text, out Option.Measures[0].Laser.Data[0].DoublePreFilterRange);
            int.TryParse(txt_refPreNum2.Text, out Option.Measures[0].Laser.Data[0].DoublePreFilterNumber);
            int.TryParse(txt_refMinData.Text, out Option.Measures[0].Laser.Data[0].MinValidData);

            double.TryParse(txt_strNdBinRange.Text, out Option.Measures[0].Laser.Data[1].BinRange);
            Option.Measures[0].Laser.Data[1].BinSelect = (EBinSelection)cmb_strNdBinSelect.SelectedIndex;
            double.TryParse(txt_str2ndRate.Text, out Option.Measures[0].Laser.Data[1].Bin2ndDataRate);
            double.TryParse(txt_strPreRange1.Text, out Option.Measures[0].Laser.Data[1].PreFilterRange);
            int.TryParse(txt_strPreNum1.Text, out Option.Measures[0].Laser.Data[1].PreFilterNumber);
            double.TryParse(txt_strPreRange2.Text, out Option.Measures[0].Laser.Data[1].DoublePreFilterRange);
            int.TryParse(txt_strPreNum2.Text, out Option.Measures[0].Laser.Data[1].DoublePreFilterNumber);
            int.TryParse(txt_strMinData.Text, out Option.Measures[0].Laser.Data[1].MinValidData);

            Option.Measures[0].Laser.NdLevelRef = (ENdLevelReference)cmb_NdReference.SelectedIndex;
            Option.Measures[0].Laser.IsDoublePreFilter = rdb_Enable.Checked;

            double.TryParse(txt_TblSpeed.Text, out Option.Measures[0].TblSpeed);
            Option.Measures[0].Laser.RefArea = SwMath.ToDouble(txt_RefArea.Text);
        }

        public void Set()
        {
            txt_refNdBinRange.Text = Option.Measures[0].Laser.Data[0].BinRange.ToString();
            cmb_refNdBinSelect.SelectedIndex = (int)Option.Measures[0].Laser.Data[0].BinSelect;
            txt_ref2ndRate.Text = Option.Measures[0].Laser.Data[0].Bin2ndDataRate.ToString();
            txt_refPreRange1.Text = Option.Measures[0].Laser.Data[0].PreFilterRange.ToString();
            txt_refPreNum1.Text = Option.Measures[0].Laser.Data[0].PreFilterNumber.ToString();
            txt_refPreRange2.Text = Option.Measures[0].Laser.Data[0].DoublePreFilterRange.ToString();
            txt_refPreNum2.Text = Option.Measures[0].Laser.Data[0].DoublePreFilterNumber.ToString();
            txt_refMinData.Text = Option.Measures[0].Laser.Data[0].MinValidData.ToString();

            txt_strNdBinRange.Text = Option.Measures[0].Laser.Data[1].BinRange.ToString();
            cmb_strNdBinSelect.SelectedIndex = (int)Option.Measures[0].Laser.Data[1].BinSelect;
            txt_str2ndRate.Text = Option.Measures[0].Laser.Data[1].Bin2ndDataRate.ToString();
            txt_strPreRange1.Text = Option.Measures[0].Laser.Data[1].PreFilterRange.ToString();
            txt_strPreNum1.Text = Option.Measures[0].Laser.Data[1].PreFilterNumber.ToString();
            txt_strPreRange2.Text = Option.Measures[0].Laser.Data[1].DoublePreFilterRange.ToString();
            txt_strPreNum2.Text = Option.Measures[0].Laser.Data[1].DoublePreFilterNumber.ToString();
            txt_strMinData.Text = Option.Measures[0].Laser.Data[1].MinValidData.ToString();

            cmb_NdReference.SelectedIndex = (int)Option.Measures[0].Laser.NdLevelRef;
            rdb_Enable.Checked = Option.Measures[0].Laser.IsDoublePreFilter;
            rdb_Disable.Checked = !Option.Measures[0].Laser.IsDoublePreFilter;

            txt_TblSpeed.Text = Option.Measures[0].TblSpeed.ToString();
            txt_RefArea.Text = Option.Measures[0].Laser.RefArea.ToString();
        }
    }
}
