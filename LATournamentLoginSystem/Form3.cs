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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams param = base.CreateParams;
                param.ExStyle |= 0x8000000;
                return param;
            }
        }


        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{+}");
        }

        private void btnEnter2_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{ENTER}");
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{ENTER}");
        }

        private void btnSpace_Click(object sender, EventArgs e)
        {
            SendKeys.Send(" ");
        }

        private void alphabet(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (chkCapsLock.Checked == true || chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send((btn.Text).ToUpper());
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;
            }

            else
            {
                SendKeys.Send((btn.Text).ToLower());
            }
        }

        private void btnBS_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{BACKSPACE}");
        }

        private void button1_Click(object sender, EventArgs e)
        {

            SendKeys.Send("{ESC}");
        }

        private void btnF1_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{F1}");
        }

        private void btnF2_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{F2}");
        }

        private void btnF3_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{F3}");
        }

        private void btnF4_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{F4}");
        }

        private void btnF5_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{F5}");
        }

        private void btnF6_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{F6}");
        }

        private void btnF7_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{F7}");
        }

        private void btnF8_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{F8}");
        }

        private void btnF9_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{F9}");
        }

        private void btnF10_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{F10}");
        }

        private void btnF11_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{F11}");
        }

        private void btnF12_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{F12}");
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{HOME}");
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{INSERT}");
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{END}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{PRTSC}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{DELETE}");
        }

        private void btnPrtScrn_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{PRTSC}");
        }

        private void btnNumPad(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (chkNumLock.Checked == true)
            {
                SendKeys.Send((btn.Text));
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{TAB}");
        }

        private void btnPgUp_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{PGUP}");
        }

        private void btnPgDown_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{PDGN}");
        }

        private void btnArrowUp_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{UP}");
        }

        private void btnArrowL_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{LEFT}");
        }

        private void btnArrowR_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{RIGHT}");
        }

        private void btnArrowDown_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{DOWN}");
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{+}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{=}");
            }
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{_}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{-}");
            }
        }

        private void btnBracketRight_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{)}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{0}");
            }
        }

        private void btnBracketLeft_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{)}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{9}");
            }
        }

        private void btnAsterik_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{*}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{8}");
            }
        }

        private void btnAmpersand_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{&}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{7}");
            }
        }

        private void btnExpo_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{^}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{6}");
            }
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{%}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{5}");
            }
        }

        private void btnDollar_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{$}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{4}");
            }
        }

        private void btnPound_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{£}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{3}");
            }
        }

        private void btnQuota_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{£}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{3}");
            }
        }

        private void btnExclam_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{!}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{1}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{¬}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{`}");
            }
        }

        private void btnBSlash_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{|}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{\\}");
            }
        }

        private void btnComps1_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{<}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{,}");
            }
        }

        private void btnComps2_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{>}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{.}");
            }
        }

        private void btnColon_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{:}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{;}");
            }
        }

        private void btnAsign_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{@}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{'}");
            }
        }

        private void btnHash_Click(object sender, EventArgs e)
        {


            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{~}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{#}");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult iExit;

            iExit = MessageBox.Show("Confirm if you want to exit", "Tournament Login System", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (iExit == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnQuestion_Click(object sender, EventArgs e)
        {
            if (chkShiftL.Checked == true || chkShiftR.Checked == true)
            {
                SendKeys.Send("{?}");
                chkShiftR.Checked = false;
                chkShiftL.Checked = false;

            }

            else
            {
                SendKeys.Send("{/}");
            }
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{-}");
        }

        private void btnWindows_Click(object sender, EventArgs e)
        {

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
    }
}
