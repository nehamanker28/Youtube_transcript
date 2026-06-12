"""initial schema

Revision ID: 20260611_0001
Revises:
Create Date: 2026-06-11
"""

from collections.abc import Sequence

from alembic import op
import sqlalchemy as sa

# revision identifiers, used by Alembic.
revision: str = "20260611_0001"
down_revision: str | None = None
branch_labels: str | Sequence[str] | None = None
depends_on: str | Sequence[str] | None = None


def upgrade() -> None:
    op.create_table(
        "videos",
        sa.Column("id", sa.Integer(), primary_key=True, autoincrement=True),
        sa.Column("video_id", sa.String(length=32), nullable=False),
        sa.Column("title", sa.String(length=500), nullable=False),
        sa.Column("thumbnail_url", sa.String(length=1000), nullable=False),
        sa.UniqueConstraint("video_id", name="uq_videos_video_id"),
    )
    op.create_index("ix_videos_video_id", "videos", ["video_id"], unique=True)

    op.create_table(
        "transcripts",
        sa.Column("id", sa.Integer(), primary_key=True, autoincrement=True),
        sa.Column("video_id", sa.Integer(), nullable=False),
        sa.Column("language", sa.String(), nullable=False, server_default="en"),
        sa.Column("content", sa.Text(), nullable=False),
        sa.ForeignKeyConstraint(["video_id"], ["videos.id"], ondelete="CASCADE"),
    )
    op.create_index("ix_transcripts_video_id", "transcripts", ["video_id"], unique=False)

    op.create_table(
        "summaries",
        sa.Column("id", sa.Integer(), primary_key=True, autoincrement=True),
        sa.Column("video_id", sa.Integer(), nullable=False),
        sa.Column("transcript_id", sa.Integer(), nullable=False),
        sa.Column("model", sa.String(), nullable=False, server_default="gpt-4o"),
        sa.Column("key_points", sa.Text(), nullable=False),
        sa.Column("concise_summary", sa.Text(), nullable=False),
        sa.ForeignKeyConstraint(["video_id"], ["videos.id"], ondelete="CASCADE"),
        sa.ForeignKeyConstraint(["transcript_id"], ["transcripts.id"], ondelete="CASCADE"),
    )
    op.create_index("ix_summaries_video_id", "summaries", ["video_id"], unique=False)
    op.create_index("ix_summaries_transcript_id", "summaries", ["transcript_id"], unique=False)


def downgrade() -> None:
    op.drop_index("ix_summaries_transcript_id", table_name="summaries")
    op.drop_index("ix_summaries_video_id", table_name="summaries")
    op.drop_table("summaries")

    op.drop_index("ix_transcripts_video_id", table_name="transcripts")
    op.drop_table("transcripts")

    op.drop_index("ix_videos_video_id", table_name="videos")
    op.drop_table("videos")
