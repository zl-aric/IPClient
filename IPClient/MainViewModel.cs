using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Documents;

namespace IPClient
{
    public partial class MainViewModel : ObservableObject
    {
        /// <summary>
        /// 
        /// </summary>
        public MainViewModel()
        {
            // Initialize properties
            Porty = 13456;
            Prefix = string.Empty;
            Start = 1;
            RouteRulestr = string.Empty;
            OutRulestr = string.Empty;
        }

        [ObservableProperty]
        private int porty;

        [ObservableProperty]
        private string prefix;

        [ObservableProperty]
        private int start;

        [ObservableProperty]
        private string outRulestr;

        [ObservableProperty]
        private string routeRulestr;
    }
}