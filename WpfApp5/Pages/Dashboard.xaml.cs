using System.Collections.ObjectModel;
using System.Windows.Controls;
using WpfApp5.Models;

namespace WpfApp5.Pages
{
    public partial class Dashboard : Page
    {
        public ObservableCollection<AgentData> AgentList { get; set; }

        public Dashboard()
        {
            InitializeComponent();

            // Sample data
            AgentList = new ObservableCollection<AgentData>
            {
                new AgentData { Id = "1", Name = "John Doe", Commission = "$4,500", Sold = "3" },
                new AgentData { Id = "2", Name = "Jane Smith", Commission = "$3,800", Sold = "2" },
                new AgentData { Id = "3", Name = "Alex Johnson", Commission = "$5,200", Sold = "4" }
            };

            // Set DataContext so DataGrid can bind
            DataContext = this;
        }
    }
}
