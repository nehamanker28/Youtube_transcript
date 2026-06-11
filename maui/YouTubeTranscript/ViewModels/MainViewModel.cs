using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows.Input;
using YouTubeTranscript.Models;
using YouTubeTranscript.Services;

namespace YouTubeTranscript.ViewModels;

public sealed class MainViewModel : BaseViewModel
{
	private readonly ITranscriptService _transcriptService;
	private readonly ISummaryService _summaryService;
	private TranscriptDocument? _currentTranscript;
	private string _youtubeUrl = string.Empty;
	private string _transcript = string.Empty;
	private string _errorMessage = string.Empty;
	private bool _isBusy;

	public MainViewModel(ITranscriptService transcriptService, ISummaryService summaryService)
	{
		_transcriptService = transcriptService;
		_summaryService = summaryService;
		SummaryPoints.CollectionChanged += OnSummaryPointsChanged;
		GetTranscriptCommand = new Command(async () => await GetTranscriptAsync());
		SummarizeCommand = new Command(async () => await SummarizeAsync());
		YouTubeUrl = "https://www.youtube.com/watch?v=demo123";
	}

	public string YouTubeUrl
	{
		get => _youtubeUrl;
		set => SetProperty(ref _youtubeUrl, value);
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

			_currentTranscript = await _transcriptService.GetTranscriptAsync(YouTubeUrl);
			Transcript = _currentTranscript.TranscriptText;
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
