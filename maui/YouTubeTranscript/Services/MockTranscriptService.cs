using YouTubeTranscript.Models;

namespace YouTubeTranscript.Services;

public sealed class MockTranscriptService : ITranscriptService
{
	public async Task<TranscriptDocument> GetTranscriptAsync(string youtubeUrl, CancellationToken cancellationToken = default)
	{
		await Task.Delay(700, cancellationToken);

		var title = $"Mock transcript for {ExtractVideoLabel(youtubeUrl)}";
		var transcript = """
			Welcome back to the channel. In this mock video, we walk through a practical way to turn long-form content into notes you can actually use.
			First, capture the full transcript so the user can review the original context before reading the summary.
			Next, identify the main theme, supporting details, and any action items that appear more than once.
			Finally, produce a short list of clear bullet points so the takeaway is obvious even when the transcript is long.
			""";

		return new TranscriptDocument(youtubeUrl, title, transcript);
	}

	private static string ExtractVideoLabel(string youtubeUrl)
	{
		if (!Uri.TryCreate(youtubeUrl, UriKind.Absolute, out var uri))
		{
			return "video";
		}

		var query = uri.Query.TrimStart('?');
		var videoId = query
			.Split('&', StringSplitOptions.RemoveEmptyEntries)
			.Select(part => part.Split('=', 2))
			.FirstOrDefault(part => part.Length == 2 && string.Equals(part[0], "v", StringComparison.OrdinalIgnoreCase))?[1];

		if (!string.IsNullOrWhiteSpace(videoId))
		{
			return $"video {videoId}";
		}

		return uri.Segments.LastOrDefault()?.Trim('/') is { Length: > 0 } segment
			? $"video {segment}"
			: "video";
	}
}
