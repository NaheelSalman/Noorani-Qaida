using AsyncAwaitBestPractices;
using NooraniQaida.Services;
using NooraniQaida.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace NooraniQaida.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ReadingHistoryService _historyService; // NEW: Service reference
        public event PropertyChangedEventHandler? PropertyChanged;    
        public ICommand StartReadingCommand { get; }
        public ICommand ContinueReadingCommand { get; }

        private bool _canContinueReading;
        public bool CanContinueReading
        {
            get => _canContinueReading;
            set { _canContinueReading = value; OnPropertyChanged(); }
        }

        private string _lastReadInfo;

      

        public string LastReadInfo
        {
            get => _lastReadInfo;
            set { _lastReadInfo = value; OnPropertyChanged(); }
        }

        // Modified constructor to accept the service
        public MainViewModel(ReadingHistoryService historyService)
        {
            _historyService = historyService;

            // Load history *after* the ViewModel is created (e.g., in OnAppearing or a dedicated method)
            LoadLastReadHistoryAsync().SafeFireAndForget();

            // Start Reading will now clear the history
            StartReadingCommand = new Command(async () =>
            {
                await _historyService.ClearHistoryAsync(); // Clear history to ensure start at page 1
                await Shell.Current.GoToAsync(nameof(ReaderPage));
            });

            ContinueReadingCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync(nameof(ReaderPage));
            }, () => CanContinueReading);
        }

        // NEW: Load history asynchronously from SQLite
        public async Task LoadLastReadHistoryAsync()
        {
            var record = await _historyService.GetLastHistoryAsync();

            if (record != null)
            {
                // Display page number is index + 1
                int pageNum = record.LastReadPageIndex + 1;

                LastReadInfo = $"Last Read: Page {pageNum} on {record.LastReadDate:MMM dd, yyyy}";
                CanContinueReading = true;
            }
            else
            {
                CanContinueReading = false;
            }
            // Update the state of the command button
            (ContinueReadingCommand as Command)?.ChangeCanExecute();
        }

        // ... (INotifyPropertyChanged Implementation)
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
