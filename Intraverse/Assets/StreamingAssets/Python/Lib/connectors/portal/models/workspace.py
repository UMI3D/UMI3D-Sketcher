"""Workspace models for Portal API."""

from typing import Optional, List
from pydantic import BaseModel, Field, ConfigDict


class VerifyApiKeyRequest(BaseModel):
    """Request model for API key verification."""
    
    api_key: str = Field(..., alias="apiKey", description="API key")
    
    model_config = ConfigDict(
        populate_by_name=True
    )


class VerifyApiKeyResponse(BaseModel):
    """Response model for API key verification."""
    
    valid: bool = Field(..., description="Whether the API key is valid")
    
    @classmethod
    def from_response(cls, data: dict) -> "VerifyApiKeyResponse":
        """Create from API response."""
        return cls(valid=data.get("valid", False))


class KnowledgeBase(BaseModel):
    """Knowledge base model."""
    
    id: Optional[str] = Field(None, description="Knowledge base ID")
    name: Optional[str] = Field(None, description="Knowledge base name")
    
    @classmethod
    def from_response(cls, data: dict) -> "KnowledgeBase":
        """Create from API response."""
        return cls(
            id=data.get("id"),
            name=data.get("name")
        )


class Agent(BaseModel):
    """Agent model."""
    
    id: Optional[str] = Field(None, description="Agent ID")
    name: Optional[str] = Field(None, description="Agent name")
    
    @classmethod
    def from_response(cls, data: dict) -> "Agent":
        """Create from API response."""
        return cls(
            id=data.get("id"),
            name=data.get("name")
        )
