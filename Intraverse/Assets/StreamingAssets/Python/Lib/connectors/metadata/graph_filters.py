"""
Graph Filter Builder for Metadata API

Provides classes to build graph filters in a type-safe and intuitive way
for the SearchAddonData endpoint.
"""

from typing import List, Optional, Union, Dict, Any
import json
from enum import Enum


class Operator(Enum):
    """MongoDB comparison operators"""
    EQ = "$eq"
    NE = "$ne"
    GT = "$gt"
    GTE = "$gte"
    LT = "$lt"
    LTE = "$lte"
    IN = "$in"
    NIN = "$nin"
    EXISTS = "$exists"
    REGEX = "$regex"
    ELEMMATCH = "$elemMatch"
    ALL = "$all"
    SIZE = "$size"
    AND = "$and"
    OR = "$or"
    NOT = "$not"
    NOR = "$nor"


class Field:
    """Represents a field with an operator and value(s)"""
    
    def __init__(self, name: str, parent=None):
        self.name = name
        self._operators: Dict[str, Any] = {}
        self._parent = parent  # Reference to parent NodeFilter or EdgeFilter
    
    def equals(self, value: Any) -> 'Field':
        """Add $eq operator"""
        self._operators[Operator.EQ.value] = value
        return self
    
    def not_equals(self, value: Any) -> 'Field':
        """Add $ne operator"""
        self._operators[Operator.NE.value] = value
        return self
    
    def greater_than(self, value: Union[int, float, str]) -> 'Field':
        """Add $gt operator"""
        self._operators[Operator.GT.value] = value
        return self
    
    def greater_than_or_equal(self, value: Union[int, float, str]) -> 'Field':
        """Add $gte operator"""
        self._operators[Operator.GTE.value] = value
        return self
    
    def less_than(self, value: Union[int, float, str]) -> 'Field':
        """Add $lt operator"""
        self._operators[Operator.LT.value] = value
        return self
    
    def less_than_or_equal(self, value: Union[int, float, str]) -> 'Field':
        """Add $lte operator"""
        self._operators[Operator.LTE.value] = value
        return self
    
    def in_list(self, values: List[Any]) -> 'Field':
        """Add $in operator"""
        self._operators[Operator.IN.value] = values
        return self
    
    def not_in_list(self, values: List[Any]) -> 'Field':
        """Add $nin operator"""
        self._operators[Operator.NIN.value] = values
        return self
    
    def exists(self, value: bool = True) -> 'Field':
        """Add $exists operator"""
        self._operators[Operator.EXISTS.value] = value
        return self
    
    def regex(self, pattern: str, options: Optional[str] = None) -> 'Field':
        """Add $regex operator"""
        if options:
            self._operators[Operator.REGEX.value] = {"$regex": pattern, "$options": options}
        else:
            self._operators[Operator.REGEX.value] = pattern
        return self
    
    def all(self, values: List[Any]) -> 'Field':
        """Add $all operator (for arrays)"""
        self._operators[Operator.ALL.value] = values
        return self
    
    def size(self, value: int) -> 'Field':
        """Add $size operator (for arrays)"""
        self._operators[Operator.SIZE.value] = value
        return self
    
    def field(self, name: str) -> Union['Field', 'NodeFilter', 'EdgeFilter']:
        """Get or create a field filter on the parent filter.
        
        This allows method chaining like:
        node_filter.field("Tags").in_list(["tag"]).field("Label").equals("value")
        
        Returns:
            The parent NodeFilter or EdgeFilter for method chaining
        """
        if self._parent:
            return self._parent.field(name)
        raise AttributeError("Field has no parent filter. Use NodeFilter.field() or EdgeFilter.field() instead.")
    
    def to_dict(self) -> Dict[str, Any]:
        """Convert field to dictionary"""
        if len(self._operators) == 0:
            return {}
        
        if len(self._operators) == 1:
            # Single operator, return directly
            op_name, op_value = next(iter(self._operators.items()))
            return {op_name: op_value}
        
        # Multiple operators, return as dict
        return self._operators


class VectorSearch:
    """Represents a vector search configuration"""
    
    def __init__(self, vector: List[float], threshold: Optional[float] = None, k: Optional[int] = None):
        """
        Initialize vector search
        
        Args:
            vector: The vector array for similarity search
            threshold: Minimum similarity score (optional)
            k: Maximum number of results (optional, default: 100 for constraints, 10 for main)
        """
        self.vector = vector
        self.threshold = threshold
        self.k = k
    
    def to_dict(self) -> Dict[str, Any]:
        """Convert to dictionary"""
        result = {"vector": self.vector}
        if self.threshold is not None:
            result["threshold"] = self.threshold
        if self.k is not None:
            result["k"] = self.k
        return result


