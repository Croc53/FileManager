using System.Collections.Generic;
using System.Windows;

namespace FManager
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }

        private void ItemsControl_Drop(object sender, DragEventArgs e)
        {
            MainViewModel viewModel = (MainViewModel)DataContext;
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            viewModel.AddFiles(files);
        }

        private void ShowHide_Click(object sender, RoutedEventArgs e)
        {
            MainViewModel viewModel = (MainViewModel)DataContext;

            List<string> paths = new List<string>();
            foreach (FileItem item in viewModel.Files)
            {
                paths.Add(item.Path);
            }

            FilesWindow window = new FilesWindow(paths);
            window.Owner = this;
            window.ShowDialog();
        }
    }
}