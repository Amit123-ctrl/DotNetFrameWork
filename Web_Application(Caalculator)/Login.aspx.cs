using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web_Application_Caalculator_
{
    public partial class Login : Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Simple authentication logic (replace with real validation)
            if (txtUsername.Text == "admin" && txtPassword.Text == "password")
            {
                Response.Redirect("WebForm1.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid username or password.";
            }
        }
    }
}