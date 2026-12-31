using System.Drawing;
using System.Windows.Forms;

namespace SmartGymManagementSystem
{
    public class ProgressBarCustom : ProgressBar
    {
        private Color progressColor = Color.FromArgb(50, 150, 50);

        public Color ProgressColor
        {
            get { return progressColor; }
            set { progressColor = value; Invalidate(); }
        }

        public ProgressBarCustom()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, Width, Height);

            using (SolidBrush backBrush = new SolidBrush(Color.FromArgb(45, 45, 50)))
            {
                e.Graphics.FillRectangle(backBrush, rect);
            }

            if (Value > 0)
            {
                int progressWidth = (int)((double)Value / Maximum * Width);
                Rectangle progressRect = new Rectangle(0, 0, progressWidth, Height);
                using (SolidBrush progressBrush = new SolidBrush(progressColor))
                {
                    e.Graphics.FillRectangle(progressBrush, progressRect);
                }
            }

            using (Pen borderPen = new Pen(Color.FromArgb(60, 60, 65), 1))
            {
                e.Graphics.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
            }
        }
    }
}