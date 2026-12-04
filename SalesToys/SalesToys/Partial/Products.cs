using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace SalesToys
{
    public partial class Products
    {
        //public string ImagePath => string.IsNullOrEmpty(Image) ? "/Image/picture.png" : 
        //    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", Image);
        public BitmapImage CoverPath
        {
            get
            {
                var fileName = string.IsNullOrWhiteSpace(Image) ? "/Image/picture.png" : Image;
                var ImagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", fileName);
                if(!File.Exists(ImagePath)) return null;

                BitmapImage bitmapImage = new BitmapImage();
                using (var stream = new FileStream(ImagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    bitmapImage.BeginInit();
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                    bitmapImage.StreamSource = stream;
                    bitmapImage.EndInit();
                }
                bitmapImage.Freeze();
                return bitmapImage;
            }
        }
    }
}
