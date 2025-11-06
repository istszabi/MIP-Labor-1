namespace Labor1_1
{
    public partial class Form1 : Form
    {
        int tickCounter = 0;
        public Form1()
        {
            InitializeComponent();
            label2.Text = "Ticks:";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = "RIGHT BUTTON WAS PRESSED!";
            this.Location = new Point(this.Location.X + 20, this.Location.Y);

            MessageBox.Show(
        "Jobb gomb lenyomva.",
        "Információ",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Information
    );

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = "LEFT BUTTON WAS PRESSED!";
            this.Location = new Point(this.Location.X - 20, this.Location.Y);
            MessageBox.Show(
       "BAL GOMB!!!!",
       "Figyelem",
       MessageBoxButtons.RetryCancel,
       MessageBoxIcon.Warning
   );
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = "UP BUTTON WAS PRESSED!";
            this.Location = new Point(this.Location.X, this.Location.Y - 20);

            MessageBox.Show(
        "Felfele gomb.",
        "Kérdés",
        MessageBoxButtons.OKCancel,
        MessageBoxIcon.Question
    );
        }
        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = "DOWN BUTTON WAS PRESSED!";
            this.Location = new Point(this.Location.X, this.Location.Y + 20);

            MessageBox.Show(
           "LE GOMB!!!",
           "Hiba",
           MessageBoxButtons.AbortRetryIgnore,
           MessageBoxIcon.Error
       );
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void button5_Click(object sender, EventArgs e)
        {
            tickCounter = 0;
            Timer.Start();
            button7.BackColor = Color.Green;
            textBox1.ForeColor = Color.DarkGreen;
            textBox1.Text = "TIMER STARTED";

            label2.Text = "Ticks: " + tickCounter;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Timer.Stop();
            button7.BackColor = Color.Red;
            textBox1.ForeColor = Color.DarkRed;
            textBox1.Text = "TIMER STOPPED";
            button4.BackColor = SystemColors.Control;
            button3.BackColor = SystemColors.Control;
            button2.BackColor = SystemColors.Control;
            button1.BackColor = SystemColors.Control;
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            tickCounter++;
            label2.Text = "Ticks: " + tickCounter;

            {
                if (this.BackColor == Color.BlueViolet)
                {
                    this.BackColor = Color.Yellow;
                }
                else
                {
                    this.BackColor = Color.BlueViolet;
                }
            }


        }



        int remainingTime = 50;
        private void button8_Click(object sender, EventArgs e)
        {

            label1.Text = remainingTime.ToString();
            CountdownTimer.Start();
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            remainingTime--;
            label1.Text = remainingTime.ToString();

            if (remainingTime <= 0)
            {
                CountdownTimer.Stop();
                Timer.Stop();
                System.Media.SystemSounds.Beep.Play();
                MessageBox.Show("COUNTDOWN OVER");
                button4.BackColor = SystemColors.Control;
                button3.BackColor = SystemColors.Control;
                button2.BackColor = SystemColors.Control;
                button1.BackColor = SystemColors.Control;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {

        }
        Random rnd = new Random();
        private void button9_MouseEnter(object sender, EventArgs e)
        {
            int maxX = this.ClientSize.Width - button9.Width;
            int maxY = this.ClientSize.Height - button9.Height;

            int newX = rnd.Next(0, maxX);
            int newY = rnd.Next(0, maxY);

            button9.Location = new Point(newX, newY);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form2 newForm = new Form2();
            newForm.ShowDialog();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            int newInterval;

            if (int.TryParse(textBox2.Text, out newInterval))
            {
                if (newInterval < 50)
                {
                    newInterval = 50;
                }
                Timer.Interval = newInterval;
                textBox1.Text = "Interval: " + newInterval + " ms";

            }


            else
            {
                textBox1.Text = "Invalid number!";
            }
        }

    
    }
}
