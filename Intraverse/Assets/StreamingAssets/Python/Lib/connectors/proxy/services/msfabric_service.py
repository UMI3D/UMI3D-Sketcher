"""MSFabricService for Microsoft Fabric operations."""

from typing import Optional, Dict, Any, Union
import aiohttp
import logging

from connectors.proxy.client.base_proxy_client import BaseProxyClient

logger = logging.getLogger(__name__)


class MSFabricService(BaseProxyClient):
    """Service for Microsoft Fabric operations."""
    
    def _build_fabric_headers(self) -> Dict[str, str]:
        """
        Build headers for MSFabric API.
        
        The controller accepts either:
        - Authorization: Bearer {token} (preferred)
        - userToken: {token} (fallback)
        
        We use Authorization header like other proxy services.
        """
        headers = {}
        token = self._get_token()
        if token:
            # Use Authorization header (controller will also check userToken if needed)
            headers["Authorization"] = f"Bearer {token}"
        return headers
    
    async def list_files(
        self,
        workspace: str,
        item: str,
        path: str = "Files",
        recursive: bool = False,
        user_guid: str = "",
        out_format: str = "json",
        retries: int = 3
    ) -> Dict[str, Any]:
        """
        List files in a Microsoft Fabric workspace item.
        
        Args:
            workspace: The workspace ID
            item: The item ID
            path: Path to list files from (default: "Files")
            recursive: Whether to list files recursively (default: False)
            user_guid: User GUID for the request (default: "")
            out_format: Output format, "json" or other (default: "json")
            retries: Number of retry attempts (default: 3)
            
        Returns:
            Dictionary containing the list of files
            
        Example:
            files = await intraverse.MSFabricService.list_files(
                workspace="workspace-123",
                item="item-456",
                path="Files",
                recursive=True
            )
        """
        url = self._build_url(f"api/MSFabricProxy/ListFiles/{workspace}/{item}")
        headers = self._build_fabric_headers()
        
        params = {
            "path": path,
            "recursive": str(recursive).lower(),
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        for attempt in range(retries):
            try:
                async with aiohttp.ClientSession(timeout=self.timeout) as session:
                    async with session.get(url, headers=headers, params=params) as response:
                        raw_text = await response.text()
                        if not response.ok:
                            self._handle_response(response, raw_text)
                        return self._handle_response(response, raw_text)
            except Exception as e:
                logger.warning(f"Attempt {attempt + 1} failed: {e}")
                if attempt == retries - 1:
                    logger.error(f"Error in list_files after {retries} attempts: {e}")
                    raise
                import asyncio
                delay = 2 ** attempt  # Exponential backoff: 1s, 2s, 4s...
                await asyncio.sleep(delay)
    
    def _normalize_file_path(self, file_path: str) -> str:
        """
        Normalize file path according to controller logic.
        
        The controller:
        1. Trims leading slashes
        2. Adds "Files/" prefix if path doesn't start with "Files/"
        """
        normalized = file_path.lstrip('/')
        if not normalized.startswith("Files/"):
            normalized = "Files/" + normalized
        return normalized
    
    async def get_file_metadata(
        self,
        workspace: str,
        item: str,
        file_path: str,
        user_guid: str = "",
        out_format: str = "json",
        retries: int = 3
    ) -> Dict[str, Any]:
        """
        Get metadata for a specific file in a Microsoft Fabric workspace item.
        
        The file_path will be normalized: leading slashes are removed and "Files/" 
        prefix is added if not present.
        
        Args:
            workspace: The workspace ID
            item: The item ID
            file_path: Path to the file (relative to Files folder, e.g., "folder/file.json" or "Files/folder/file.json")
            user_guid: User GUID for the request (default: "")
            out_format: Output format, "json" or "bson" (default: "json")
            retries: Number of retry attempts (default: 3)
            
        Returns:
            Dictionary containing file metadata (LakehouseFileInfo structure)
            
        Example:
            # Path will be normalized to "Files/document.pdf"
            metadata = await intraverse.MSFabricService.get_file_metadata(
                workspace="workspace-123",
                item="item-456",
                file_path="document.pdf"
            )
            
            # Or explicitly include "Files/" prefix
            metadata = await intraverse.MSFabricService.get_file_metadata(
                workspace="workspace-123",
                item="item-456",
                file_path="Files/folder/document.pdf"
            )
        """
        # Normalize path (controller logic: trim leading / and add Files/ if needed)
        normalized_path = self._normalize_file_path(file_path)
        
        # The controller uses {*filePath} which captures the entire path
        # We need to URL encode each segment but preserve slashes
        from urllib.parse import quote
        # Encode each path segment separately
        path_segments = normalized_path.split('/')
        encoded_segments = [quote(segment, safe='') for segment in path_segments]
        encoded_file_path = '/'.join(encoded_segments)
        
        url = self._build_url(f"api/MSFabricProxy/GetFileMetadata/{workspace}/{item}/{encoded_file_path}")
        headers = self._build_fabric_headers()
        
        params = {
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        for attempt in range(retries):
            try:
                async with aiohttp.ClientSession(timeout=self.timeout) as session:
                    async with session.get(url, headers=headers, params=params) as response:
                        raw_text = await response.text()
                        if not response.ok:
                            self._handle_response(response, raw_text)
                        return self._handle_response(response, raw_text)
            except Exception as e:
                logger.warning(f"Attempt {attempt + 1} failed: {e}")
                if attempt == retries - 1:
                    logger.error(f"Error in get_file_metadata after {retries} attempts: {e}")
                    raise
                import asyncio
                delay = 2 ** attempt  # Exponential backoff: 1s, 2s, 4s...
                await asyncio.sleep(delay)
    
    async def get_file_content(
        self,
        workspace: str,
        item: str,
        file_path: str,
        user_guid: str = "",
        retries: int = 3
    ) -> Union[str, bytes]:
        """
        Get the content of a specific file in a Microsoft Fabric workspace item.
        
        The file_path will be normalized: leading slashes are removed and "Files/" 
        prefix is added if not present.
        
        Returns the raw file content as text if possible, otherwise as bytes.
        
        Args:
            workspace: The workspace ID
            item: The item ID
            file_path: Path to the file (relative to Files folder, e.g., "folder/file.json" or "Files/folder/file.json")
            user_guid: User GUID for the request (default: "")
            retries: Number of retry attempts (default: 3)
            
        Returns:
            - str: If the file content can be decoded as text
            - bytes: If the file content cannot be decoded as text (binary file)
            
        Example:
            # Get text file (returns str)
            text_content = await intraverse.MSFabricService.get_file_content(
                workspace="workspace-123",
                item="item-456",
                file_path="data/config.txt"
            )
            print(text_content)
            
            # Get binary file (returns bytes)
            content = await intraverse.MSFabricService.get_file_content(
                workspace="workspace-123",
                item="item-456",
                file_path="Files/document.pdf"
            )
            
            # Save to file
            with open("document.pdf", "wb") as f:
                f.write(content)
        """
        # Normalize path (controller logic: trim leading / and add Files/ if needed)
        normalized_path = self._normalize_file_path(file_path)
        
        # The controller uses {*filePath} which captures the entire path
        # We need to URL encode each segment but preserve slashes
        from urllib.parse import quote
        # Encode each path segment separately
        path_segments = normalized_path.split('/')
        encoded_segments = [quote(segment, safe='') for segment in path_segments]
        encoded_file_path = '/'.join(encoded_segments)
        
        url = self._build_url(f"api/MSFabricProxy/GetFileContent/{workspace}/{item}/{encoded_file_path}")
        headers = self._build_fabric_headers()
        
        params = {
            "userGuid": user_guid
        }
        
        for attempt in range(retries):
            try:
                async with aiohttp.ClientSession(timeout=self.timeout) as session:
                    async with session.get(url, headers=headers, params=params) as response:
                        if not response.ok:
                            raw_text = await response.text()
                            self._handle_response(response, raw_text)
                        
                        # Try to get as text first, fall back to bytes if not possible
                        try:
                            return await response.text()
                        except UnicodeDecodeError:
                            # Not valid text, return raw bytes
                            return await response.read()
            except Exception as e:
                logger.warning(f"Attempt {attempt + 1} failed: {e}")
                if attempt == retries - 1:
                    logger.error(f"Error in get_file_content after {retries} attempts: {e}")
                    raise
                import asyncio
                delay = 2 ** attempt  # Exponential backoff: 1s, 2s, 4s...
                await asyncio.sleep(delay)
