# How to import 3D models ?

The Sketcher supports various 3D formats: GLB/GLTF, OBJ, and FBX (models will be converted to gltf) and [Unity Asset Bundle](https://docs.unity3d.com/2022.3/Documentation/Manual/AssetBundlesIntro.html) (both prefabs and scenes are supported).

## Import

To import 3D models, simply drag and drop them onto the Sketcher or use the import button.

![Import button](img/import-3d-models_import-button.jpg)

A popup opens :

![Import popup](img/import-3d-models_import-popup.jpg)

There are several options:

- **Bundle type:** Defines whether the model targets all browsers (default) or only Android browsers (android). GLTF, FBX, and OBJ models can be loaded on all platforms.
- **Import as:** Determines if the model's children will be visible in the Sketcher hierarchy. Example:

A model "house.glb" with this structure :

```bash
- House
    - Window1
    - Window2
    - Room1
```

When imported as a simple object in the Sketcher hierarchy:

```bash
- House
```

When imported as a hierarchical object in the Sketcher hierarchy :

```bash
- House
    - Window1
    - Window2
    - Room1
```

## Asset bundles

Unity Asset Bundles are built for a specific platform. That’s why, if you import a model built for Windows, you must also provide an Android version if you are targeting Meta Quest users, for instance.
To merge all these platform variants into a single Sketcher asset, create a folder containing two subfolders following this convention:

```bash
- default
    - [name-of-your-model].bundle // the windows variant
- android
    - [name-of-your-model].bundle // the android variant
```

Drag and drop this folder and tag your bundles with the correct platform:

![Import popup for bundles](img/import-3d-models_import-bundle-popup.jpg)

Click on "Import", only a single has been imported, the Sketcher will automatically use the default variant for Windows users and the other for Android users !