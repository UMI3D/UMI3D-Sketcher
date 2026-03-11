"""Metadata API Client Library

A complete wrapper for the AdvancedMetaData API service.
This module provides a clean, type-safe interface for interacting with
the Metadata service, including AddonData and UserData operations.
"""

from connectors.metadata.services.addon_data_service import AddonDataService
from connectors.metadata.services.user_data_service import UserDataService
from connectors.metadata.models.addon_data import AddonData
from connectors.metadata.models.user_data import UserData
from connectors.metadata.models.graph_edge import GraphEdge
from connectors.metadata.models.graph_result import GraphSearchResult, GraphLookupNode
from connectors.metadata.models.common import (
    InsertionResult,
    MetaDataAccessInt,
    MetaDataAccessString,
    SearchResult,
)
from connectors.metadata.filters import ExtraFieldsFilterBuilder
from connectors.metadata.graph_filters import (
    GraphFilter,
    NodeFilter,
    EdgeFilter,
    GraphConstraint,
    VectorSearch,
    Field,
    Operator,
)

__all__ = [
    # Services
    "AddonDataService",
    "UserDataService",
    # Models
    "AddonData",
    "UserData",
    "GraphEdge",
    "GraphSearchResult",
    "GraphLookupNode",
    "InsertionResult",
    "MetaDataAccessInt",
    "MetaDataAccessString",
    "SearchResult",
    # Filters
    "ExtraFieldsFilterBuilder",
    # Graph Filters
    "GraphFilter",
    "NodeFilter",
    "EdgeFilter",
    "GraphConstraint",
    "VectorSearch",
    "Field",
    "Operator",
]
