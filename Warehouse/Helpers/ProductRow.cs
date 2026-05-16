using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WarehouseData.Models;

namespace Warehouse.Helpers
{
    public class ProductRow
    {
        static ImageSource _noPhoto;

        public Product Product { get; set; }
        public string Name { get { return Product.Name; } }
        public string CategoryName { get { return Product.CategoryName; } }
        public string ManufacturerName { get { return Product.ManufacturerName; } }
        public string SupplierName { get { return Product.SupplierName; } }
        public decimal Price { get { return Product.Price; } }
        public int Stock { get { return Product.Stock; } }
        public decimal DiscountPct { get { return Product.DiscountPct; } }

        public ImageSource Photo
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Product.PhotoPath) && File.Exists(Product.PhotoPath))
                {
                    try
                    {
                        var img = new BitmapImage();
                        img.BeginInit();
                        img.UriSource = new System.Uri(Path.GetFullPath(Product.PhotoPath));
                        img.CacheOption = BitmapCacheOption.OnLoad;
                        img.DecodePixelWidth = 48;
                        img.EndInit();
                        img.Freeze();
                        return img;
                    }
                    catch { }
                }
                return NoPhoto();
            }
        }

        static ImageSource NoPhoto()
        {
            if (_noPhoto != null) return _noPhoto;
            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                dc.DrawRectangle(Brushes.LightGray, new Pen(Brushes.Gray, 1), new System.Windows.Rect(0, 0, 40, 40));
                dc.DrawText(new FormattedText("нет", System.Globalization.CultureInfo.CurrentCulture,
                    System.Windows.FlowDirection.LeftToRight, new Typeface("Segoe UI"), 10, Brushes.DimGray, 1.0),
                    new System.Windows.Point(8, 12));
            }
            var rtb = new RenderTargetBitmap(40, 40, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(dv);
            rtb.Freeze();
            _noPhoto = rtb;
            return _noPhoto;
        }
    }
}
