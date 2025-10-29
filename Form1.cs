using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Topic_12_GUI___Radio_Buttons_and_Group_Boxes
{
    public partial class FormRadioDemo : Form
    {
        public FormRadioDemo()
        {
            InitializeComponent();
        }

        private void FormRadioDemo_Load(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            lblAnswer.Text = "Answer: The Enterprise";

            lblResult.Visible = true;

            if (radEnterprise.Checked)
            {
                lblResult.Text = "You are correct.";
            }
            else if (radFalcon.Checked)
            {
                lblResult.Text = "I see you don't like science fiction.";
            }
            else if (radTitanic.Checked)
            {
                lblResult.Text = "Hang your head in shame.";
            }
        }

        private void radRed_CheckedChanged(object sender, EventArgs e)
        {
            imgSaber.Image = Properties.Resources.SaberRed;
        }

        private void radBlue_CheckedChanged(object sender, EventArgs e)
        {
            imgSaber.Image = Properties.Resources.SaberBlue;
        }

        private void radGreen_CheckedChanged(object sender, EventArgs e)
        {
            imgSaber.Image = Properties.Resources.SaberGreen;
        }
    }
}
