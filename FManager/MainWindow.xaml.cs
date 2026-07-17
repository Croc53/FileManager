using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace FManager
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<string> _files = new List<string>();

        public string FilePath { get; set; }
        public MainWindow()
        {
            InitializeComponent();
        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == true)
            {
                _files.Add(ofd.FileName);
                L1.Content = "";
                ShowHide.Visibility = Visibility.Hidden;
                UpdateUI();

            }
            
        }

        private void SP1_Drop(object sender, DragEventArgs e)
        {
            List <string> newFiles = ((string[])e.Data.GetData(DataFormats.FileDrop)).ToList();



            foreach (string file in newFiles)
            {
                foreach (string file2 in _files)
                {
                    if (file == file2)
                    {
                        showMessage("Файл с именем " + System.IO.Path.GetFileName(file2) + " уже добавлен");
                        return;
                    }
                }
            }

            _files.AddRange(newFiles);

            UpdateUI();

        }



        public void showMessage(string message)
        {
            MessageBox.Show(message);
        }

        private void delete (object sender, MouseButtonEventArgs e) {

            Border sender1 = (Border)sender;

            string path = (string)sender1.ToolTip;
            _files.Remove(path);

            UpdateUI();
        
        }

        private void UpdateUI()
        {
            L1.Content = "";
            ShowHide.Visibility = Visibility.Hidden;
            Drawer drawer = new Drawer();
            drawer.Draw(8, SP1, _files, delete);

            if (_files.Count > 8)
            {
                L1.Content = "+" + (_files.Count - 8).ToString();
                ShowHide.Visibility = Visibility.Visible;
            }

        }
        

        private void ShowHide_Click(object sender, RoutedEventArgs e)
        {
            FilesWindow window = new FilesWindow(_files, this);

            window.Owner = this;
            window.ShowDialog();
        }
    }


    public class Drawer
    {
        public void Draw(int maxItems, Panel panel, List<string> files, MouseButtonEventHandler delete)
        {

            panel.Children.Clear();


            int toShow = files.Count <= maxItems ? files.Count : maxItems;

            for (int i = 0; i < toShow; i++)
            {

                Grid grid = new Grid();

                Border box = new Border
                {

                    Background = Brushes.White,
                    BorderBrush = Brushes.Gray,
                    BorderThickness = new Thickness(1),
                    Margin = new Thickness(5),
                    CornerRadius = new CornerRadius(5),
                };

                TextBlock text = new TextBlock
                {
                    Text = System.IO.Path.GetFileName(files[i]),
                    TextWrapping = TextWrapping.Wrap,
                    TextAlignment = TextAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(3),
                    FontSize = 11
                };

                Border boxCancel = new Border
                {
                    Width = 16,
                    Height = 16,
                    CornerRadius = new CornerRadius(2),

                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,

                    Margin = new Thickness(3),

                    ToolTip = files[i]
                };

                TextBlock x = new TextBlock
                {
                    TextAlignment = TextAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Text = "x"
                };

                grid.Children.Add(text);
                grid.Children.Add(boxCancel);
                boxCancel.Child = x;

                box.Child = grid;
                panel.Children.Add(box);


                boxCancel.MouseLeftButtonDown += delete;

            }

            
        }
    }
}

   


    




