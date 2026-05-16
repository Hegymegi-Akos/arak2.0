using ArakCli;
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


namespace ArakClli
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

        private void dtgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dtgAdatok.SelectedIndex > -1)
            {
                labNev.Content = Program.arak[dtgAdatok.SelectedIndex].Megnevezes;
                pgbProgress.Value = Program.arak[dtgAdatok.SelectedIndex].Valtozas();
            }

        }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Program.Beolvasas();
            dtgAdatok.ItemsSource = Program.arak;
        }
        private void btnTorles_Click(object sender, RoutedEventArgs e)
        {
            {
                if (dtgAdatok.SelectedIndex > -1)
                {
                    Program.arak.RemoveAt(dtgAdatok.SelectedIndex);
                    dtgAdatok.Items.Refresh();
                }
                else
                {
                    MessageBox.Show("Nincs kijeleölt elem!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StreamWriter sw = new StreamWriter("Termekek.txt");
                foreach (var item in Program.arak)
                {
                    sw.WriteLine($"{item.Megnevezes} ==> {(item.Valtozas() > 0 ? "+" : "")} {item.Valtozas()}");
                }
                sw.Close();
                MessageBox.Show("Sikeres mentés");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }



}
