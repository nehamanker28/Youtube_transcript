from sqlalchemy.ext.asyncio import AsyncSession

from app.core.config import settings
from app.schemas.summarise import SummariseRequest, SummaryResponse
from app.services.ai_service import generate_summary
from app.services.transcript_service import fetch_transcript
from app.services.youtube_service import extract_video_id, fetch_video_meta


async def summarise_video(payload: SummariseRequest, session: AsyncSession) -> SummaryResponse:
    _ = session
    video_id = extract_video_id(str(payload.video_url))
    video_meta = await fetch_video_meta(video_id, settings.yt_api_key)
    transcript = await fetch_transcript(video_id, language=payload.language)
    ai_output = await generate_summary(transcript)

    # TODO: persist Video/Transcript/Summary entities and return DB-generated summary_id.
    return SummaryResponse(
        summary_id=None,
        video_id=video_id,
        title=video_meta["title"],
        thumbnail_url=video_meta["thumbnail_url"],
        concise_summary=str(ai_output["concise_summary"]),
        key_points=list(ai_output["key_points"]),
    )
