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

namespace Gym_Management_System
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new MemberControl();

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new TrainerControl();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new PaymentControl();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new PaymentHistoryControl();
        }
    }
}