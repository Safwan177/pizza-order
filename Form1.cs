using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pizza
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        float GetSizePrice()
        { 
           if (rbSmall.Checked)
                return Convert.ToSingle(rbSmall.Tag);
            if (rbMeduim.Checked)
                return Convert.ToSingle(rbMeduim.Tag);
            else 
                return Convert.ToSingle(rbLarg.Tag);
        }
        float GetCrustTypePrice()
        {
            if (rbThinCrust.Checked)
                return Convert.ToSingle(rbThinCrust.Tag);
            else
                return Convert.ToSingle (rbLarg.Tag);
        }

        float CalcoulateTopping()
        {
            float topping = 0;

            if (chkExstraChees.Checked)
                topping += Convert .ToSingle( chkExstraChees.Tag);
            if (chkGreenPeppars.Checked)
                topping += Convert.ToSingle(chkGreenPeppars.Tag);
            if (chkMushrooms.Checked)
                topping += Convert.ToSingle(chkMushrooms.Tag);
            if (chkOlives.Checked)
                topping += Convert.ToSingle(chkOlives.Tag);
            if (chkOnion.Checked)
                topping+= Convert.ToSingle(chkOnion.Tag);
            else
                topping+= Convert.ToSingle(chkTomatoes.Tag);
            return topping;
        }

        float CalcoulateTotalPrice()
        {
            return GetCrustTypePrice()+GetSizePrice()+CalcoulateTopping();
        }

        void UpdateTotalePrice()
        {
            lbTotalPrice.Text="$"+CalcoulateTotalPrice().ToString();
        }

        void UpdateSize()
        {
            UpdateTotalePrice();
            if (rbSmall.Checked)
            {
                lbSize.Text = "Small"; return;
            }

            if (rbMeduim.Checked)
            {
                lbSize.Text = "Meduim"; return;
            }
            else
            {
                lbSize.Text = "Larg"; return;
            }
                 
        }

       void UpdateCrustType()
        {
            UpdateTotalePrice();
            if (rbThinCrust.Checked)
            {
                lbCrustType.Text = "Thin Crust"; return;
            }

            else
            {
                lbCrustType.Text = "Think Crust"; return;
            }
        }
        void UpdateOrderSummary()
        {
            UpdateSize();
            UpdateTopping();
            UpdateCrustType();
            UpdateWhereToEat();
            UpdateTotalePrice();

        }
        void UpdateTopping()
        {
            UpdateTotalePrice();

            string sToppings = "";

            if (chkExstraChees.Checked)
            {
                sToppings = "Extra Chees";
            }


            if (chkOnion.Checked)
            {
                sToppings += ", Onion";
            }

            if (chkMushrooms.Checked)
            {
                sToppings += ", Mushrooms";
            }

            if (chkOlives.Checked)
            {
                sToppings += ", Olives";
            }

            if (chkTomatoes.Checked)
            {
                sToppings += ", Tomatos";
            }

            if (chkGreenPeppars.Checked)
            {
                sToppings += ", Green Peppars";
            }

            if (sToppings.StartsWith(","))
            {
                sToppings = sToppings.Substring(1, sToppings.Length - 1).Trim();
            }

            if (sToppings == "")
                sToppings = "No Toppings";

            lbTopping.Text = sToppings;



        }
        void UpdateWhereToEat()
        {
            if(rbEatOut.Checked)
            {
                lbWhereToEat.Text = "Eat out";

            }
            if(RbEatIn.Checked)
            {
                lbWhereToEat.Text = "Eat in";

            }
        }

        void Reset()
        {
            grBoxSize.Enabled = true;
            grBoxTopping.Enabled = true;
            grBoxCrust.Enabled = true;
            grBoxWherToEat.Enabled = true;

            chkExstraChees.Checked = false;
            chkGreenPeppars.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkOnion.Checked = false;
            chkTomatoes.Checked = false;


            rbEatOut.Checked = true;

            rbSmall.Checked = true;

            rbThinCrust.Checked = true;

           


        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotalePrice();
        }

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
             UpdateCrustType();
        }

        private void chkExstraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();
        }

        private void grBoxTopping_Enter(object sender, EventArgs e)
        {

        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();

        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();

        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();

        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();

        }

        private void chkGreenPeppars_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();

        }

        private void RbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbEatOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("are yk", "dd", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                grBoxSize.Enabled = false;
                grBoxTopping.Enabled = false;
                grBoxCrust.Enabled = false;
                grBoxWherToEat.Enabled = false;

            }
        }

        private void btnRestForm_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void lbTotalPrice_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
             UpdateOrderSummary();
        }
    }
}
