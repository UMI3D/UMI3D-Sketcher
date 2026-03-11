"""Exceptions for Metadata API operations."""

from connectors.metadata.exceptions.metadata_exceptions import (
    MetadataException,
    MetadataClientError,
    MetadataServerError,
    MetadataNotFoundError,
    MetadataValidationError,
    MetadataAuthenticationError,
)

__all__ = [
    "MetadataException",
    "MetadataClientError",
    "MetadataServerError",
    "MetadataNotFoundError",
    "MetadataValidationError",
    "MetadataAuthenticationError",
]
