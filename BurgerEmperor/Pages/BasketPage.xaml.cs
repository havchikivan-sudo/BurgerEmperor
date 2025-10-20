using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Globalization;
using MailKit.Net.Smtp;
using System.Security.Authentication;
using System.Windows;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml.Linq;
using BurgerEmperor.Models;
using MaterialDesignThemes.Wpf;
using Microsoft.Office.Interop.Word;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;
using word = Microsoft.Office.Interop.Word;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using Button = System.Windows.Controls.Button;
using TextBox = System.Windows.Controls.TextBox;
using Task = System.Threading.Tasks.Task;
using MimeKit;
using System.Windows.Controls.Primitives;
using System.Data;

namespace BurgerEmperor.Pages
{
    /// <summary>
    /// Логика взаимодействия для BasketPage.xaml
    /// </summary>
    public partial class BasketPage : System.Windows.Controls.Page
    {

        public static int totalCost = 0;
        DispatcherTimer _timerCost;
        int orderNumber = 0;
        Client necUser = new Client();
        Account necAcount = new Account();
        DateTime dateTime = new DateTime();
        int writefBall = 0;//кол во баллов, для списывания
        public BasketPage()
        {
            InitializeComponent();
            necUser = MenuPage.dataBase.Clients.FirstOrDefault(x => x.Mail == MenuPage.maillUser);
            if(necUser != null)
            {
                necAcount = MenuPage.dataBase.Accounts.FirstOrDefault(y => y.Id == necUser.IdAccount);
            }
            _timerCost = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };
            _timerCost.Tick += _timerCost_Tick;
            _timerCost.Start();
            if (writefBall <= 0)
            {
                StpointsDeb.Visibility = Visibility.Hidden;
                ToBPoints.Visibility = Visibility.Hidden;
            }
            TbCountPosition.Text += " " + MenuPage.CheckProduct.Count().ToString();
            UpdateBasketItems();

        }

        private void _timerCost_Tick(object? sender, EventArgs e)
        {
            if(totalCost < 0)
            {
                totalCost = 0;
              
            }
            TbCost.Text = "ИТОГО:" + " " + totalCost.ToString() + " ₽";
           
        }

