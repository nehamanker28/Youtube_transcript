from app.services.youtube_service import extract_video_id


def test_extract_video_id_from_query_url() -> None:
    assert extract_video_id("https://www.youtube.com/watch?v=dQw4w9WgXcQ") == "dQw4w9WgXcQ"
