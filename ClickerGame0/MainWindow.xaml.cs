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
using System.Timers;

namespace ClickerGame0
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private int _clicks = 0;


        private bool _boostActive = false;
        private int _boostMultiplier = 1;
        private Timer _boostTimer; 


        private Timer _autoClickTimer;

        public MainWindow()
        {
            InitializeComponent();
        }


        private void ClickButton_Click(object sender, RoutedEventArgs e)
        {
            _clicks += _boostMultiplier;
            CounterText.Text = $"Кликов: {_clicks}";
        }

        // Смена цвета фона (кастомизация)
        private void CustomizeButton_Click(object sender, RoutedEventArgs e)
        {
            Random rand = new Random();
            this.Background = new SolidColorBrush(Color.FromRgb((byte)rand.Next(256), (byte)rand.Next(256), (byte)rand.Next(256)));
        }

        // Бустер усиления
        private void BoostButton_Click(object sender, RoutedEventArgs e)
        {
            if (_clicks >= 10 && !_boostActive)
            {
                _clicks -= 10;
                _boostActive = true;
                _boostMultiplier = 2;
                BoostStatus.Text = "Усиление активно (10 сек)";
                CounterText.Text = $"Кликов: {_clicks}";

                _boostTimer = new Timer(10000);
                _boostTimer.Elapsed += (s, args) =>
                {

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        _boostActive = false;
                        _boostMultiplier = 1;
                        BoostStatus.Text = "";
                    });
                    _boostTimer.Stop();
                    _boostTimer.Dispose();
                };
                _boostTimer.AutoReset = false;
                _boostTimer.Start();
            }
        }

        private void AutoClickerButton_Click(object sender, RoutedEventArgs e)
        {
            if (_clicks >= 20 && _autoClickTimer == null)
            {
                _clicks -= 20;
                CounterText.Text = $"Кликов: {_clicks}";

                _autoClickTimer = new Timer(1000); 
                _autoClickTimer.Elapsed += (s, args) =>
                {

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        _clicks += _boostMultiplier;
                        CounterText.Text = $"Кликов: {_clicks}";
                    });
                };
                _autoClickTimer.Start();
            }
        }


        private void Window_Closed(object sender, EventArgs e)
        {
            _boostTimer?.Stop();
            _autoClickTimer?.Stop();
        }
    }
}


