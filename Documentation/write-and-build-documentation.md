# How to write and build documentation ?

This project provides two documentations :

- The Developer Manual, located at `Documentation/DeveloperManual` and hosted [here](https://sketcherdevelopermanual.z28.web.core.windows.net/).
- The User manual located at `Documentation/UserManual` and hosted [here](https://sketcherusermanual.z28.web.core.windows.net/).

Both run with [mkdocs](https://www.mkdocs.org/).


## Edit the documentation

More information about how to use mkdocs to [write documentation](https://www.mkdocs.org/user-guide/](https://www.mkdocs.org/user-guide/).

Whenever a new feature is added, it is a good idea to add documentation about it.
If this is a feature of the Sketcher, it may be useful to:

- add a how-to guide explaining how to use the feature
- add an entry to the reference/glossary if a new concept is introduced
- add a new page to the reference if the feature is complex

If this is an SDK feature, it may be useful to add:

- an entry in the how-to section
- edit the references
- complete the cheat sheets

## Build the documentation

- Install [Python](https://www.python.org/downloads/) (if not already installed)
- Install MkDocs by running the following command in a terminal:
  ```bash
  pip install mkdocs
  ```
- Run the following command in a terminal, from the manual folder:
  ```bash
  mkdocs build
  ```