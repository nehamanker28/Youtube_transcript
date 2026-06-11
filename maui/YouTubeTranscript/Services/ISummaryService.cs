using YouTubeTranscript.Models;

namespace YouTubeTranscript.Services;

public interface ISummaryService
{
	Task<SummaryResult> SummarizeAsync(TranscriptDocument transcriptDocument, CancellationToken cancellationToken = default);
}
