using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI.Controls
{
    class TouchListBox : ListBox
    {
        private bool showScrollBar;
        public bool ShowScrollbar
        {
            get { return showScrollBar; }
            set
            {
                if (value != showScrollBar)
                {
                    showScrollBar = value;
                    if (IsHandleCreated)
                        RecreateHandle();
                }
            }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                if (!showScrollBar)
                    cp.Style = cp.Style & ~0x200000;
                return cp;
            }
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            e.DrawBackground();

            if (e.Index >= 0 && Items.Count > 0)
            {
                SizeF itemTextSize = e.Graphics.MeasureString(Items[e.Index].ToString(), this.Font);
                RectangleF layoutRectangle = new RectangleF(e.Bounds.X + this.Margin.Left, e.Bounds.Y + e.Bounds.Height / 2 - itemTextSize.Height / 2, e.Bounds.Width - this.Margin.Left - this.Margin.Right, itemTextSize.Height);

                if (e.State.HasFlag(DrawItemState.Selected))
                {
                    e.Graphics.FillRectangle(SystemBrushes.Highlight, e.Bounds);
                    e.Graphics.DrawString(Items[e.Index].ToString(), this.Font, Brushes.White, layoutRectangle);
                }
                else
                {
                    e.Graphics.DrawString(Items[e.Index].ToString(), this.Font, new SolidBrush(this.ForeColor), layoutRectangle);
                }
            }
        }
    }
}
