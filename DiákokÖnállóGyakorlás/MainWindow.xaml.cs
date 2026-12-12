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
using System.Text.Encodings.Web;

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
            var bealllitasok = new JsonSerializerOptions { 
                WriteIndented=true,
                Encoder=JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };


            string szoveg = JsonSerializer.Serialize<List<Diak>>(diakok);

            File.WriteAllText("diakok.json", szoveg);

        }

        private void hozzaadas(object sender, RoutedEventArgs e) {
            ComboBoxItem kivalasztott = tipus.SelectedItem as ComboBoxItem;

            Diak diak = new Diak(new Nev(vezNev.Text, kerNev.Text),tel.Text, email.Text, int.Parse(penz.Text), kivalasztott.Content.ToString());
            diakok.Add(diak);
            vezNev.Text = "";
            kerNev.Text = "";
            tel.Text = "";
            email.Text = "";
            penz.Text = "";


            dataGrid.Items.Refresh();
            jsonbe(sender,e);
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is not Diak) {
                MessageBox.Show("Ki kell választani egy diákot a módosításhoz", "üzenet", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            else
            {
                torles(sender, e);
                hozzaadas(sender, e);

            }
        }

        private void torles(object sender, RoutedEventArgs e) {
            if (dataGrid.SelectedItem is Diak) {
                Diak torlendo = (Diak)dataGrid.SelectedItem;
                diakok.Remove(torlendo);
                /*
                vezNev.Text = "";
                kerNev.Text = "";
                tel.Text = "";
                email.Text = "";
                penz.Text = "";
                */
                dataGrid.ItemsSource = diakok; //Mondjuk ez mellőzhető mert már beállítottuk
                dataGrid.Items.Refresh();
                jsonbe(sender, e);
            }

            else
            {
                MessageBox.Show("A törléshez ki kell választani egy diákot");
            }
        }



        private void valtas(object sender, RoutedEventArgs e) {
            if (dataGrid.SelectedItem is Diak)
            {
                Diak adott = dataGrid.SelectedItem as Diak;


                vezNev.Text=adott.név.vezetéknév;
                
                kerNev.Text=adott.név.keresztnév;
                tel.Text = adott.telefonszám;
                email.Text=adott.emailcím;
                penz.Text=adott.zsebpénz.ToString();

                //Tudom, hogy suliban nem így csináltuk
                switch (adott.telefonTípus) {
                    case "iphone":
                        tipus.SelectedIndex = 0;
                        break;

                    case "android":
                        tipus.SelectedIndex = 1;
                        break;

                    case "egyéb":
                        tipus.SelectedIndex = 2;
                        break;

                    default:
                        MessageBox.Show("Hiba történt", "Érdekes eset", MessageBoxButton.OK, MessageBoxImage.Error);
                        break;
                }
            
        }
    }
    }
}