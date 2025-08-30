using FruitNinja.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FruitNinjaWinFormApp
{
    public partial class MainForm : Form
    {
        private List<Ball> balls = new List<Ball>();
        public MainForm()
        {
            InitializeComponent();
            var ball = new Ball(this, new PointF(150f, 150f), Color.Black);
            balls.Add(ball);
            ball.Start();

        }

        
    }
}
