using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Labor1_1
{
    public partial class Form2 : Form
    {
        private bool shouldDraw = false;
        private bool shouldDrawRectangle = false;
        public Form2()
        {
            InitializeComponent();
        }
        public void DrawLineInt(PaintEventArgs e)
        {
            using (Pen blackPen = new Pen(Color.Black, 5))
            {
                e.Graphics.DrawLine(blackPen, 200, 100, 600, 100);
                e.Graphics.DrawLine(blackPen, 600, 100, 600, 300);
            }
            using (Pen redPen = new Pen(Color.Red, 5))
            {
                e.Graphics.DrawLine(redPen, 200, 300, 200, 100);
                e.Graphics.DrawLine(redPen, 200, 300, 600, 300);
            }
        }

        public void DrawRectangleInt(PaintEventArgs e)
        {

            Pen blackPen = new Pen(Color.Firebrick, 3);

            int x = 10;
            int y = 10;
            int width = 150;
            int height = 150;

            e.Graphics.DrawRectangle(blackPen, x, y, width, height);
        }










        private void button1_Click(object sender, EventArgs e)
        {
            shouldDraw = true;
            shouldDrawRectangle = true;
            this.Invalidate();
        }

        private void Form2_Paint(object sender, PaintEventArgs e)
        {
            if (shouldDraw)
                DrawLineInt(e);
            if (shouldDrawRectangle)
                DrawRectangleInt(e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            shouldDraw = false;
            shouldDrawRectangle = false;
            this.Invalidate();
        }
    }
}
