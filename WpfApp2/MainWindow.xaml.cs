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

namespace WpfApp2
{

    public partial class MainWindow : Window
    {
        List<Car> CarList = new List<Car>()
        {
            new Car("123ABC", 5, false, 95000, "Red", new DateTime(2020, 5, 12), 1),
            new Car("456DEF", 2, true, 250000, "Blue", new DateTime(2023, 3, 25), 1),
            new Car("789GHI", 7, false, 180000, "Black", new DateTime(2021, 11, 5), 2),
            new Car("321JKL", 4, false, 75000, "White", new DateTime(2019, 6, 10), 3),
            new Car("654MNO", 5, true, 310000, "Yellow", new DateTime(2024, 1, 15), 1),
            new Car("987PQR", 2, true, 270000, "Green", new DateTime(2022, 9, 8), 1),
            new Car("159STU", 5, false, 120000, "Silver", new DateTime(2020, 4, 20), 2),
            new Car("753VWX", 4, false, 88000, "Gray", new DateTime(2018, 2, 17), 3),
            new Car("852YZA", 5, false, 99000, "Orange", new DateTime(2021, 12, 1), 2),
            new Car("951BCD", 2, true, 320000, "Red", new DateTime(2023, 8, 30), 1)
        };

        public MainWindow()
        {
            InitializeComponent();

            car.ItemsSource = CarList;
            car2.ItemsSource = CarList;

        }
        private void Hover(object sender, RoutedEventArgs e)
        {
            Details.Text = car.SelectedItem.ToString();
        }

        private void Hover1(object sender, RoutedEventArgs e)
        {
            Details1.Text = car.SelectedItem.ToString();
        }
    }
}