class NodeFilter:
    """Represents a filter on node fields"""
    
    def __init__(self):
        self._fields: Dict[str, Any] = {}
        self._logical_ops: Dict[str, List[Any]] = {}
    
    def field(self, name: str) -> Field:
        """Get or create a field filter"""
        if name not in self._fields:
            self._fields[name] = Field(name, parent=self)
        return self._fields[name]
    
    def add_field(self, field: Field) -> 'NodeFilter':
        """Add a field filter"""
        self._fields[field.name] = field
        return self
    
    def and_filter(self, *filters: Union['NodeFilter', Field, Dict[str, Any]]) -> 'NodeFilter':
        """Add $and logical operator"""
        if "$and" not in self._logical_ops:
            self._logical_ops["$and"] = []
        for f in filters:
            if isinstance(f, Field):
                self._logical_ops["$and"].append({f.name: f.to_dict()})
            elif isinstance(f, dict):
                self._logical_ops["$and"].append(f)
            else:
                self._logical_ops["$and"].append(f.to_dict())
        return self
    
    def or_filter(self, *filters: Union['NodeFilter', Field, Dict[str, Any]]) -> 'NodeFilter':
        """Add $or logical operator"""
        if "$or" not in self._logical_ops:
            self._logical_ops["$or"] = []
        for f in filters:
            if isinstance(f, Field):
                self._logical_ops["$or"].append({f.name: f.to_dict()})
            elif isinstance(f, dict):
                self._logical_ops["$or"].append(f)
            else:
                self._logical_ops["$or"].append(f.to_dict())
        return self
    
    def to_dict(self) -> Dict[str, Any]:
        """Convert to dictionary"""
        result = {}
        
        # Add field filters
        for field_name, field in self._fields.items():
            field_dict = field.to_dict()
            if field_dict:
                result[field_name] = field_dict
        
        # Add logical operators
        result.update(self._logical_ops)
        
        return result


class EdgeFilter:
    """Represents a filter on edge fields"""
    
    def __init__(self):
        self._fields: Dict[str, Any] = {}
        self._logical_ops: Dict[str, List[Any]] = {}
    
    def field(self, name: str) -> Field:
        """Get or create a field filter"""
        if name not in self._fields:
            self._fields[name] = Field(name, parent=self)
        return self._fields[name]
    
    def add_field(self, field: Field) -> 'EdgeFilter':
        """Add a field filter"""
        self._fields[field.name] = field
        return self
    
    def and_filter(self, *filters: Union['EdgeFilter', Field]) -> 'EdgeFilter':
        """Add $and logical operator"""
        if "$and" not in self._logical_ops:
            self._logical_ops["$and"] = []
        for f in filters:
            if isinstance(f, Field):
                self._logical_ops["$and"].append({f.name: f.to_dict()})
            else:
                self._logical_ops["$and"].append(f.to_dict())
        return self
    
    def or_filter(self, *filters: Union['EdgeFilter', Field]) -> 'EdgeFilter':
        """Add $or logical operator"""
        if "$or" not in self._logical_ops:
            self._logical_ops["$or"] = []
        for f in filters:
            if isinstance(f, Field):
                self._logical_ops["$or"].append({f.name: f.to_dict()})
            else:
                self._logical_ops["$or"].append(f.to_dict())
        return self
    
    def to_dict(self) -> Dict[str, Any]:
        """Convert to dictionary"""
        result = {}
        
        # Add field filters
        for field_name, field in self._fields.items():
            field_dict = field.to_dict()
            if field_dict:
                result[field_name] = field_dict
        
        # Add logical operators
        result.update(self._logical_ops)
        
        return result


