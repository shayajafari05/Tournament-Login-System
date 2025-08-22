using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace LATournamentLoginSystem
{
    public partial class Form2 : Form
    {
        string Username, Password;
        int attempt = 0;

        public Form2()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            DialogResult iReset;
            iReset = MessageBox.Show("Confirm if you want to reset", "Tournament Login System", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            chkPlayer1.Checked = false;
            chkPlayer2.Checked = false;
            chkPlayer3.Checked = false;
            chkPlayer4.Checked = false;
            chkPlayer5.Checked = false;

            chkPlayer6.Checked = false;
            chkPlayer7.Checked = false;
            chkPlayer8.Checked = false;
            chkPlayer9.Checked = false;
            chkPlayer10.Checked = false;

            chkPlayer11.Checked = false;
            chkPlayer12.Checked = false;
            chkPlayer13.Checked = false;
            chkPlayer14.Checked = false;
            chkPlayer15.Checked = false;

            chkPlayer16.Checked = false;
            chkPlayer17.Checked = false;
            chkPlayer18.Checked = false;
            chkPlayer19.Checked = false;
            chkPlayer20.Checked = false;

            chkEvent1.Checked = false;
            chkEvent2.Checked = false;
            chkEvent3.Checked = false;
            chkEvent4.Checked = false;
            chkEvent5.Checked = false;

            if (iReset== DialogResult.Yes)
            {
                lblTotal1.Text = "";
                lblTotal2.Text = "";
                lblTotal3.Text = "";
                lblTotal4.Text = "";

            }

          






            //if user selects yes they can reset the form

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

        private void label31_Click(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal1.Text);

            if (chkPlayer18.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer18.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer18.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer18.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer18.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer18.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer18.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer18.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer18.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer18.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void lblPlayer1_Click(object sender, EventArgs e)
        {
            
        }

        private void label18_Click(object sender, EventArgs e)
        {
            int r = Convert.ToInt32(lblEvent1.Text);
            int t = Convert.ToInt32(lblTotal1.Text);

            if (chkEvent1.Checked)
            {
                r = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(r + t);
            }

            else if (chkEvent1.Checked == false)
            {
                r = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(t - r);
            }
        }

        private void lblPlayer11_Click(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal1.Text);

            if (chkPlayer11.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer11.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer11.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer11.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer11.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer11.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer11.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer11.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer11.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer11.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void label10_Click(object sender, EventArgs e)
        {
            int r = Convert.ToInt32(lblEvent2.Text);
            int t = Convert.ToInt32(lblTotal2.Text);

            if (chkEvent2.Checked)
            {
                r = Convert.ToInt32(lblEvent1.Text);
                lblTotal2.Text = Convert.ToString(r + t);
            }

            else if (chkEvent1.Checked == false)
            {
                r = Convert.ToInt32(lblEvent1.Text);
                lblTotal2.Text = Convert.ToString(t - r);
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {
            int r = Convert.ToInt32(lblEvent3.Text);
            int t = Convert.ToInt32(lblTotal3.Text);

            if (chkEvent3.Checked)
            {
                r = Convert.ToInt32(lblEvent3.Text);
                lblTotal3.Text = Convert.ToString(r + t);
            }

            else if (chkEvent3.Checked == false)
            {
                r = Convert.ToInt32(lblEvent3.Text);
                lblTotal3.Text = Convert.ToString(t - r);
            }
        }

        private void label12_Click(object sender, EventArgs e)
        {
            int r = Convert.ToInt32(lblEvent4.Text);
            int t = Convert.ToInt32(lblTotal4.Text);

            if (chkEvent1.Checked)
            {
                r = Convert.ToInt32(lblEvent4.Text);
                lblTotal4.Text = Convert.ToString(r + t);
            }

            else if (chkEvent4.Checked == false)
            {
                r = Convert.ToInt32(lblEvent4.Text);
                lblTotal4.Text = Convert.ToString(t - r);
            }
        }

        private void label13_Click(object sender, EventArgs e)
        {
            int r = Convert.ToInt32(lblEvent5.Text);
            int t = Convert.ToInt32(lblTotal4.Text);

            if (chkEvent1.Checked)
            {
                r = Convert.ToInt32(lblEvent5.Text);
                lblTotal4.Text = Convert.ToString(r + t);
            }

            else if (chkEvent1.Checked == false)
            {
                r = Convert.ToInt32(lblEvent5.Text);
                lblTotal4.Text = Convert.ToString(t - r);
            }
        }

        private void chkPlayer1_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal1.Text);
            
            if (chkPlayer1.Checked && chkEvent1.Checked )
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(Event1 + addScore);
            }
            else if (chkPlayer1.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(Event1 - addScore);
            }
           
            
            if (chkPlayer1.Checked && chkEvent2.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 + addScore);
                
            }
            else if (chkPlayer1.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer1.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer1.Checked == false || chkEvent3.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer1.Checked && chkEvent4.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer1.Checked == false || chkEvent2.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer1.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer1.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(Event5 - addScore);
            }
        }

        private void btnCalculator_Click(object sender, EventArgs e)
        {
            Form calForm = new Form4();

            calForm.Show();
        }

        private void lblPlayer2_Click(object sender, EventArgs e)
        {
            


        }

        private void chkPlayer3_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal1.Text);

            if (chkPlayer3.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer3.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer3.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer3.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer3.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer3.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer3.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer3.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer3.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer3.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void lblPlayer4_Click(object sender, EventArgs e)
        {
           
        }

        private void lblPlayer5_Click(object sender, EventArgs e)
        {
            
        }

        private void lblPlayer6_Click(object sender, EventArgs e)
        {
            

        }

        private void lblPlayer7_Click(object sender, EventArgs e)
        {
            
        }

        private void lblPlayer8_Click(object sender, EventArgs e)
        {
            

        }

        private void lblPlayer9_Click(object sender, EventArgs e)
        {
           

        }

        private void lblPlayer10_Click(object sender, EventArgs e)
        {
            

        }

        private void lblPlayer12_Click(object sender, EventArgs e)
        {
            
        }

        private void lblPlayer13_Click(object sender, EventArgs e)
        {
            

        }

        private void lblPlayer14_Click(object sender, EventArgs e)
        {
            

        }

        private void lblPlayer15_Click(object sender, EventArgs e)
        {
            

        }

        private void lblPlayer16_Click(object sender, EventArgs e)
        {
           
        }

        private void lblPlayer17_Click(object sender, EventArgs e)
        {
            

        }

        private void lblPlayer19_Click(object sender, EventArgs e)
        {
            

        }

        private void lblPlayer20_Click(object sender, EventArgs e)
        {
           

        }

        private void lblEvent1_Click(object sender, EventArgs e)
        {
            int r = Convert.ToInt32(lblEvent1.Text);
            int t = Convert.ToInt32(lblTotal1.Text);

            if (chkEvent1.Checked)
            {
                r = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(r + t);
            }

            else if (chkEvent1.Checked == false)
            {
                r = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(t - r);
            }
        }

        private void lblEvent3_Click(object sender, EventArgs e)
        {
            int r = Convert.ToInt32(lblEvent3.Text);
            int t = Convert.ToInt32(lblTotal3.Text);

            if (chkEvent1.Checked)
            {
                r = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(r + t);
            }

            else if (chkEvent1.Checked == false)
            {
                r = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(t - r);
            }
        }

        private void lblEvent4_Click(object sender, EventArgs e)
        {
            int r = Convert.ToInt32(lblEvent4.Text);
            int t = Convert.ToInt32(lblTotal4.Text);

            if (chkEvent1.Checked)
            {
                r = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(r + t);
            }

            else if (chkEvent1.Checked == false)
            {
                r = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(t - r);
            }
        }

        private void lblEvent5_Click(object sender, EventArgs e)
        {
            int r = Convert.ToInt32(lblEvent5.Text);
            int t = Convert.ToInt32(lblTotal1.Text);

            if (chkEvent1.Checked)
            {
                r = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(r + t);
            }

            else if (chkEvent5.Checked == false)
            {
                r = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(t - r);
            }
        }

        private void lblEvent2_Click(object sender, EventArgs e)
        {
            int r = Convert.ToInt32(lblEvent2.Text);
            int t = Convert.ToInt32(lblTotal1.Text);

            if (chkEvent2.Checked)
            {
                r = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(r + t);
            }

            else if (chkEvent2.Checked == false)
            {
                r = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(t - r);
            }
        }

        private void chkPlayer2_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal1.Text);

            if (chkPlayer2.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer2.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer2.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer2.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer2.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer2.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer2.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer2.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer2.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer2.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer5_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal1.Text);

            if (chkPlayer5.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer5.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer5.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer5.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer5.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer5.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal1.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer5.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer5.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal1.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer5.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer5.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal1.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer6_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal2.Text);

            if (chkPlayer6.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal2.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer6.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal2.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer6.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer6.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal2.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer6.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal2.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer6.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal2.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer6.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal2.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer6.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal2.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer6.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal2.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer6.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal2.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer7_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal2.Text);

            if (chkPlayer7.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal2.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer7.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal2.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer7.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal2.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer7.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal2.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer7.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal2.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer7.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal2.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer7.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal2.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer7.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal2.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer7.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal2.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer7.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal2.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer8_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal2.Text);

            if (chkPlayer8.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal2.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer8.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal2.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer8.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal2.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer8.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal2.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer8.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal2.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer8.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal2.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer8.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal2.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer8.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal2.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer8.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal2.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer8.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal2.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer9_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal2.Text);

            if (chkPlayer9.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal2.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer9.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal2.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer9.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal2.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer9.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal2.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer9.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal2.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer9.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal2.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer9.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal2.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer9.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal2.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer9.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal2.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer9.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal2.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer10_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal2.Text);

            if (chkPlayer10.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal2.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer10.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal2.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer10.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal2.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer10.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal1.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer10.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal2.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer10.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal2.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer10.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal2.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer10.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal2.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer10.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal2.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer10.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal2.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer11_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal3.Text);

            if (chkPlayer11.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal3.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer11.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal3.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer11.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal3.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer11.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal3.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer11.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal3.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer11.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal3.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer11.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal3.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer11.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal3.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer11.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal3.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer11.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal3.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer12_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal3.Text);

            if (chkPlayer12.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal3.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer12.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal3.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer12.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal3.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer12.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal3.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer12.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal3.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer12.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal3.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer12.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal3.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer12.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal3.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer12.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal3.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer12.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal3.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer13_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal3.Text);

            if (chkPlayer13.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal3.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer13.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal3.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer13.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal3.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer13.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal3.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer13.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal3.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer13.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal3.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer13.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal3.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer13.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal3.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer13.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal3.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer13.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal3.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer14_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal3.Text);

            if (chkPlayer14.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal3.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer14.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal3.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer14.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal3.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer14.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal3.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer14.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal3.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer14.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal3.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer14.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal3.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer14.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal3.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer14.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal3.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer14.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal3.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer15_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal3.Text);

            if (chkPlayer15.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal3.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer15.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal3.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer15.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal3.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer15.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal3.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer15.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal3.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer15.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal3.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer15.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal3.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer15.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal3.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer15.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal3.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer15.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal3.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer16_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal4.Text);

            if (chkPlayer16.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal4.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer16.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal4.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer16.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal4.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer16.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal4.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer16.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal4.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer16.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal4.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer16.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal4.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer16.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal4.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer16.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal4.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer16.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal4.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer17_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal4.Text);

            if (chkPlayer17.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal4.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer17.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal4.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer17.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal4.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer17.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal4.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer17.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal4.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer17.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal4.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer17.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal4.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer17.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal4.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer17.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal4.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer17.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal4.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer18_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal4.Text);

            if (chkPlayer18.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal4.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer18.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal4.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer18.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal4.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer18.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal4.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer18.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal4.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer18.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal4.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer18.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal4.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer18.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal4.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer18.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal4.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer18.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal4.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer19_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal4.Text);

            if (chkPlayer19.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal4.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer19.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal4.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer19.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal4.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer19.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal4.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer19.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal4.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer19.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal4.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer19.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal4.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer19.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal4.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer19.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal4.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer19.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal4.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkPlayer20_CheckedChanged(object sender, EventArgs e)
        {
            int addScore = Convert.ToInt32(lblTotal4.Text);

            if (chkPlayer20.Checked && chkEvent1.Checked)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal4.Text = Convert.ToString(Event1 + addScore);

            }
            else if (chkPlayer20.Checked == false || chkEvent1.Checked == false)
            {
                int Event1 = Convert.ToInt32(lblEvent1.Text);
                lblTotal4.Text = Convert.ToString(Event1 - addScore);
            }

            if (chkPlayer20.Checked && chkEvent1.Checked)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal4.Text = Convert.ToString(Event2 + addScore);

            }
            else if (chkPlayer20.Checked == false || chkEvent2.Checked == false)
            {
                int Event2 = Convert.ToInt32(lblEvent2.Text);
                lblTotal4.Text = Convert.ToString(Event2 - addScore);
            }

            if (chkPlayer20.Checked && chkEvent3.Checked)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal4.Text = Convert.ToString(Event3 + addScore);

            }
            else if (chkPlayer20.Checked == false || chkEvent2.Checked == false)
            {
                int Event3 = Convert.ToInt32(lblEvent3.Text);
                lblTotal4.Text = Convert.ToString(Event3 - addScore);
            }

            if (chkPlayer20.Checked && chkEvent1.Checked)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal4.Text = Convert.ToString(Event4 + addScore);

            }
            else if (chkPlayer20.Checked == false || chkEvent4.Checked == false)
            {
                int Event4 = Convert.ToInt32(lblEvent4.Text);
                lblTotal4.Text = Convert.ToString(Event4 - addScore);
            }

            if (chkPlayer20.Checked && chkEvent2.Checked)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal4.Text = Convert.ToString(Event5 + addScore);

            }
            else if (chkPlayer20.Checked == false || chkEvent5.Checked == false)
            {
                int Event5 = Convert.ToInt32(lblEvent5.Text);
                lblTotal4.Text = Convert.ToString(Event5 - addScore);
            }

        }

        private void chkEvent1_CheckedChanged(object sender, EventArgs e)
        {
            /* int r = Convert.ToInt32(lblEvent1.Text);
            int t = Convert.ToInt32(lblTotal1.Text);

            if (chkEvent1.Checked)
            {
                r = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(r + t);
            }

            else if (chkEvent1.Checked == false)
            {
                r = Convert.ToInt32(lblEvent1.Text);
                lblTotal1.Text = Convert.ToString(t - r);
            } */
        }

        private void lblTotal1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
    
        }
     }
    }

