using Microsoft.Win32;
using Newtonsoft.Json;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IPClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = mainViewModel;
        }

        private MainViewModel mainViewModel = new MainViewModel();
        private List<IpItem> Ips = [];

        private void ImportButton_Click(object sender, RoutedEventArgs e)
        {
            Ips = new List<IpItem>();
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|All Files|*.*";
            openFileDialog.Title = "导入文件";

            if (openFileDialog.ShowDialog() == true)
            {
                string filePath = openFileDialog.FileName;
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var arrays = line.Split(":", StringSplitOptions.RemoveEmptyEntries);
                        if (arrays == null || arrays.Length != 4)
                        {
                            continue;
                        }
                        IpItem item = new IpItem();
                        item.Address = arrays[0];
                        item.Port = int.Parse(arrays[1]);
                        item.UserName = arrays[2];
                        item.Password = arrays[3];
                        this.Ips.Add(item);
                    }
                }

                MessageBox.Show($"导入完成，共导入{Ips.Count}");
            }
        }

        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            List<OutRule> outRules = [];
            List<RouteRule> routeRules = [];
            foreach (var ip in Ips)
            {
                var inboundTag = $"inbound-{mainViewModel.Porty}";
                var tag = $"{mainViewModel.Prefix}{mainViewModel.Start}";
                routeRules.Add(new RouteRule(tag, inboundTag));
                outRules.Add(new OutRule(tag, ip));
                mainViewModel.Start++;
            }

            mainViewModel.OutRulestr = JsonConvert.SerializeObject(outRules).TrimStart('[').TrimEnd(']');
            mainViewModel.RouteRulestr = JsonConvert.SerializeObject(routeRules).TrimStart('[').TrimEnd(']');
        }
    }
}