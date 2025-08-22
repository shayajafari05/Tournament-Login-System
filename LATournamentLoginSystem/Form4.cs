using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LATournamentLoginSystem
{
    public partial class Form4 : Form
    {
        double fstNum, secNum;
        string oper;

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            this.Width = 360; //816
            txtDisplay.Width = 318;
        }

        private void btn7_Click(object sender, EventArgs e)
        {
           

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "1";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "1";

            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "2";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "2";

            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "3";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "3";

            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "4";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "4";

            }
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "5";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "5";

            }
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "6";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "6";

            }
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "8";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "8";

            }
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "9";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "9";

            }
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "0";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "0";

            }
        }

        private void btnPM_Click(object sender, EventArgs e)
        {
            double q = Convert.ToDouble(txtDisplay.Text);
            txtDisplay.Text = Convert.ToString(-1 * q);
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            fstNum = double.Parse(txtDisplay.Text);
            oper = "-";
            txtDisplay.Text = "";
        }

        private void btnMulti_Click(object sender, EventArgs e)
        {
            fstNum = double.Parse(txtDisplay.Text);
            oper = "*";
            txtDisplay.Text = "";
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            fstNum = double.Parse(txtDisplay.Text);
            oper = "/";
            txtDisplay.Text = "";
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";

            string f, s;

            f = Convert.ToString(fstNum);
            s = Convert.ToString(secNum);

            f = "";
            s = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (btnDot.Text == ".")
            {
                if (!txtDisplay.Text.Contains("."))
                {
                    txtDisplay.Text = txtDisplay.Text + btnDot.Text;
                }

            }
        }

   

        private void btnEquals_Click(object sender, EventArgs e)
        {
            secNum = double.Parse(txtDisplay.Text);

            switch (oper)
            {

                case "+":
                    txtDisplay.Text = (fstNum + secNum).ToString();
                    break;
                case "-":
                    txtDisplay.Text = (fstNum - secNum).ToString();
                    break;
                case "*":
                    txtDisplay.Text = (fstNum * secNum).ToString();
                    break;
                case "/":
                    txtDisplay.Text = (fstNum / secNum).ToString();
                    break;

                case "Mod":
                    txtDisplay.Text = (fstNum % secNum).ToString();
                    break;

                case "Exp":
                    double i = Convert.ToDouble(txtDisplay.Text);
                    double j;
                    j = secNum;
                    txtDisplay.Text = Math.Exp(i * Math.Log(j * 4)).ToString();
                    break;

                default:
                    break;
            }
        }

        private void btnPi_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "3.141592653589976323";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double logg = Convert.ToDouble(txtDisplay.Text);
            logg = Math.Log10(logg);
            txtDisplay.Text = Convert.ToString(logg);
        }

        private void btnSqr_Click(object sender, EventArgs e)
        {
            double sq = Convert.ToDouble(txtDisplay.Text);
            sq = Math.Sqrt(sq);
            txtDisplay.Text = Convert.ToString(sq);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double sh = Convert.ToDouble(txtDisplay.Text);
            sh = Math.Sinh(sh);
            txtDisplay.Text = Convert.ToString(sh);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double x;

            x = Convert.ToDouble(txtDisplay.Text) * Convert.ToDouble(txtDisplay.Text);
            txtDisplay.Text = Convert.ToString(x);
        }

        private void btnx3_Click(object sender, EventArgs e)
        {
            double x, q, p, m;
            q = Convert.ToDouble(txtDisplay.Text);
            p = Convert.ToDouble(txtDisplay.Text);
            m = Convert.ToDouble(txtDisplay.Text);



            x = (q * p * m);
            txtDisplay.Text = Convert.ToString(x);

        }

        private void btnSin_Click(object sender, EventArgs e)
        {
            double sin = Convert.ToDouble(txtDisplay.Text);
            sin = Math.Sin(sin);
            txtDisplay.Text = Convert.ToString(sin);
        }

        private void btnCos_Click(object sender, EventArgs e)
        {
            double cos = Convert.ToDouble(txtDisplay.Text);
            cos = Math.Cos(cos);
            txtDisplay.Text = Convert.ToString(cos);
        }

        private void btnCosh_Click(object sender, EventArgs e)
        {
            double ch = Convert.ToDouble(txtDisplay.Text);
            ch = Math.Cos(ch);
            txtDisplay.Text = Convert.ToString(ch);
        }

        private void btnTanh_Click(object sender, EventArgs e)
        {
            double th = Convert.ToDouble(txtDisplay.Text);
            th = Math.Tanh(th);
            txtDisplay.Text = Convert.ToString(th);
        }

        private void btnTan_Click(object sender, EventArgs e)
        {
            double tan = Convert.ToDouble(txtDisplay.Text);
            tan = Math.Tan(tan);
            txtDisplay.Text = Convert.ToString(tan);
        }

        private void btn1x_Click(object sender, EventArgs e)
        {
            double a;
            a = Convert.ToDouble(1.0 / Convert.ToDouble(txtDisplay.Text));
            txtDisplay.Text = Convert.ToString(a);

        }

        private void btnlnx_Click(object sender, EventArgs e)
        {
            double ln = Convert.ToDouble(txtDisplay.Text);
            ln = Math.Log(ln);
            txtDisplay.Text = Convert.ToString(ln);
        }

        private void btnPre_Click(object sender, EventArgs e)
        {
            double a;
            a = Convert.ToDouble(txtDisplay.Text) / Convert.ToDouble(100);
            txtDisplay.Text = Convert.ToString(a);


        }

        private void btnDec_Click(object sender, EventArgs e)
        {
            double dec = Convert.ToDouble(txtDisplay.Text);
            int i1 = Convert.ToInt32(dec);
            int i2 = (int)dec;

            txtDisplay.Text = Convert.ToString(i2);
        }

        private void btnBin_Click(object sender, EventArgs e)
        {
            int a = int.Parse(txtDisplay.Text);
            txtDisplay.Text = Convert.ToString(a, 2);
        }

        private void btnHex_Click(object sender, EventArgs e)
        {
            int a = int.Parse(txtDisplay.Text);
            txtDisplay.Text = Convert.ToString(a, 16);
        }

        private void btnOct_Click(object sender, EventArgs e)
        {
            int a = int.Parse(txtDisplay.Text);
            txtDisplay.Text = Convert.ToString(a, 8);
        }

     

        private void standardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Width = 360; //816
            txtDisplay.Width = 318;
        }

        private void scientificToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Width = 720; //816
            txtDisplay.Width = 636;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult exitCal;
            exitCal = MessageBox.Show("Confirm if you want to exit", "Scientific Calculator", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (exitCal == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnBS_Click_1(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 0)
            {
                txtDisplay.Text = txtDisplay.Text.Remove(txtDisplay.Text.Length - 1, 1);
            }
            if (txtDisplay.Text == "")
            {
                txtDisplay.Text = "0";
            }
        }

        private void btn7_Click_1(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "7";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "7";

            }
        }

        private void btn8_Click_1(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "8";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "8";

            }
        }

        private void btnCE_Click_1(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";

            string f, s;

            f = Convert.ToString(fstNum);
            s = Convert.ToString(secNum);

            f = "";
            s = "";
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
        }

        private void btnPM_Click_1(object sender, EventArgs e)
        {
            double q = Convert.ToDouble(txtDisplay.Text);
            txtDisplay.Text = Convert.ToString(-1 * q);
        }

        private void btn1_Click_1(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "1";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "1";

            }
        }

        private void btn2_Click_1(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "2";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "2";

            }
        }

        private void btn3_Click_1(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "3";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "3";

            }
        }

        private void btn4_Click_1(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "4";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "4";

            }
        }

        private void btn5_Click_1(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "5";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "5";

            }
        }

        private void btn6_Click_1(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "6";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "6";

            }
        }

        private void btn9_Click_1(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "9";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "9";

            }
        }

        private void btn0_Click_1(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = "0";
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text + "0";

            }
        }

        private void btnDot_Click_1(object sender, EventArgs e)
        {
            if (btnDot.Text == ".")
            {
                if (!txtDisplay.Text.Contains("."))
                {
                    txtDisplay.Text = txtDisplay.Text + btnDot.Text;
                }

            }
        }

        private void btnEquals_Click_1(object sender, EventArgs e)
        {
            secNum = double.Parse(txtDisplay.Text);

            switch (oper)
            {

                case "+":
                    txtDisplay.Text = (fstNum + secNum).ToString();
                    break;
                case "-":
                    txtDisplay.Text = (fstNum - secNum).ToString();
                    break;
                case "*":
                    txtDisplay.Text = (fstNum * secNum).ToString();
                    break;
                case "/":
                    txtDisplay.Text = (fstNum / secNum).ToString();
                    break;

                case "Mod":
                    txtDisplay.Text = (fstNum % secNum).ToString();
                    break;

                case "Exp":
                    double i = Convert.ToDouble(txtDisplay.Text);
                    double j;
                    j = secNum;
                    txtDisplay.Text = Math.Exp(i * Math.Log(j * 4)).ToString();
                    break;

                default:
                    break;
            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            fstNum = double.Parse(txtDisplay.Text);
            oper = "+";
            txtDisplay.Text = "";
        }

        private void btnSub_Click_1(object sender, EventArgs e)
        {
            fstNum = double.Parse(txtDisplay.Text);
            oper = "-";
            txtDisplay.Text = "";
        }

        private void btnMulti_Click_1(object sender, EventArgs e)
        {
            fstNum = double.Parse(txtDisplay.Text);
            oper = "*";
            txtDisplay.Text = "";
        }

        private void btnDiv_Click_1(object sender, EventArgs e)
        {
            fstNum = double.Parse(txtDisplay.Text);
            oper = "/";
            txtDisplay.Text = "";
        }

        private void btnPi_Click_1(object sender, EventArgs e)
        {
            txtDisplay.Text = "3.141592653589976323";
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            double logg = Convert.ToDouble(txtDisplay.Text);
            logg = Math.Log10(logg);
            txtDisplay.Text = Convert.ToString(logg);
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            double sq = Convert.ToDouble(txtDisplay.Text);
            sq = Math.Sqrt(sq);
            txtDisplay.Text = Convert.ToString(sq);
        }

        private void btnx2_Click(object sender, EventArgs e)
        {
            double x;

            x = Convert.ToDouble(txtDisplay.Text) * Convert.ToDouble(txtDisplay.Text);
            txtDisplay.Text = Convert.ToString(x);
        }

        private void btnx3_Click_1(object sender, EventArgs e)
        {
            double x, q, p, m;
            q = Convert.ToDouble(txtDisplay.Text);
            p = Convert.ToDouble(txtDisplay.Text);
            m = Convert.ToDouble(txtDisplay.Text);



            x = (q * p * m);
            txtDisplay.Text = Convert.ToString(x);
        }

        private void btnSinh_Click(object sender, EventArgs e)
        {
            double sh = Convert.ToDouble(txtDisplay.Text);
            sh = Math.Sinh(sh);
            txtDisplay.Text = Convert.ToString(sh);
        }

        private void btnSin_Click_1(object sender, EventArgs e)
        {
            double sin = Convert.ToDouble(txtDisplay.Text);
            sin = Math.Sin(sin);
            txtDisplay.Text = Convert.ToString(sin);
        }

        private void btnCos_Click_1(object sender, EventArgs e)
        {
            double cos = Convert.ToDouble(txtDisplay.Text);
            cos = Math.Cos(cos);
            txtDisplay.Text = Convert.ToString(cos);
        }

        private void btnCosh_Click_1(object sender, EventArgs e)
        {
            double ch = Convert.ToDouble(txtDisplay.Text);
            ch = Math.Cos(ch);
            txtDisplay.Text = Convert.ToString(ch);
        }

        private void btnTanh_Click_1(object sender, EventArgs e)
        {
            double th = Convert.ToDouble(txtDisplay.Text);
            th = Math.Tanh(th);
            txtDisplay.Text = Convert.ToString(th);
        }

        private void btnTan_Click_1(object sender, EventArgs e)
        {
            double tan = Convert.ToDouble(txtDisplay.Text);
            tan = Math.Tan(tan);
            txtDisplay.Text = Convert.ToString(tan);
        }

        private void btnDec_Click_1(object sender, EventArgs e)
        {
            double dec = Convert.ToDouble(txtDisplay.Text);
            int i1 = Convert.ToInt32(dec);
            int i2 = (int)dec;

            txtDisplay.Text = Convert.ToString(i2);
        }

        private void btnBin_Click_1(object sender, EventArgs e)
        {
            int a = int.Parse(txtDisplay.Text);
            txtDisplay.Text = Convert.ToString(a, 2);
        }

        private void btnHex_Click_1(object sender, EventArgs e)
        {
            int a = int.Parse(txtDisplay.Text);
            txtDisplay.Text = Convert.ToString(a, 16);
        }

        private void btnOct_Click_1(object sender, EventArgs e)
        {
            int a = int.Parse(txtDisplay.Text);
            txtDisplay.Text = Convert.ToString(a, 8);
        }

        private void btnPre_Click_1(object sender, EventArgs e)
        {
            double a;
            a = Convert.ToDouble(txtDisplay.Text) / Convert.ToDouble(100);
            txtDisplay.Text = Convert.ToString(a);
        }

        private void btnlnx_Click_1(object sender, EventArgs e)
        {
            double ln = Convert.ToDouble(txtDisplay.Text);
            ln = Math.Log(ln);
            txtDisplay.Text = Convert.ToString(ln);
        }

        private void btn1x_Click_1(object sender, EventArgs e)
        {
            double a;
            a = Convert.ToDouble(1.0 / Convert.ToDouble(txtDisplay.Text));
            txtDisplay.Text = Convert.ToString(a);
        }

        private void exitToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            DialogResult exitCal;
            exitCal = MessageBox.Show("Confirm if you want to exit", "Scientific Calculator", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (exitCal == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult iExit;
            iExit = MessageBox.Show("Confirm if you want to exit", "Tournament Login System", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (iExit == DialogResult.Yes)
            {
                Application.Exit();

                //if user selects yes they can exit the application
            }
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            fstNum = double.Parse(txtDisplay.Text);
            oper = "+";
            txtDisplay.Text = "";
        }
    }
}
  

