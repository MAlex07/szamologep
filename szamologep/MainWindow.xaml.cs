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

namespace szamologep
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

        private void btn_bevitel_Click(object sender, RoutedEventArgs e)
        {
            string szam = tb_adatbevitel1.Text;
            string[] reszek = szam.Split(' ');
            int elsoSzam = int.Parse(reszek[0]);
            string muvelet = reszek[1];
            int masodikSzam = int.Parse(reszek[2]);

            if (muvelet == "+")
            {
                int eredmeny = elsoSzam + masodikSzam;
                lb_eredmeny.Content = eredmeny;
            }
            else if (muvelet == "-")
            {
                int eredmeny = elsoSzam- masodikSzam;
                lb_eredmeny.Content= eredmeny;
            }
            else if(muvelet == "*")
            {
                int eredmeny = elsoSzam * masodikSzam;
                lb_eredmeny.Content =eredmeny;
            }
            else
            {
                int eredmeny = elsoSzam / masodikSzam;
                lb_eredmeny.Content = eredmeny;
            }
		}
	}
}