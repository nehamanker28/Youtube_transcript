from youtube_transcript_api import YouTubeTranscriptApi


async def fetch_transcript(video_id: str, language: str = "en") -> str:
    transcript = YouTubeTranscriptApi.get_transcript(video_id, languages=[language])
    return " ".join(item["text"] for item in transcript)
