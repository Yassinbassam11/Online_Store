using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.Net;

namespace WebApplication3.Main.Cart
{
    public partial class cart : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True");

        string username;
        string email;
        float t_price;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            con.Open();
            username = (string)Session["username"];
             email = (string)Session["email"];
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            SendWelcomeEmail(email);
            //Response.Redirect("../Home/home.aspx");
        }
        private void SendWelcomeEmail(string recipientEmail)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("ejustsupermarket@gmail.com");
                mail.To.Add(recipientEmail);
                mail.Subject = "Purchase Successfully";
                mail.Body = $"Dear {username},\nYou placed your order.\n\nBest Regards.";
                mail.IsBodyHtml = true;


                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("ejustsupermarket@gmail.com", "baxgxrwejaednksk");
                smtp.EnableSsl = true;


                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Email sending failed: " + ex.Message;
                lblMessage.CssClass = "error-message";
            }
        }
    }
}