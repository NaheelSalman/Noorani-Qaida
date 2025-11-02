namespace NooraniQaida.Views;

public partial class ReaderPage : ContentPage
{
    private double currentScale = 1;
    private double startScale = 1;
    private double xOffset = 0;
    private double yOffset = 0;

    public ReaderPage(ReaderViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
   
  

    void OnPinchUpdated(object sender, PinchGestureUpdatedEventArgs e)
    {
        var image = (Image)sender;

        if (e.Status == GestureStatus.Started)
        {
            startScale = currentScale;
            image.AnchorX = 0.5;
            image.AnchorY = 0.5;
        }
        else if (e.Status == GestureStatus.Running)
        {
            currentScale = startScale * e.Scale;
            currentScale = Math.Max(1, Math.Min(currentScale, 5)); // clamp between 1x and 5x

            image.Scale = currentScale;

            // Enable/disable scrolling based on zoom level
            var scrollView = FindParentScrollView(image);
            if (scrollView != null)
            {
                if (currentScale > 1)
                {
                    scrollView.HorizontalScrollBarVisibility = ScrollBarVisibility.Always;
                    scrollView.VerticalScrollBarVisibility = ScrollBarVisibility.Always;
                }
                else
                {
                    scrollView.HorizontalScrollBarVisibility = ScrollBarVisibility.Never;
                    scrollView.VerticalScrollBarVisibility = ScrollBarVisibility.Never;
                }
            }
        }
        else if (e.Status == GestureStatus.Completed)
        {
            // If zoomed out to minimum, reset to 1
            if (currentScale <= 1.05)
            {
                currentScale = 1;
                image.Scale = 1;

                var scrollView = FindParentScrollView(image);
                if (scrollView != null)
                {
                    scrollView.HorizontalScrollBarVisibility = ScrollBarVisibility.Never;
                    scrollView.VerticalScrollBarVisibility = ScrollBarVisibility.Never;
                    scrollView.ScrollToAsync(0, 0, false);
                }
            }
        }
    }

    void OnDoubleTap(object sender, EventArgs e)
    {
        var image = (Image)sender;

        // Toggle between 1x and 2x zoom on double tap
        if (currentScale > 1)
        {
            // Reset to original size
            currentScale = 1;
            image.Scale = 1;

            var scrollView = FindParentScrollView(image);
            if (scrollView != null)
            {
                scrollView.HorizontalScrollBarVisibility = ScrollBarVisibility.Never;
                scrollView.VerticalScrollBarVisibility = ScrollBarVisibility.Never;
                scrollView.ScrollToAsync(0, 0, false);
            }
        }
        else
        {
            // Zoom to 2x
            currentScale = 2;
            image.Scale = 2;

            var scrollView = FindParentScrollView(image);
            if (scrollView != null)
            {
                scrollView.HorizontalScrollBarVisibility = ScrollBarVisibility.Always;
                scrollView.VerticalScrollBarVisibility = ScrollBarVisibility.Always;
            }
        }
    }

    void OnScrollViewScrolled(object sender, ScrolledEventArgs e)
    {
        // This ensures smooth scrolling when zoomed
        // No action needed, just tracking the event
    }

    private ScrollView FindParentScrollView(Element element)
    {
        var parent = element.Parent;
        while (parent != null)
        {
            if (parent is ScrollView scrollView)
                return scrollView;
            parent = parent.Parent;
        }
        return null;
    }
}