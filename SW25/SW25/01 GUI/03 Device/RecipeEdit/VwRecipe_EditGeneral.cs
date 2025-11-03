using SwComponent;
using SwComponent.PAD;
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
    public partial class VwRecipe_EditGeneral : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;

        public VwRecipe_EditGeneral()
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
            Data.EditRecipe[Globals.STAGE_1].Width = SwMath.ToDouble(txt_Width.Text);
            Data.EditRecipe[Globals.STAGE_1].Height = SwMath.ToDouble(txt_Heigth.Text);
        }

        public void Set()
        {
            txt_Width.Text = Data.EditRecipe[Globals.STAGE_1].Width.ToString();
            txt_Heigth.Text = Data.EditRecipe[Globals.STAGE_1].Height.ToString();
        }
    }
}
