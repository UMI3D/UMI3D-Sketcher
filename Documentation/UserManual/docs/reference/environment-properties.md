# Environment properties

The environment has several properties. To view them, click on the **Scene** label at the top of the hierarchy. All environment/scene components will be displayed in the Inspector.

![Scene settings](img/scene-settings.jpg)

## Ambient settings

This component controls the ambient light (i.e., the general illumination of the environment).

Its lighting source can be:

- **Gradient**: Three colors (Sky color, Horizon color, and Ground color) will be used to generate the ambient light.
- **Skybox**: Ambient lighting will be generated from the skybox color set in the [Skybox component](#skybox).

## Skybox

A Skybox is a specific type of texture that can be displayed on a sphere to simulate a sky. Skyboxes are much more performance-efficient compared to a full 3D environment.

- **Type**: The Sketcher supports two formats/types of skyboxes: equirectangular or cubemap textures.
- **Texture**: The resource texture (.png or .jpg only; .hdr and .hdri are not supported).
- **Rotation**: Allows you to rotate the skybox along the Y-axis.

Nodes to modify these settings : Set Skybox, Set Skybox Rotation

## Audio Settings

If the [audio chat is enabled](../how-to-guides/environment/enable-audio-chat.md) you can custom it.

- **Spatialized**: If true, the audio chat will be spatialized. This means the closer you are to another user, the louder their voice will be.
- **Fading distances**: (Available if spatialized is checked) Set up fading distances: the sound will start fading out after the start distance and will be completely muted after the end distance.
- **Debug**:
  - **Object**: Set an object to display the fading distances from this debug object. The object will simulate a user's position.
  - **Play mode**: If checked, a gizmo displaying all fading distances will be shown for every connected user.

![Spatialized gizmo](img/scene-settings_spatialized-gizmo.jpg)
*The green circle shows the start fading distance (from the debug object set) and the red circle the end fading distance*

## Navigation settings

This component allows customization of how users navigate in the environment. By default, users have a first-person controller (immersive mode), but this can be changed.

- **Enable Omniscient View**: If true, non-VR connected users' navigation will switch from a first-person controller to a free camera controller (similar to the camera viewport of the Sketcher). This option is required to use navigation nodes.
- **Is Default Navigation Mode?**: If true, non-VR connected users will, by default, use a free camera controller.
- **Omniscient Bounding Box Parameter**: Defines the bounding box that constrains the free camera's movement.

Nodes to modify users' navigation : Get User Navigation, Set User Navigation Immersive, Set User Navigation Omniscient, Set User Orthographic Camera, Set User Perspective Camera.
