using YouTubeTranscript.Models;

namespace YouTubeTranscript.Services;

public sealed class MockSummaryService : ISummaryService
{
	public async Task<SummaryResult> SummarizeAsync(TranscriptDocument transcriptDocument, CancellationToken cancellationToken = default)
	{
		await Task.Delay(500, cancellationToken);

		var keyPoints = new[]
		{
			$"{transcriptDocument.VideoTitle} focuses on turning long videos into quick, usable notes.",
			"Load the full transcript first so users can inspect the original wording and context.",
			"Look for repeated themes, supporting details, and action items before summarizing.",
			"Return a short set of bullets so the takeaway is readable on mobile and desktop layouts."
		};

		return new SummaryResult(keyPoints);
	}
}