class GraphConstraint:
    """Represents a graph constraint (successor/predecessor)"""
    
    def __init__(self, direction: str = "forward", exist: Union[str, int] = "one"):
        """
        Initialize graph constraint
        
        Args:
            direction: "forward", "backward", or "both"
            exist: "one", "all", or a number (e.g., 4 for exactly 4 matches)
        """
        self.direction = direction
        self.exist = exist
        self.edge_filter: Optional[EdgeFilter] = None
        self.node_filter: Optional[NodeFilter] = None
        self.vector_search: Optional[VectorSearch] = None
    
    def with_edge(self, edge_filter: EdgeFilter) -> 'GraphConstraint':
        """Set edge filter"""
        self.edge_filter = edge_filter
        return self
    
    def with_node(self, node_filter: NodeFilter) -> 'GraphConstraint':
        """Set node filter"""
        self.node_filter = node_filter
        return self
    
    def with_vector_search(self, vector_search: VectorSearch) -> 'GraphConstraint':
        """Set vector search (applied to linked nodes) - adds vectorSearch to the node filter"""
        self.vector_search = vector_search
        return self
    
    def to_dict(self) -> Dict[str, Any]:
        """Convert to dictionary"""
        result = {
            "direction": self.direction,
            "exist": self.exist
        }
        
        if self.edge_filter:
            result["edge"] = self.edge_filter.to_dict()
        
        node_dict = {}
        if self.node_filter:
            node_dict.update(self.node_filter.to_dict())
        if self.vector_search:
            # Vector search can be at node level or constraint level
            # If node_filter exists, add it to node, otherwise add at constraint level
            if self.node_filter:
                node_dict["vectorSearch"] = self.vector_search.to_dict()
            else:
                result["vectorSearch"] = self.vector_search.to_dict()
        
        if node_dict:
            result["node"] = node_dict
        
        return result
    
    @staticmethod
    def from_dict(data: Dict[str, Any]) -> 'GraphConstraint':
        """Create GraphConstraint from dictionary"""
        constraint = GraphConstraint(
            direction=data.get("direction", "forward"),
            exist=data.get("exist", "one")
        )
        
        if "edge" in data:
            edge_filter = EdgeFilter()
            for key, value in data["edge"].items():
                if key.startswith("$"):
                    continue
                field = Field(key)
                if isinstance(value, dict):
                    field._operators = value
                else:
                    field._operators = {"$eq": value}
                edge_filter.add_field(field)
            constraint.edge_filter = edge_filter
        
        if "node" in data:
            node_filter = NodeFilter()
            node_data = data["node"]
            for key, value in node_data.items():
                if key == "vectorSearch":
                    vs_data = value
                    constraint.vector_search = VectorSearch(
                        vector=vs_data["vector"],
                        threshold=vs_data.get("threshold"),
                        k=vs_data.get("k")
                    )
                elif key.startswith("$"):
                    continue
                else:
                    field = Field(key)
                    if isinstance(value, dict):
                        field._operators = value
                    else:
                        field._operators = {"$eq": value}
                    node_filter.add_field(field)
            constraint.node_filter = node_filter
        
        return constraint


