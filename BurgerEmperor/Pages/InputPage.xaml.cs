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
using BurgerEmperor.Models;
namespace BurgerEmperor.Pages
{
    /// <summary>
    /// Логика взаимодействия для InputPage.xaml
    /// </summary>
    public partial class InputPage : Page
    {
        BurgerEmperorContext _database = new BurgerEmperorContext();
        public InputPage()
        {
            InitializeComponent();
            MainWindow.ellipse.Visibility = Visibility.Visible;
            MainWindow.Grphon.Visibility = Visibility.Visible;
        }

        private void BtINput_Click(object sender, RoutedEventArgs e)// метод входа
        {
           string mail = TbMail.Text;
           string number = TbNumber.Text;
           if(mail == "" || number == "")
           {
                MessageBox.Show("Введите незаполненные поля");
           }
           else
           {
               var necessary = _database.Clients.FirstOrDefault(x => x.Mail == mail && x.PhoneNumber == number);
               if(necessary != null)
               {
                    string fullname = necessary.Surname + " " + necessary.Name + " " + necessary.MiddleName;
                    MainWindow.MainFrame.Navigate(new MenuPage(necessary.Mail, necessary.PhoneNumber, fullname));
               }
               else
               {
                   MessageBox.Show("Пользователь не найден");
               }
           }
        }

        private void BtRegistrat_Click(object sender, RoutedEventArgs e)// переходна страницу регистрации
        {
            MainWindow.MainFrame.Navigate(new RegistratPage());
        }

        private void BtINput_MouseEnter(object sender, MouseEventArgs e)// наведение на кнопку
        {
            if (sender is Button bt)
            {
                if (bt.Name == "BtINput")
                {
                    BtINput.Foreground = new SolidColorBrush(Colors.WhiteSmoke);
                }
                if (bt.Name == "BtRegistrat")
                {
                    BtRegistrat.Foreground = new SolidColorBrush(Colors.WhiteSmoke);
                }
            }
            if(sender is TextBlock tb)
            {
                if(tb.Name == "TbSkip")
                {
                    TbSkip.Foreground = new SolidColorBrush(Colors.WhiteSmoke);
                }
            }
        }

        private void BtINput_MouseLeave(object sender, MouseEventArgs e)// отведение мыши от кнопки
        {
            if(sender is Button bt){
                if(bt.Name == "BtINput")
                {
                    BtINput.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#262525"));
                }
                if(bt.Name == "BtRegistrat")
                {
                    BtRegistrat.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#262525"));
                }
            }
            if(sender is TextBlock tb)
            {
                if(tb.Name == "TbSkip")
                {
                    TbSkip.Foreground = new SolidColorBrush(Colors.Gray);
                }
            }
        }

        private void TbSkip_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)// пропустить авторизацию
        {
            MainWindow.MainFrame.Navigate(new MenuPage("нет","нет","нет"));
        }

        private void TbNumber_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }
        public static bool IsTextAllowed(string text)
        {
            // Проверяем, состоит ли текст только из цифр
            foreach (char c in text)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
