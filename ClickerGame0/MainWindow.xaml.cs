using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ClickerGame0
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
             }

            private int _clicks = 0;

        private void ClickButton_Click(object sender, RoutedEventArgs e)
        {
            _clicks++;
            CounterText.Text = $"Кликов: {_clicks}";
        }

        private void CustomizeButton_Click(object sender, RoutedEventArgs e)
        {
            // Простая кастомизация: случайный цвет фона окна
            Random rand = new Random();
            this.Background = new SolidColorBrush(Color.FromRgb((byte)rand.Next(256), (byte)rand.Next(256), (byte)rand.Next(256)));
        }
    }
}

