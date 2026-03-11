# How to import addons ?

Addons are external content (e.g., assets, components, nodes) that can be loaded into the Sketcher to extend its features.
Addon file format is *.dtmod*.

## Import

Click on the import button (1), browse a local addon file (2) and click on import (3). Make sur your addon is compatible with you Sketcher version.

![Import addon](img/import_addons.jpg)

A new container is available in your Asset Explorer named like your addon: double click on it to explore its content.

## Addon limitation

Warning : due to technical limitations, once an add-on has been loaded into the software, it cannot be completely unloaded. Therefore, if you load add-on **addonA_1.0.0** and then a new version **addonA_2.0.0** of this same add-on, the new version will be ignored. You must first save your project, close the software, restart it, use the [add-on update panel](update-addons.md), and then open your save file. 

*Closing your project is not enough; you must restart the application.*

However, there is no problem if you load two different add-ons one after the other.
