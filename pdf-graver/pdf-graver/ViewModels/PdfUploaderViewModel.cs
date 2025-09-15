using Caliburn.Micro;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pdf_graver.ViewModels
{
    public class PdfUploaderViewModel : Screen
    {
        public ObservableCollection<string> SelectedFiles { get; set; } = new ObservableCollection<string>();
        private string filePath;

        public string FilePath
        {
            get { return filePath; }
            set { filePath = value; NotifyOfPropertyChange(() => FilePath); }
        }
        public void BrowseFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.DefaultExt = ".pdf";
            openFileDialog.Multiselect = true;
            openFileDialog.Filter = "PDF Files (*.pdf)|*.pdf;*.PDF";
            openFileDialog.Title = "Select one or more PDF file (at most 10)";
            if (openFileDialog.ShowDialog() == true)
            {
                SelectedFiles.Clear();
                foreach (var file in openFileDialog.FileNames)
                {
                    SelectedFiles.Add(file);
                }

            }
        }
        public async Task UploadFileAsync()
        {
           

        }
    }
}
