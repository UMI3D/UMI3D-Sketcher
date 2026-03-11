# How to setup a gate ?

A gate is a link to another environment. It enables you to connect different environments you made to create a complete world.
Gates can defined a destination (where users spawn when they arrive), an interaction (to teleport themselves to a new environment) or both.

## Setup

To create a gate, just add a *Project/Intraverse assets/Components/World/Gate* component to a scene object (if the gate wil be an interaction, this object must be a 3d object otherwise an empty object is fine).

![Gate component settings](img/gate-component.jpg)

Settings:

- **Name** : this name will be displayed in the Intraverse Portal, in the world tab to create your link between environments.
- **Label** : if users can interact with the gate, this is the tooltip they will see.
- **Spawn Point** : defines where the user spawns when they arrive and in which direction. If **radius** is greater than zero, users will spawn randomly inside the circle defined.
- **Interaction** : if true and the component is on a 3 object, users will be able to interact with the gate.
- **Interaction distance:** available if interaction is set to true, defines the minimum distance to interact with the gate.
- the last settings **None, Cylinder or Box** enables you to define a trigger zone : if users enter this zone, they will automatically interact with the gate (so they will be teleported to the linked environment).