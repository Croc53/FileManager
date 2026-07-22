using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.IO;

namespace FManager
{
    public class FileItem : INotifyPropertyChanged
    {
        private string path;

        public string Path
        {
            get { return path; }
            set
            {
                path = value;
                OnPropertyChanged("Path");
                OnPropertyChanged("Name");
            }
        }

        public string Name
        {
            get { return System.IO.Path.GetFileName(path); }
        }

        public FileItem(string path)
        {
            this.path = path;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}