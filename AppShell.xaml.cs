using NooraniQaida.Views;

namespace NooraniQaida;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
        Routing.RegisterRoute(nameof(ReaderPage), typeof(ReaderPage));
    }
}
