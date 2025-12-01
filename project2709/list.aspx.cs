using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace project2709
{
    public partial class list : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            //list
            //List<int> numbers = new List<int>();
            //numbers.Add(10);
            //numbers.Add(20);
            //foreach(int num in numbers)
            //{
            //    ListBox1.Items.Add(num.ToString());
            //}

            //List<int> numberrs = new List<int>();
            //for(int i=1;i<=100;i++)
            //{
            //    ListBox1.Items.Add(i.ToString());
            //}

            //arraylist
            //ArrayList mylist = new ArrayList();
            //mylist.Add(10);
            //mylist.Add(20.4);
            //mylist.Add("DILNA");
            //mylist.Add(true);

            //foreach(var item in mylist)
            //{
            //    ListBox1.Items.Add(item.ToString());
            //}

            //dictionary
            //Dictionary<int, string> student = new Dictionary<int, string>();
            //student.Add(1, "a");
            //student.Add(2, "b");

            //foreach(var items in student)
            //{
            //    ListBox1.Items.Add("ID:" + items.Key + "Name:" + items.Value);
            //}


            //if,else

            //int a=Convert.ToInt32(TextBox1.Text);

            //if (a == 5)
            //{
            //    TextBox1.Text = "equal=5";
            //}
            //else if(a==10)
            //{

            //    TextBox1.Text = " equal=10";
            //}
            //else if(a==6)
            //{
            //    TextBox1.Text = " equal=6";
            //}
            //else
            //{
            //    TextBox1.Text = " error";
            //}

            //Largest among 3 numbers
            int a = Convert.ToInt32(TextBox1.Text);
            int b = Convert.ToInt32(TextBox2.Text);
            int c = Convert.ToInt32(TextBox3.Text);
            if(a>b && a>c)
            {
                TextBox4.Text = "a is big"; 
            }
            else if(b>a && b>c)
            {
                TextBox4.Text = "b is big";
            }
            else
            {
                TextBox4.Text = "c is big";
            }

            //switch


            //string text = "";
            //int a = Convert.ToInt32(TextBox1.Text);
            //switch(a)
            //{
            //    case 0:text = "case 0 matched";
            //        break;
            //    case 1:text = "case 1 matched";
            //        break;
            //    default:text = "error";
            //        break;

            //}
            //TextBox1.Text = text.ToString();


           // dictionary
            //Dictionary<int, string> student = new Dictionary<int, string>();
            //student.Add(1, "a");
            //student.Add(2, "b");
            //student.Add(3, "c");
            //student.Add(4, "d");
            //student.Add(5, "e");

            //foreach (var items in student)
            //{
            //    ListBox1.Items.Add("Rollno:" + items.Key + "Name:" + items.Value);
            //}

        }
    }
}