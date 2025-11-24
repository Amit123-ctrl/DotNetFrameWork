using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web_Application_Caalculator_
{
    public partial class WebForm1 : Page
    {
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            double num1 = 0, num2 = 0, result = 0;
            bool valid = double.TryParse(txtNumber1.Text, out num1) && double.TryParse(txtNumber2.Text, out num2);

            if (!valid)
            {
                lblResult.Text = "Please enter valid numbers.";
                return;
            }

            switch (ddlOperator.SelectedValue)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        lblResult.Text = "Cannot divide by zero.";
                        return;
                    }
                    result = num1 / num2;
                    break;
            }

            lblResult.Text = "Result: " + result.ToString();
        }
    }
}