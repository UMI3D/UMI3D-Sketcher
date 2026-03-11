"""Custom exceptions for Metadata API operations."""


class MetadataException(Exception):
    """Base exception for all Metadata API errors."""
    
    def __init__(self, message: str, status_code: int = None, response_body: str = None):
        super().__init__(message)
        self.status_code = status_code
        self.response_body = response_body


class MetadataClientError(MetadataException):
    """Client error (4xx status codes)."""
    pass


class MetadataServerError(MetadataException):
    """Server error (5xx status codes)."""
    pass


class MetadataNotFoundError(MetadataException):
    """Resource not found (404)."""
    pass


class MetadataValidationError(MetadataException):
    """Validation error (400)."""
    pass


class MetadataAuthenticationError(MetadataException):
    """Authentication error (401, 403)."""
    pass
