using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Memory_Game.Properties;
using System.Timers;


namespace Memory_Game
{
    public partial class memorygame : Form
    {
        int RemainingTime = 0;

        System.Windows.Forms.Timer timer;
        short[] pbTags = { 0, 0, 1, 1, 2, 2, 3, 3 };

        short[] pbTags_Indexs = { 0, 9, 9, 9, 9, 9,9,9};

        private short IndexsCounter = 0, Counter = 0;
        Button FirstButton = null, SecondButton = null;
        Random Rend = new Random();


        public memorygame()
        {
            InitializeComponent();
            InitializeTimer();
            DisableAllPtn();
            GetRandomPBTags();
        }
        void UpdateArray()
        {
            for (int i = 0; i < 8; i++)
            {
                pbTags_Indexs[i] = 9;
            }
        }
        bool IsExiste(short Index)
        {
            for (short i = 0; i < 8; i++)
            {
                if (pbTags_Indexs[i] == Index)
                {
                    return true;
                }
            }
            return false;
        }
        short GetTag()
        {
            short Index;
          
            do
            {
                Index = Convert.ToInt16(Rend.Next(0, 8));
             } while (IsExiste(Index));
            pbTags_Indexs[IndexsCounter] = Index;
            IndexsCounter++;
          
            return pbTags[Index];
        }
        void GetRandomPBTags()
        {
            btn1.Tag = GetTag();
            btn2.Tag = GetTag();
            btn3.Tag = GetTag();
            btn4.Tag = GetTag();
            btn5.Tag = GetTag();
            btn6.Tag = GetTag();
            btn7.Tag = GetTag();
            btn8.Tag = GetTag();
        }
        void DisableAllPtn()
        {
            btn1.Enabled = false;
            btn2.Enabled = false;
            btn3.Enabled = false;
            btn4.Enabled = false;
            btn5.Enabled = false;
            btn6.Enabled = false;
            btn7.Enabled = false;
            btn8.Enabled = false;
        }
        void EnabledAllPtn()
        {
            btn1.Enabled = true;
            btn2.Enabled = true;
            btn3.Enabled = true;
            btn4.Enabled = true;
            btn5.Enabled = true;
            btn6.Enabled = true;
            btn7.Enabled = true;
            btn8.Enabled = true;
        }
        private void InitializeTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick+= timer1_Tick;
        }
        bool IsCardMatched()
        {
            return FirstButton.Tag.ToString() == SecondButton.Tag.ToString() ? true : false;
        }
        void HideMisMachedCards()
        {
            if (SecondButton == null)
                return;

            if (IsCardMatched() == false)
            {
                timer.Stop();
                MessageBox.Show("Wrong Choice", "Try Again");
                {
                    timer.Start();
                }

                Thread.Sleep(1000);
                FirstButton.BackgroundImage = imageList1.Images[4];
                SecondButton.BackgroundImage = imageList1.Images[4];
                FirstButton = null;
                SecondButton = null;
            }
            else
            {
                Counter++;
                FirstButton = null;
                SecondButton = null;
            }
        }
        void WinnerOrLost()
        {
            if (Counter == 4)
            {
                MessageBox.Show("You Win-:)", "Message Winner");
                timer.Stop();
            }
        }

      
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (RemainingTime > 0)
            {
                RemainingTime -= ((int)nudSpeed.Value);
                lblTimer.Text = TimeSpan.FromSeconds(RemainingTime).ToString(@"mm\:ss");
            }
            else
            {

                IndexsCounter = 0;
                timer.Stop();
                MessageBox.Show("You Lost Game:-(");

            }
        }

      

        private void btnReset_Click_1(object sender, EventArgs e)
        {
            lblTimer.Text = "Timer";
            btn1.BackgroundImage = Resources.Mark;
            btn2.BackgroundImage = Resources.Mark;
            btn3.BackgroundImage = Resources.Mark;
            btn4.BackgroundImage = Resources.Mark;
            btn5.BackgroundImage = Resources.Mark;
            btn6.BackgroundImage = Resources.Mark;
            btn7.BackgroundImage = Resources.Mark;
            btn8.BackgroundImage = Resources.Mark;
            IndexsCounter = 0;
            timer.Stop();
            UpdateArray();
            DisableAllPtn();
            GetRandomPBTags();
            SecondButton = null;
            FirstButton = null;
            nudSpeed.Value = 1;
            nudSpeed.Value = 1;
            Counter = 0;
        }

        private void lblTimer_Click(object sender, EventArgs e)
        {

        }

        private void nudTime_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnStart_Click_1(object sender, EventArgs e)
        {
            RemainingTime = Convert.ToInt32(nudTime.Value) * 60;
            lblTimer.Text = TimeSpan.FromSeconds(RemainingTime).ToString();
            timer.Start();
            EnabledAllPtn();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            ((Button)sender).BackgroundImage = imageList1.Images[(short)((Button)sender).Tag];
            if ((FirstButton == null))
            {
                FirstButton = (Button)sender;
            }
            else
            {
                SecondButton = (Button)sender;
            }
            HideMisMachedCards();
            WinnerOrLost();
        }

    
    }
}




