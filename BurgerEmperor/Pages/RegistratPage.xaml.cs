using MailKit.Net.Smtp;
using MimeKit;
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
using System;
using System.Threading.Tasks;

using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using MailKit;
using System.Security.Authentication;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;
using static System.Runtime.InteropServices.JavaScript.JSType;
using BurgerEmperor.Models;
namespace BurgerEmperor.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegistratPage.xaml
    /// </summary>
    public partial class RegistratPage : Page
    {
        int _rand = 0;
        BurgerEmperorContext _database = new BurgerEmperorContext();
        public RegistratPage()
        {
            InitializeComponent();
            MainWindow.ellipse.Visibility = Visibility.Visible;
            MainWindow.Grphon.Visibility = Visibility.Visible;

        }

private async void BtINput_Click(object sender, RoutedEventArgs e)// метод входа
{
    string mail = TbMail.Text;
    string number = TbNumber.Text;
    string fullName = TbFullName.Text;

    if (string.IsNullOrWhiteSpace(mail) || string.IsNullOrWhiteSpace(number) || string.IsNullOrWhiteSpace(fullName))
    {
        MessageBox.Show("Введите незаполненные поля");
    }
    else
    {
        // проверка на существование пользователя
        bool flag = true;
        foreach(var item in _database.Clients)
        {
            if(item.Mail == mail || item.PhoneNumber == number)
            {
                flag = false;
            }
        }
        if (flag)
        {
            _rand = new Random().Next(1000, 10000);
            await SendEmailAsync($"{mail}", "Код", $"{_rand}");
        }
        else
        {
           MessageBox.Show("Такой пользователь уже существует");
           TbMail.Text = "";
           TbNumber.Text = "";
           TbFullName.Text = "";
        }
    }
}

public async Task SendEmailAsync(string email, string subject, string message)// метод отправки кода на почту
{
    using var emailMessage = new MimeMessage();
    emailMessage.From.Add(new MailboxAddress("BurgerEmperor", "ivankhavtorin@mail.ru"));
    emailMessage.To.Add(new MailboxAddress("", email));
    emailMessage.Subject = subject;
    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Html)
    {
        Text = message
    };

    using (var client = new SmtpClient())
    {
        try
        {
            // Используйте SSL для безопасности
            await client.ConnectAsync("smtp.mail.ru", 465, true);
            await client.AuthenticateAsync("ivankhavtorin@mail.ru", "wwSeEIRXlCmWxZQb4VKR");
            await client.SendAsync(emailMessage);
            MainWindow.MainFrame.Navigate(new GetCodePage(TbMail.Text, TbNumber.Text, TbFullName.Text, _rand));
        }
        catch (AuthenticationException ae)
        {
             MessageBox.Show($"Введённая почта некорректна");
             return;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Введённая почта некорректна");
            return;
        }
        finally
        {
            await client.DisconnectAsync(true);

        }
    }
}
        private void BtINput_MouseEnter(object sender, MouseEventArgs e)
        {
            if(sender is TextBlock tb)
            {
                if(tb.Name == "TbSkip")
                {
                    TbSkip.Foreground = new SolidColorBrush(Colors.WhiteSmoke);
                }
            }
            else
            {
                BtINput.Foreground = new SolidColorBrush(Colors.WhiteSmoke);
            }
        }

        private void BtINput_MouseLeave(object sender, MouseEventArgs e)
        {
            if(sender is TextBlock tb)
            {
                if (tb.Name == "TbSkip")
                {
                    TbSkip.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#262525"));
                }
            }
            else
            {
                BtINput.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#262525"));
            }
        }

        private void TbSkip_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainWindow.MainFrame.Navigate(new MenuPage("нет", "нет", "нет"));
        }

        private void TbNumber_PreviewTextInput(object sender, TextCompositionEventArgs e)// метод который отключает ввод в TextBox символы кроме цифр
        {
            e.Handled = !InputPage.IsTextAllowed(e.Text);
        }
    }
}
