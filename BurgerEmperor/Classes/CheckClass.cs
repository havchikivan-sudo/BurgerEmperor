using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace BurgerEmperor.Classes
{
    public class CheckClass:INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string promp = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(promp));
        }
        public BitmapImage bitmapimg
        {
            get
            {
                return ImageProcessing.ByteToImage(Picture);
            }
        }
        private int _count;
        public int Count
        {
            get { return _count; }
            set
            {
                _count = value;
                OnPropertyChanged("Count");
                OnPropertyChanged("SpecPrice");
            }
        }
        public decimal SpecPrice
        {
            get
            {
                return int.Parse(PriceProduct) * Count;
            }
        }
        public string NameProduct {  get; set; }
        public string  PriceProduct {  get; set; }
        public byte[] Picture { get; set; }



    }
}
