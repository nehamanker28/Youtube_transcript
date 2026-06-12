from fastapi.testclient import TestClient

from app.main import app


def test_summarise_route_exists() -> None:
    client = TestClient(app)
    response = client.post("/api/v1/summarise", json={"video_url": "https://youtu.be/dQw4w9WgXcQ"})
    assert response.status_code in {200, 422}
