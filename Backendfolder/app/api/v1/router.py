from fastapi import APIRouter

from app.api.v1.summarise import router as summarise_router
from app.api.v1.summaries import router as summaries_router


api_router = APIRouter()
api_router.include_router(summarise_router, tags=["summarise"])
api_router.include_router(summaries_router, tags=["summaries"])
