"""AIProxyService for OpenAI proxy operations."""

from typing import Optional, Dict, List, Any, AsyncIterator
from urllib.parse import quote
import aiohttp
import json
import asyncio
import logging

from connectors.proxy.client.base_proxy_client import BaseProxyClient

logger = logging.getLogger(__name__)


class AIProxyService(BaseProxyClient):
    """Service for OpenAI proxy operations."""
    
    async def get_completion(
        self,
        payload: Dict[str, Any],
        model: str = "gpt-5",
        retries: int = 3
    ) -> tuple:
        """
        Get completion from OpenAI API with automatic retry and exponential backoff.
        
        Args:
            payload: Request payload (messages, temperature, etc.)
            model: Model name (default: "gpt-5")
            retries: Number of retry attempts (default: 3)
            
        Returns:
            Tuple of (usage, message) or ("error", None) on failure
        """
        url = self._build_url("v2/GetCompletionWithToken")
        headers = self._build_headers(model=model)
        headers["Content-Type"] = "application/json"
        
        for attempt in range(retries):
            try:
                async with aiohttp.ClientSession(timeout=self.timeout) as session:
                    async with session.post(url, headers=headers, json=payload) as response:
                        response.raise_for_status()
                        text = await response.text()
                        res = json.loads(text)
                        return res.get("usage", {}), res.get("choices", [{}])[0].get("message", {})
            except Exception as e:
                logger.warning(f"Attempt {attempt + 1} failed: {e}")
                if attempt == retries - 1:
                    logger.error(f"Error in get_completion after {retries} attempts: {e}")
                    return "error", None
                delay = 2 ** attempt  # Exponential backoff: 1s, 2s, 4s...
                await asyncio.sleep(delay)
    
    async def create_embedding(
        self,
        text: str,
        model: str = "ada",
        retries: int = 3
    ) -> List[float]:
        """
        Create embedding with automatic retry and exponential backoff.
        
        Args:
            text: Text to embed
            model: Model name (default: "ada")
            retries: Number of retry attempts (default: 3)
            
        Returns:
            List of embedding floats or empty list on failure
        """
        encoded_text = quote(text, safe='')
        url = self._build_url(f"v2/CreateEmbeddingWithToken?text={encoded_text}")
        headers = self._build_headers(model=model)
        
        for attempt in range(retries):
            try:
                async with aiohttp.ClientSession(timeout=self.timeout) as session:
                    async with session.post(url, headers=headers) as response:
                        response.raise_for_status()
                        text = await response.text()
                        embedding_response = json.loads(text)
                        return embedding_response.get("data", [{}])[0].get("embedding", [])
            except Exception as e:
                logger.warning(f"Attempt {attempt + 1} failed: {e}")
                if attempt == retries - 1:
                    logger.error(f"Error in create_embedding after {retries} attempts: {e}")
                    return []
                delay = 2 ** attempt  # Exponential backoff: 1s, 2s, 4s...
                await asyncio.sleep(delay)
    
    async def chat_completion(
        self,
        messages: List[Dict[str, str]],
        model: str = "gpt-5",
        temperature: Optional[float] = None,
        max_tokens: Optional[int] = None,
        retries: int = 3
    ) -> Dict[str, Any]:
        """
        Chat completion (non-deprecated alternative to get_completion).
        
        Args:
            messages: List of message dictionaries with "role" and "content"
            model: Model name (default: "gpt-5")
            temperature: Sampling temperature (0.0-2.0)
            max_tokens: Maximum tokens to generate
            retries: Number of retry attempts (default: 3)
            
        Returns:
            Response dictionary with choices and usage
        """
        url = self._build_url("v2/ChatCompletionWithToken")
        headers = self._build_headers(model=model)
        headers["Content-Type"] = "application/json"
        
        payload = {"messages": messages}
        if temperature is not None:
            payload["temperature"] = temperature
        if max_tokens is not None:
            payload["max_tokens"] = max_tokens
        
        for attempt in range(retries):
            try:
                async with aiohttp.ClientSession(timeout=self.timeout) as session:
                    async with session.post(url, headers=headers, json=payload) as response:
                        response.raise_for_status()
                        text = await response.text()
                        return json.loads(text)
            except Exception as e:
                logger.warning(f"Attempt {attempt + 1} failed: {e}")
                if attempt == retries - 1:
                    logger.error(f"Error in chat_completion after {retries} attempts: {e}")
                    raise
                delay = 2 ** attempt
                await asyncio.sleep(delay)
    
    async def chat_completion_stream(
        self,
        messages: List[Dict[str, str]],
        model: str = "gpt-5",
        temperature: Optional[float] = None,
        max_tokens: Optional[int] = None,
        retries: int = 3
    ) -> AsyncIterator[Dict[str, Any]]:
        """
        Chat completion with streaming support.
        
        Args:
            messages: List of message dictionaries with "role" and "content"
            model: Model name (default: "gpt-5")
            temperature: Sampling temperature (0.0-2.0)
            max_tokens: Maximum tokens to generate
            retries: Number of retry attempts (default: 3)
            
        Yields:
            Response chunks as dictionaries (Server-Sent Events format)
            
        Example:
            async for chunk in service.chat_completion_stream(
                messages=[{"role": "user", "content": "Hello!"}],
                model="gpt-5"
            ):
                if "choices" in chunk:
                    content = chunk["choices"][0].get("delta", {}).get("content", "")
                    if content:
                        print(content, end="", flush=True)
        """
        url = self._build_url("v2/GetCompletionWithTokenStream")
        headers = self._build_headers(model=model)
        headers["Content-Type"] = "application/json"
        
        payload = {"messages": messages}
        if temperature is not None:
            payload["temperature"] = temperature
        if max_tokens is not None:
            payload["max_tokens"] = max_tokens
        
        for attempt in range(retries):
            try:
                async with aiohttp.ClientSession(timeout=self.timeout) as session:
                    async with session.post(url, headers=headers, json=payload) as response:
                        response.raise_for_status()
                        
                        buffer = ""
                        async for chunk_bytes in response.content.iter_any():
                            if chunk_bytes:
                                # Decode bytes to string
                                chunk = chunk_bytes.decode('utf-8', errors='ignore')
                                buffer += chunk
                                
                                # Process complete lines (SSE format: "data: {...}\n")
                                while "\n" in buffer:
                                    line, buffer = buffer.split("\n", 1)
                                    
                                    if not line.strip():
                                        continue
                                    
                                    # Check for end of stream
                                    if line.strip() == "data: [DONE]":
                                        return
                                    
                                    # Parse SSE data line
                                    if line.startswith("data: "):
                                        json_str = line[6:]  # Remove "data: " prefix
                                        try:
                                            data = json.loads(json_str)
                                            
                                            # Check for errors
                                            if "error" in data:
                                                raise Exception(f"API Error: {data['error']}")
                                            
                                            yield data
                                        except json.JSONDecodeError as e:
                                            logger.warning(f"Failed to parse JSON chunk: {e}, line: {line}")
                                            continue
                        
                        # Process any remaining buffer
                        if buffer.strip():
                            if buffer.strip().startswith("data: "):
                                json_str = buffer.strip()[6:]
                                try:
                                    data = json.loads(json_str)
                                    if "error" not in data:
                                        yield data
                                except json.JSONDecodeError:
                                    pass
                        
                        return  # Success, exit retry loop
                        
            except Exception as e:
                logger.warning(f"Attempt {attempt + 1} failed: {e}")
                if attempt == retries - 1:
                    logger.error(f"Error in chat_completion_stream after {retries} attempts: {e}")
                    raise
                delay = 2 ** attempt
                await asyncio.sleep(delay)
    
    async def create_embeddings_batch(
        self,
        texts: List[str],
        model: str = "ada",
        retries: int = 3
    ) -> List[List[float]]:
        """
        Create embeddings for multiple texts.
        
        Args:
            texts: List of texts to embed
            model: Model name (default: "ada")
            retries: Number of retry attempts (default: 3)
            
        Returns:
            List of embedding vectors
        """
        url = self._build_url("v2/CreateEmbeddingsBatchWithToken")
        headers = self._build_headers(model=model)
        headers["Content-Type"] = "application/json"
        
        payload = {"texts": texts}
        
        for attempt in range(retries):
            try:
                async with aiohttp.ClientSession(timeout=self.timeout) as session:
                    async with session.post(url, headers=headers, json=payload) as response:
                        response.raise_for_status()
                        text = await response.text()
                        result = json.loads(text)
                        return [item.get("embedding", []) for item in result.get("data", [])]
            except Exception as e:
                logger.warning(f"Attempt {attempt + 1} failed: {e}")
                if attempt == retries - 1:
                    logger.error(f"Error in create_embeddings_batch after {retries} attempts: {e}")
                    return []
                delay = 2 ** attempt
                await asyncio.sleep(delay)
