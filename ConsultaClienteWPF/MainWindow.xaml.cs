using System.Linq;
using System.Windows;
using ConsultaClienteWPF.Models;

namespace ConsultaClienteWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCargar_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new ClienteContext())
            {
                var lista = context.Alumnos.ToList();
                dgAlumnos.ItemsSource = lista;
            }
        }

        private void dgAlumnos_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
    }
}
