using Microsoft.Extensions.DependencyInjection;
using YouTubeTranscript.ViewModels;

namespace YouTubeTranscript.Views;

public partial class Home : ContentPage
{
	private readonly IServiceProvider _serviceProvider;
	private readonly HomeViewModel _viewModel;

	public Home(HomeViewModel viewModel, IServiceProvider serviceProvider)
	{
		InitializeComponent();
		_viewModel = viewModel;
		_serviceProvider = serviceProvider;
		BindingContext = _viewModel;
	}

	private async void OpenSummaryScreenClicked(object? sender, EventArgs e)
	{
		var loadingPage = _serviceProvider.GetRequiredService<LoadingPage>();
		loadingPage.SetYouTubeUrl(_viewModel.YouTubeUrl);
		await Navigation.PushAsync(loadingPage);
	}
}
