using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Brushes = System.Windows.Media.Brushes;
using Color = System.Windows.Media.Color;
using ColorConverter = System.Windows.Media.ColorConverter;
using Image = System.Windows.Controls.Image;
using Label = System.Windows.Controls.Label;
using ListView = System.Windows.Controls.ListView;
using ListViewItem = System.Windows.Controls.ListViewItem;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;
using BurgerEmperor.Classes;
using Microsoft.EntityFrameworkCore.Storage;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using MaterialDesignThemes.Wpf;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using HtmlAgilityPack;
using OpenQA.Selenium.Support.UI;
using BurgerEmperor.Models;
using System.Diagnostics.CodeAnalysis;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI; // Не забудьте добавить это пространство имен
using SeleniumExtras.WaitHelpers;
using static MaterialDesignThemes.Wpf.Theme;
using Point = System.Windows.Point;
using System.Windows.Controls.Primitives;
using static MaterialDesignThemes.Wpf.Theme.ComboBox;
using Popup = System.Windows.Controls.Primitives.Popup;
using TextBox = System.Windows.Controls.TextBox;
using Button = System.Windows.Controls.Button;
using Brush = System.Windows.Media.Brush;
using NAudio.Wave;
using Vosk;
using Model = Vosk.Model;
using Newtonsoft.Json.Linq;
using Microsoft.IdentityModel.Tokens;
namespace BurgerEmperor.Pages
{
    /// <summary>
    /// Логика взаимодействия для MenuPage.xaml
    /// </summary>
    public partial class MenuPage : Page
    {
        public static List<CheckClass> CheckProduct = new List<CheckClass>();
        public static BurgerEmperorContext dataBase = new BurgerEmperorContext();
        static int _index = 0;
        public static HttpClient _httpClient;
        private static string _url = "https://vkusnoitochka.ru/?ysclid=m2ywcyadyf625190676";
        public static int _totalCost = 0;
        public static Label LbPosit = new Label();
        public static string fullNameUser;
        public static string maillUser;
        public static string NumberUser;
        DispatcherTimer timerPosit;
        private List<ContextMenu> openContextMenus = new List<ContextMenu>();
        public bool ActivatePromocode = false;
        public static bool PointsDebiting = false;
        public Popup popupMenu;
        public Popup popupItem;
        public MenuPage(string mailUsre, string numberUser, string nameUser)
        {
            InitializeComponent();
            MainWindow.ellipse.Visibility = Visibility.Hidden;
            MainWindow.Grphon.Visibility = Visibility.Hidden;
            popupMenu = new Popup();
            popupItem = new Popup();
            if (mailUsre != "нет")
            {
                fullNameUser = nameUser;
                maillUser = mailUsre;
                NumberUser = numberUser;
            }
            else
            {
                fullNameUser = "нет";
                maillUser = "нет";
                NumberUser = "нет";
            }
            timerPosit = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };
            timerPosit.Tick += TimerPosit_Tick;
            timerPosit.Start();

        }

        private void TimerPosit_Tick(object? sender, EventArgs e)// метод обновления отображени итоговой стоимости
        {
            if (CheckProduct.Count == 0)
            {
                LbPositionCheck.Content = "";
                TbTotalCost.Text = "";
                LbTotalCost.Content = "";
            }
            else
            {
                LbTotalCost.Content = "Итоговая стоимость:";

            }
            if (LbPosit.Content != "")
            {
                LbPositionCheck.Content = LbPosit.Content;
                LbPosit.Content = "";
            }
        }

