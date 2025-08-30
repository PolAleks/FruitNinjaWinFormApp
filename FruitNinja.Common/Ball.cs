using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FruitNinja.Common
{
    public class Ball
    {
        public RectangleF Bounds => bounds;
        protected RectangleF bounds;

        protected GraphicsPath path;

        public Color Color { get; set; }
        protected int Radius { get; } = 25;
        protected float CenterX { get; private set; }
        protected float CenterY { get; private set; }

        protected float VX { get; set; } = 2f;
        protected float VY { get; set; } = 2f;

        private Form form;
        private Timer timer;


        public Ball(Form form, PointF center, Color color)
        {
            this.form = form;
            
            CenterX = center.X;
            CenterY = center.Y;
            Color = color;
            InitialTimer();

            // Создаем непосредственно шарик
            bounds = new RectangleF(CenterX - Radius, CenterY - Radius, Radius, Radius);
            path = new GraphicsPath();
            path.AddEllipse(bounds);
        }

        private void InitialTimer()
        {
            timer = new Timer();
            timer.Interval = 50;
            timer.Tick += Timer_Tick;
        }

        public bool Contains(Point point) => path.IsVisible(point);

        private void Timer_Tick(object sender, EventArgs e) => Move();

        private void Draw(Color color)
        {
            using (Brush brush = new SolidBrush(color))
            using (Graphics graphics = form.CreateGraphics())
            {
                graphics.FillEllipse(brush, bounds);
            }
        }

        public void Move()
        {
            Clear();
            Go();
            Show();
        }
        private void Clear() => Draw(SystemColors.Control);

        public virtual void Go() => bounds.Offset(VX, VY);

        public void Show() => Draw(Color);

        public void Start() => timer.Start();

        public void Stop() => timer.Stop();
    }
}
