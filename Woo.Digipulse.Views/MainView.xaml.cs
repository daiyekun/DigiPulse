using System.Windows;
using Woo.DigiPulse.ViewModels;

namespace Woo.DigiPulse.Views
{
    /// <summary>
    /// MainView.xaml 的交互逻辑
    /// </summary>
    public partial class MainView : Window
    {
        private readonly MainViewModel _viewModel;
        public MainView(MainViewModel mainViewModel)
        {
            InitializeComponent();
            _viewModel= mainViewModel ?? throw new ArgumentNullException(nameof(mainViewModel));
            DataContext = _viewModel;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
