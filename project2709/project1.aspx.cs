using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace project2709
{
    public partial class project1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public void read()
        {

        }
        public int read1()
        {
            return 10;
        }
        //public int read1(int a)
        //{
        //    return a;
        //}
        public int read2(int a, int b)
        {
            int c;
            c = a + b;
            return c;
        }

        public int read1(int a, int b)
        {
            int c;
            c = a + b;
            return c;
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            read();
            TextBox1.Text = read1().ToString();
            TextBox2.Text = read2(5, 2).ToString();


            //int a, b;
           int a = Convert.ToInt32(TextBox1.Text);
           int b = Convert.ToInt32(TextBox2.Text);
            //TextBox1.Text = "read1() = " + read1().ToString();
            //TextBox2.Text = "read1(a) = " + read1(a).ToString();
            //TextBox3.Text = "read1(a, b) = " + read1(a, b).ToString();
            //TextBox3.Text = "read2(a, b) = " + read2(a, b).ToString();
             TextBox3.Text = read2(a, b).ToString();
            //int a, b;
            //a = Convert.ToInt32(TextBox1.Text);
            //b = Convert.ToInt32(TextBox2.Text);
            //TextBox2.Text = read1(a, b).ToString();
            //TextBox3.Text = read1(a).ToString();
        }
    }
}