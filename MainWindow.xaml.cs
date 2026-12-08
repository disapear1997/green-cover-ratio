using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using Ratio_of_green_cover.UI.View;

namespace Ratio_of_green_cover
{
    public partial class MainWindow : Window
    {
        TransparentMask transparentMask;
        public MainWindow()
        {
            InitializeComponent();
            
            transparentMask = new TransparentMask();
            transparentMask.Show();

            Thread thread = new Thread(() => 
            {
                while (true) 
                {
                    Dispatcher.Invoke(() =>
                    {
                        transparentMask.Hide();
                        //Thread.Sleep(100); // 等 100ms，讓 OS 完成 redraw
                        transparentMask.CaptureScreen();
                        button_green_rate.Content = $"綠覆率：{transparentMask.green_rate}%";
                        transparentMask.Visibility = Visibility.Visible;
                    });
                     
                    Thread.Sleep(1000);
                }
            });
            thread.IsBackground = true;
            thread.Start();
        }

        private async void button_update_Click(object sender, RoutedEventArgs e)
        {
            transparentMask.Hide();
            await Task.Delay(100); // 等 100ms，讓 OS 完成 redraw
            transparentMask.CaptureScreen();
            button_green_rate.Content = $"綠覆率：{transparentMask.green_rate}%";
            transparentMask.Visibility = Visibility.Visible;

            
        }
    }
}
