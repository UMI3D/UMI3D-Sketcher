# InputField Factory

This class is responsible for providing a [`VisualElement`](https://docs.unity3d.com/ScriptReference/UIElements.VisualElement.html) to display an input to modify a certain type.

## Supported types

To be supported a type must be serializable. [All types](serialization.md) serializable by default in Intraverse are supported.

## Filters

Filters are parameters used to suggest a UI display, for example, displaying only certain options in a dropdown menu.

The following types support filters:

- `string` : to limit values to certain strings, use `InputFieldFactory.GetOptionsFilter(params string[] options)`,
- `AbstractComponent` : to only list a certain type of component, use `InputFieldFactory.GetFilterForType(typeof(CompentType))`,
- `System.Type` : to only list a certain types, use `InputFieldFactory.GetFilterForType(Type type)`,
- `ResourceInformation` : to list files with a specific extension you can use already created filters :
  - `InputFieldFactory.IMAGE_RESOURCE_FILTER` : .jpg;.jpeg;.png;.tif;.gif;.exr,
  - `InputFieldFactory.OBJECT_RESOURCE_FILTER` : .bundle;.glb;.gltf;.obj,
  - `InputFieldFactory.SOUND_RESOURCE_FILTER` : .mp3;.ogg;.wav;.flac;.aif;.aiff;.mod;.it;.xm,
  - `InputFieldFactory.VIDEO_RESOURCE_FILTER` : .asf;.avi;.dv;.m4v;.mov;.mp4;.mpg;.mpeg;.ogv;.vp8;.webm;.wmv,
  - `InputFieldFactory.POSE_RESOURCE_FILTER` : ".umi3dpose",
  - or create your own extension filter with : `InputFieldFactory.EXTENSION_FILTER` + your extensions separated with a `;`,
- `IntraverseEvent` : to only list modifiable event, use `InputFieldFactory.ONLY_MODIFIABLE_EVENT`.
- `Graph` : to only list graph which can be added as a subgraph to the current graph, use `InputFieldFactory.ONLY_ALLOWED_SUBGRAPHS`.
