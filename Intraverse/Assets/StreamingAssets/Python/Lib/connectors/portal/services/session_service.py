"""SessionService for Portal API Session operations."""

from typing import Optional
import aiohttp
import json

from connectors.portal.client.base_client import BasePortalClient
from connectors.portal.models.session import ScheduleTeamsSessionModel


class SessionService(BasePortalClient):
    """Service for Session operations."""
    
    async def schedule_teams(
        self,
        schedule_model: ScheduleTeamsSessionModel
    ) -> dict:
        """
        Schedule a Teams session.
        
        Args:
            schedule_model: ScheduleTeamsSessionModel instance
            
        Returns:
            Response dictionary
        """
        url = self._build_url(f"/api/{{version}}/Session/scheduleTeams")
        headers = self._build_headers()
        headers["Content-Type"] = "application/json"
        
        # Convert model to dict with proper field names
        data = schedule_model.dict(by_alias=True, exclude_none=True)
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, json=data) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
