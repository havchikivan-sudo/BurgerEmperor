using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using BurgerEmperor.Models;
using Microsoft.EntityFrameworkCore;
using BurgerEmperor.Models;
using BurgerEmperor.Pages;

namespace BurgerEmperor.Classes
{
   
    public static class ImageProcessing
    {
        
        public static async Task SaveImageToDatabaseAsync(string file_path,string Name,int Price,string Unit,string count,int IdMenuCategory)
        {
            byte[] imageData;
            using (FileStream fs = new(file_path, FileMode.Open, FileAccess.Read))
            {
                imageData = new byte[fs.Length];
                await fs.ReadAsync(imageData, 0, imageData.Length);
            }

            // Создаем новый продукт
            Product product = new Product
            {
                Name = Name,
                Price = Price,
                Picture = imageData
            };

            if (!MenuPage.dataBase.Products.Any())
            {
                product.ArticleNumber = 1;
            }
            else
            {
                product.ArticleNumber = MenuPage.dataBase.Products.Max(x => x.ArticleNumber) + 1;
            }

            // Создаем новую категорию
            var category = new Category { Name = count, UnitMeasurement = Unit };
            product.IdCategoryNavigation = category;

            if (!MenuPage.dataBase.Categories.Any())
            {
                category.Id = 1;
            }
            else
            {
                category.Id = MenuPage.dataBase.Categories.Max(x => x.Id) + 1;
            }
            bool existsOne = await MenuPage.dataBase.Categories.AnyAsync(item => item.Name == category.Name && item.UnitMeasurement == category.UnitMeasurement && item.Id == category.Id);
            if(!existsOne)
            {
                // Добавляем категорию в базу данных
                MenuPage.dataBase.Categories.Add(category);
                await MenuPage.dataBase.SaveChangesAsync();
            }
            product.IdCategoryMenu = IdMenuCategory;




            bool exists = await MenuPage.dataBase.Products.AnyAsync(item => item.Name == product.Name && item.Price == product.Price && item.IdCategoryMenu == product.IdCategoryMenu);

            if (!exists)
            {
                MenuPage.dataBase.Products.Add(product);
                await MenuPage.dataBase.SaveChangesAsync(); 
            }

        }
        public static BitmapImage ByteToImage(byte[] data)
        {
            using (var ms = new MemoryStream(data))
            {
                var Image = new BitmapImage();
                Image.BeginInit();
                Image.CacheOption = BitmapCacheOption.OnLoad;
                Image.StreamSource = ms;
                Image.EndInit();
                return Image;
            }
        }


    }
}
