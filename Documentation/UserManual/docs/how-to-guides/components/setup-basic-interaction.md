# How to setup a basic interactions

Basic interaction components refer to a type of component that makes an object movable according to basic kinematic pairs (e.g., revolute joint, prismatic joint, screw joint, cylindrical joint, spherical joint, planar joint).

Basic interaction components are located in the *Intraverse assets/Components/Basic Interactions* folder:

| Basic Interaction      | Degrees of freedom                |
| -----------            | -----------                       |
| Button                 | 0 translation, 0 rotation         |
| Grab                   | 3 translations, 3 rotations       |
| Helical                | 1 translation, 1 rotation (linked)|
| Pivot                  | 0 translation, 1 rotation         |
| Pivot Slider           | 1 translation, 1 rotation         |
| Plane contact          | 2 translations, 1 rotation        |
| Slider                 | 1 translation, 0 rotation         |
| Spherical joint        | 0 translation, 3 rotations        |

## Setup

All the basic interactions share common settings:

- **Name**: A unique name to identify the basic interaction.
- **Interaction zone**: Defined by two settings, distance and position.
  - **Distance**: The minimum distance required to interact with the object. Warning: For desktop users, if the distance is set to less than 2 meters, the value will be overridden to 2 meters for these users.
  - **Position**: An offset used to define the point from which the distance to the user is computed.

Then, there are different settings depending on the number of degrees of freedom of the component.

For instance, for the **Pivot** component, which allows one possible rotation, you can define settings for this degree of freedom:

- Rotation axis: The axis around which the object rotates.
- Offset: An offset from the object's center for this axis.
- Angular range: The range of angles within which the rotation is allowed.

![Component pivot example](img/component-pivot.jpg)

This example shows a pivot around the (1, 0, 0) axis (relative to the object's local coordinate system), which can rotate from 0 to 90 degrees. The axis has no offset from the object's center.

## Operations

Basic interaction components can define **operations**. **Operations** refer to movements that can be detected when the user interacts with the component. These movements are defined based on the number of degrees of freedom.
For instance, you can add a **Pivot** component to a 3D door model to enable users to open and close it. You can create two operations to detect these opening and closing movements.

To create a new operation:

- Click on the "+" button next to the Operations label.
- Then, click on the gear button next to New operation to configure it.

![Opening operation](img/component-pivot__opening.jpg)

- **Name**: A unique name to identify the operation.
- **Operation label**: Since it can be challenging for users connected from a desktop browser to manipulate an object, a point-and-click interaction is added for each operation. This label will be displayed when these users hover over the object.
- **Initial range**: Defines that an opening movement can only be detected if the user starts interacting with the pivot within the range [85°; 90°].
- **Destination**: Specifies that an opening movement can only be detected if the user starts manipulating the pivot within the initial range and moves it to the range [0°; 85°].
- **Detection time (VR)**: If set to a value greater than zero, the operation will only be detected if the user remains in the destination range for at least the specified detection time (applies only to users in virtual reality).

You can define the closing operation the same way :

![Closing operation](img/component-pivot__closing.jpg)

The closing operations refers to a movement which starts in range [0°; 85°] and ends in range [85°; 90°].

## Listen to operations

Actions can be performed when a user completes an operation; indeed, each operation generates a global event that [can be listened to in a graph](../graph-editor/create-and-listen-to-event.md).
