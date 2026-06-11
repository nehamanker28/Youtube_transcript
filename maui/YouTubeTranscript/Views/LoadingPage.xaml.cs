using Microsoft.Extensions.DependencyInjection;
using YouTubeTranscript.ViewModels;

namespace YouTubeTranscript.Views;

public partial class LoadingPage : ContentPage
{
	private readonly LoadingPageViewModel _viewModel;
	private readonly IServiceProvider _serviceProvider;
	private string _youtubeUrl = string.Empty;
	private bool _started;

	public LoadingPage(LoadingPageViewModel viewModel, IServiceProvider serviceProvider)
	{
		InitializeComponent();
		_viewModel = viewModel;
		_serviceProvider = serviceProvider;
		BindingContext = _viewModel;
	}

	public void SetYouTubeUrl(string youtubeUrl)
	{
		_youtubeUrl = youtubeUrl;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		if (_started)
		{
			return;
		}

		_started = true;
		await RunPipelineAsync();
	}

	private async Task RunPipelineAsync()
	{
		var summaryPage = _serviceProvider.GetRequiredService<SummaryPage>();
		var summaryViewModel = summaryPage.ViewModel;

		_viewModel.StartFetching();
		await summaryViewModel.FetchTranscriptAsync(_youtubeUrl);
		if (summaryViewModel.HasError)
		{
			await DisplayAlertAsync("Error", summaryViewModel.ErrorMessage, "OK");
			await Navigation.PopAsync();
			return;
		}

		_viewModel.StartGenerating(summaryViewModel.VideoTitle);
		await summaryViewModel.GenerateSummaryAsync();
		if (summaryViewModel.HasError)
		{
			await DisplayAlertAsync("Error", summaryViewModel.ErrorMessage, "OK");
			await Navigation.PopAsync();
			return;
		}

		_viewModel.StartOrganizing();
		await Task.Delay(450);
		_viewModel.Complete();
		await Task.Delay(250);

		await FadeOutAsync();
		await Navigation.PushAsync(summaryPage, false);
		Navigation.RemovePage(this);
	}

	private async Task FadeOutAsync()
	{
		const int steps = 8;
		for (var i = 1; i <= steps; i++)
		{
			Opacity = 1 - (i / (double)steps);
			await Task.Delay(50);
		}
	}
}
