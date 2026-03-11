# How to create and modify materials

Materials control the object appearances.

## Create a PBR Material

[PBR Materials](../../reference/glossary.md) can be created via **Create PBR Material node**. The node has the most common properties of PBR materials.

To add this material to an object, you can use the **Set Material** node:

![A PBR material added to the current object](img/create-and-modify-materials_pbr.jpg)

Using the **Set Material** node with a null material will reset the object material to its default appearance.

## Modify a material properties

If you know the property names of the materials on your objects (for example, if you imported Unity Asset Bundles), you can directly modify these property values at runtime using the **Set Material Property** node (only float and color properties are supported).

[Set Material Property](img/create-and-modify-materials_modify_property.jpg)
*In this example, the node will modify the material property _Albedo from pink to blue over the course of a 4-second animation.*
