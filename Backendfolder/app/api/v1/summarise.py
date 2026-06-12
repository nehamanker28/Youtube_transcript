from fastapi import APIRouter, Depends
from sqlalchemy.ext.asyncio import AsyncSession

from app.core.database import get_session
from app.schemas.summarise import SummariseRequest, SummaryResponse
from app.services.summary_service import summarise_video


router = APIRouter()


@router.post("/summarise", response_model=SummaryResponse)
async def post_summarise(payload: SummariseRequest, session: AsyncSession = Depends(get_session)) -> SummaryResponse:
    return await summarise_video(payload, session)
