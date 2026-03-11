# Prefab cheat sheet

## Recipe: how to create a simple prefab ?

1. Import your 3d file (.glb, .gltf, .obj or .bundle) to the data folder,
2. Create a prefab in Unity from an empty GameObject into *[Addon Name]/3DResources/* folder,
3. Add a `ResourcesUpdater` component to the empty,
4. Simple object : add a `GenericAbstractAsset` to the empty,
5. Add a `UMI3DModel` to the empty,
6. Set the variant of the `UMI3DModel` with the path of your 3d file, remember to check `isLocalFile` within the variant parameter
7. (Optional) If you want to add a custom 3D preview for the Sketcher, import your 3d file in Unity and add it as a child of this empty object. Check `GenericAbstractAsset.previewInPrefab`,
8. Reference the `UMI3DModel` into `GenericAbstractAsset.models`,
9. Create a mod description with *Right click > Create > Modding > Generic Asset Mod*,
10. Set description addon, id, name, label and prefab. Asset path and icon are optional.

## Recipe: how to create a hierarchical prefab ?

1. Import your 3d file (.glb, .gltf, .obj or .bundle) to the data folder,
2. Create a prefab in Unity from an empty GameObject into *[Addon Name]/3DResources/* folder,
3. Add a `ResourcesUpdater` component to the empty,
4. Hierarchical object : add a `GenericHierarchicalAbstractAsset` to the empty,
5. Add a `UMI3DModel` to the empty and check `UMI3DModel.areSubobjectsTracked`,
6. Set the variant of the `UMI3DModel` with the path of your 3d file, remember to check `isLocalFile` within the variant parameter
7. Import your 3d file in Unity and add it as a child of this empty object. Check `GenericHierarchicalAbstractAsset.previewInPrefab,
8. Reference the `UMI3DModel` into `GenericHierarchicalAbstractAsset.models`,
9. Create a mod description with *Right click > Create > Modding > Generic Asset Mod*,
10. Set description addon, id, name, label and prefab. Asset path and icon are optional.