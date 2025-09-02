using System;
using System.Collections.Generic;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace TiliToli
{
    public partial class Form1 : Form
    {
        Random r = new Random();
        Timer timer;
        int labelSize = 64;
        Label[,] labels;
        Label timerLabel;
        DateTime started;
        Panel panel1;

        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            timer = new Timer();
            timerLabel = new Label();
            panel1 = new Panel();
            labels = new Label[4, 4];

            this.Size = new Size(labelSize * 4 + 27, labelSize * 4 + 100);
            panel1.Size = new Size(labelSize * 4 + 27, labelSize * 4);
            timerLabel.Location = new Point(0, Height-80);
            timerLabel.Text = "00:00:00";
            timer.Interval = 100;

            Controls.Add(panel1);
            this.Controls.Add(timerLabel);

            timer.Tick += UpdateTime;


            CreateLabels();
            DrawLabels();
            Scramble();

            HardModeSelect();

        }

        void HardModeSelect()
        {
            if(MessageBox.Show("Do you want self torture mode?", "Moder selector.", MessageBoxButtons.YesNo) == DialogResult.Yes)
                FormClosing += ClosingFunc;
        }

        void ClosingFunc(object sender, FormClosingEventArgs e)
        {
            if (!CheckSorrend())
            {
                e.Cancel = true;
            }
        }

        void CreateLabels()
        {
            int c = 1;

            for(int i = 0; i < 4; i++)
            {
                for(int j = 0; j < 4; j++)
                {
                    Label label = new Label();
                    label.AutoSize = false;
                    label.Size = new Size(labelSize, labelSize);

                    if (c != 16)
                    {
                        label.Text = c.ToString();
                        label.BackColor = Color.Red;
                        label.TextAlign = ContentAlignment.MiddleCenter;
                        label.Click += ClickEvent;
                    }
                    else
                    {
                        label.Text = "";
                    }

                    c++;

                    labels[j, i] = label;
                }
            }
        }

        void DrawLabels()
        {
            panel1.Controls.Clear();
            Label[] tmp = new Label[16];
            int c = 0;

            for (int i = 0; i < labels.GetLength(0); i++)
            {
                for(int j = 0;j < labels.GetLength(1); j++)
                {
                    labels[i, j].Location = new Point(i * labelSize + 5, j * labelSize + 5);
                    tmp[c] = labels[i, j];
                    c++;
                }
            }

            panel1.Controls.AddRange(tmp);
        }

        void ClickEvent(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Tuple<int, int> i = labelsIndexof(label);

            if (i.Item2 != 3 && labels[i.Item1, i.Item2 + 1].Text == "")
                SwitchLabels(i, new Tuple<int, int>(i.Item1, i.Item2 + 1));

            else if (i.Item2 != 0 && labels[i.Item1, i.Item2 - 1].Text == "")
                SwitchLabels(i, new Tuple<int, int>(i.Item1, i.Item2 - 1));

            else if (i.Item1 != 3 && labels[i.Item1 + 1, i.Item2].Text == "")
                SwitchLabels(i, new Tuple<int, int>(i.Item1 + 1, i.Item2));

            else if (i.Item1 != 0 && labels[i.Item1 - 1, i.Item2].Text == "")
                SwitchLabels(i, new Tuple<int, int>(i.Item1 - 1, i.Item2));

            bool isGood = CheckSorrend();
            if (isGood)
            {
                timer.Stop();
                MessageBox.Show(
                    (DateTime.Now - started).Hours.ToString().PadLeft(2, '0') +
                    ":" + (DateTime.Now - started).Minutes.ToString().PadLeft(2, '0') + ":" +
                    (DateTime.Now - started).Seconds.ToString().PadLeft(2, '0') + " alatt sikerült megoldanod.");
            }
            else if (timer.Enabled == false)
            {
                started = DateTime.Now;
                timer.Start();
            }
        }

        Tuple<int, int> labelsIndexof(Label label)
        {
            for (int i = 0;i < labels.GetLength(0);i++)
            {
                for(int j = 0; j < labels.GetLength(1);j++)
                if (labels[i,j] == label)
                        return new Tuple<int, int>(i,j);
            }

            return new Tuple<int, int>(-1, -1);
        }

        void Scramble()
        {
            for (int a = 0; a < 10000; a++) 
            {
                Tuple<int, int> whiteLoc = FindWhite();
                int random = r.Next(4);

                switch(random)
                {
                    case 0: { if (whiteLoc.Item1 != 0) SwitchLabels(whiteLoc, new Tuple<int, int>(whiteLoc.Item1-1, whiteLoc.Item2)); break; }
                    case 1: { if (whiteLoc.Item1 != 3) SwitchLabels(whiteLoc, new Tuple<int, int>(whiteLoc.Item1+1, whiteLoc.Item2)); break; }
                    case 2: { if (whiteLoc.Item2 != 0) SwitchLabels(whiteLoc, new Tuple<int, int>(whiteLoc.Item1, whiteLoc.Item2-1)); break; }
                    case 3: { if (whiteLoc.Item2 != 3) SwitchLabels(whiteLoc, new Tuple<int, int>(whiteLoc.Item1, whiteLoc.Item2+1)); break; }
                }
            }

        }

        Tuple<int,int> FindWhite()
        {
            for (int i = 0; i < labels.GetLength(0); i++)
            {
                for (int j = 0; j < labels.GetLength(1); j++)
                {
                    if (labels[i,j].Text == string.Empty)
                    {
                        return new Tuple<int, int>(i, j);
                    }
                }
            }

            return new Tuple<int, int>( -1, -1 );
        }

        void SwitchLabels(Tuple<int, int> what, Tuple<int, int> where)
        {
            Point pointTmp = labels[what.Item1, what.Item2].Location;
            labels[what.Item1, what.Item2].Location = labels[where.Item1, where.Item2].Location;
            labels[where.Item1, where.Item2].Location = pointTmp;
            
            Label tmp = labels[what.Item1, what.Item2];
            labels[what.Item1, what.Item2] = labels[where.Item1, where.Item2];
            labels[where.Item1, where.Item2] = tmp;
        }

        bool CheckSorrend()
        {
            for (int i = 0; i < labels.GetLength(1); i++)
            {
                for (int j = 0; j < labels.GetLength(0); j++)
                {
                    if (labels[j, i].Text == "")
                        return false;

                    if (int.Parse(labels[j, i].Text) != (i * 4 + 1) * (j+1))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        void UpdateTime(object sender, EventArgs e)
        {
            timerLabel.Text = (DateTime.Now - started).Hours.ToString().PadLeft(2, '0') + 
                ":" + (DateTime.Now - started).Minutes.ToString().PadLeft(2, '0') + ":" +
                (DateTime.Now - started).Seconds.ToString().PadLeft(2, '0');
        }
    }
}
