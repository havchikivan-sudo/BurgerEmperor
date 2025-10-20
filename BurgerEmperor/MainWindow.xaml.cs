using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using BurgerEmperor.Pages;
namespace BurgerEmperor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static Frame MainFrame;
        public static Window Window;

        private Random _random = new Random();
        private DispatcherTimer _timer;
        private DispatcherTimer _timerShade;
        private DoubleAnimation _lightShadeAnimation;
        private DoubleAnimation _blackShadeAnimation;
        private Color[] _lastColors = new Color[6]; 
        public static Ellipse ellipse;
        public static Grid Grphon;
        public MainWindow()
        {
            InitializeComponent();
            ellipse = ElAnim;
            Grphon = GrPhone;
            Window = this;
            MainFrame = FrMain;
            MainFrame.Navigate(new InputPage());
            GrPhone.Background = (LinearGradientBrush)ElAnim.Fill;
            StartGradientAnimation();

            _timerShade = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timerShade.Tick += _timerShade_Tick;
            _timerShade.Start();

            // Инициализация анимаций
            _lightShadeAnimation = new DoubleAnimation
            {
                Duration = TimeSpan.FromSeconds(2),
                EasingFunction = new QuadraticEase() { EasingMode = EasingMode.EaseInOut }
            };

            _blackShadeAnimation = new DoubleAnimation
            {
                Duration = TimeSpan.FromSeconds(2),
                EasingFunction = new QuadraticEase() { EasingMode = EasingMode.EaseInOut }
            };
        }

        private void _timerShade_Tick(object? sender, EventArgs e)
        {
            GrPhone.Background = (LinearGradientBrush)ElAnim.Fill;
            int shade = _random.Next(1, 3);
            double minValue = 0.1;
            double maxValue = 3.0;
            double randValue = minValue + (_random.NextDouble() * (maxValue - minValue));

            if (shade == 1)
            {
                _lightShadeAnimation.To = randValue;
                LightShade.BeginAnimation(GradientStop.OffsetProperty, _lightShadeAnimation);
            }
            else
            {
                _blackShadeAnimation.To = randValue;
                BlacktShade.BeginAnimation(GradientStop.OffsetProperty, _blackShadeAnimation);
            }
        }

        private void StartGradientAnimation()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(15) // Интервал смены градиента
            };
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private Color[] _predefinedColors = new Color[]
        {
    Color.FromRgb(75, 0, 130), // Индиго
    Color.FromRgb(255, 127, 80),
    Color.FromRgb(138, 43, 226), // Синий с фиолетовым оттенком
    Color.FromRgb(0, 0, 255), // Синий
    Color.FromRgb(0, 255, 255), // Циан
    Color.FromRgb(80, 200, 120),
    Color.FromRgb(255, 165, 0), // Оранжевый
    Color.FromRgb(255, 0, 0), // Красный
    Color.FromRgb(165, 42, 42),
    Color.FromRgb(255, 255, 0), // Желтый
    Color.FromRgb(255, 192, 203), // Розовый
    Color.FromRgb(128, 0, 128) // Пурпурный
        };

        private void Timer_Tick(object sender, EventArgs e)
        {
            var gradientBrush = (LinearGradientBrush)ElAnim.Fill;

            for (int i = 0; i < gradientBrush.GradientStops.Count; i++)
            {
                Color currentColor = gradientBrush.GradientStops[i].Color;

                Color randomPredefinedColor = _predefinedColors[_random.Next(0, _predefinedColors.Length)];

                Color newColor = GetMixedColor(currentColor, randomPredefinedColor);
                gradientBrush.GradientStops[i].Color = newColor;

                _lastColors[i] = newColor; // Сохраняем новые цвета
            }
        }

        private Color GetMixedColor(Color baseColor, Color mixColor)
        {
            byte r = (byte)Math.Clamp((baseColor.R + mixColor.R) / 2, 0, 255);
            byte g = (byte)Math.Clamp((baseColor.G + mixColor.G) / 2, 0, 255);
            byte b = (byte)Math.Clamp((baseColor.B + mixColor.B) / 2, 0, 255);
            return Color.FromRgb(r, g, b);
        }

    }
}