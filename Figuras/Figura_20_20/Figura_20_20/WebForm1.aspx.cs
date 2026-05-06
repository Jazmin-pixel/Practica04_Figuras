using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Figura_20_20
{
    public partial class WebForm3 : System.Web.UI.Page
    {
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            Session["Product"] = "Product.Text";

        }
    }
}