using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace BurgerEmperor.Classes
{
    public class OrderHistoryClass
    {
        public int OrderNumber { get; set; }
        public ObservableCollection<ProductInOrder> Products { get; set; } = new ObservableCollection<ProductInOrder>();
        public string TotalCost { get; set; }
        public string Date { get; set; }

        public class ProductInOrder
        {
            public ImageSource Image { get; set; }
            public string NameProduct { get; set; }
            public string CountMultPrice { get; set; }
        }
    }
}
