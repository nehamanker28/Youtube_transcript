import json

from openai import AsyncOpenAI

from app.core.config import settings
from app.prompts.templates import KEY_POINTS_SYSTEM


client = AsyncOpenAI(api_key=settings.openai_api_key)


async def generate_summary(transcript_text: str) -> dict[str, str | list[str]]:
    completion = await client.chat.completions.create(
        model="gpt-4o",
        response_format={"type": "json_object"},
        messages=[
            {"role": "system", "content": KEY_POINTS_SYSTEM},
            {
                "role": "user",
                "content": "Summarise this transcript and return JSON only:\n\n{transcript_text}",
            },
        ],
    )

    content = completion.choices[0].message.content or "{}"
    payload = json.loads(content)

    return {
        "concise_summary": payload.get("concise_summary", ""),
        "key_points": payload.get("key_points", []),
    }
