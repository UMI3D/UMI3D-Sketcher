# How to build

## Configure Inno Setup

 [Inno Setup](https://jrsoftware.org/isinfo.php) is a software tool used to package your application into a single executable file. It must be configured using an `.iss` file.

A template for the configuration file is provide [here](inno-setup-template.iss).

Three variables must be set to use this file :

- `#define MyAppId "INTRAVERSE_APP_ID"`→ Change INTRAVERSE_APP_ID with the Intraverse Sketcher App Id, it can be found [here](https://portal.azure.com/#@gfi.fr/asset/Microsoft_Azure_KeyVault/Secret/https://keyvaultvirtualworlds.vault.azure.net/secrets/IntraverseAppID/1fb51a4ab6e04fdc9e2fd38ac4880742) if you have acces to this Key Vault.
- `#define SetupIconFilePath "Intraverse_icon_path.ico"` → Replace `Intraverse_icon_path.ico` with the local path to the software's icon file. The icon file can be found [here](Intraverse-logo.ico).
- `#define BuildFolderPath "YOUR BUILD PATH"` → Replace `YOUR BUILD PATH` with the directory of your build folder.
- `#define OutputFolderPath "WHERE EXE SHOULD BE GENERATED"` → Replace `WHERE EXE SHOULD BE GENERATED` with the folder where the executable file should be generated.

## Configure the build

1. Open the Unity project.

2. Open the "Intraverse/Build" window.

   ![Popup](build-popup.png)

3. Set a build folder: Select the folder chosen as your build directory in the `.iss` file.

4. Set the `.iss` file you created as the installer file.

5. Set a license file: The project license file to use is located in the repository at `Intraverse/license.txt`.

6. Set a build version

7. Fill in the changelog.

8. Check all build options.

9. Click on run !

## Build 

Clicking the **Run** button will start the Unity building  process. If it succeeds, several actions will be performed automatically (provided you checked all build options):

- A folder with the build version will be created: `your_build_folder_path/../Intraverse[build_version]`.
- this folder contains several files :
  - A **DLL** folder: Contains the Intraverse Sketcher SDK.
  - An **Addon Project Template.zip** file: Contains an empty Intraverse Addon project for Unity.
  - An **Addon Developer Manual** folder: Contains the Intraverse Addon documentation. To generate this, Python and the [MkDocs](https://pypi.org/project/mkdocs/) package must be installed.
  - A **graph-editor-node-manual.html** file: Contains a description of every Graph Editor node.

Once the build and these automatic tasks are complete, the build folder should open.

## Generate executable

To complete the process, you must generate an executable using [Inno Setup](https://jrsoftware.org/isinfo.php). Open the `.iss` file and click on this butto

![package](package-innosetup.png)
