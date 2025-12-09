using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp5.Controls
{
    public partial class Sidebar : UserControl
    {
        public event RoutedEventHandler DashboardClicked;
        public event RoutedEventHandler AgentManagementClicked;
        public event RoutedEventHandler PayrollClicked;
        public event RoutedEventHandler IncentivesClicked;

        private Button _selectedButton;

        public Sidebar()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                HighlightButton(btn);

                switch (tag)
                {
                    case "Dashboard":
                        DashboardClicked?.Invoke(this, e);
                        break;
                    case "AgentManagement":
                        AgentManagementClicked?.Invoke(this, e);
                        break;
                    case "Payroll":
                        PayrollClicked?.Invoke(this, e);
                        break;
                    case "Incentives":
                        IncentivesClicked?.Invoke(this, e);
                        break;
                }
            }
        }

        private void HighlightButton(Button btn)
        {
            // Reset previous button
            if (_selectedButton != null)
            {
                _selectedButton.Background = Brushes.Transparent;
            }

            // Highlight current button
            btn.Background = new SolidColorBrush(Color.FromRgb(21, 101, 192)); // darker blue
            _selectedButton = btn;
        }
    }
}
