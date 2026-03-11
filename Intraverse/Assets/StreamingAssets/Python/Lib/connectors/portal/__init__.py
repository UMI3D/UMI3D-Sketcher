"""Portal API Client Library

A complete wrapper for the Portal API service.
This module provides a clean, type-safe interface for interacting with
the Portal service, including Graphs, Sessions, Users, and Workspace operations.
"""

from connectors.portal.services.graph_service import GraphService
from connectors.portal.services.session_service import SessionService
from connectors.portal.services.user_service import UserService
from connectors.portal.services.workspace_service import WorkspaceService
from connectors.portal.models.graph import Graph, GraphState, GraphType
from connectors.portal.models.session import ScheduleTeamsSessionModel
from connectors.portal.models.user import (
    AuthenticateRequest,
    AuthenticateResponse,
    AuthPinRequest,
    MumbleUrlsResponse,
    ServiceTokenResponse,
    ProxyUrlResponse,
)
from connectors.portal.models.workspace import (
    VerifyApiKeyRequest,
    VerifyApiKeyResponse,
    KnowledgeBase,
    Agent,
)

__all__ = [
    # Services
    "GraphService",
    "SessionService",
    "UserService",
    "WorkspaceService",
    # Models
    "Graph",
    "GraphState",
    "GraphType",
    "ScheduleTeamsSessionModel",
    "AuthenticateRequest",
    "AuthenticateResponse",
    "AuthPinRequest",
    "MumbleUrlsResponse",
    "ServiceTokenResponse",
    "ProxyUrlResponse",
    "VerifyApiKeyRequest",
    "VerifyApiKeyResponse",
    "KnowledgeBase",
    "Agent",
]
