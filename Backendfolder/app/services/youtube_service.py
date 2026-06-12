from urllib.parse import parse_qs, urlparse


def extract_video_id(video_url: str) -> str:
    parsed = urlparse(video_url)
    if parsed.hostname in {"youtu.be"}:
        return parsed.path.strip("/")

    query = parse_qs(parsed.query)
    if "v" in query and query["v"]:
        return query["v"][0]

    raise ValueError("Unable to extract YouTube video ID from URL")


async def fetch_video_meta(video_id: str, yt_api_key: str) -> dict[str, str]:
    # TODO: call YouTube Data API. This is a temporary scaffold return.
    _ = yt_api_key
    return {
        "video_id": video_id,
        "title": f"Video {video_id}",
        "thumbnail_url": f"https://img.youtube.com/vi/{video_id}/maxresdefault.jpg",
    }
