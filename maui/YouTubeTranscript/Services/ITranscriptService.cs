using YouTubeTranscript.Models;

namespace YouTubeTranscript.Services;

public interface ITranscriptService
{
	Task<TranscriptDocument> GetTranscriptAsync(string youtubeUrl, CancellationToken cancellationToken = default);
}
