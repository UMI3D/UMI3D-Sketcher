"""UserData model for Metadata API.

UserData represents metadata with specific access rights.
Maps to AdvancedMetaData when OwnerIds is not null.
"""

from typing import Optional, List, Any, Dict
from pydantic import BaseModel, Field
import json

from connectors.metadata.models.common import MetaDataAccessInt, MetaDataAccessString


class UserData(BaseModel):
    """UserData model mapping to all AdvancedMetaData fields.
    
    Includes all AddonData fields plus access control:
    - OwnerIds (List<string>)
    - UserId
    - IsPublic, IsInternal
    - SharedWithGroups (List<MetaDataAccess<int>>)
    - SharedWithUsers (List<MetaDataAccess<string>>)
    """
    
    # Common fields (same as AddonData)
    id: Optional[str] = Field(None, description="MongoDB ID (IntraverseId in AdvancedMetaData)")
    world_id: Optional[str] = Field(None, description="ID of the Intraverse world")
    experience_id: Optional[str] = Field(None, description="ID of the Intraverse Experience")
    place_id: Optional[str] = Field(None, description="ID of the Intraverse Place")
    tags: Optional[List[str]] = Field(None, description="List of tags associated to the data")
    vector: Optional[List[float]] = Field(None, description="Semantic vector for the data")
    label: Optional[str] = Field(None, description="Label of the metadata")
    text: str = Field(..., description="Metadata content (Data in AdvancedMetaData)")
    extra_fields: Optional[Dict[str, Any]] = Field(None, description="Dynamic fields stored as JSON object")
    
    # Access control fields (specific to UserData)
    owner_ids: Optional[List[str]] = Field(None, description="List of user IDs who own the data")
    user_id: Optional[str] = Field(None, description="ID of the Intraverse User the data is about (GDPR perspective)")
    is_public: Optional[bool] = Field(None, description="Whether the data is shared to any group of users")
    is_internal: Optional[bool] = Field(None, description="Whether data access is restrained to internal places")
    shared_with_groups: Optional[List[MetaDataAccessInt]] = Field(None, description="List of groups having access to this metadata")
    shared_with_users: Optional[List[MetaDataAccessString]] = Field(None, description="List of users having access to this metadata")
    
    @classmethod
    def from_advanced_metadata(cls, data: Dict[str, Any]) -> "UserData":
        """Create UserData from AdvancedMetaData response.
        
        Args:
            data: AdvancedMetaData dictionary from API response
            
        Returns:
            UserData instance
        """
        # Helper function to get value with fallback to lowercase
        def get_value(key_upper: str, key_lower: str = None) -> Any:
            if key_lower is None:
                key_lower = key_upper[0].lower() + key_upper[1:] if key_upper else ""
            value = data.get(key_upper) or data.get(key_lower)
            # Convert string "null" to None
            if value == "null" or value is None:
                return None
            return value
        
        # Convert SharedWithGroups from List[Dict] to List[MetaDataAccessInt]
        shared_with_groups = None
        shared_with_groups_data = get_value("SharedWithGroups", "sharedWithGroups")
        if shared_with_groups_data:
            shared_with_groups = []
            for item in shared_with_groups_data:
                if isinstance(item, dict):
                    # Handle both uppercase and lowercase keys
                    normalized_item = {}
                    for key, value in item.items():
                        # Convert camelCase to PascalCase for Pydantic aliases
                        if key == "entityId":
                            normalized_item["EntityId"] = value
                        elif key == "read":
                            normalized_item["Read"] = value
                        elif key == "write":
                            normalized_item["Write"] = value
                        elif key == "share":
                            normalized_item["Share"] = value
                        else:
                            # Try uppercase version
                            normalized_item[key.capitalize()] = value
                    shared_with_groups.append(MetaDataAccessInt(**normalized_item))
                else:
                    shared_with_groups.append(item)
        
        # Convert SharedWithUsers from List[Dict] to List[MetaDataAccessString]
        shared_with_users = None
        shared_with_users_data = get_value("SharedWithUsers", "sharedWithUsers")
        if shared_with_users_data:
            shared_with_users = []
            for item in shared_with_users_data:
                if isinstance(item, dict):
                    # Handle both uppercase and lowercase keys
                    normalized_item = {}
                    for key, value in item.items():
                        # Convert camelCase to PascalCase for Pydantic aliases
                        if key == "entityId":
                            normalized_item["EntityId"] = value
                        elif key == "read":
                            normalized_item["Read"] = value
                        elif key == "write":
                            normalized_item["Write"] = value
                        elif key == "share":
                            normalized_item["Share"] = value
                        else:
                            # Try uppercase version
                            normalized_item[key.capitalize()] = value
                    shared_with_users.append(MetaDataAccessString(**normalized_item))
                else:
                    shared_with_users.append(item)
        
        # Parse ExtraFields if present
        extra_fields = None
        extra_fields_data = get_value("ExtraFields", "extraFields")
        if extra_fields_data:
            if isinstance(extra_fields_data, str):
                try:
                    extra_fields = json.loads(extra_fields_data)
                except json.JSONDecodeError:
                    extra_fields = None
            elif isinstance(extra_fields_data, dict):
                extra_fields = extra_fields_data
        
        return cls(
            id=get_value("IntraverseId", "intraverseId") or get_value("Id", "id"),
            world_id=get_value("WorldId", "worldId"),
            experience_id=get_value("ExperienceId", "experienceId"),
            place_id=get_value("PlaceId", "placeId"),
            tags=get_value("Tags", "tags"),  # Already a List[str] from API
            vector=get_value("Vector", "vector"),  # Already a List[float] from API
            label=get_value("Label", "label"),
            text=get_value("Data", "data") or get_value("Text", "text") or "",
            extra_fields=extra_fields,
            owner_ids=get_value("OwnerIds", "ownerIds"),  # Already a List[str] from API
            user_id=get_value("UserId", "userId"),
            is_public=get_value("IsPublic", "isPublic"),
            is_internal=get_value("IsInternal", "isInternal"),
            shared_with_groups=shared_with_groups,
            shared_with_users=shared_with_users,
        )
    
    def to_entry_user_data(self, addon_id: str) -> Dict[str, str]:
        """Convert to EntryUserData DTO format for API requests.
        
        Converts Lists and objects to JSON strings as required by EntryUserData.
        
        Args:
            addon_id: The AddonId to include in the DTO
            
        Returns:
            Dictionary in EntryUserData format (form data ready)
        """
        data = {
            "AddonId": addon_id,
            "Text": self.text,
        }
        
        if self.id is not None:
            data["Id"] = self.id
        if self.world_id is not None:
            data["WorldId"] = self.world_id
        if self.experience_id is not None:
            data["ExperienceId"] = self.experience_id
        if self.place_id is not None:
            data["PlaceId"] = self.place_id
        if self.tags is not None:
            data["Tags"] = json.dumps(self.tags)
        if self.vector is not None:
            data["Vector"] = json.dumps(self.vector)
        if self.label is not None:
            data["Label"] = self.label
        
        # Access control fields
        if self.owner_ids is not None:
            data["OwnerIds"] = json.dumps(self.owner_ids)
        if self.user_id is not None:
            data["UserId"] = self.user_id
        if self.is_public is not None:
            data["IsPublic"] = str(self.is_public).lower()
        if self.is_internal is not None:
            data["IsInternal"] = str(self.is_internal).lower()
        if self.shared_with_groups is not None:
            # Convert List[MetaDataAccessInt] to JSON string
            groups_dict = [item.model_dump(by_alias=True) for item in self.shared_with_groups]
            data["SharedWithGroups"] = json.dumps(groups_dict)
        if self.shared_with_users is not None:
            # Convert List[MetaDataAccessString] to JSON string
            users_dict = [item.model_dump(by_alias=True) for item in self.shared_with_users]
            data["SharedWithUsers"] = json.dumps(users_dict)
        if self.extra_fields is not None:
            data["ExtraFields"] = json.dumps(self.extra_fields)
        
        return data
