using System.Windows.Forms;

namespace AdapaHMI.Pages
{
    public partial class InitializationPage : UserControl
    {
        public InitializationPage()
        {
            InitializeComponent();
        }

        public void SetProgressText(string text)
        {
            initializationLabel.Text = text;
        }
    }
}
