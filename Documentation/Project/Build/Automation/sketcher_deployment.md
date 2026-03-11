# Sketcher Deployment Porposal

This document describes the deployment process for Sketcher across different environments: development (alpha), preproduction (beta), and production (release).

## Deployment Steps

1. **Deployment to Development (alpha)**
   - Sketcher is first deployed to the development environment.
   - This step allows validation of changes in a controlled environment.

2. **Deployment to Preproduction (beta)**
   - If validation in alpha is successful, Sketcher is deployed to the preproduction environment.
   - This step allows testing of features in an environment close to production.

3. **Deployment to Production (release)**
   - After validation in beta, Sketcher is deployed to the production environment.
   - This step makes new features available to end users.

## Triggering Deployment Actions

- Deployment can be triggered by after a Pull Request (PR) Merge on a branch named `version/[version_number]/[alpha|beta|release]`.
- The PR content should include:
  - A changelog detailing the changes made.

## Retrieving Build Parameters

- **Version number:**
  The version number can be either
  - Automatically generated starting from version 2.11.
  - Extracted from the PR commit message.
- **Release type:**
 The release type will be appended to end of the version number (e.g., `2.15-alpha`) and will be extracted from the branch name (e.g., `version/2.15/alpha`).
- **Changelog:**
  - Manually written based on the PR commit content.
  - A text file is created before the build (to be verified according to the workflow).
