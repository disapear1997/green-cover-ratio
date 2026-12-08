using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Forms;

namespace Ratio_of_green_cover.UI.View
{
    /// <summary>
    /// TransparentMask.xaml 的互動邏輯
    /// </summary>
    public partial class TransparentMask : Window
    {
        public double green_rate = 0;
        //WriteableBitmap writable;
        public TransparentMask()
        {
            InitializeComponent();

            this.Left = 0;
            this.Top = 0;
            this.Width = SystemParameters.PrimaryScreenWidth;
            this.Height = SystemParameters.PrimaryScreenHeight;


            CaptureScreen();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            IntPtr hwnd = new WindowInteropHelper(this).Handle;

            // 取得當前視窗樣式
            int extendedStyle = GetWindowLong(hwnd, GWL_EXSTYLE);

            // 加上 WS_EX_LAYERED | WS_EX_TRANSPARENT：透明 且 點擊穿透
            SetWindowLong(hwnd, GWL_EXSTYLE, extendedStyle | WS_EX_LAYERED | WS_EX_TRANSPARENT);
        }

        public void CaptureScreen()
        {
            int width = Screen.PrimaryScreen.Bounds.Width;
            int height = Screen.PrimaryScreen.Bounds.Height;

            IntPtr screenDC = NativeMethods.GetDC(IntPtr.Zero);
            IntPtr memDC = NativeMethods.CreateCompatibleDC(screenDC);
            IntPtr hBitmap = NativeMethods.CreateCompatibleBitmap(screenDC, width, height);
            IntPtr oldBitmap = NativeMethods.SelectObject(memDC, hBitmap);

            NativeMethods.BitBlt(memDC, 0, 0, width, height, screenDC, 0, 0, 0x00CC0020);

            BitmapSource source = Imaging.CreateBitmapSourceFromHBitmap(
                hBitmap, IntPtr.Zero, Int32Rect.Empty,
                BitmapSizeOptions.FromWidthAndHeight(width, height));

            NativeMethods.SelectObject(memDC, oldBitmap);
            NativeMethods.DeleteObject(hBitmap);
            NativeMethods.DeleteDC(memDC);
            NativeMethods.ReleaseDC(IntPtr.Zero, screenDC);

            // 建立可寫入的影像，支援透明
            WriteableBitmap writable = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
            int stride = writable.BackBufferStride;
            int bytesPerPixel = 4;
            byte[] pixels = new byte[height * stride];

            // 從來源影像讀入像素
            source.CopyPixels(pixels, stride, 0);
            int green_number = 0;
            // 處理像素：綠度分析 + 透明處理
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * stride + x * bytesPerPixel;

                    byte b = pixels[index + 0];
                    byte g = pixels[index + 1];
                    byte r = pixels[index + 2];

                    double numerator = g - r;
                    double denominator = g + r == 0 ? 1 : g + r;
                    double ratio = numerator / denominator;

                    if (ratio > 0.2)
                    {
                        green_number++;
                        pixels[index + 0] = 0;
                        pixels[index + 1] = 255;
                        pixels[index + 2] = 0;
                        pixels[index + 3] = 128; // 半透明綠色
                    }
                    else
                    {
                        pixels[index + 0] = 0;
                        pixels[index + 1] = 0;
                        pixels[index + 2] = 0;
                        pixels[index + 3] = 0; // 完全透明
                    }
                }
            }

            green_rate = green_number*1.0 /(width*height)*100;
            // 寫回處理後像素
            writable.WritePixels(new Int32Rect(0, 0, width, height), pixels, stride, 0);

            // 指定給 Image 控制項

             CapturedImage.Source = writable;

        }

        internal static class NativeMethods
        {
            [DllImport("user32.dll")]
            public static extern IntPtr GetDC(IntPtr hWnd);

            [DllImport("user32.dll")]
            public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

            [DllImport("gdi32.dll")]
            public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

            [DllImport("gdi32.dll")]
            public static extern IntPtr CreateCompatibleBitmap(IntPtr hDC, int nWidth, int nHeight);

            [DllImport("gdi32.dll")]
            public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

            [DllImport("gdi32.dll")]
            public static extern bool BitBlt(IntPtr hDestDC, int x, int y, int nWidth, int nHeight,
                                             IntPtr hSrcDC, int xSrc, int ySrc, int dwRop);

            [DllImport("gdi32.dll")]
            public static extern bool DeleteDC(IntPtr hdc);

            [DllImport("gdi32.dll")]
            public static extern bool DeleteObject(IntPtr hObject);
        }


        #region Win32 API

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_LAYERED = 0x00080000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        #endregion
    }
}

