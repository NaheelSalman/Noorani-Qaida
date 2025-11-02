using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;
using AsyncAwaitBestPractices;
public class ReaderViewModel : INotifyPropertyChanged
{
    public ObservableCollection<string> BookPages { get; } = new ObservableCollection<string>();

    int selectedIndex;
    public int SelectedIndex
    {
        get => selectedIndex;
        set
        {
            if (selectedIndex != value)
            {
                selectedIndex = value;
                OnPropertyChanged(nameof(SelectedIndex));
                OnPropertyChanged(nameof(PageIndicator));
            }
        }
    }

    public string PageIndicator => $"Page {GetDisplayPageNumber()} of {BookPages.Count}";

    public ICommand NextCommand { get; }
    public ICommand PreviousCommand { get; }

    public ReaderViewModel()
    {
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
        //LoadPages();
        LoadPagesFromManifestAsync().SafeFireAndForget();
    }
    //private void LoadPages()
    //{
    //    BookPages.Clear();
    //    for (int i = 1; i <= 31; i++)
    //    {
    //        var fileName = $"page_{i}.png";
    //        BookPages.Add(fileName);
    //    }
    //    OnPropertyChanged(nameof(PageIndicator));
    //}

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
                // We assume manifest lists pages in reading order (rightmost first).
                foreach (var p in list)
                    BookPages.Add(p);
            }
            OnPropertyChanged(nameof(PageIndicator));
        }
        catch (Exception ex)
        {
            // Fallback: if no manifest, you can try to generate names programmatically
            // or show error. For now, keep it simple.
            System.Diagnostics.Debug.WriteLine("Failed to load pages.json: " + ex);
        }
    }

    int GetDisplayPageNumber()
    {
        // Because pages.json is in right-to-left reading order, mapping to logical "page number" is:
        // display page as (BookPages.Count - SelectedIndex)
        if (BookPages.Count == 0) return 0;
        return BookPages.Count - SelectedIndex;
    }

    public event PropertyChangedEventHandler PropertyChanged;
    void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
