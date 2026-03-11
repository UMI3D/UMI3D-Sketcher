"""Graph models for Portal API."""

from typing import Optional, Any
from enum import IntEnum
from pydantic import BaseModel, Field, ConfigDict


class GraphState(IntEnum):
    """Graph state enumeration."""
    INACTIVE = 0
    ACTIVE = 1


class GraphType(IntEnum):
    """Graph type enumeration."""
    TYPE_0 = 0
    TYPE_1 = 1
    TYPE_2 = 2


class Graph(BaseModel):
    """Graph model for Portal API."""
    
    graph_id: Optional[str] = Field(None, alias="graphId", description="Graph ID (UUID)")
    name: Optional[str] = Field(None, description="Graph name")
    version: Optional[str] = Field(None, description="Graph version")
    api_version: Optional[str] = Field(None, alias="apiVersion", description="API version")
    description: Optional[str] = Field(None, description="Graph description")
    state: Optional[GraphState] = Field(None, description="Graph state")
    graph_type: Optional[GraphType] = Field(None, alias="type", description="Graph type")
    inputs_outputs_description: Optional[str] = Field(
        None, 
        alias="inputsOutputsDescription", 
        description="Inputs and outputs description"
    )
    # graph_file is excluded from validation as BinaryIO is not a valid Pydantic type
    # It's only used for uploads, not in API responses
    graph_file: Optional[Any] = Field(None, alias="graphFile", description="Graph file (binary)", exclude=True)
    
    model_config = ConfigDict(
        populate_by_name=True,  # Replaces allow_population_by_field_name in v2
        use_enum_values=True,
        arbitrary_types_allowed=True
    )
