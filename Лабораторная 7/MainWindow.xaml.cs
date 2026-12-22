using System.Windows;

namespace Lab7
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            sldAngle.Value = 0;
            sldSkew.Value = 0;
        }
    }
}
