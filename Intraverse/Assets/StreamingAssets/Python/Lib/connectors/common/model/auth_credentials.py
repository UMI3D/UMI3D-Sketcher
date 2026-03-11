"""Authentication credentials manager for shared token management."""

from typing import Optional


class AuthCredentials:
    """
    Centralized authentication credentials manager.
    
    This class allows sharing authentication tokens across all services.
    When tokens are updated, all services using the same instance automatically
    have access to the new tokens.
    """
    
    def __init__(
        self,
        user_token: Optional[str] = None,
        service_token: Optional[str] = None,
        api_key: Optional[str] = None
    ):
        """
        Initialize authentication credentials.
        
        Args:
            user_token: User authentication token (priority 1)
            service_token: Service authentication token (priority 3)
            api_key: API key for authentication (priority 2)
        """
        self._user_token = user_token
        self._service_token = service_token
        self._api_key = api_key
    
    @property
    def user_token(self) -> Optional[str]:
        """Get user token."""
        return self._user_token
    
    @user_token.setter
    def user_token(self, value: Optional[str]) -> None:
        """Set user token."""
        self._user_token = value
    
    @property
    def service_token(self) -> Optional[str]:
        """Get service token."""
        return self._service_token
    
    @service_token.setter
    def service_token(self, value: Optional[str]) -> None:
        """Set service token."""
        self._service_token = value
    
    @property
    def api_key(self) -> Optional[str]:
        """Get API key."""
        return self._api_key
    
    @api_key.setter
    def api_key(self, value: Optional[str]) -> None:
        """Set API key."""
        self._api_key = value
    
    def get_best_token(self) -> Optional[str]:
        """
        Get the best available token with priority: user_token > service_token > api_key.
        
        Returns:
            The best available token or None
        """
        return self._user_token if self._user_token else (self._service_token if self._service_token else self._api_key)
