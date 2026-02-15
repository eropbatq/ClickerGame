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

        private bool _boostActive = false;
        private int _boostMultiplier = 1;
        private System.Timers.Timer _autoClickTimer;

        // Изменяем обработчик клика с учётом бустера
        private void ClickButton_Click(object sender, RoutedEventArgs e)
        {
            _clicks += _boostMultiplier;
            CounterText.Text = $"Кликов: {_clicks}";
        }

        private void BoostButton_Click(object sender, RoutedEventArgs e)
        {
            if (_clicks >= 10)
            {
                _clicks -= 10;
                _boostActive = true;
                _boostMultiplier = 2;
                BoostStatus.Text = "Усиление активно!";
                CounterText.Text = $"Кликов: {_clicks}";
            }
        }

        private void AutoClickerButton_Click(object sender, RoutedEventArgs e)
        {
            if (_clicks >= 20 && _autoClickTimer == null)
            {
                _clicks -= 20;
                CounterText.Text = $"Кликов: {_clicks}";
                _autoClickTimer = new System.Timers.Timer(1000);
                _autoClickTimer.Elapsed += (s, args) =>
                {
                    // Добавляем клик каждую секунду в UI поток
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        _clicks += _boostMultiplier;
                        CounterText.Text = $"Кликов: {_clicks}";
                    });
                };
                _autoClickTimer.Start();
            }
        }
    }
    }
}

