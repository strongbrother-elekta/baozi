using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Web.WebView2.Wpf;
using System;
using System.IO;

namespace baozi
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool isDragging;
        private Point dragStartScreen;
        private Point dragWindowPosition;

        public MainWindow()
        {
            InitializeComponent();
            BaoziWebView.DefaultBackgroundColor = System.Drawing.Color.Transparent;
            _ = InitializeWebViewAsync();
        }

        private async Task InitializeWebViewAsync()
        {
            await BaoziWebView.EnsureCoreWebView2Async();

            var resourceDirectory = System.IO.Path.Combine(AppContext.BaseDirectory, "res");
            BaoziWebView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "appassets.local",
                resourceDirectory,
                Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow);
            BaoziWebView.Source = new Uri("https://appassets.local/baozi.html");
        }

        private void DragArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            isDragging = true;
            dragStartScreen = PointToScreen(e.GetPosition(this));
            dragWindowPosition = new Point(Left, Top);
            ((IInputElement)sender).CaptureMouse();
            e.Handled = true;
        }

        private void DragArea_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDragging || e.LeftButton != MouseButtonState.Pressed)
            {
                return;
            }

            var currentScreen = PointToScreen(e.GetPosition(this));
            Left = dragWindowPosition.X + (currentScreen.X - dragStartScreen.X);
            Top = dragWindowPosition.Y + (currentScreen.Y - dragStartScreen.Y);
            e.Handled = true;
        }

        private void DragArea_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            isDragging = false;
            ((IInputElement)sender).ReleaseMouseCapture();
            e.Handled = true;
        }
    }
}

