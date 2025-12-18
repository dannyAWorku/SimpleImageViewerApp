using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace SimpleImageViewer;

public partial class MainWindow : Window
{

    string[] imageTypes = [".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff"];
    string[]? imageFiles;
    int currentImage = 0;
    public MainWindow()
    {
        InitializeComponent();

        string[] args = Environment.GetCommandLineArgs();
        if(args.Length > 1)
        {
            LoadFromStart(args);
        }
        //else
        //{
        //    MessageBox.Show("Please provide a file or directory path as a command line argument.");
        //    Application.Current.Shutdown();
        //}
    }

    private void LoadFromStart(string[] args)
    {
        DirectoryInfo dir = new(args[1]);
        LoadImages(dir);
    }

    private void LoadImages(DirectoryInfo dir)
    {
        imageFiles = dir.GetFiles()
            .Where(f => imageTypes.Contains(f.Extension.ToLower()))
            .Select(f => f.FullName)
            .ToArray();
        currentImage = imageFiles.Length;
        MoveNextImage();
    }

    private void MoveNextImage()
    {
        if(imageFiles?.Length > 0)
        {
            if(currentImage >=imageFiles.Length - 1)
            {
                currentImage = 0;
            }
            else
            {
                currentImage++;
            }
        }
        screenImage.Source = new BitmapImage(new Uri(imageFiles[currentImage], UriKind.Absolute));
    }
    private void MovePreviousImage()
    {
        if(imageFiles?.Length > 0)
        {
            if(currentImage <1)
            {
                currentImage = imageFiles.Length - 1;
            }
            else
            {
                currentImage--;
            }
        }
        screenImage.Source = new BitmapImage(new Uri(imageFiles[currentImage], UriKind.Absolute));
    }

    private void LoadImage_LoadDirectory_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dlg = new();
        dlg.Title = "Select an image file in the directory to load images from";
        dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff";

        bool? result = dlg.ShowDialog();
        if(result == true)
        {
            string? folderPath = Path.GetDirectoryName(dlg.FileName);
            if(folderPath is null)
            {
                return;
            }

            DirectoryInfo dir = new(folderPath);
            LoadImages(dir);
        }
    }

    private void MenuItem_Exit_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        switch(e.Key)
        {
            case Key.Right:
                MoveNextImage();
                break;
            case Key.Left:
                MovePreviousImage();
                break;
            case Key.Up:
                MovePreviousImage();
                break;
            case Key.Down:
                MoveNextImage();
                break;
            case Key.Escape:
                if(WindowState == WindowState.Maximized)
                {
                    WindowState = WindowState.Normal;
                }
                else
                {
                    Close();
                }
                break;
            default:
                break;
        }
    }

    private void Window_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if(e.ChangedButton == MouseButton.Left)
        {
            DragMove();
        }
    }

    private void Window_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if(WindowState==WindowState.Maximized)
        {
            WindowState = WindowState.Normal;
        }
        else
        {
            WindowState = WindowState.Maximized;
        }
    }
}