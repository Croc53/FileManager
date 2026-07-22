using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using Microsoft.Win32;

namespace FManager
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private const int MaxVisible = 8;

        public ObservableCollection<FileItem> Files { get; set; }

        public MainViewModel()
        {
            Files = new ObservableCollection<FileItem>();
            Files.CollectionChanged += Files_CollectionChanged;
        }

        private void Files_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged("OverflowText");
            OnPropertyChanged("IsOverflowVisible");
        }

        public string OverflowText
        {
            get
            {
                if (Files.Count > MaxVisible)
                    return "+" + (Files.Count - MaxVisible).ToString();
                else
                    return "";
            }
        }

        public bool IsOverflowVisible
        {
            get { return Files.Count > MaxVisible; }
        }


        private RelayCommand addFileCommand;
        public RelayCommand AddFileCommand
        {
            get
            {
                if (addFileCommand == null)
                {
                    addFileCommand = new RelayCommand(delegate (object obj)
                    {
                        OpenFileDialog ofd = new OpenFileDialog();
                        if (ofd.ShowDialog() == true)
                        {
                            AddFile(ofd.FileName);
                        }
                    });
                }
                return addFileCommand;
            }
        }

        private RelayCommand removeFileCommand;
        public RelayCommand RemoveFileCommand
        {
            get
            {
                if (removeFileCommand == null)
                {
                    removeFileCommand = new RelayCommand(delegate (object obj)
                    {
                        FileItem item = obj as FileItem;
                        if (item != null)
                        {
                            Files.Remove(item);
                        }
                    });
                }
                return removeFileCommand;
            }
        }

        public void AddFile(string path)
        {
            bool alreadyExists = false;

            foreach (FileItem existing in Files)
            {
                if (existing.Path == path)
                {
                    alreadyExists = true;
                    break;
                }
            }

            if (alreadyExists)
            {
                MessageBox.Show("Файл с именем " + System.IO.Path.GetFileName(path) + " уже добавлен");
                return;
            }

            Files.Add(new FileItem(path));
        }

        public void AddFiles(string[] paths)
        {
            for (int i = 0; i < paths.Length; i++)
            {
                AddFile(paths[i]);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}