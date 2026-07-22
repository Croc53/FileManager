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
using System.Windows.Shapes;

namespace FManager 
{



    public partial class FilesWindow : Window
    {

        private List<string> _files;
        public FilesWindow(List<string> files)
        {
            InitializeComponent();

            _files = files;
            //UpdateUI();
        }

        private void delete(object sender, MouseButtonEventArgs e)
        {

            Border sender1 = (Border)sender;

            string path = (string)sender1.ToolTip;
            _files.Remove(path);
            //UpdateUI();

        }

        //private void UpdateUI()
        //{
        //    Drawer drawer = new Drawer();
        //    drawer.Draw(_files.Count, SP1, _files, delete);

        //}
    }
}
