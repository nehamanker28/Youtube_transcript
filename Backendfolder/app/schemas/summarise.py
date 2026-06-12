from pydantic import BaseModel, HttpUrl


class SummariseRequest(BaseModel):
    video_url: HttpUrl
    language: str = "en"


class SummaryResponse(BaseModel):
    summary_id: int | None = None
    video_id: str
    title: str
    thumbnail_url: HttpUrl | None = None
    concise_summary: str
    key_points: list[str]
