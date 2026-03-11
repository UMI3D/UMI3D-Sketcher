"""Session models for Portal API."""

from typing import Optional
from datetime import datetime
from pydantic import BaseModel, Field, ConfigDict


class ScheduleTeamsSessionModel(BaseModel):
    """Model for scheduling Teams sessions."""
    
    graph_id: Optional[str] = Field(None, alias="graphId", description="Graph ID")
    utc_start: datetime = Field(..., alias="utcStart", description="UTC start time")
    utc_stop: datetime = Field(..., alias="utcStop", description="UTC stop time")
    assistant_name: Optional[str] = Field(None, alias="assistantName", description="Assistant name")
    title: Optional[str] = Field(None, description="Session title")
    link: Optional[str] = Field(None, description="Session link")
    language: Optional[str] = Field(None, description="Session language")
    persona_id: Optional[str] = Field(None, alias="personaId", description="Persona ID")
    
    model_config = ConfigDict(
        populate_by_name=True,
        json_encoders={
            datetime: lambda v: v.isoformat()
        }
    )
