using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows.Input;
using YouTubeTranscript.Models;
using YouTubeTranscript.Services;

namespace YouTubeTranscript.ViewModels;

public sealed class SummaryPageViewModel : BaseViewModel
{
	private readonly ITranscriptService _transcriptService;
	private readonly ISummaryService _summaryService;
	private TranscriptDocument? _currentTranscript;
	private string _youtubeUrl = string.Empty;
	private string _videoTitle = "Summary";
	private string _transcript = string.Empty;
	private string _overview = string.Empty;
	private string _errorMessage = string.Empty;
	private bool _isBusy;
	private bool _initialized;

	public SummaryPageViewModel(ITranscriptService transcriptService, ISummaryService summaryService)
	{
		_transcriptService = transcriptService;
		_summaryService = summaryService;
		SummaryPoints.CollectionChanged += OnSummaryPointsChanged;
		GetTranscriptCommand = new Command(async () => await GetTranscriptAsync());
		SummarizeCommand = new Command(async () => await SummarizeAsync());
	}

	public string YouTubeUrl
	{
		get => _youtubeUrl;
		set => SetProperty(ref _youtubeUrl, value);
	}

	public string VideoTitle
	{
		get => _videoTitle;
		private set => SetProperty(ref _videoTitle, value);
	}

	public string Transcript
	{
		get => _transcript;
		private set
		{
			if (SetProperty(ref _transcript, value))
			{
				OnPropertyChanged(nameof(HasTranscript));
				OnPropertyChanged(nameof(CanSummarize));
			}
		}
	}

	public string Overview
	{
		get => _overview;
		private set => SetProperty(ref _overview, value);
	}

	public ObservableCollection<string> SummaryPoints { get; } = [];

	public string ErrorMessage
	{
		get => _errorMessage;
		private set
		{
			if (SetProperty(ref _errorMessage, value))
			{
				OnPropertyChanged(nameof(HasError));
			}
		}
	}

	public bool IsBusy
	{
		get => _isBusy;
		private set
		{
			if (SetProperty(ref _isBusy, value))
			{
				OnPropertyChanged(nameof(IsNotBusy));
				OnPropertyChanged(nameof(CanSummarize));
			}
		}
	}

	public bool IsNotBusy => !IsBusy;

	public bool HasTranscript => !string.IsNullOrWhiteSpace(Transcript);

	public bool HasSummary => SummaryPoints.Count > 0;

	public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

	public bool CanSummarize => HasTranscript && IsNotBusy;

	public ICommand GetTranscriptCommand { get; }

	public ICommand SummarizeCommand { get; }

	public async Task LoadAsync(string youtubeUrl)
	{
		if (_initialized)
		{
			return;
		}

		_initialized = true;
		await FetchTranscriptAsync(youtubeUrl);
		await GenerateSummaryAsync();
	}

	public async Task FetchTranscriptAsync(string youtubeUrl)
	{
		YouTubeUrl = youtubeUrl;
		await GetTranscriptAsync();
	}

	public async Task GenerateSummaryAsync()
	{
		await SummarizeAsync();
	}

	private async Task GetTranscriptAsync()
	{
		if (IsBusy)
		{
			return;
		}

		if (!IsValidYouTubeUrl(YouTubeUrl))
		{
			ErrorMessage = "Enter a valid YouTube URL from youtube.com or youtu.be.";
			return;
		}

		try
		{
			IsBusy = true;
			ErrorMessage = string.Empty;
			SummaryPoints.Clear();
			Overview = string.Empty;

			_currentTranscript = await _transcriptService.GetTranscriptAsync(YouTubeUrl);
			Transcript = _currentTranscript.TranscriptText;
			VideoTitle = _currentTranscript.VideoTitle;
		}
		finally
		{
			IsBusy = false;
		}
	}

	private async Task SummarizeAsync()
	{
		if (IsBusy || _currentTranscript is null)
		{
			return;
		}

		try
		{
			IsBusy = true;
			ErrorMessage = string.Empty;
			SummaryPoints.Clear();

			var summary = await _summaryService.SummarizeAsync(_currentTranscript);
			foreach (var point in summary.KeyPoints)
			{
				SummaryPoints.Add(point);
			}

			Overview = summary.KeyPoints.Count > 0
				? string.Join(" ", summary.KeyPoints)
				: "No summary available.";
		}
		finally
		{
			IsBusy = false;
		}
	}

	private static bool IsValidYouTubeUrl(string value)
	{
		if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
		{
			return false;
		}

		return uri.Host.Contains("youtube.com", StringComparison.OrdinalIgnoreCase)
			|| uri.Host.Contains("youtu.be", StringComparison.OrdinalIgnoreCase);
	}

	private void OnSummaryPointsChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged(nameof(HasSummary));
	}
}