        static async Task AddDatainDatabase()//метод загрузки продуктов в бд
        {
            string _filePath = "";
            var options = new ChromeOptions();

            options.AddArgument("--headless");
            options.AddArgument("--disable-gpu");
            options.AddUserProfilePreference("safebrowsing.enabled", true);

            var driverService = ChromeDriverService.CreateDefaultService();
            driverService.SuppressInitialDiagnosticInformation = true;
            driverService.HideCommandPromptWindow = true;
            driverService.EnableVerboseLogging = false;

            using (var driver = new ChromeDriver(driverService, options))
            {
                await Task.Run(() => driver.Navigate().GoToUrl(_url));

                // Получаем HTML-код обновленной страницы
                string pageSource = driver.PageSource;
                var resultDoc = new HtmlAgilityPack.HtmlDocument();
                resultDoc.LoadHtml(pageSource);

                // Получаем элементы <ul> с классом 'menu-categories__list-scrolled'
                var items = resultDoc.DocumentNode.SelectNodes("//ul[contains(@class, 'menu-categories__list-scrolled')]//li");
                for (int i = 0; i < 7; i++)
                {
                    var li = items[i];

                    // Формируем XPath вручную, используя текст элемента или другие атрибуты
                    string textContent = li.InnerText.Trim();
                    string xpath = $"//ul[contains(@class, 'menu-categories__list-scrolled')]//li[contains(text(), '{textContent}')]";

                    // Используем Selenium для взаимодействия с элементом на странице
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                    var webElement = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(By.XPath(xpath)));

                    // Прокручиваем к элементу перед кликом
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", webElement);

                    // Используем JavaScript для клика
                    try
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", webElement);
                    }
                    catch (ElementClickInterceptedException)
                    {
                        Console.WriteLine($"Не удалось кликнуть по элементу: {textContent}. Элемент перекрыт.");
                        continue; // Пропускаем текущий элемент, если клик не удался
                    }

                    // Ждем, пока страница загрузится
                    await Task.Delay(500);

                    string pageSourceTwo = driver.PageSource;
                    var resultDocTwo = new HtmlAgilityPack.HtmlDocument();
                    resultDocTwo.LoadHtml(pageSourceTwo);

                    var productNodes = resultDocTwo.DocumentNode.SelectNodes("//li[contains(@class, 'product-card')]");
                    foreach (var node in productNodes)
                    {
                        var productName = node.SelectSingleNode(".//span").InnerText.Trim();
                        var productPrice = node.SelectSingleNode(".//b").InnerText.Trim();
                        var productCount = node.SelectSingleNode(".//span[contains(@class, 'font-type-9 leading-12')]").InnerText.Trim();
                        var productImgNode = node.SelectSingleNode(".//img[contains(@class,'common-image__img')]");

                        if (productImgNode != null)
                        {
                            string imgSrc = productImgNode.Attributes["src"].Value;
                            if (!string.IsNullOrEmpty(imgSrc))
                            {
                                // Преобразуем относительные URL в абсолютные
                                if (!imgSrc.StartsWith("http"))
                                {
                                    Uri baseUri = new Uri(_url);
                                    Uri absoluteUri = new Uri(baseUri, imgSrc);
                                    imgSrc = absoluteUri.ToString();
                                }

                                // Получаем имя файла из URL
                                var fileName = Path.GetFileNameWithoutExtension(imgSrc) + $"{_index}.png";
                                string projectPath = Directory.GetCurrentDirectory(); // Получаем текущую директорию
                                var mas = projectPath.Split('\\');
                                string path = "";

                                // Изменяем цикл, чтобы избежать выхода за границы массива
                                for (int j = 0; j < mas.Length; j++)
                                {
                                    path += mas[j] + "\\";

                                    // Проверяем, что следующий элемент существует
                                    if (j < mas.Length - 1 && mas[j] == mas[j + 1])
                                    {
                                        path += mas[j] + "\\"; // Дублируем текущий элемент
                                        break;
                                    }
                                }

                                string relativePath = @"card\";
                                // Создаем путь к папке card
                                string cardFolderPath = Path.Combine(path, relativePath);

                                var filePath = Path.Combine(cardFolderPath, fileName);
                                _filePath = filePath;
                                // Загружаем изображение
                                using (var httpClient = new HttpClient())
                                {
                                    using (var response = await httpClient.GetAsync(imgSrc))
                                    {
                                        response.EnsureSuccessStatusCode();
                                        using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                                        {
                                            await response.Content.CopyToAsync(fileStream);
                                        }
                                    }
                                }

                            }
                        }


                        if (!string.IsNullOrEmpty(productName) && !string.IsNullOrEmpty(productPrice) && !string.IsNullOrEmpty(_filePath))
                        {
                            string editPrice = new string(productPrice.Where(char.IsDigit).ToArray());
                            int countCifr = 0;
                            if (productCount == "")
                            {
                                await ImageProcessing.SaveImageToDatabaseAsync(_filePath, productName, int.Parse(editPrice), "", "", i);
                            }
                            foreach (char item in productCount)
                            {
                                if (char.IsDigit(item))
                                {
                                    countCifr++;
                                }
                            }
                            if (countCifr == 0)
                            {
                                await ImageProcessing.SaveImageToDatabaseAsync(_filePath, productName, int.Parse(editPrice), productCount, "", i);

                            }
                            else
                            {
                                string editCountName = new string(productCount.Where(char.IsDigit).ToArray());
                                string editCountUnit = new string(productCount.Where(char.IsLetter).ToArray());
                                await ImageProcessing.SaveImageToDatabaseAsync(_filePath, productName, int.Parse(editPrice), editCountUnit, editCountName, i);
                            }

                        }
                    }
                    _index++;
                }
            }
        }
        private void DisplayData(int index)// отображение продуктов
        {
            var necessary = dataBase.Products.Where(x => x.IdCategoryMenu == index).ToList();
            foreach (var item in necessary)
            {
                IcMain.Items.Add(item);
            }

        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            TbTotalCost.Text = _totalCost.ToString() + " " + "₽";
            if (!dataBase.Products.Any())
            {
                StLoad.Visibility = Visibility.Visible;
                await AddDatainDatabase();
            }
            StLoad.Visibility = Visibility.Collapsed;
            DisplayData(0);


        }
        private void GrMenu_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {  // Анимация расширения меню
            DoubleAnimation expandAnimation = new DoubleAnimation
            {
                From = GrMenu.Width,
                To = 380,  // Полная ширина
                Duration = TimeSpan.FromSeconds(0.3)

            };
            GrMenu.BeginAnimation(WidthProperty, expandAnimation);
            LbNow.Visibility = Visibility.Visible;
            LbDrinks.Visibility = Visibility.Visible;
            LbSetCouples.Visibility = Visibility.Visible;
            LbSuperBox.Visibility = Visibility.Visible;
            LbPopular.Visibility = Visibility.Visible;
            LbComboLunch.Visibility = Visibility.Visible;
            LbBurgerRoll.Visibility = Visibility.Visible;
        }

        private void GrMenu_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            // Анимация сжатия меню
            DoubleAnimation collapseAnimation = new DoubleAnimation
            {
                From = GrMenu.Width,
                To = 100,  // Минимальная ширина
                Duration = TimeSpan.FromSeconds(0.3)
            };
            GrMenu.BeginAnimation(WidthProperty, collapseAnimation);
            LbNow.Visibility = Visibility.Collapsed;
            LbDrinks.Visibility = Visibility.Collapsed;
            LbSetCouples.Visibility = Visibility.Collapsed;
            LbSuperBox.Visibility = Visibility.Collapsed;
            LbPopular.Visibility = Visibility.Collapsed;
            LbComboLunch.Visibility = Visibility.Collapsed;
            LbBurgerRoll.Visibility = Visibility.Collapsed;
        }

        private void GrNav_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)// при наведении на карточку товара
        {
            if (sender is Grid grid)
            {
                // Задаем цвет
                var color = Color.FromRgb(196, 166, 126);
                var brush = new SolidColorBrush(color);

                // Устанавливаем цвет для фона грида
                grid.Background = brush;

                // Получаем родительский элемент
                var parent = VisualTreeHelper.GetParent(grid);

                // Проверяем, является ли родитель Border
                if (parent is Border parentBorder)
                {
                    // Устанавливаем цвет рамки
                    parentBorder.BorderBrush = brush; // Изменяем BorderBrush
                }
            }
        }


        private void GrNav_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (sender is Grid grid)
            {
                // Задаем цвет
                var color = Color.FromRgb(210, 180, 140);
                var brush = new SolidColorBrush(color);

                // Устанавливаем цвет для фона грида
                grid.Background = brush;

                // Получаем родительский элемент
                var parent = VisualTreeHelper.GetParent(grid);

                // Проверяем, является ли родитель Border
                if (parent is Border parentBorder)
                {
                    // Устанавливаем цвет рамки
                    parentBorder.BorderBrush = brush; // Изменяем BorderBrush
                }
            }
        }

        private void ListViewItem_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)//наведение на элементы меню
        {
            if (sender is ListViewItem item)
            {
                // Находим StackPanel
                var stackPanel = FindVisualChild<StackPanel>(item);
                if (stackPanel != null)
                {
                    // Находим PackIcon внутри StackPanel
                    var packIcon = FindVisualChild<PackIcon>(stackPanel);
                    if (packIcon != null)
                    {
                        packIcon.Opacity = 1.0;
                    }
                    var label = FindVisualChild<Label>(stackPanel);
                    if (label != null)
                    {
                        label.FontSize = 32;
                    }
                }
            }
            if (sender is PackIcon packIcon2)
            {
                packIcon2.Opacity = 1.0;
                LbBasket.Opacity = 1.0;
                LbPositionCheck.Opacity = 1.0;
            }

        }

        private void ListViewItem_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (sender is ListViewItem item)
            {
                // Находим StackPanel
                var stackPanel = FindVisualChild<StackPanel>(item);
                if (stackPanel != null)
                {
                    // Находим PackIcon внутри StackPanel
                    var packIcon = FindVisualChild<PackIcon>(stackPanel);
                    if (packIcon != null)
                    {
                        packIcon.Opacity = 0.4;
                    }
                    var label = FindVisualChild<Label>(stackPanel);
                    if (label != null)
                    {
                        label.FontSize = 25;
                    }
                }
            }
            if (sender is PackIcon packIcon2)
            {
                packIcon2.Opacity = 0.5;
                LbBasket.Opacity = 0.5;
                LbPositionCheck.Opacity = 0.5;
            }
        }

        // Метод для поиска дочерних элементов
        private T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typedChild)
                {
                    return typedChild;
                }

                var childOfChild = FindVisualChild<T>(child);
                if (childOfChild != null)
                {
                    return childOfChild;
                }
            }
            return null;
        }

        private void Tblink_TextChanged_1(object sender, TextChangedEventArgs e)//поиск продуктов
        {
            string text = Tblink.Text;
            if (!string.IsNullOrEmpty(text))
            {
                Tblink.VerticalContentAlignment = VerticalAlignment.Bottom;
                IcMain.Items.Clear();
                var necessary = dataBase.Products.Where(x => x.Name.Contains(text)).ToList();
                foreach (var item in necessary)
                {
                    IcMain.Items.Add(item);
                }
            }
            else
            {
                Tblink.VerticalContentAlignment = VerticalAlignment.Center;
                List<Product> products = dataBase.Products.ToList();
                foreach (var item in products)
                {
                    IcMain.Items.Add(item);
                }
            }
        }

        private void LvMenu_SelectionChanged(object sender, SelectionChangedEventArgs e)//выбор эллемент меню
        {
            IcMain.Items.Clear();
            int selected = LvMenu.SelectedIndex;
            DisplayData(selected);
        }

        private void GrNav_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)// нажатие на карточку продукта
        {
            BrCard.Visibility = Visibility.Visible;
            GrGround.Visibility = Visibility.Visible;
            DoubleAnimation collapseAnimation = new DoubleAnimation
            {
                From = BrCard.Height,
                To = 630,
                Duration = TimeSpan.FromSeconds(0.5)
            };
            BrCard.BeginAnimation(Grid.HeightProperty, collapseAnimation);
            if (sender is Grid grid)
            {
                if (grid.Children[0] is StackPanel stackMain)
                {
                    for (int i = 0; i < stackMain.Children.Count; i++)
                    {
                        if (stackMain.Children[i] is Image image)
                        {
                            ImCard.Source = image.Source;
                        }
                        if (stackMain.Children[i] is TextBlock tbName && i == 1)
                        {
                            TbName.Text = tbName.Text;
                        }
                        if (stackMain.Children[i] is StackPanel stackPanel)
                        {
                            if ((stackPanel.Children[0] is TextBlock tbCount))
                            {
                                TbCount.Text = tbCount.Text;
                            }
                            if (stackPanel.Children[1] is TextBlock tbUnit)
                            {
                                TbUnit.Text = tbUnit.Text;
                            }

                        }
                        else
                        {
                            if (stackMain.Children[i] is TextBlock tbPrice)
                            {
                                TbPrice.Text = tbPrice.Text;
                            }

                        }
                    }
                }
            }
        }

        private void GrGround_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DoubleAnimation collapseAnimation = new DoubleAnimation
            {
                From = BrCard.Height,
                To = 100,             // Конечная высота
                Duration = TimeSpan.FromSeconds(0.2)
            };

            // Подписываемся на событие завершения анимации
            collapseAnimation.Completed += CollapseAnimation_Completed;

            // Запускаем анимацию
            BrCard.BeginAnimation(Grid.HeightProperty, collapseAnimation);
        }
        private void CollapseAnimation_Completed(object sender, EventArgs e)
        {
            // Скрываем BrCard и GrGround после завершения анимации
            BrCard.Visibility = Visibility.Collapsed;
            GrGround.Visibility = Visibility.Collapsed;
        }

        private void BtAddPosition_Click(object sender, RoutedEventArgs e)
        {
            DoubleAnimation collapseAnimation = new DoubleAnimation
            {
                From = BrCard.Height,
                To = 100,             // Конечная высота
                Duration = TimeSpan.FromSeconds(0.2) 
            };

            // Подписываемся на событие завершения анимации
            collapseAnimation.Completed += CollapseAnimation_Completed;
            // Запускаем анимацию
            BrCard.BeginAnimation(Grid.HeightProperty, collapseAnimation);
            string nameText = TbName.Text;
            string price = "";
            foreach (char item in TbPrice.Text)
            {
                if (char.IsDigit(item))
                {
                    price += item;
                }
                else
                {
                    break;
                }
            }

            CheckProduct.Add(new CheckClass { NameProduct = nameText, PriceProduct = price.ToString(), Count = 1 });
            _totalCost = 0;
            foreach (var item in CheckProduct)
            {
                _totalCost += int.Parse(item.PriceProduct) * item.Count;
            }
            StAddCheck.Visibility = Visibility.Visible;
            LbPositionCheck.Content = CheckProduct.Count;
            TbTotalCost.Text = _totalCost.ToString() + " ₽";

        }

        private async void PackIcon_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (CheckProduct.Count > 0)
            {
                await Animate();
                MainWindow.MainFrame.Navigate(new BasketPage());
                await RollbackAnimation();
            }
        }
        async Task RollbackAnimation()
        {

            var tasks = new List<Task>();

            // Анимация для GrTop
            tasks.Add(AnimateElement(GrTop, new ThicknessAnimation
            {
                From = GrTop.Margin,
                To = new Thickness(-3100, -700, 0, 0),
                Duration = TimeSpan.FromSeconds(0.5)
            }));

            // Анимация для GrCenter
            tasks.Add(AnimateElement(GrCenter, new ThicknessAnimation
            {
                From = GrCenter.Margin,
                To = new Thickness(1020, -40, 0, 0),
                Duration = TimeSpan.FromSeconds(0.5)
            }));

            // Анимация для GrDown
            tasks.Add(AnimateElement(GrDown, new ThicknessAnimation
            {
                From = GrDown.Margin,
                To = new Thickness(-3100, 630, 0, 0),
                Duration = TimeSpan.FromSeconds(0.5)
            }));

            // Ожидание завершения всех анимаций
            await Task.WhenAll(tasks);
            GrTop.Visibility = Visibility.Collapsed;
            GrCenter.Visibility = Visibility.Collapsed;
            GrDown.Visibility = Visibility.Collapsed;
        }

        async Task Animate()
        {
            GrTop.Visibility = Visibility.Visible;
            GrCenter.Visibility = Visibility.Visible;
            GrDown.Visibility = Visibility.Visible;

            var tasks = new List<Task>();

            // Анимация для GrTop
            tasks.Add(AnimateElement(GrTop, new ThicknessAnimation
            {
                From = GrTop.Margin,
                To = new Thickness(2920, -700, 0, 0),
                Duration = TimeSpan.FromSeconds(2.6)
            }));

            // Анимация для GrCenter
            tasks.Add(AnimateElement(GrCenter, new ThicknessAnimation
            {
                From = GrCenter.Margin,
                To = new Thickness(-3720, -50, 0, 0),
                Duration = TimeSpan.FromSeconds(2.3)
            }));

            // Анимация для GrDown
            tasks.Add(AnimateElement(GrDown, new ThicknessAnimation
            {
                From = GrDown.Margin,
                To = new Thickness(2920, 670, 0, 0),
                Duration = TimeSpan.FromSeconds(2.6)
            }));

            // Ожидание завершения всех анимаций
            await Task.WhenAll(tasks);
        }

        private Task AnimateElement(UIElement element, ThicknessAnimation animation)
        {
            var tcs = new TaskCompletionSource<bool>();

            animation.Completed += (s, e) => tcs.SetResult(true);
            element.BeginAnimation(Grid.MarginProperty, animation);

            return tcs.Task;
        }
        // КОНТЕКСТНОЕ МЕНЮ 
        private void IAccount_MouseEnter(object sender, MouseEventArgs e)
        {
            var icon = sender as PackIcon;
            if (icon == null) return;

            // Если popup уже открыт, ничего не делаем
            if (popupMenu != null && popupMenu.IsOpen)
                return;

            // Создаем Popup
            popupMenu = new Popup
            {
                PlacementTarget = icon,
                Margin = new Thickness(-40, 0, 0, 0),
                Placement = System.Windows.Controls.Primitives.PlacementMode.Top,
                StaysOpen = false // по умолчанию
            };

            // Создаем контейнер для меню - Grid внутри Border
            var gridContainer = new Grid();

            // Создаем Border для выделения
            var border = new Border
            {
                BorderBrush = Brushes.Gold, // Цвет бордера для выделения
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(8),
                Background = (System.Windows.Media.Brush)new BrushConverter().ConvertFrom("#313131"),
                Padding = new Thickness(5),
                Child = gridContainer
            };

            // Обработчик MouseLeave для закрытия popup при уходе мыши
            border.MouseLeave += (senderBorder, eBorder) =>
            {
                if (!border.IsMouseOver && !popupItem?.IsMouseOver == true)
                {
                    popupMenu.IsOpen = false;
                }
            };

            // Создаем строки для элементов внутри Grid
            int rowIndex = 0;

            if (maillUser == "нет")
            {
                // Войти в аккаунт
                var loginButton = new MenuItem { Header = "Войти в аккаунт", Name = "MiInput", Foreground = Brushes.WhiteSmoke, FontSize = 16 };
                loginButton.Click += MenuItem_Click;

                gridContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                Grid.SetRow(loginButton, rowIndex++);
                gridContainer.Children.Add(loginButton);
            }
            else
            {
                // Информация о пользователе и меню
                var fullNameTextBlock = new TextBlock
                {
                    Text = fullNameUser,
                    Foreground = Brushes.WhiteSmoke,
                    Margin = new Thickness(5)
                };

                var MiUserInfo = new MenuItem
                {
                    Header = fullNameTextBlock,
                    IsEnabled = false,
                    Focusable = false
                };

                var MiPoints = new MenuItem
                {
                    Header = "Баллы лояльности",
                    FontSize = 14,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.WhiteSmoke
                };

                MiPoints.MouseEnter += (s, args) =>
                {
                    popupItem = CreatePopupPoints(MiPoints);
                    popupItem.IsOpen = true;
                };

                var MiPromocod = new MenuItem
                {
                    Header = "Ввод промокода",
                    FontSize = 14,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.WhiteSmoke
                };

                MiPromocod.MouseEnter += (s, args) =>
                {
                    popupItem = CreatePopupPromocode(MiPromocod);
                    popupItem.IsOpen = true;
                };

                var MiHistoryOrder = new MenuItem
                {
                    Header = "История заказов",
                    FontSize = 14,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.WhiteSmoke
                };

                MiHistoryOrder.Click += MiHistoryOrder_Click;

                var MiExit = new Button
                {
                    Background = Brushes.LightCoral,
                    Margin = new Thickness(0, 30, 0, 0),
                    Width = 150,
                    Content = "Выход",
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.WhiteSmoke

                };

                MiExit.Click += MiExit_Click;

                // Добавляем элементы в Grid с разными строками
                gridContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                // Пользователь info (только если нужно)
                Grid.SetRow(MiUserInfo, rowIndex++);
                gridContainer.Children.Add(MiUserInfo);

                // Баллы лояльности
                gridContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                Grid.SetRow(MiPoints, rowIndex++);

                gridContainer.Children.Add(MiPoints);

                // Ввод промокода 
                gridContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                Grid.SetRow(MiPromocod, rowIndex++);
                gridContainer.Children.Add(MiPromocod);

                // История заказов 
                gridContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                Grid.SetRow(MiHistoryOrder, rowIndex++);
                gridContainer.Children.Add(MiHistoryOrder);

                // Выход из аккаунта 
                gridContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                Grid.SetRow(MiExit, rowIndex++);
                gridContainer.Children.Add(MiExit);
            }

            // Назначаем содержимое Popup - обертка с бордером и гридом внутри него.
            popupMenu.Child = border;

            // Открываем Popup
            popupMenu.IsOpen = true;
        }
        private Popup CreatePopupPoints(MenuItem menuItem)
        {
            popupMenu.IsOpen = true;
            popupItem.IsOpen = false;

            // Создаем Popup
            Popup codePopup = new Popup()
            {
                Width = 300,
                Height = 230,
                Margin = new Thickness(-40, 0, 0, 0),
                PlacementTarget = menuItem,
                Placement = System.Windows.Controls.Primitives.PlacementMode.Left,
            };

            // Создаем StackPanel для содержимого
            StackPanel stackPanel = new StackPanel();
            stackPanel.Background = (Brush)new BrushConverter().ConvertFromString("#313131");
            stackPanel.Orientation = Orientation.Vertical;

            // Создаем Labels
            Label LbOne = new Label
            {
                Content = "1 БАЛ = 10Р",
                Foreground = Brushes.WhiteSmoke,
                Margin = new Thickness(80, 10, 0, 0),
                FontSize = 18
            };

            Label LbTwo = new Label
            {
                Content = "У вас:",
                Margin = new Thickness(0, 30, 0, 0),
                Foreground = Brushes.WhiteSmoke,
            };

            var necUser = dataBase.Clients.FirstOrDefault(x => x.Mail == maillUser);
            var necAccount = dataBase.Accounts.FirstOrDefault(x => x.Id == necUser.IdAccount);

            Label LbThree = new Label
            {

                Content = $"Кол-во - {necAccount.LoyaltyPoints}б",
                Foreground = Brushes.WhiteSmoke
            };

            Label LbFour = new Label
            {
                Content = $"Дата регистрации - {necAccount.RegistrationDate.ToString()}",
                Foreground = Brushes.WhiteSmoke
            };

            // Добавляем Labels в StackPanel
            stackPanel.Children.Add(LbOne);
            stackPanel.Children.Add(LbTwo);
            stackPanel.Children.Add(LbThree);
            stackPanel.Children.Add(LbFour);

            // Оборачиваем StackPanel в Border для бордера
            var border = new Border
            {
                BorderBrush = Brushes.Gold,
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(8),
                Background = (Brush)new BrushConverter().ConvertFromString("#313131"),
                Padding = new Thickness(5),
                Child = stackPanel
            };

            // Назначаем бордер как содержимое Popup
            codePopup.Child = border;

            return codePopup;
        }
        private Popup CreatePopupPromocode(MenuItem menuItem)
        {
            popupMenu.IsOpen = true;
            popupItem.IsOpen = false;

            // Создаем Popup
            Popup codePopup = new Popup()
            {
                Width = 300,
                Height = 230,
                Margin = new Thickness(-40, 0, 0, 0),
                PlacementTarget = menuItem,
                Placement = System.Windows.Controls.Primitives.PlacementMode.Left,
            };

            // Создаем Labels и другие элементы
            Label label = new Label
            {
                Content = "Введите промокод",
                Foreground = Brushes.WhiteSmoke,
                FontSize = 20,
                Margin = new Thickness(50, 0, 0, 0),
                IsHitTestVisible = false
            };

            TextBox TbInputPromo = new TextBox
            {
                Margin = new Thickness(20, 30, 0, 0),
                Width = 200,
                Height = 30,
                Name = "MiInputPromo",
                Foreground = Brushes.LightGray,
                FontSize = 16
            };
            TbInputPromo.PreviewTextInput += TbInputPromo_PreviewTextInput;
            Button BtInput = new Button
            {
                Margin = new Thickness(0, 50, 0, 0),
                Background = (Brush)new BrushConverter().ConvertFrom("#12a99b"),
                Width = 140,
                Content = "Ввод",
                Foreground = Brushes.WhiteSmoke
            };
            BtInput.Click += MiInput_Click;

            // Создаем StackPanel для содержимого
            StackPanel stackPanel = new StackPanel();
            stackPanel.Background = (Brush)new BrushConverter().ConvertFromString("#313131");
            stackPanel.Orientation = Orientation.Vertical;
            stackPanel.Children.Add(label);
            stackPanel.Children.Add(TbInputPromo);
            stackPanel.Children.Add(BtInput);

            // Оборачиваем StackPanel в Border для бордера
            var border = new Border
            {
                BorderBrush = Brushes.Gold,
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(8),
                Background = (Brush)new BrushConverter().ConvertFromString("#313131"),
                Padding = new Thickness(5),
                Child = stackPanel
            };

            // Назначаем бордер как содержимое Popup
            codePopup.Child = border;

            return codePopup;
        }

        private void TbInputPromo_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !InputPage.IsTextAllowed(e.Text);
        }

        private void MiInput_Click(object sender, RoutedEventArgs e)
        {
            var BTInput = sender as Button;
            if (BTInput == null) return;

            var parent = BTInput.Parent as Panel; // или ItemsControl, если подходит
            if (parent == null) return;

            string text = "";

            foreach (var item in parent.Children)
            {
                if (item is TextBox Tb && Tb.Name == "MiInputPromo")
                {

                    text = Tb.Text;
                    break;

                }
            }


            if (!string.IsNullOrWhiteSpace(text))
            {
                    var necPromo = dataBase.PromoCodes.FirstOrDefault(x => x.CountPoints != null && x.CountPoints == int.Parse(text));
                    if (necPromo != null)
                    {
                        var necClient = dataBase.Clients.FirstOrDefault(x => x.Mail == maillUser);
                        if (necClient != null && necPromo.IdClient != necClient.Id && necPromo.Status != "зарегистрирован")
                        {
                            necPromo.IdClient = necClient.Id;
                            necPromo.Status = "зарегистрирован";

                            var account = dataBase.Accounts.FirstOrDefault(x => x.Id == necClient.IdAccount);
                            if (account != null)
                            {
                                account.LoyaltyPoints += 3;
                            }

                            dataBase.SaveChanges();
                            MessageBox.Show("Промокод был активирован");
                        }
                        else
                        {
                            MessageBox.Show("Данный промокод был ранее активирован");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Такого промокода не существует");
                    }
                
            }
            else
            {
                MessageBox.Show("Введите промокод");
            }

        }
        private void MiHistoryOrder_Click(object sender, RoutedEventArgs e)
        {
            popupMenu.IsOpen = false;
            MainWindow.MainFrame.Navigate(new OrderHistoryPage());
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.MainFrame.Navigate(new InputPage());
            MenuPage.CheckProduct.Clear();
            MenuPage._totalCost = 0;
        }
      
        private void MiExit_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.MainFrame.Navigate(new InputPage());
            maillUser = "нет";
            fullNameUser = "нет";
            popupMenu.IsOpen = false;
            NumberUser = "нет";
            CheckProduct.Clear();
            TbTotalCost.Text = "";
            _totalCost = 0;
        }

        private void PaIMicro_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Указываем путь к модели
            var modelPath = "model"; // папка с vosk-model-small-ru-0.22
            if (!System.IO.Directory.Exists(modelPath))
            {
                MessageBox.Show($"Модель не найдена в {System.IO.Path.GetFullPath(modelPath)}");
                return;
            }

            Vosk.Vosk.SetLogLevel(0); // отключаем лишние логи
            var model = new Model(modelPath);

            // Настройка микрофона
            var waveIn = new WaveInEvent
            {
                DeviceNumber = 0, // 0 = дефолтный микрофон
                WaveFormat = new WaveFormat(16000, 1) // 16 кГц, моно
            };

            var recognizer = new VoskRecognizer(model, 16000.0f);

            bool phraseRecognized = false;

            waveIn.DataAvailable += (s, a) =>
            {
                if (phraseRecognized) return; // игнорируем лишние данные

                if (recognizer.AcceptWaveform(a.Buffer, a.BytesRecorded))
                {
                    var result = recognizer.Result();
                    var text = JObject.Parse(result)["text"]?.ToString().ToLower();
                    if (!string.IsNullOrEmpty(text))
                    {
                        Task.Run(() =>
                        {
                            List<string> labelsMenuContents = null;

                            Dispatcher.Invoke(() =>
                            {
                                labelsMenuContents = LvMenu.Items
                                    .OfType<ListViewItem>()
                                    .Select(item => (item.Content as StackPanel)?.Children[1] as Label)
                                    .Where(lb => lb != null)
                                    .Select(lb => lb.Content?.ToString() ?? string.Empty)
                                    .ToList();
                            });


                            var matchedText = labelsMenuContents
                                .FirstOrDefault(content =>
                                    content.ToLower().Contains(text));


                            Dispatcher.Invoke(() =>
                            {
                                if (matchedText != null)
                                {
                                    IcMain.Items.Clear();

                                    // Выбираем нужный элемент
                                    var matchedItem = LvMenu.Items
                                        .OfType<ListViewItem>()
                                        .FirstOrDefault(item =>
                                            (item.Content as StackPanel)?.Children[1] is Label lb &&
                                            lb.Content?.ToString() == matchedText);

                                    LvMenu.SelectedItem = matchedItem;
                                    int selectIndex = LvMenu.SelectedIndex;
                                    DisplayData(selectIndex);
                                }
                                else
                                {
                                    Tblink.VerticalContentAlignment = VerticalAlignment.Bottom;
                                    IcMain.Items.Clear();

                                    var necessary = dataBase.Products
                                        .Where(x => x.Name.ToLower().Contains(text))
                                        .ToList();

                                    foreach (var item in necessary)
                                    {
                                        IcMain.Items.Add(item);
                                    }
                                }

                                waveIn.StopRecording();
                            });
                        });
                    }

                    else
                    {
                        Dispatcher.Invoke(() =>
                        {
                            Tblink.VerticalContentAlignment = VerticalAlignment.Center;
                            IcMain.Items.Clear();

                            foreach (var item in dataBase.Products.ToList())
                            {
                                IcMain.Items.Add(item);
                            }
                        });
                    }
                }
            };
            waveIn.RecordingStopped += (s, a) =>
            {
                Dispatcher.Invoke(() =>
                {
                    PaIMicro.Foreground = Brushes.Black;
                });
            };

            waveIn.StartRecording();
            PaIMicro.Foreground = Brushes.Red;
        }

    }

}