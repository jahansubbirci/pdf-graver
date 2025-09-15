using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pdf_graver.ViewModels
{
    public class HomeViewModel:Conductor<Screen>
    {
        private readonly SimpleContainer container;

        public HomeViewModel(SimpleContainer container)
        {
            this.container = container;
        }
        public async void OpenPdfUploader()
        {
            var uploader = container.GetInstance<PdfUploaderViewModel>();
            await ActivateItemAsync(uploader);
        }
    }
}
