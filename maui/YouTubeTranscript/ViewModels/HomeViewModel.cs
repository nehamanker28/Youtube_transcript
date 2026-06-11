namespace YouTubeTranscript.ViewModels;

public sealed class HomeViewModel : BaseViewModel
{
	private string _youtubeUrl = string.Empty;

	public HomeViewModel()
	{
		YouTubeUrl = "https://www.youtube.com/watch?v=demo123";
	}

	public string YouTubeUrl
	{
		get => _youtubeUrl;
		set => SetProperty(ref _youtubeUrl, value);
	}
}
