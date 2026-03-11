# Object properties

Scene objects have different properties that can be modified within the inspector.
To modify these properties, select an object.

![Object properties](img/object-properties.jpg)

## Properties

- **Label**: Name of the object. For children of a hierarchical object, the name must be unique among the children.
- **Model Path**: Not used.
- **Connector**: Describes where the resource comes from.
- **Always Visible**: If true, the object will always be visible even if the isolate feature is used.
- **VR Only**: The object will only be visible to users connected via a VR headset.
- **Traversable**: If true, users will be able to navigate through this object; otherwise, it will act as an obstacle.
- **Part of Nav Mesh**: If true, designates the object as a walkable area for users.
- **Blocking Interaction Behind**: If true, users will not be able to interact with objects located behind this object.
- **Display Indicator**: Not implemented. If true, users will see feedback on top of this object if it is interactable.
- **Indicator Delta**: Not implemented. If Display Indicator is true, defines an offset (relative to the object) for displaying the indicator.

## Transform

- Position: local position
- Rotation: local rotation
- Scale : local scale

## Components

All object components added to the object are displayed after the properties and the transform.
