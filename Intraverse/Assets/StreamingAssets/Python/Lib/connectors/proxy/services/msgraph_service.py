"""MSGraphService for Microsoft Graph operations."""

from typing import Optional, Dict, Any, Union
import aiohttp
import json
import logging

from connectors.proxy.client.base_proxy_client import BaseProxyClient

logger = logging.getLogger(__name__)


class MSGraphService(BaseProxyClient):
    """Service for Microsoft Graph operations."""
    
    def _build_graph_headers(self) -> Dict[str, str]:
        """
        Build headers for MSGraph API.
        
        The controller requires user token in Authorization header.
        """
        headers = {}
        token = self._get_token()
        if token:
            headers["Authorization"] = f"Bearer {token}"
        return headers
    
    # ============================================================================
    # User Operations
    # ============================================================================
    
    async def get_user_detail(
        self,
        user_email: str,
        user_guid: str = "",
        format_type: str = "custom",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Get user's information (customized or standard Graph format).
        
        Args:
            user_email: User email address
            user_guid: User GUID (optional)
            format_type: "custom" for customized format, "standard" for Graph format (default: "custom")
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            User information dictionary
        """
        url = self._build_url(f"api/MSGraphProxy/GetUserDetail/{user_email}")
        headers = self._build_graph_headers()
        
        params = {
            "userGuid": user_guid,
            "f": format_type,
            "outformat": out_format
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    # ============================================================================
    # Teams Operations
    # ============================================================================
    
    async def get_teams(
        self,
        user_email: str,
        user_guid: str = "",
        format_type: str = "custom",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Get all Teams for a user.
        
        Args:
            user_email: User email address
            user_guid: User GUID (optional)
            format_type: "custom" for customized format, "standard" for Graph format (default: "custom")
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            List of teams
        """
        url = self._build_url(f"api/MSGraphProxy/GetTeams/{user_email}")
        headers = self._build_graph_headers()
        
        params = {
            "userGuid": user_guid,
            "f": format_type,
            "outformat": out_format
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_teams_channels(
        self,
        teams_group_id: str,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Get all channels for a Teams group.
        
        Args:
            teams_group_id: Teams group ID
            user_guid: User GUID (optional)
            
        Returns:
            List of channels
        """
        url = self._build_url(f"api/MSGraphProxy/GetTeamsChannels/{teams_group_id}")
        headers = self._build_graph_headers()
        
        params = {"userGuid": user_guid} if user_guid else {}
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_channel_messages(
        self,
        teams_group_id: str,
        channel_id: str,
        message_id: Optional[str] = None,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Get messages from a Teams channel.
        
        Args:
            teams_group_id: Teams group ID
            channel_id: Channel ID
            message_id: Optional message ID to get replies for a specific message
            user_guid: User GUID (optional)
            
        Returns:
            List of messages or replies
        """
        url = self._build_url(f"api/MSGraphProxy/GetChannelMessages/{teams_group_id}/{channel_id}")
        headers = self._build_graph_headers()
        
        params = {"userGuid": user_guid} if user_guid else {}
        if message_id:
            params["messageid"] = message_id
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def send_channel_message(
        self,
        teams_group_id: str,
        channel_id: str,
        content: str,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Send a message to a Teams channel.
        
        Args:
            teams_group_id: Teams group ID
            channel_id: Channel ID
            content: Message content
            user_guid: User GUID (optional)
            
        Returns:
            Created message object
        """
        url = self._build_url(f"api/MSGraphProxy/SendChannelMessage/{teams_group_id}/{channel_id}")
        headers = self._build_graph_headers()
        headers["Content-Type"] = "application/json"
        
        params = {"userGuid": user_guid} if user_guid else {}
        payload = {"body": {"content": content}}
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, json=payload, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    # ============================================================================
    # Planner/Board Operations
    # ============================================================================
    
    async def get_boards(
        self,
        team_id: str,
        user_guid: str = "",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Get all Planner boards for a team.
        
        Args:
            team_id: Team ID
            user_guid: User GUID (optional)
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            Planner boards information
        """
        url = self._build_url(f"api/MSGraphProxy/GetBoards/{team_id}")
        headers = self._build_graph_headers()
        
        params = {
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_board(
        self,
        board_id: str,
        user_guid: str = "",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Get details of a specific Planner board.
        
        Args:
            board_id: Board ID
            user_guid: User GUID (optional)
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            Board details
        """
        url = self._build_url(f"api/MSGraphProxy/GetBoard/{board_id}")
        headers = self._build_graph_headers()
        
        params = {
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_task_details(
        self,
        task_id: str,
        user_guid: str = "",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Get details of a specific Planner task.
        
        Args:
            task_id: Task ID
            user_guid: User GUID (optional)
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            Task details
        """
        url = self._build_url(f"api/MSGraphProxy/GetTaskDetails/{task_id}")
        headers = self._build_graph_headers()
        
        params = {
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def create_task(
        self,
        plan_id: str,
        bucket_id: str,
        title: str,
        assignments: Optional[Dict[str, Any]] = None,
        due_date_time: Optional[str] = None,
        start_date_time: Optional[str] = None,
        user_guid: str = "",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Create a new Planner task.
        
        Args:
            plan_id: Plan ID
            bucket_id: Bucket ID
            title: Task title
            assignments: Optional assignments dictionary
            due_date_time: Optional due date/time (ISO format)
            start_date_time: Optional start date/time (ISO format)
            user_guid: User GUID (optional)
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            Created task object
        """
        url = self._build_url("api/MSGraphProxy/CreateTask")
        headers = self._build_graph_headers()
        headers["Content-Type"] = "application/json"
        
        params = {
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        payload = {
            "planId": plan_id,
            "bucketId": bucket_id,
            "title": title
        }
        
        if assignments:
            payload["assignments"] = assignments
        if due_date_time:
            payload["dueDateTime"] = due_date_time
        if start_date_time:
            payload["startDateTime"] = start_date_time
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, json=payload, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def update_task_details(
        self,
        task_id: str,
        title: Optional[str] = None,
        assignments: Optional[Dict[str, Any]] = None,
        due_date_time: Optional[str] = None,
        start_date_time: Optional[str] = None,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Update a Planner task.
        
        Args:
            task_id: Task ID
            title: Optional new title
            assignments: Optional assignments dictionary
            due_date_time: Optional due date/time (ISO format)
            start_date_time: Optional start date/time (ISO format)
            user_guid: User GUID (optional)
            
        Returns:
            Updated task object
        """
        url = self._build_url(f"api/MSGraphProxy/UpdateTaskDetails/{task_id}")
        headers = self._build_graph_headers()
        headers["Content-Type"] = "application/json"
        
        params = {"userGuid": user_guid} if user_guid else {}
        
        payload = {}
        if title:
            payload["title"] = title
        if assignments:
            payload["assignments"] = assignments
        if due_date_time:
            payload["dueDateTime"] = due_date_time
        if start_date_time:
            payload["startDateTime"] = start_date_time
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.patch(url, headers=headers, json=payload, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def delete_task(
        self,
        task_id: str,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Delete a Planner task.
        
        Args:
            task_id: Task ID
            user_guid: User GUID (optional)
            
        Returns:
            Deletion result
        """
        url = self._build_url(f"api/MSGraphProxy/DeleteTask/{task_id}")
        headers = self._build_graph_headers()
        
        params = {"userGuid": user_guid} if user_guid else {}
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.delete(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def move_task(
        self,
        task_id: str,
        bucket_id: str,
        order_hint: Optional[str] = None,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Move a task to a different bucket.
        
        Args:
            task_id: Task ID
            bucket_id: Target bucket ID
            order_hint: Optional order hint
            user_guid: User GUID (optional)
            
        Returns:
            Updated task object
        """
        url = self._build_url("api/MSGraphProxy/MoveTask")
        headers = self._build_graph_headers()
        headers["Content-Type"] = "application/json"
        
        params = {"userGuid": user_guid} if user_guid else {}
        
        payload = {
            "taskId": task_id,
            "bucketId": bucket_id
        }
        if order_hint:
            payload["orderHint"] = order_hint
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.patch(url, headers=headers, json=payload, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def move_task_vertical(
        self,
        task_id: str,
        order_hint: str,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Move a task vertically (change order within same bucket).
        
        Args:
            task_id: Task ID
            order_hint: Order hint for positioning
            user_guid: User GUID (optional)
            
        Returns:
            Updated task object
        """
        url = self._build_url("api/MSGraphProxy/MoveTaskVertical")
        headers = self._build_graph_headers()
        headers["Content-Type"] = "application/json"
        
        params = {"userGuid": user_guid} if user_guid else {}
        
        payload = {
            "taskId": task_id,
            "orderHint": order_hint
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.patch(url, headers=headers, json=payload, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    # ============================================================================
    # SharePoint/Pinboard Operations
    # ============================================================================
    
    async def get_pinboards_of_team(
        self,
        team_id: str,
        user_guid: str = "",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Get all pinboards (SharePoint lists) for a team.
        
        Args:
            team_id: Team ID
            user_guid: User GUID (optional)
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            List of pinboards
        """
        url = self._build_url(f"api/MSGraphProxy/GetPinboardsOfTeam/{team_id}")
        headers = self._build_graph_headers()
        
        params = {
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_items_of_pinboard(
        self,
        site_id: str,
        pinboard_id: str,
        user_guid: str = "",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Get all items in a pinboard (SharePoint list).
        
        Args:
            site_id: SharePoint site ID
            pinboard_id: Pinboard (list) ID
            user_guid: User GUID (optional)
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            List of items
        """
        url = self._build_url(f"api/MSGraphProxy/GetItemsOfPinboard/{site_id}/{pinboard_id}")
        headers = self._build_graph_headers()
        
        params = {
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def create_list(
        self,
        site_id: str,
        display_name: str,
        template: str = "genericList",
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Create a new SharePoint list.
        
        Args:
            site_id: SharePoint site ID
            display_name: List display name
            template: List template (default: "genericList")
            user_guid: User GUID (optional)
            
        Returns:
            Created list object
        """
        url = self._build_url("api/MSGraphProxy/CreateList")
        headers = self._build_graph_headers()
        headers["Content-Type"] = "application/json"
        
        params = {
            "siteid": site_id,
            "userGuid": user_guid
        }
        
        payload = {
            "displayName": display_name,
            "template": template
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, json=payload, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def create_list_item(
        self,
        site_id: str,
        list_id: str,
        fields: Dict[str, Any],
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Create a new item in a SharePoint list.
        
        Args:
            site_id: SharePoint site ID
            list_id: List ID
            fields: Dictionary of field values
            user_guid: User GUID (optional)
            
        Returns:
            Created list item object
        """
        url = self._build_url("api/MSGraphProxy/CreateListItem")
        headers = self._build_graph_headers()
        headers["Content-Type"] = "application/json"
        
        params = {"userGuid": user_guid} if user_guid else {}
        
        payload = {
            "siteId": site_id,
            "listId": list_id,
            "fields": fields
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.post(url, headers=headers, json=payload, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def update_list_item(
        self,
        site_id: str,
        pinboard_id: str,
        pinboard_item_id: str,
        new_title: str,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Update a SharePoint list item.
        
        Args:
            site_id: SharePoint site ID
            pinboard_id: Pinboard (list) ID
            pinboard_item_id: List item ID
            new_title: New title for the item
            user_guid: User GUID (optional)
            
        Returns:
            Updated list item object
        """
        url = self._build_url("api/MSGraphProxy/UpdateListItem")
        headers = self._build_graph_headers()
        headers["Content-Type"] = "application/json"
        
        params = {
            "siteId": site_id,
            "pinBoardId": pinboard_id,
            "pinBoardIdItemId": pinboard_item_id,
            "newTitle": new_title,
            "userGuid": user_guid
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.patch(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def delete_list_item(
        self,
        site_id: str,
        pinboard_id: str,
        pinboard_item_id: str,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Delete a SharePoint list item.
        
        Args:
            site_id: SharePoint site ID
            pinboard_id: Pinboard (list) ID
            pinboard_item_id: List item ID
            user_guid: User GUID (optional)
            
        Returns:
            Deletion result
        """
        url = self._build_url("api/MSGraphProxy/DeleteListItem")
        headers = self._build_graph_headers()
        
        params = {
            "siteId": site_id,
            "pinBoardId": pinboard_id,
            "pinBoardIdItemId": pinboard_item_id,
            "userGuid": user_guid
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.delete(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    # ============================================================================
    # Chat Operations
    # ============================================================================
    
    async def get_chat_messages(
        self,
        chat_id: str,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Get messages from a chat.
        
        Args:
            chat_id: Chat ID
            user_guid: User GUID (optional)
            
        Returns:
            List of chat messages
        """
        url = self._build_url(f"api/MSGraphProxy/GetChatMessages/{chat_id}")
        headers = self._build_graph_headers()
        
        params = {"userGuid": user_guid} if user_guid else {}
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_chat_members(
        self,
        chat_id: str,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Get members of a chat.
        
        Args:
            chat_id: Chat ID
            user_guid: User GUID (optional)
            
        Returns:
            List of chat members
        """
        url = self._build_url(f"api/MSGraphProxy/GetChatMembers/{chat_id}")
        headers = self._build_graph_headers()
        
        params = {"userGuid": user_guid} if user_guid else {}
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_chat_member(
        self,
        chat_id: str,
        membership_id: str,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Get a specific member of a chat.
        
        Args:
            chat_id: Chat ID
            membership_id: Membership ID
            user_guid: User GUID (optional)
            
        Returns:
            Chat member information
        """
        url = self._build_url(f"api/MSGraphProxy/GetChatMember/{chat_id}/{membership_id}")
        headers = self._build_graph_headers()
        
        params = {"userGuid": user_guid} if user_guid else {}
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    # ============================================================================
    # Drive/File Operations
    # ============================================================================
    
    async def get_drive_boards(
        self,
        team_id: str,
        user_guid: str = "",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Get drive boards (sites) for a team.
        
        Args:
            team_id: Team ID
            user_guid: User GUID (optional)
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            List of drive boards
        """
        url = self._build_url(f"api/MSGraphProxy/GetDriveBoards/{team_id}")
        headers = self._build_graph_headers()
        
        params = {
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_files_items_by_drive_board(
        self,
        site_id: str,
        board_id: str,
        user_guid: str = "",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Get file items from a drive board.
        
        Args:
            site_id: SharePoint site ID
            board_id: Board (drive) ID
            user_guid: User GUID (optional)
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            List of file items
        """
        url = self._build_url(f"api/MSGraphProxy/GetFilesItemsByDriveBoard/{site_id}/{board_id}")
        headers = self._build_graph_headers()
        
        params = {
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_file_by_item_id(
        self,
        site_id: str,
        board_id: str,
        item_id: str,
        user_guid: str = "",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Get a file by its item ID.
        
        Args:
            site_id: SharePoint site ID
            board_id: Board (drive) ID
            item_id: Item ID
            user_guid: User GUID (optional)
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            File information
        """
        url = self._build_url(f"api/MSGraphProxy/GetFIleByItemId/{site_id}/{board_id}/{item_id}")
        headers = self._build_graph_headers()
        
        params = {
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_drives_of_site(
        self,
        site_id: str,
        user_guid: str = "",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Get all drives for a SharePoint site.
        
        Args:
            site_id: SharePoint site ID
            user_guid: User GUID (optional)
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            List of drives
        """
        url = self._build_url(f"api/MSGraphProxy/GetDrivesOfSite/{site_id}")
        headers = self._build_graph_headers()
        
        params = {
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def get_folders_items_by_drive_board(
        self,
        site_id: str,
        board_id: str,
        user_guid: str = "",
        out_format: str = "json"
    ) -> Dict[str, Any]:
        """
        Get folder items from a drive board.
        
        Args:
            site_id: SharePoint site ID
            board_id: Board (drive) ID
            user_guid: User GUID (optional)
            out_format: Output format "json" or "bson" (default: "json")
            
        Returns:
            List of folder items
        """
        url = self._build_url(f"api/MSGraphProxy/GetFoldersItemsByDriveBoard/{site_id}/{board_id}")
        headers = self._build_graph_headers()
        
        params = {
            "userGuid": user_guid,
            "outformat": out_format
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def upload_file_on_drive(
        self,
        site_id: str,
        drive_id: str,
        file_name: str,
        file_content: bytes,
        parent_folder_path: Optional[str] = None,
        user_guid: str = ""
    ) -> Dict[str, Any]:
        """
        Upload a file to a drive.
        
        Args:
            site_id: SharePoint site ID
            drive_id: Drive ID
            file_name: Name of the file
            file_content: File content as bytes
            parent_folder_path: Optional parent folder path
            user_guid: User GUID (optional)
            
        Returns:
            Uploaded file information
        """
        url = self._build_url("api/MSGraphProxy/UploadFIleOnDrive")
        headers = self._build_graph_headers()
        headers["Content-Type"] = "application/json"
        
        params = {
            "siteid": site_id,
            "driveid": drive_id,
            "filename": file_name,
            "userGuid": user_guid
        }
        if parent_folder_path:
            params["parentFolderPath"] = parent_folder_path
        
        # Note: Controller may expect file in request body differently
        # This is a placeholder - actual implementation may need multipart/form-data
        payload = {
            "fileName": file_name,
            "fileContent": file_content.hex()  # Convert bytes to hex string for JSON
        }
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.put(url, headers=headers, json=payload, params=params) as response:
                raw_text = await response.text()
                if not response.ok:
                    self._handle_response(response, raw_text)
                return self._handle_response(response, raw_text)
    
    async def download_file_content(
        self,
        site_id: str,
        board_id: str,
        item_id: str,
        user_guid: str = ""
    ) -> bytes:
        """
        Download file content from a drive.
        
        Args:
            site_id: SharePoint site ID
            board_id: Board (drive) ID
            item_id: Item ID
            user_guid: User GUID (optional)
            
        Returns:
            File content as bytes
        """
        url = self._build_url(f"api/MSGraphProxy/DownloadFileContent/{site_id}/{board_id}/{item_id}")
        headers = self._build_graph_headers()
        
        params = {"userGuid": user_guid} if user_guid else {}
        
        async with aiohttp.ClientSession(timeout=self.timeout) as session:
            async with session.get(url, headers=headers, params=params) as response:
                if not response.ok:
                    raw_text = await response.text()
                    self._handle_response(response, raw_text)
                return await response.read()
