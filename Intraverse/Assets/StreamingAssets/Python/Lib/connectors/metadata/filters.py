"""ExtraFields filter builder for Metadata API.

This module provides a fluent builder for constructing extraFields filters
used in AddonData and UserData queries.
"""

from typing import Dict, Any, Optional, Union
import json


class ExtraFieldsFilterBuilder:
    """Builder for constructing extraFields filters.
    
    Supports MongoDB-style query operators for filtering on dynamic fields:
    - Simple equality: {"customField1": "value1", "customField2": 123}
    - Date/number comparisons: {"dateField": {"$gt": "2024-01-01T00:00:00Z"}}
    - Range queries: {"price": {"$gte": 10, "$lte": 100}}
    
    Operators: $gt, $gte, $lt, $lte, $ne, $eq
    
    Example:
        # Simple equality
        filter = ExtraFieldsFilterBuilder().equals("status", "active").equals("type", "document").build()
        
        # Date comparison
        filter = ExtraFieldsFilterBuilder().greater_than("created_at", "2024-01-01T00:00:00Z").build()
        
        # Range query
        filter = ExtraFieldsFilterBuilder().greater_or_equal("price", 10).less_or_equal("price", 100).build()
        
        # Complex filter
        filter = ExtraFieldsFilterBuilder()\\
            .equals("status", "active")\\
            .greater_than("created_at", "2024-01-01T00:00:00Z")\\
            .less_or_equal("quantity", 50)\\
            .build()
    """
    
    def __init__(self):
        """Initialize an empty filter builder."""
        self._filters: Dict[str, Any] = {}
    
    def equals(self, field: str, value: Union[str, int, float, bool]) -> "ExtraFieldsFilterBuilder":
        """Add an equality filter.
        
        Args:
            field: Field name to filter on
            value: Value to match (string, number, or boolean)
            
        Returns:
            Self for method chaining
        """
        self._filters[field] = value
        return self
    
    def not_equals(self, field: str, value: Union[str, int, float, bool]) -> "ExtraFieldsFilterBuilder":
        """Add a not-equal filter.
        
        Args:
            field: Field name to filter on
            value: Value to exclude
            
        Returns:
            Self for method chaining
        """
        self._filters[field] = {"$ne": value}
        return self
    
    def greater_than(self, field: str, value: Union[str, int, float]) -> "ExtraFieldsFilterBuilder":
        """Add a greater-than filter.
        
        Args:
            field: Field name to filter on
            value: Minimum value (exclusive)
            
        Returns:
            Self for method chaining
        """
        if field not in self._filters:
            self._filters[field] = {}
        elif not isinstance(self._filters[field], dict):
            # Convert existing value to dict with $eq
            self._filters[field] = {"$eq": self._filters[field]}
        self._filters[field]["$gt"] = value
        return self
    
    def greater_or_equal(self, field: str, value: Union[str, int, float]) -> "ExtraFieldsFilterBuilder":
        """Add a greater-or-equal filter.
        
        Args:
            field: Field name to filter on
            value: Minimum value (inclusive)
            
        Returns:
            Self for method chaining
        """
        if field not in self._filters:
            self._filters[field] = {}
        elif not isinstance(self._filters[field], dict):
            # Convert existing value to dict with $eq
            self._filters[field] = {"$eq": self._filters[field]}
        self._filters[field]["$gte"] = value
        return self
    
    def less_than(self, field: str, value: Union[str, int, float]) -> "ExtraFieldsFilterBuilder":
        """Add a less-than filter.
        
        Args:
            field: Field name to filter on
            value: Maximum value (exclusive)
            
        Returns:
            Self for method chaining
        """
        if field not in self._filters:
            self._filters[field] = {}
        elif not isinstance(self._filters[field], dict):
            # Convert existing value to dict with $eq
            self._filters[field] = {"$eq": self._filters[field]}
        self._filters[field]["$lt"] = value
        return self
    
    def less_or_equal(self, field: str, value: Union[str, int, float]) -> "ExtraFieldsFilterBuilder":
        """Add a less-or-equal filter.
        
        Args:
            field: Field name to filter on
            value: Maximum value (inclusive)
            
        Returns:
            Self for method chaining
        """
        if field not in self._filters:
            self._filters[field] = {}
        elif not isinstance(self._filters[field], dict):
            # Convert existing value to dict with $eq
            self._filters[field] = {"$eq": self._filters[field]}
        self._filters[field]["$lte"] = value
        return self
    
    def range(
        self,
        field: str,
        min_value: Optional[Union[str, int, float]] = None,
        max_value: Optional[Union[str, int, float]] = None,
        min_inclusive: bool = True,
        max_inclusive: bool = True
    ) -> "ExtraFieldsFilterBuilder":
        """Add a range filter for a field.
        
        Args:
            field: Field name to filter on
            min_value: Minimum value (optional)
            max_value: Maximum value (optional)
            min_inclusive: Whether minimum is inclusive (default: True)
            max_inclusive: Whether maximum is inclusive (default: True)
            
        Returns:
            Self for method chaining
            
        Example:
            # Price between 10 and 100 (inclusive)
            builder.range("price", min_value=10, max_value=100)
            
            # Date after 2024-01-01 (inclusive) and before 2024-12-31 (exclusive)
            builder.range("date", min_value="2024-01-01", max_value="2024-12-31", max_inclusive=False)
        """
        if field not in self._filters:
            self._filters[field] = {}
        elif not isinstance(self._filters[field], dict):
            # Convert existing value to dict with $eq
            self._filters[field] = {"$eq": self._filters[field]}
        
        if min_value is not None:
            operator = "$gte" if min_inclusive else "$gt"
            self._filters[field][operator] = min_value
        
        if max_value is not None:
            operator = "$lte" if max_inclusive else "$lt"
            self._filters[field][operator] = max_value
        
        return self
    
    def add_custom(self, field: str, filter_dict: Dict[str, Any]) -> "ExtraFieldsFilterBuilder":
        """Add a custom filter dictionary for a field.
        
        Args:
            field: Field name to filter on
            filter_dict: Dictionary with operators (e.g., {"$gt": 10, "$lte": 100})
            
        Returns:
            Self for method chaining
            
        Example:
            builder.add_custom("price", {"$gte": 10, "$lte": 100})
        """
        if field not in self._filters:
            self._filters[field] = {}
        elif not isinstance(self._filters[field], dict):
            # Convert existing value to dict with $eq
            self._filters[field] = {"$eq": self._filters[field]}
        
        self._filters[field].update(filter_dict)
        return self
    
    def build(self) -> str:
        """Build the filter as a JSON string.
        
        Returns:
            JSON string representation of the filter
            
        Raises:
            ValueError: If filter is empty
        """
        if not self._filters:
            raise ValueError("Filter is empty. Add at least one filter condition.")
        return json.dumps(self._filters)
    
    def build_dict(self) -> Dict[str, Any]:
        """Build the filter as a dictionary.
        
        Returns:
            Dictionary representation of the filter
            
        Raises:
            ValueError: If filter is empty
        """
        if not self._filters:
            raise ValueError("Filter is empty. Add at least one filter condition.")
        return self._filters.copy()
    
    @classmethod
    def from_dict(cls, filter_dict: Dict[str, Any]) -> "ExtraFieldsFilterBuilder":
        """Create a builder from an existing dictionary.
        
        Args:
            filter_dict: Dictionary with filter conditions
            
        Returns:
            ExtraFieldsFilterBuilder instance
            
        Example:
            builder = ExtraFieldsFilterBuilder.from_dict({
                "status": "active",
                "price": {"$gte": 10, "$lte": 100}
            })
        """
        instance = cls()
        instance._filters = filter_dict.copy()
        return instance
    
    @classmethod
    def from_json(cls, json_string: str) -> "ExtraFieldsFilterBuilder":
        """Create a builder from a JSON string.
        
        Args:
            json_string: JSON string with filter conditions
            
        Returns:
            ExtraFieldsFilterBuilder instance
            
        Example:
            builder = ExtraFieldsFilterBuilder.from_json('{"status": "active", "price": {"$gte": 10}}')
        """
        instance = cls()
        instance._filters = json.loads(json_string)
        return instance
