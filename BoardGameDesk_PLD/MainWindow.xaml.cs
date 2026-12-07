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

namespace BoardGameDesk_PLD
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<BoardGame> list = new List<BoardGame>();
        
        
        public MainWindow()
        {
            InitializeComponent();
            lb_Boardgames.ItemsSource = list;
            cb_BoardgameCategory.ItemsSource = ;


        }
    }
}