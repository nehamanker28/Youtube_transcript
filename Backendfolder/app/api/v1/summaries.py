from fastapi import APIRouter

from app.schemas.summary import SummaryListItem


router = APIRouter(prefix="/summaries")


@router.get("", response_model=list[SummaryListItem])
async def get_summaries() -> list[SummaryListItem]:
    # TODO: load summaries from DB.
    return []


@router.delete("/{summary_id}")
async def delete_summary(summary_id: int) -> dict[str, bool | int]:
    # TODO: delete summary from DB.
    return {"deleted": True, "summary_id": summary_id}
