using System.Windows;
using WpfApp5.Pages;

namespace WpfApp5
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Wire sidebar events to navigate the Frame
            SidebarControl.DashboardClicked += (s, e) => MainFrame.Navigate(new Dashboard());
            SidebarControl.AgentManagementClicked += (s, e) => MainFrame.Navigate(new HRAgentManagement());
            SidebarControl.PayrollClicked += (s, e) => MainFrame.Navigate(new Payroll());
            SidebarControl.IncentivesClicked += (s, e) => MainFrame.Navigate(new Incentives());
        }
    }
}
