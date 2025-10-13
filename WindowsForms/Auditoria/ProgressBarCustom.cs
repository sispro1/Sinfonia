using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms.Auditoria
{

		public class ProgressBarCustom : ProgressBar
		{
			public ProgressBarCustom()
			{
				this.SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
			}

			protected override void OnPaint(PaintEventArgs e)
			{
				LinearGradientBrush brush = null;
				Rectangle rec = new Rectangle(0, 0, this.Width, this.Height);
				double scaleFactor = (((double)Value - (double)Minimum) / ((double)Maximum - (double)Minimum));

				if (ProgressBarRenderer.IsSupported)
					ProgressBarRenderer.DrawHorizontalBar(e.Graphics, rec);

				rec.Width = (int)((rec.Width * scaleFactor) - 4);
				rec.Height -= 4;
			//brush = new LinearGradientBrush(rec, this.ForeColor, this.BackColor, LinearGradientMode.Vertical);
			//e.Graphics.FillRectangle(brush, 2, 2, rec.Width, rec.Height);
		}
		}
	
}
