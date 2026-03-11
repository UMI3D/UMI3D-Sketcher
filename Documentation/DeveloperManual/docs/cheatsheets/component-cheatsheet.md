# Component cheat sheet

## Component Lifecycle

The following diagram summarizes the life cycle of a component :

![Component lifecycle](img/component-lifecylce.png)

- `OnEnable`/`OnDisable` are called when the component is enabled/disabled. This can be do either by code or via an `Enable Component` node.
- `OnCollectionShow`/`OnCollectionHide` are called when the object which has teh component is shown/hidden in the Sketcher hierarchy.

## Component Attributes

A list of attributes that can be added to a class that inherits from `AbstractGenericComponent` :

- `ComponentLabel` : defines the component label for the asset explorer and the inspector.
- `AssetPathAttribute` : defines where the component will be located in the asset explorer inside the addon folder.
- `ComponentIconAttribute` : defines an icon for the component in the asset explorer
- `HiddenComponent(bool hideAddToAsset, bool hideInAsset)` : if *hideAddToAsset* is true, the component won't be available in the asset explorer. *hideInAsset* is currently not implement.
- `NonDeletableAttribute` : defines this component cannot be deleted by a user from the inspector.
- `ComponentGizmoAttribute` : defines this component has gizmo defined by a C# class.

## Property Attributes

A list of attributes that can be added to properties of a class that inherits from `AbstractGenericComponent` :

- `PropertyLabelAttribute` : by default variable name if used for the inspector but it can be overridden with this attribute.
- `HidePropertyAttribute` : defines a public field not used as a component property.
- `DisplayPropertyAttribute` : defines a private field used as a component property.
- `ReadOnlyPropertyAttribute` : defines a component property which is not editable.
- `PropertyFilterAttribute` : if a component property type is compatible, defines a filter for this property to suggest a frontend display. For instance you can use this attribute filled with `Intraverse.Common.GenericUIElement.InputFieldFactory.IMAGE_RESOURCE_FILTER` on a `ResourceInformation` property to only display image resources in the inspector dropdown. More information about filters [here](../reference/input-field-factory.md#filters)
- `PropertyOptionsAttribute` : If a component property type is compatible (only string implemented for now), limit possible values to some options. Overrides `PropertyFilterAttribute` because this attribute only generate a filter behind the scene.
- `PropertySectionAttribute` : defines this property is part of a section.
- `PropertyHeaderAttribute` : defines a header before a component property.
- `DisplayOnConditionAttribute` : defines a property only displayed if a another property of type bool is true.

## Methods attributes

A list of attributes that can be added to methods of a class that inherits from `AbstractGenericComponent` :

- `ComponentActionAttribute` : makes the method invocable from the inspector. Note that the method must not take any parameters as input.

## AbstractGenericComponent fields

A list of class fields that can be interesting for your development : 

- `this.logger` : use this logger instead of `UnityEngine.Debug.Log` if you want to log things for the Sketcher console.
- `this.Asset` : is a reference to the 3D object linked to the component. It is set only once `OnSetup` has been called.
