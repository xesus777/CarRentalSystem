using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CarRentalSystem
{
    public partial class Cars
    {
        public ImageSource FullCarImage
        {
            get
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string logoPath = Path.Combine(baseDir, "res", "images", "logo.png");
                string targetPath = logoPath;

                if (!string.IsNullOrWhiteSpace(CarImagePath))
                {
                    string fileName = Path.GetFileName(CarImagePath);
                    string carPath = Path.Combine(baseDir, "res", "images", "cars", fileName);
                    if (File.Exists(carPath))
                    {
                        targetPath = carPath;
                    }
                }

                if (!File.Exists(targetPath)) return null;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(targetPath, UriKind.Absolute);
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap;
            }
        }
    }
}
