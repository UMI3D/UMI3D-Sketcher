"""Custom exceptions for Portal API operations."""


class PortalException(Exception):
    """Base exception for all Portal API errors."""
    
    def __init__(self, message: str, status_code: int = None, response_body: str = None):
        super().__init__(message)
        self.status_code = status_code
        self.response_body = response_body


class PortalClientError(PortalException):
    """Client error (4xx status codes)."""
    pass


class PortalServerError(PortalException):
    """Server error (5xx status codes)."""
    pass


class PortalNotFoundError(PortalException):
    """Resource not found (404)."""
    pass


class PortalValidationError(PortalException):
    """Validation error (400)."""
    pass


class PortalAuthenticationError(PortalException):
    """Authentication error (401, 403)."""
    pass
