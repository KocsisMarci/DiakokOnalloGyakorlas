using System.Security.RightsManagement;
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
using System.IO;
using System.Text.Json;

namespace DiákokÖnállóGyakorlás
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

        public class Nev { 
                public string vezetéknév { get; set; }
                public string keresztnév { get; set; }

                public Nev(string vezetéknév, string keresztnév) {
                this.vezetéknév = vezetéknév;
                this.keresztnév = keresztnév;
                }

            public override string ToString()
            {
                return this.vezetéknév + " " + this.keresztnév;
            }


        };


        public class Diak { 
            public Nev név { get; set; }
            public string telefonszám { get; set; }

            public string emailcím { get; set; }

            public int zsebpénz { get; set; }

            public string telefonTípus { get; set; }
            public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefonTípus) {
                this.név = név;
                this.telefonszám = telefonszám;
                this.emailcím = emailcím;
                this.zsebpénz = zsebpénz;
                this.telefonTípus = telefonTípus;
            }


        };

        List<Diak> diakok;

        private  void jsonbol(object sender, RoutedEventArgs e) {
            string szoveg =  File.ReadAllText("diakok.json");

            diakok = JsonSerializer.Deserialize<List<Diak>>(szoveg);

            dataGrid.ItemsSource = diakok;
        }

        private void jsonbe(object sender, RoutedEventArgs e) { 
        
        }

        private void hozzaadas(object sender, RoutedEventArgs e) { }

        private void modositas(object sender, RoutedEventArgs e) { }


        private void torles(object sender, RoutedEventArgs e) { 
        
        }

        private void valtas(object sender, RoutedEventArgs e) { 
        
        }
    }
}