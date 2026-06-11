using YouTubeTranscript.ViewModels;

namespace YouTubeTranscript.Views;

public partial class SummaryPage : ContentPage
{
	private readonly SummaryPageViewModel _viewModel;

	public SummaryPageViewModel ViewModel => _viewModel;

	public SummaryPage(SummaryPageViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}

	public Task LoadAsync(string youtubeUrl)
	{
		return _viewModel.LoadAsync(youtubeUrl);
	}
}
