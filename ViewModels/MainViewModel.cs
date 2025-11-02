using NooraniQaida.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace NooraniQaida.ViewModels
{
    public class MainViewModel
    {
        public ICommand StartReadingCommand { get; }

        public MainViewModel()
        {
            StartReadingCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync(nameof(ReaderPage));
            });
        }
    }
}
