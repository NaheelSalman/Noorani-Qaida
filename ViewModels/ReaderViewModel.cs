using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;
using AsyncAwaitBestPractices;
using NooraniQaida.Services;
public class ReaderViewModel : INotifyPropertyChanged
{
    private readonly ReadingHistoryService _historyService; // NEW: Service reference
    public ObservableCollection<string> BookPages { get; } = new ObservableCollection<string>();

    int selectedIndex;
    public int SelectedIndex
    {
        get => selectedIndex;
        set
        {
            if (selectedIndex != value)
            {
                _historyService.SaveHistoryAsync(value).SafeFireAndForget();
                selectedIndex = value;
                OnPropertyChanged(nameof(SelectedIndex));
                OnPropertyChanged(nameof(PageIndicator));
            }
        }
    }

    public string PageIndicator => $"Page {GetDisplayPageNumber()} of {BookPages.Count}";

    public ICommand NextCommand { get; }
    public ICommand PreviousCommand { get; }

    public ReaderViewModel(ReadingHistoryService historyService)
    {
        _historyService = historyService;
        NextCommand = new Command(() =>
        {
            if (SelectedIndex < BookPages.Count - 1)
                SelectedIndex++;
        });

        PreviousCommand = new Command(() =>
        {
            if (SelectedIndex > 0)
                SelectedIndex--;
        });

        LoadPagesFromManifestAsync().SafeFireAndForget();
    }

    async Task LoadPagesFromManifestAsync()
    {
        try
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("pages.json");
            using var sr = new StreamReader(stream);
            var json = await sr.ReadToEndAsync();
            var list = JsonSerializer.Deserialize<List<string>>(json);
            if (list != null)
            {
                foreach (var p in list)
                    BookPages.Add(p);
            }
            var record = await _historyService.GetLastHistoryAsync();
            int lastIndex = record?.LastReadPageIndex ?? 0; // Use 0 if no record exists

            // Ensure the last index is valid for the loaded collection
            SelectedIndex = Math.Min(lastIndex, BookPages.Count > 0 ? BookPages.Count - 1 : 0);
            OnPropertyChanged(nameof(PageIndicator));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Failed to load pages.json: " + ex);
        }
    }

    int GetDisplayPageNumber()
    {
        // Because pages.json is in right-to-left reading order, mapping to logical "page number" is:
        // display page as (BookPages.Count - SelectedIndex)
        if (BookPages.Count == 0) return 0;
        return SelectedIndex + 1;
    }

    public event PropertyChangedEventHandler PropertyChanged;
    void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
