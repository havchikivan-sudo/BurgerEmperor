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
using System.Windows.Threading;
using BurgerEmperor.Models;
namespace BurgerEmperor.Pages
{
    /// <summary>
    /// Логика взаимодействия для GetCodePage.xaml
    /// </summary>
    public partial class GetCodePage : Page
    {
        BurgerEmperorContext database = new BurgerEmperorContext();
        List<TextBox> textBlocks;
        string _mail;
        string _number;
        string _fullname;
        int _cod;
        DispatcherTimer _codDot;
        int sec = 0;
        public GetCodePage(string mail,string number,string fullName,int cod)
        {
            InitializeComponent();
            MainWindow.ellipse.Visibility = Visibility.Hidden;
            MainWindow.Grphon.Visibility = Visibility.Hidden;
            _mail = mail;
            _number = number;
            _fullname = fullName;
            _cod = cod; 
            textBlocks = new List<TextBox>
            {
                TbOne,
                TbTwo,
                TbThree,
                TbFour
            };
            TbOne.Focus();// ввод будет осуществятся сразу в первмо textbox
            _codDot = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(300)
            };
            _codDot.Tick += _codDot_Tick;
            _codDot.Start();
        }

        private void _codDot_Tick(object? sender, EventArgs e)
        {
           sec++;
            if(sec == 4)
            {
                LbCod.Content = "Мы отправили код на почту";
                sec = 0;
            }
            else
            {
                LbCod.Content += " .";
            }
        }

        private void Tb_TextChanged(object sender, TextChangedEventArgs e)// методввода кода к textBox
        {
            if(sender is TextBox tb)
            { 

                for (int i = 0;i < textBlocks.Count() - 1; i++ )
                {
                    if (tb.Name == textBlocks[i].Name)
                    {
                        var necessary = textBlocks[i + 1];
                        foreach (TextBox item in StMain.Children)
                        {
                            if (item is TextBox textBox && textBox == necessary)
                            {

                                item.Focus();
                                break;
                            }
                        }
                        break;
                    }
                    e.Handled = true;
                }
            }
            if(TbOne.Text != "" && TbTwo.Text != "" && TbThree.Text != "" && TbFour.Text != "")
            {
                string str = "";
                string _surName = "";
                string _name = "";
                string _middlename = "";
                foreach(var item in textBlocks)
                {
                    str += item.Text;
                }
                if(str == _cod.ToString())
                {
                    string[] words = _fullname.Split(' ');
                    int id;
                    if (!database.Clients.Any())
                    {
                        id = 1; 
                    }
                    else
                    {
                        id = database.Clients.Max(x => x.Id) + 1;
                    }
                    for(int i = 0; i < words.Length; i++)
                    {
                        if(i == 0)
                        {
                            _surName = words[i];
                        }
                        if(i == 1)
                        {
                            _name = words[i];
                        }
                        if(i == 2)
                        {
                            _middlename = words[i];
                        }
                    }
                    Account account = new Account();
                    if (!database.Accounts.Any())
                    {
                        account.Id = 1;
                    }
                    else
                    {
                        account.Id = database.Accounts.Max(x => x.Id) + 1;
                    }
                    account.Status = "зарегистрирован";
                    account.RegistrationDate = DateOnly.FromDateTime(DateTime.Now);
                    account.LoyaltyPoints = 0;
                    database.Accounts.Add(account);
                    database.SaveChanges();
                    Client client = new Client() {Mail = _mail,PhoneNumber = _number,Surname = _surName, Name = _name, MiddleName = _middlename, Id = id,IdAccount = account.Id};
                    database.Clients.Add(client);
                    database.SaveChanges();
                    MainWindow.MainFrame.Navigate(new MenuPage(_mail, _number, _fullname));
                }
                else
                {
                    MessageBox.Show("Код неверный");
                }
            }
        }

        private void TbOne_KeyDown(object sender, KeyEventArgs e)//автоматические переход на след textbox
        {
            if (e.Key == Key.Back)
            {
                TextBox currentTextBox = sender as TextBox;
                int currentIndex = textBlocks.IndexOf(currentTextBox);
                currentTextBox.Text = "";

                if (currentIndex > 0)
                {
                    textBlocks[currentIndex - 1].Focus();
                }
                else
                {
                    textBlocks[currentIndex].Focus();
                }
                e.Handled = true; 
            }
            if(e.Key == Key.Left)
            {
                TextBox currentTextBox = sender as TextBox;
                int currentIndex = textBlocks.IndexOf(currentTextBox);

                if (currentIndex > 0)
                {
                    textBlocks[currentIndex - 1].Focus();
                }
                else
                {
                    textBlocks[currentIndex].Focus();
                    e.Handled = true; 
                }
            }
            if (e.Key == Key.Right)
            {
                TextBox currentTextBox = sender as TextBox;
                int currentIndex = textBlocks.IndexOf(currentTextBox);

                if (currentIndex < textBlocks.Count() - 1)
                {
                    textBlocks[currentIndex + 1].Focus();
                }
                else
                {
                    textBlocks[currentIndex].Focus();
                    e.Handled = true;
                }
            }
        }
    }
}

