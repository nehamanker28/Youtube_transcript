namespace YouTubeTranscript.ViewModels;

public sealed class LoadingPageViewModel : BaseViewModel
{
	private string _videoTitle = "Preparing summary...";
	private string _statusDetail = "Analyzing key insights...";
	private bool _isStep1Complete;
	private bool _isStep2Active;
	private bool _isStep2Complete;
	private bool _isStep3Active;
	private bool _isStep3Complete;

	public string VideoTitle
	{
		get => _videoTitle;
		set => SetProperty(ref _videoTitle, value);
	}

	public string StatusDetail
	{
		get => _statusDetail;
		set => SetProperty(ref _statusDetail, value);
	}

	public bool IsStep1Complete
	{
		get => _isStep1Complete;
		private set => SetProperty(ref _isStep1Complete, value);
	}

	public bool IsStep2Active
	{
		get => _isStep2Active;
		private set => SetProperty(ref _isStep2Active, value);
	}

	public bool IsStep2Complete
	{
		get => _isStep2Complete;
		private set => SetProperty(ref _isStep2Complete, value);
	}

	public bool IsStep3Active
	{
		get => _isStep3Active;
		private set => SetProperty(ref _isStep3Active, value);
	}

	public bool IsStep3Complete
	{
		get => _isStep3Complete;
		private set => SetProperty(ref _isStep3Complete, value);
	}

	public void StartFetching()
	{
		IsStep1Complete = false;
		IsStep2Active = false;
		IsStep2Complete = false;
		IsStep3Active = false;
		IsStep3Complete = false;
		StatusDetail = "Fetching transcript...";
	}

	public void StartGenerating(string title)
	{
		VideoTitle = title;
		IsStep1Complete = true;
		IsStep2Active = true;
		StatusDetail = "Analyzing key insights...";
	}

	public void StartOrganizing()
	{
		IsStep2Active = false;
		IsStep2Complete = true;
		IsStep3Active = true;
		StatusDetail = "Organizing takeaways...";
	}

	public void Complete()
	{
		IsStep3Active = false;
		IsStep3Complete = true;
		StatusDetail = "Summary ready";
	}
}
