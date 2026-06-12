from pydantic import BaseModel


class SummaryListItem(BaseModel):
    id: int
    video_id: str
    title: str
    created_at: str | None = None
