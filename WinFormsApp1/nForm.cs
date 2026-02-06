using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class nForm : Form
    {
        private bool nclose = false;
        public nForm()
        {
            InitializeComponent();
        }

        private void nForm_Load(object sender, EventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath myPath = new System.Drawing.Drawing2D.GraphicsPath();
            myPath.AddPolygon(new[] //AddLines(new[]
            {
                new Point(0, Height / 2),
                new Point(Width / 2, 0),
                new Point(Width, Height / 2),
                new Point(Width / 2, Height)
      //          new Point(rectangle.X, rectangle.Y + (rectangle.Height / 2)),
      //new Point(rectangle.X + (rectangle.Width / 2), rectangle.Y),
      //new Point(rectangle.X + rectangle.Width, rectangle.Y + (rectangle.Height / 2)),
      //new Point(rectangle.X + (rectangle.Width / 2), rectangle.Y + rectangle.Height),
      //new Point(rectangle.X, rectangle.Y + (rectangle.Height / 2))
            });
            Region myRegion = new Region(myPath);
            this.Region = myRegion;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        public new void Close()
        {
            nclose = true;
            base.Close();
        }
    }
}
