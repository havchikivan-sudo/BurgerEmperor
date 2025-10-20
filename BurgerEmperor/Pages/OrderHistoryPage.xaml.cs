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
using BurgerEmperor.Classes;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;
using MaterialDesignThemes.Wpf;
using static BurgerEmperor.Classes.OrderHistoryClass;

namespace BurgerEmperor.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderHistoryPage.xaml
    /// </summary>
    public partial class OrderHistoryPage : Page
    {
        List<OrderHistoryClass> _historyOrders= new List<OrderHistoryClass>();
        
        public OrderHistoryPage()
        {
            InitializeComponent();
            var client = MenuPage.dataBase.Clients.FirstOrDefault(x => x.Mail == MenuPage.maillUser);
            if (client == null) return;

            List<Sale> sales = MenuPage.dataBase.Sales.Where(y => y.IdClient == client.Id).ToList();

            _historyOrders.Clear();

            foreach (var sale in sales)
            {
                // Создаем один объект заказа
                OrderHistoryClass orderHistoryClass = new OrderHistoryClass();
                orderHistoryClass.OrderNumber = sale.OrderNumber;
                orderHistoryClass.TotalCost = $"{sale.TotalCost} ₽";
                DateOnly date = DateOnly.FromDateTime(sale.DateTime);
                orderHistoryClass.Date = $"{date.Day:D2}.{date.Month:D2}.{date.Year % 100:D2}";
                // Получаем продукты для этого заказа
                List<ProductSale> productSales = MenuPage.dataBase.ProductSales.Where(z => z.ReceiptNumber == sale.ReceiptNumber).ToList();

                foreach (var productSale in productSales)
                {
                    Product product = MenuPage.dataBase.Products.FirstOrDefault(i => i.ArticleNumber == productSale.ArticleProduct);
                    if (product == null) continue;

                    ProductInOrder productInOrder = new ProductInOrder()
                    {
                        Image = product.bitmapimg,
                        NameProduct = product.Name,
                        CountMultPrice = productSale.CountMultPrice + " ₽"
                    };

                    orderHistoryClass.Products.Add(productInOrder);
                }

                _historyOrders.Add(orderHistoryClass);
            }
            _historyOrders.Reverse();
            IcMain.ItemsSource = null;
            IcMain.ItemsSource = _historyOrders;
            if(IcMain.Items.Count == 0)
            {
                LbEmpty.Visibility = Visibility.Visible;
            }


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

        private void PacBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainWindow.MainFrame.GoBack();
        }
    }
}
