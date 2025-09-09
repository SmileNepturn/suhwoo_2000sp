using SwComponent;
using SwUtil;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW25.GUI.RecipeUI
{
    public partial class VwSett_RcpEdt_Gen : UserControl, IViewControl
    {
        public VwSett_RcpEdt_Gen()
        {
            InitializeComponent();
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

        }

        public void Get()
        {
            Data.TempRecipe.Width = SwMath.ToDouble(txt_Width.Text);
            Data.TempRecipe.Height = SwMath.ToDouble(txt_Heigth.Text);
        }

        public void Set()
        {
            txt_Width.Text = Data.TempRecipe.Width.ToString();
            txt_Heigth.Text = Data.TempRecipe.Height.ToString();
        }
    }
}
