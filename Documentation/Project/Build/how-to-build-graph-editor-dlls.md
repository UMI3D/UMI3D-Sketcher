# How to Build the Graph Editor DLL

This guide explains how to build the DLL for the Graph Editor.

> **Note:** The GraphEditor Visual Studio project uses **.NET 9** as its target framework And Dlls are build in **.NET 8**.

## Steps

1. **Open the GraphEditor Solution in Visual Studio**
   - Navigate to the `GraphEditor` folder in your solution.
   - Open the `GraphEditor.sln` solution file.

2. **Run the Execute Project**
   - Locate the `Execute` project within the `GraphEditor` solution.
   - Set `Execute` as the startup project.
   - Run the project (press `F5` or click `Start`).  

     ![Graph Editor Build Process](graph-editor-build-process.png)
	
3. **What Happens Next**
   - A command prompt window will open automatically.
   - The program will copy the necessary `.cs` files from the Sketcher project.
   - The DLL will be built using these files.

4. **Access the Output**
   - Once the build is complete, the output folder containing the DLL will open in File Explorer.
   - You can now use the generated DLL as needed.

## Notes

- If you encounter errors, check the output in the command prompt for details.
- The generated DLL and any copied files are ignored by Git and should not be visible in the repository. This is managed by the `.gitignore` file.
