# Installation

Intraverse SDK is base on [Unity 2022.3.13f1](https://unity.com/releases/editor/archive).
## Create an addon project

Creating an addon project is easy. Unzip the *Addon Project Template.zip* archive provided with the Sketcher installation files.
Rename the folder *Addon Project Template* as you wish and open it from the Unity Hub (first project opening can be quite long as Unity needs to generate config files).

## Setup the project

Once the project, is open. Open the setup window via *Intraverse Addon > Project Configurator*.
Complete the window with your project information, then click on *Init !* to generate your project structure.

![Project Configurator Window](project-setup-window.png)

## Project structure

After using the project setup window, your project folder has this structure :

- *Dependencies* : a folder which contains Intraverse SDK Dlls. If you want to update your project to a newer version of Intraverse, get its dlls (they are provided with the Sketcher release) and replace your project dlls with them,
- *Scenes* : a folder which contains a default to create your prefab if needed, you can delete it
- *Settings* Intraverse uses the [Universal Render Pipeline](https://unity.com/fr/srp/universal-render-pipeline), this folder contains URP settings,
- *[Your Addon Name]* : you will mainly work inside this folder,
    - *3D Resources* : a folder to store all your 3D Resources,
    - *Bundles* : a folder to store all your icons, sprites, UI prefabs, etc,
    - *Mods* : a folder which will contains all descriptions of objects you added in your addon,
    - *Scripts* : a folder where to place all the C# scripts you will create for your addon,
    - a scriptable object named like your addon : it describes your addon (it defines its name, its id, its version) and allow you to build your addon.
