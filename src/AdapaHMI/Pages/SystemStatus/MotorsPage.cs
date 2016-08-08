using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using AdapaHMI.Managers;
using Adapa;
using System.Collections.ObjectModel;

namespace AdapaHMI.Pages.SystemStatus
{
    public partial class MotorsPage : UserControl
    {
        private MotorsStateManager motorsStateManager;

        public MotorsPage(MotorsStateManager motorsStateManager)
        {
            InitializeComponent();

            this.motorsStateManager = motorsStateManager;
        }

        private void MotorsPage_Load(object sender, EventArgs e)
        {
            UpdateComponents();
            // TODO: Update UI

            motorsStateManager.PropertyChanged += MotorsStateManager_PropertyChanged;
        }

        private void MotorsStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MotorsStateManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "MotorsRespondingState":
                    UpdateMotorsRespondingState();
                    break;
                case "MotorsNotResponding":
                    UpdateMotorsNotResponding();
                    break;
                // TODO: More
            }
        }

        private void UpdateComponents()
        {
            UpdateMotorsRespondingState();
            UpdateMotorsNotResponding();
        }

        private void UpdateMotorsRespondingState()
        {
            motorsRespondingStatePictureBox.Image = SystemStatusPage.GetStateImage(motorsStateManager.MotorsRespondingState);
        }
        private void UpdateMotorsNotResponding()
        {
            ReadOnlyCollection<ushort> motorsNotResponding = motorsStateManager.MotorsNotResponding;
            if (motorsNotResponding.Count == 0)
            {
                motorsNotRespondingLabel.Text = "";
            }
            else
            {
                motorsNotRespondingLabel.Text = "(" + intervalStringFromSortedNumbers(motorsNotResponding) + ")";
            }
        }

        private string intervalStringFromSortedNumbers(IEnumerable<ushort> sortedNumbers)
        {
            Interval<ushort>[] intervals = intervalsFromSortedNumbers(sortedNumbers).ToArray();
            string interval = "";
            for (int i = 0; i < intervals.Length; i++)
            {
                if (intervals[i].IsDegenerate)
                {
                    interval += intervals[i].Minimum;
                }
                else
                {
                    interval += intervals[i].Minimum + "-" + intervals[i].Maximum;
                }

                if (i < intervals.Length - 1)
                {
                    interval += ", ";
                }
            }
            return interval;
        }
        private IEnumerable<Interval<ushort>> intervalsFromSortedNumbers(IEnumerable<ushort> sortedNumbers)
        {
            Interval<ushort>? currentInterval = null;
            foreach (var number in sortedNumbers)
            {
                if (!currentInterval.HasValue)
                {
                    currentInterval = new Interval<ushort>(number, number);
                }
                else if (currentInterval.Value.Maximum == number - 1)
                {
                    currentInterval = new Interval<ushort>(currentInterval.Value.Minimum, number);
                }
                else
                {
                    yield return currentInterval.Value;
                    currentInterval = new Interval<ushort>(number, number);
                }
            }
            if (currentInterval.HasValue)
            {
                yield return currentInterval.Value;
            }
        }
    }
}