class GraphFilter:
    """Main graph filter builder"""
    
    def __init__(self):
        self.node_filter: Optional[NodeFilter] = None
        self.edge_filter: Optional[EdgeFilter] = None
        self.successors: List[Union[GraphConstraint, Dict[str, Any]]] = []
        self.predecessors: List[Union[GraphConstraint, Dict[str, Any]]] = []
        self.vector_search: Optional[VectorSearch] = None
        self._logical_ops: Dict[str, List[Any]] = {}
    
    def node(self, node_filter: NodeFilter) -> 'GraphFilter':
        """Set node filter"""
        self.node_filter = node_filter
        return self
    
    def edge(self, edge_filter: EdgeFilter) -> 'GraphFilter':
        """Set edge filter (applied to all edges)"""
        self.edge_filter = edge_filter
        return self
    
    def add_successor(self, constraint: GraphConstraint) -> 'GraphFilter':
        """Add a successor constraint"""
        self.successors.append(constraint)
        return self
    
    def add_predecessor(self, constraint: GraphConstraint) -> 'GraphFilter':
        """Add a predecessor constraint"""
        self.predecessors.append(constraint)
        return self
    
    def vector_search_main(self, vector_search: VectorSearch) -> 'GraphFilter':
        """Set vector search on main node"""
        self.vector_search = vector_search
        return self
    
    def and_constraints(self, *constraints: Union[GraphConstraint, Dict[str, Any]]) -> 'GraphFilter':
        """Add $and logical operator for constraints"""
        if "$and" not in self._logical_ops:
            self._logical_ops["$and"] = []
        for c in constraints:
            if isinstance(c, GraphConstraint):
                self._logical_ops["$and"].append(c.to_dict())
            else:
                self._logical_ops["$and"].append(c)
        return self
    
    def or_constraints(self, *constraints: Union[GraphConstraint, Dict[str, Any]]) -> 'GraphFilter':
        """Add $or logical operator for constraints"""
        if "$or" not in self._logical_ops:
            self._logical_ops["$or"] = []
        for c in constraints:
            if isinstance(c, GraphConstraint):
                self._logical_ops["$or"].append(c.to_dict())
            else:
                self._logical_ops["$or"].append(c)
        return self
    
    def to_dict(self) -> Dict[str, Any]:
        """Convert to dictionary"""
        result = {}
        
        if self.node_filter:
            result["node"] = self.node_filter.to_dict()
        
        if self.edge_filter:
            result["edge"] = self.edge_filter.to_dict()
        
        if self.successors:
            if len(self.successors) == 1 and not self._logical_ops:
                result["successors"] = self.successors[0].to_dict() if isinstance(self.successors[0], GraphConstraint) else self.successors[0]
            else:
                successors_list = []
                for s in self.successors:
                    if isinstance(s, GraphConstraint):
                        successors_list.append(s.to_dict())
                    else:
                        successors_list.append(s)
                
                if self._logical_ops:
                    # Combine with logical operators
                    if "$and" in self._logical_ops:
                        result["successors"] = {"$and": successors_list + self._logical_ops["$and"]}
                    elif "$or" in self._logical_ops:
                        result["successors"] = {"$or": successors_list + self._logical_ops["$or"]}
                    else:
                        result["successors"] = successors_list
                else:
                    result["successors"] = successors_list
        
        if self.predecessors:
            if len(self.predecessors) == 1 and not self._logical_ops:
                result["predecessors"] = self.predecessors[0].to_dict() if isinstance(self.predecessors[0], GraphConstraint) else self.predecessors[0]
            else:
                predecessors_list = []
                for p in self.predecessors:
                    if isinstance(p, GraphConstraint):
                        predecessors_list.append(p.to_dict())
                    else:
                        predecessors_list.append(p)
                
                if self._logical_ops:
                    if "$and" in self._logical_ops:
                        result["predecessors"] = {"$and": predecessors_list + self._logical_ops["$and"]}
                    elif "$or" in self._logical_ops:
                        result["predecessors"] = {"$or": predecessors_list + self._logical_ops["$or"]}
                    else:
                        result["predecessors"] = predecessors_list
                else:
                    result["predecessors"] = predecessors_list
        
        if self.vector_search:
            result["vectorSearch"] = self.vector_search.to_dict()
        
        return result
    
    def to_json(self, indent: Optional[int] = None) -> str:
        """Convert to JSON string"""
        return json.dumps(self.to_dict(), indent=indent)
    
    @staticmethod
    def from_dict(data: Dict[str, Any]) -> 'GraphFilter':
        """Create GraphFilter from dictionary"""
        filter_obj = GraphFilter()
        
        if "node" in data:
            filter_obj.node_filter = NodeFilter()
            # Parse node filter (simplified - would need full parsing)
            for key, value in data["node"].items():
                if key.startswith("$"):
                    # Logical operator
                    continue
                else:
                    field = Field(key)
                    if isinstance(value, dict):
                        field._operators = value
                    else:
                        field._operators = {"$eq": value}
                    filter_obj.node_filter.add_field(field)
        
        if "edge" in data:
            filter_obj.edge_filter = EdgeFilter()
            # Parse edge filter (simplified)
            for key, value in data["edge"].items():
                if key.startswith("$"):
                    continue
                else:
                    field = Field(key)
                    if isinstance(value, dict):
                        field._operators = value
                    else:
                        field._operators = {"$eq": value}
                    filter_obj.edge_filter.add_field(field)
        
        if "successors" in data:
            successors_data = data["successors"]
            if isinstance(successors_data, list):
                for s in successors_data:
                    constraint = GraphConstraint.from_dict(s)
                    filter_obj.add_successor(constraint)
            elif isinstance(successors_data, dict):
                if "$and" in successors_data or "$or" in successors_data:
                    # Handle logical operators
                    pass
                else:
                    constraint = GraphConstraint.from_dict(successors_data)
                    filter_obj.add_successor(constraint)
        
        if "predecessors" in data:
            predecessors_data = data["predecessors"]
            if isinstance(predecessors_data, list):
                for p in predecessors_data:
                    constraint = GraphConstraint.from_dict(p)
                    filter_obj.add_predecessor(constraint)
            elif isinstance(predecessors_data, dict):
                if "$and" in predecessors_data or "$or" in predecessors_data:
                    pass
                else:
                    constraint = GraphConstraint.from_dict(predecessors_data)
                    filter_obj.add_predecessor(constraint)
        
        if "vectorSearch" in data:
            vs_data = data["vectorSearch"]
            filter_obj.vector_search = VectorSearch(
                vector=vs_data["vector"],
                threshold=vs_data.get("threshold"),
                k=vs_data.get("k")
            )
        
        return filter_obj
    
    @staticmethod
    def from_json(json_str: str) -> 'GraphFilter':
        """Create GraphFilter from JSON string"""
        data = json.loads(json_str)
        return GraphFilter.from_dict(data)
