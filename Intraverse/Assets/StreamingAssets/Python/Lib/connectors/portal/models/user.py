"""User models for Portal API."""

from typing import Optional, List
from pydantic import BaseModel, Field


class AuthenticateRequest(BaseModel):
    """Request model for user authentication."""
    
    username: str = Field(..., description="Username")
    password: str = Field(..., description="Password")


class AuthenticateResponse(BaseModel):
    """Response model for user authentication."""
    
    token: str = Field(..., description="Authentication token")
    
    @classmethod
    def from_response(cls, data: dict) -> "AuthenticateResponse":
        """Create from API response."""
        return cls(token=data.get("token", ""))


class AuthPinRequest(BaseModel):
    """Request model for PIN authentication."""
    
    pin: str = Field(..., description="PIN code")


class MumbleUrlsResponse(BaseModel):
    """Response model for Mumble URLs."""
    
    urls: List[str] = Field(default_factory=list, description="List of Mumble URLs")
    
    @classmethod
    def from_response(cls, data: dict) -> "MumbleUrlsResponse":
        """Create from API response."""
        if isinstance(data, list):
            return cls(urls=data)
        return cls(urls=data.get("urls", []))


class ServiceTokenResponse(BaseModel):
    """Response model for service token."""
    
    token: str = Field(..., description="Service token")
    
    @classmethod
    def from_response(cls, data: str) -> "ServiceTokenResponse":
        """Create from API response (plain text)."""
        return cls(token=data)


class ProxyUrlResponse(BaseModel):
    """Response model for proxy URL."""
    
    url: str = Field(..., description="Proxy URL")
    
    @classmethod
    def from_response(cls, data: str) -> "ProxyUrlResponse":
        """Create from API response (plain text)."""
        return cls(url=data)