        private void UpdateBasketItems()
        {
            foreach (var item in MenuPage.CheckProduct)
            {
                item.Picture = MenuPage.dataBase.Products.FirstOrDefault(x => x.Name == item.NameProduct)?.Picture;
                totalCost += int.Parse(item.PriceProduct) * item.Count;
                LvMain.Items.Add(item);
            }
            UpdateWriteBall();
            StpointsDeb.Visibility = Visibility.Visible;
        }
        public void UpdateWriteBall()//метод обновление баллов списания
        {
            if (MenuPage.maillUser != "нет" && necAcount.LoyaltyPoints > 0)
            {
                if (necAcount.LoyaltyPoints * 10 < totalCost)
                {
                    writefBall = necAcount.LoyaltyPoints;
                }
                else
                {
                    writefBall = necAcount.LoyaltyPoints - (Math.Abs(necAcount.LoyaltyPoints * 10 - totalCost) / 10);
                }
                ToBPoints.Visibility = Visibility.Visible;
                LbPoints.Content = $"Списать {writefBall} б.";


            }
        }
        private void PackIcon_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            RecountTotalCost();
            ToBPoints.IsChecked = false;
            MenuPage._totalCost = totalCost;
            totalCost = 0;
            MainWindow.MainFrame.GoBack();


        }

        private void PacBack_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is PackIcon packIcon)
            {
                packIcon.Opacity = 0.4;
            }
        }

        private void PacBack_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is PackIcon packIcon)
            {
                packIcon.Opacity = 1.0;
            }

        }

        private void BtPluc_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button bt)
            {

                if (bt.Parent is StackPanel stack)
                {
                    if (stack.Children[0] is TextBox tb)
                    {
                        tb.Text = (int.Parse(tb.Text) + 1).ToString();
                    }
                    if (stack.Parent is StackPanel StMain && StMain.Name == "StMain")
                    {
                        if (StMain.Children[1] is StackPanel stInfo)
                        {
                            string nameProduct = "";
                            if (stInfo.Children[0] is TextBlock tbName)
                            {
                                nameProduct = tbName.Text;
                            }
                            MenuPage.CheckProduct.FirstOrDefault(x => x.NameProduct == nameProduct).Count += 1;
                            if (stInfo.Children[1] is TextBlock tbPrice)
                            {
                                string addPrice = "";
                                foreach (char item in tbPrice.Text)
                                {
                                    if (char.IsDigit(item))
                                    {
                                        addPrice += item;
                                    }
                                }
                                totalCost += int.Parse(addPrice);
                                UpdateWriteBall();


                            }
                        }
                    }
                }
            }
        }

        private void BtMinuc_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button bt)
            {
                int tbCount = 1;
                if (bt.Parent is StackPanel stack)
                {
                    if (stack.Children[0] is TextBox tb)
                    {
                        if ((int.Parse(tb.Text) > 1))
                        {
                            tbCount = int.Parse(tb.Text);
                            tb.Text = (int.Parse(tb.Text) - 1).ToString();
                        }

                    }
                    if (tbCount > 1)
                    {
                        if (stack.Parent is StackPanel StMain && StMain.Name == "StMain")
                        {
                            if (StMain.Children[1] is StackPanel stInfo)
                            {
                                string nameProduct = "";
                                if (stInfo.Children[0] is TextBlock tbName)
                                {
                                    nameProduct = tbName.Text;
                                }
                                MenuPage.CheckProduct.FirstOrDefault(x => x.NameProduct == nameProduct).Count -= 1;
                                if (tbCount >= 1)
                                {
                                    if (stInfo.Children[1] is TextBlock tbPrice)
                                    {
                                        string addPrice = "";
                                        foreach (char item in tbPrice.Text)
                                        {
                                            if (char.IsDigit(item))
                                            {
                                                addPrice += item;
                                            }
                                        }
                                        totalCost -= int.Parse(addPrice);
                                        UpdateWriteBall();


                                    }
                                }
                            }
                        }

                    }

                }
            }
        }

        private void PiDelete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is PackIcon packIcon)
            {
                if (packIcon.Parent is StackPanel StMain && StMain.Name == "StMain")
                {
                    if (StMain.Children[1] is StackPanel stInfo)
                    {
                        if (stInfo.Children[0] is TextBlock tbName)
                        {
                            foreach (var item in MenuPage.CheckProduct)
                            {
                                if (item.NameProduct == tbName.Text)
                                {
                                    totalCost -= (int.Parse(MenuPage.CheckProduct.FirstOrDefault(y => y.NameProduct == tbName.Text).PriceProduct)
                                        * MenuPage.CheckProduct.FirstOrDefault(y => y.NameProduct == tbName.Text).Count);
                                    MenuPage.CheckProduct.Remove(item);
                                    LvMain.Items.Remove(item);
                                    TbCountPosition.Text = "Кол-во позиций:" + $" {MenuPage.CheckProduct.Count}";
                                    MenuPage.LbPosit.Content = MenuPage.CheckProduct.Count;
                                    break;
                                }
                            }
                        }
                    }
                }
                UpdateWriteBall();
                RecountTotalCost();
                ToBPoints.IsChecked = false;
            }
        }
        private void EndBuy()
        {
            totalCost = 0;
            MenuPage._totalCost = 0;
            MenuPage.CheckProduct.Clear();
            MenuPage._totalCost = 0;
            GrCheck.Visibility = Visibility.Hidden;
        }
        public async Task SendWordEmail()
        {
            using var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress("BurgerEmperor", "ivankhavtorin@mail.ru"));
            emailMessage.To.Add(new MailboxAddress("", MenuPage.maillUser));
            emailMessage.Subject = "Чек";
            var attachment = new MimePart("application", "vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                Content = new MimeContent(File.OpenRead($@"{Directory.GetCurrentDirectory()}\Чек Burger Emperor {DateTime.Now.ToString("dd.MM.yyyy")}.docx"), ContentEncoding.Default),
                ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                ContentTransferEncoding = ContentEncoding.Base64,
                FileName = Path.GetFileName($@"{Directory.GetCurrentDirectory()}\Чек Burger Emperor {DateTime.Now.ToString("dd.MM.yyyy")}.docx")
            };
            var multipart = new Multipart("mixed");
            multipart.Add(attachment);
            emailMessage.Body = multipart;
            using (var client = new SmtpClient())
            {
                try
                {
                    // Используйте SSL для безопасности
                    await client.ConnectAsync("smtp.mail.ru", 465, true);
                    await client.AuthenticateAsync("ivankhavtorin@mail.ru", "wwSeEIRXlCmWxZQb4VKR");
                    await client.SendAsync(emailMessage);
                    if(ToBPoints.IsChecked == true)//списание баллов лояльности
                    {
                        necAcount.LoyaltyPoints = necAcount.LoyaltyPoints - writefBall;
                        MenuPage.dataBase.SaveChanges();
                    }
                    else
                    {
                        //добавление баллов лояльности
                        decimal discount = totalCost * 0.1m;
                        necAcount.LoyaltyPoints += (int)(discount / 10);
                        MenuPage.dataBase.SaveChanges();
                    }
                    //запись продажи в бд
                    RecordSaleDatabase();
                    MessageBox.Show("Спасибо за заказ,мы вам прислали чек на почту");
                    EndBuy();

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
        private async void BtPayment_Click(object sender, RoutedEventArgs e)//создание ворд чека
        {
            if(MenuPage.maillUser != "нет")
            {
                word.Document doc = null;
                word.Application app = new word.Application();
                try
                {
                    // Создаём объект приложения               
                    // Путь до шаблона документа
                    string source = $@"{Directory.GetCurrentDirectory()}\шаблон.docx";
                    // Открываем
                    doc = app.Documents.Open(source);
                    doc.Activate();

                    // Добавляем информацию
                    // wBookmarks содержит все закладки
                    word.Bookmarks wBookmarks = doc.Bookmarks;
                    word.Range wRange;
                    wRange = wBookmarks["tableOrder"].Range;
                    var table = doc.Tables.Add(wRange, MenuPage.CheckProduct.Count + 1, 2, 0);
                    float totalWidth = 500f;

                    float widthCol1 = totalWidth * 0.7f;
                    float widthCol2 = totalWidth * 0.3f; 

                    // Устанавливаем ширину столбцов
                    table.Columns[1].SetWidth(widthCol1, Microsoft.Office.Interop.Word.WdRulerStyle.wdAdjustNone);
                    table.Columns[2].SetWidth(widthCol2, Microsoft.Office.Interop.Word.WdRulerStyle.wdAdjustNone);
                    // Заполняем строки с данными
                    for (int i = 0; i < MenuPage.CheckProduct.Count; i++)
                    {
                        var current = MenuPage.CheckProduct[i];
                        table.Cell(i + 2, 1).Range.Text = current.NameProduct;
                        string totalPrice = $"{current.Count} * {current.PriceProduct} ₽";
                        table.Cell(i + 2, 2).Range.Text = totalPrice;
                    }
                    wBookmarks["date"].Range.Text = DateTime.Now.ToString("dd.MM.yyyy");
                    string currentTime = DateTime.Now.ToString("HH:mm:ss");
                    dateTime = DateTime.Now;
                    wBookmarks["time"].Range.Text = currentTime;
                    Random random = new Random();
                    orderNumber = random.Next(100, 1001);
                    wBookmarks["numberOrderOne"].Range.Text = orderNumber.ToString();
                    var numTwo = wBookmarks["numberOrderTwo"].Range;
                    numTwo.Text = orderNumber.ToString();
                    numTwo.Font.Size = 60;
                    numTwo.Bold = 1;
                    var totalCost = wBookmarks["totalCost"].Range;
                    totalCost.Text = TbCost.Text;
                    totalCost.Font.Size = 20;
                    totalCost.Bold = 1;
                    doc.SaveAs2($@"{Directory.GetCurrentDirectory()}\Чек Burger Emperor {DateTime.Now.ToString("dd.MM.yyyy")}.docx");
                    doc.Close();
                    doc = null;
                    app.Quit();

                    await SendWordEmail();
                    MainWindow.MainFrame.Navigate(new InputPage());


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                GrCheck.Visibility = Visibility.Visible;
            }
            

        }
        public void RecountTotalCost()//пересчёт итоговой стоимости
        {
            totalCost = 0;
            foreach (var item in MenuPage.CheckProduct)
            {
                totalCost += int.Parse(item.PriceProduct) * item.Count;
            }
        }
        private void ToBPoints_Click(object sender, RoutedEventArgs e)//списывание былло
        {
            var tob = sender as ToggleButton;
            if (tob != null)
            {
                if (tob.IsChecked == true)
                {
                    totalCost -= writefBall * 10;
                }
                else
                {
                    RecountTotalCost();
                }
            }
        }

        private void BtCancel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Спасибо за заказ");
            EndBuy();
            MainWindow.MainFrame.Navigate(new InputPage());
        }
        public void RecordSaleDatabase()//запись продаж в бд
        {
            Sale sale = new Sale();
            if (!MenuPage.dataBase.Sales.Any())
            {
                sale.ReceiptNumber = 1;
            }
            else
            {
                sale.ReceiptNumber = MenuPage.dataBase.Sales.Max(x => x.ReceiptNumber) + 1;
            }
            sale.TotalCost = totalCost;
            sale.OrderNumber = orderNumber;
            sale.DateTime = dateTime;
            sale.IdClient = necUser.Id;
            MenuPage.dataBase.Sales.Add(sale);
            MenuPage.dataBase.SaveChanges();

            foreach (var item in MenuPage.CheckProduct)
            {
                Product product = MenuPage.dataBase.Products.FirstOrDefault(x => x.Name == item.NameProduct);
                ProductSale productSale = new ProductSale();
                if (!MenuPage.dataBase.ProductSales.Any())
                {
                    productSale.RecordNumber = 1;
                }
                else
                {
                    productSale.RecordNumber = MenuPage.dataBase.ProductSales.Max(x => x.RecordNumber) + 1;
                }
                productSale.ReceiptNumber = sale.ReceiptNumber;
                productSale.ArticleProduct = product.ArticleNumber;
                productSale.Count = item.Count;
                MenuPage.dataBase.ProductSales.Add(productSale);
                MenuPage.dataBase.SaveChanges();
            }


        }
        private async void BtMail_Click(object sender, RoutedEventArgs e)//отправка чека на почта без акаунта
        {
            string email = TbMail.Text;
            if (!string.IsNullOrEmpty(email))
            {
                using var emailMessage = new MimeMessage();
                emailMessage.From.Add(new MailboxAddress("BurgerEmperor", "ivankhavtorin@mail.ru"));
                emailMessage.To.Add(new MailboxAddress("", TbMail.Text));
                emailMessage.Subject = "Чек";
                var attachment = new MimePart("application", "vnd.openxmlformats-officedocument.wordprocessingml.document")
                {
                    Content = new MimeContent(File.OpenRead($@"{Directory.GetCurrentDirectory()}\Чек Burger Emperor {DateTime.Now.ToString("dd.MM.yyyy")}.docx"), ContentEncoding.Default),
                    ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                    ContentTransferEncoding = ContentEncoding.Base64,
                    FileName = Path.GetFileName($@"{Directory.GetCurrentDirectory()}\Чек Burger Emperor {DateTime.Now.ToString("dd.MM.yyyy")}.docx")
                };
                var multipart = new Multipart("mixed");
                multipart.Add(attachment);
                emailMessage.Body = multipart;
                using (var client = new SmtpClient())
                {
                    try
                    {
                        // Используйте SSL для безопасности
                        await client.ConnectAsync("smtp.mail.ru", 465, true);
                        await client.AuthenticateAsync("ivankhavtorin@mail.ru", "wwSeEIRXlCmWxZQb4VKR");
                        await client.SendAsync(emailMessage);
                        GrCheck.Visibility = Visibility.Hidden;
                        EndBuy();
                        MessageBox.Show("Спасибо за заказ,мы вам прислали чек на почту");
                        MainWindow.MainFrame.Navigate(new InputPage());
                        MenuPage.CheckProduct.Clear();
                        MenuPage._totalCost = 0;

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
        }
    }
}

