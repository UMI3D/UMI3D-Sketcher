# Setting up an Azure DevOps automated build environment for Unity

![Unity Build Environment Diagram](assets/images/UnityBuildArchitectureDiagram.png)

## Prerequisites

- Azure DevOps organization and project
- Unity project
- Access to a Linux or Windows VM for the Unity Licensing Server (Linux recommended)
- Access to a Windows VM for the unity build machine
- Admin access to install software on the Licensing server and build machine

---

## 1. Setting up a Unity Licensing Server

Unity builds require a valid license. For automated builds, a Unity Licensing Server is highly recommended.

**Steps:**

1. Review [Unity Licensing Server documentation](https://docs.unity.com/licensing/en-us/manual/ServerSetup).
2. Deploy the server on a secure VM.
3. Configure firewall rules to allow access only from trusted build agents.
4. Store the license file securely and back it up.
5. Test the server by activating a Unity Editor instance from a remote machine.

**Tips:**

- Use environment variables to store license server address in build scripts.
- Monitor license usage to avoid build failures.

---

## 2. Setting up a self-hosted Azure DevOps agent

Self-hosted agents are required for Unity builds due to custom dependencies and licensing.

### 2.1 Adding a new agent pool for Unity Builds

1. Go to Azure DevOps > Project Settings > Agent Pools.
2. Click "Add Pool" and name it (e.g., `Unity Build Pool`).
3. Assign permissions to relevant teams.

### 2.2 Installing and configuring the self-hosted agent

1. Download the agent package from Azure DevOps (Windows or Linux).
2. Extract the package on your build machine.
3. Run the configuration script:
   - On Windows: `config.cmd`
   - On Linux: `./config.sh`
4. Register the agent to the new pool (`Unity Build Pool`).
5. Set the agent to run as a service for reliability.
6. Install required software:
   - Unity Editor (matching your project version)
   - Git
   - .NET SDK (if needed)
   - Any custom build tools (e.g., `Inno Setup`)

**Best Practices:**

- Use a dedicated VM for build agents.
- Regularly update the agent and Unity Editor.
- Monitor agent health in Azure DevOps.

---

## 3. Setting up a CI/CD pipeline

Automate Unity builds and deployments using Azure Pipelines.

**Steps:**

1. In Azure DevOps, go to Pipelines > New Pipeline.
2. Select your repository (e.g., GitHub, Azure Repos).
3. Choose "YAML" for pipeline configuration.
4. Example pipeline YAML:

    ```yaml
    trigger:
   - azure-pipelines

   pool: 'Unity Build Pool'

   variables:
     - name: InnoScriptTemplatePath
       value: $(Build.Repository.LocalPath)\Documentation\Project\Build\inno-setup-template.iss
     - name: InnoScriptPath
       value: $(Build.Repository.LocalPath)\Documentation\Project\Build\inno-setup.iss
     - name: SetupIconFilePath
       value: $(Build.Repository.LocalPath)\Documentation\Project\Build\Intraverse-logo.ico
     - name: BuildFolderPath
       value: $(Build.BinariesDirectory)\$(Build.BuildId)
     - name: OutputFolderPath
       value: $(Build.ArtifactStagingDirectory)\$(Build.BuildId)
     - name: LicenseFilePath
       value: $(Build.Repository.LocalPath)\Intraverse\license.txt

   steps:
   - checkout: none

   - task: PowerShell@2
     condition: false
     env:
       GIT_CREDENTIALS: $(GitCredentials)
       GIT_PASSWORD: $(GitPassword)
     inputs:
       targetType: inline
       script: |
         git clone https://gfi-innovation-paris:$env:GIT_PASSWORD@dev.azure.com/gfi-innovation-paris/Intraverse/_git/Intraverse%20Sketcher $(Build.Repository.LocalPath)
         cd $(Build.Repository.LocalPath)
         git checkout $(BranchToBuild)


   - task: UnityBuildTask@3
     inputs:
       versionSelectionMode: 'specify'
       version: '2022.3.13f1'
       buildTarget: 'Win64'
       buildScriptType: default
       unityProjectPath: $(Build.Repository.LocalPath)/Intraverse
       outputPath: '$(Build.BinariesDirectory)/$(Build.BuildId)'
       outputFileName: 'Intraverse'

   - task: PowerShell@2
     inputs:
       targetType: inline
       script: |
         Get-Content -Path $(InnoScriptTemplatePath) | ForEach-Object {$_ -replace 'INTRAVERSE_APP_ID', '$(AppId)'} | ForEach-Object {$_ -replace 'Intraverse_icon_path.ico', '$(SetupIconFilePath)'} | ForEach-Object {$_ -replace 'YOUR BUILD PATH', '$(BuildFolderPath)'} | ForEach-Object {$_ -replace 'WHERE EXE SHOULD BE GENERATED', '$(OutputFolderPath)'} | ForEach-Object {$_ -replace 'YOUR LICENSE FILE PATH', '$(LicenseFilePath)'} | Set-Content -Path $(InnoScriptPath)
         iscc $(InnoScriptPath)

    ```

5. Adjust the pipeline for your Unity version and build method.
6. Add steps for testing, packaging, and deployment as needed.

**Note:**  
A PR validation build named [Intraverse Sketcher Testing](https://dev.azure.com/gfi-innovation-paris/Intraverse/_build?definitionId=178&_a=summary) has been added:

- **Purpose:** Runs automated tests for the Intraverse Sketcher project.
- **Triggers:** Runs on pull requests to `main`, `build/dev`, `build/preprod`, and `build/prod` branches.
- **Main Steps:**
  - Uses Unity Build Pool.
  - Executes Unity edit mode tests.
  - Publishes NUnit test results for reporting.

**Tips:**

- Store secrets (license server address, API keys) in Azure DevOps secure variables.
- Use pipeline caching to speed up builds.
- Review build logs for troubleshooting.

---

## Troubleshooting & Maintenance

- Check agent logs for errors.
- Ensure Unity Editor paths are correct.
- Update agent and Unity Editor regularly.
- Monitor license server health.

---

## References

- [Unity Licensing Server Setup](https://docs.unity.com/licensing/en-us/manual/ServerSetup)
- [Azure DevOps Self-hosted Agents](https://learn.microsoft.com/en-us/azure/devops/pipelines/agents/v2-windows?view=azure-devops)
- [Unity Build Automation](https://docs.unity.com/build-automation/en-us/manual/Introduction)
