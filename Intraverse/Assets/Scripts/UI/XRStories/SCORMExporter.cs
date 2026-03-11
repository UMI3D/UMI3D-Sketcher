using DigitalTwinMaker.UI;
using dtm.process.view;
using System;
using System.IO;
using System.IO.Compression;
using System.Xml;
using UnityEngine;

namespace dtm.xrstories
{
    /// <summary>
    /// Export XRStory saves to a SCORM package.
    /// </summary>
    public static class SCORMExporter
    {
        public static readonly string tmpSavePath = Application.dataPath + "/../tmp-xrstories-scorm-package.zip";

        public static readonly string viewerPath = Application.dataPath + "/../StandardAssets/XRStoriesViewer";

        private static readonly string loadingScreenMessage = "Export to SCORM Package";

        /// <summary>
        /// Generates a SCORM Package and opens a pop up to ask users where the package should be saved.
        /// </summary>
        public static void ExportToSCORMPackage(string packageId, string organizationId, string trainingName, string courseName, string courseHeader)
        {
            SFB.StandaloneFileBrowser.SaveFilePanelAsync("Export to SCORM Package", "", "", "zip", (string path) =>
            {
                if (!string.IsNullOrEmpty(path))
                {
                    UIManager.Instance.SetLoadingScreen("Export to SCORM Package", true);

                    GenerateSCORMPackage(path, packageId, organizationId, trainingName, courseName, courseHeader);
                }
            });
        }

        /// <summary>
        /// Generates a SCORM Package and saves it at <paramref name="path"/>.
        /// </summary>
        /// <param name="path"></param>
        private static void GenerateSCORMPackage(string path, string packageId, string organizationId, string trainingName, string courseName, string courseHeader)
        {
            SketchAPI.GetCurrentDTMSaveFile(loadingScreenMessage, (byte[] save) =>
            {
                try
                {
                    ProcessEditorWindow.Instance.ClearSaveCopy();

                    //1. Copy the save within the viewer

                    File.WriteAllBytes(tmpSavePath, save);
                    ZipFile.ExtractToDirectory(tmpSavePath, viewerPath + "/data");
                    File.Delete(tmpSavePath);

                    //2. Create a temporary folder for SCORM Package
                    string tmpFolderPath = Application.dataPath + "/../tmp-xrstories-scorm-folder";
                    if (Directory.Exists(tmpFolderPath))
                    {
                        ClearFolder(tmpFolderPath);
                    }
                    else
                    {
                        Directory.CreateDirectory(tmpFolderPath);
                    }
                    Directory.CreateDirectory(tmpFolderPath + "/course");

                    //3. Copy the viewer in the folder.
                    CopyDirectory(viewerPath, tmpFolderPath + "/course", true);

                    //4. Add a SCORM Manifest and edit it.
                    File.Copy(viewerPath + "/imsmanifest-template.xml", tmpFolderPath + "/imsmanifest.xml", true);
                    EditManifest(tmpFolderPath + "/imsmanifest.xml", packageId, organizationId, trainingName, courseName, courseHeader);

                    //5.Move some data
                    Directory.Move(tmpFolderPath + "/course/fonts/", tmpFolderPath + "/fonts");
                    Directory.Move(tmpFolderPath + "/course/Scene/", tmpFolderPath + "/Scene");
                    Directory.Move(tmpFolderPath + "/course/Textures/", tmpFolderPath + "/Textures");

                    //6. Create ZIP
                    if (File.Exists(path))
                        File.Delete(path);

                    ZipFile.CreateFromDirectory(tmpFolderPath, path);

                    //7. TODO Delete temporary folder.
                    Directory.Delete(tmpFolderPath, true);
                }
                catch (Exception e)
                {
                    SketchAPI.Log("Error while generating SCORM package : " + e.Message, DigitalTwinMaker.LOG_SEVERITY.High);
                }
                UIManager.Instance.SetLoadingScreen(loadingScreenMessage, false);
            }, (errorMessage) =>
            {
                SketchAPI.Log("Error while generating SCORM package : " + errorMessage, DigitalTwinMaker.LOG_SEVERITY.High);
                UIManager.Instance.SetLoadingScreen(loadingScreenMessage, false);
            });
        }

        private static void EditManifest(string manifestPath, string packageId, string organizationId, string trainningName, string courseName, string courseHeader)
        {
            var manifest = new XmlDocument();
            manifest.Load(manifestPath);

            manifest.DocumentElement.Attributes["identifier"].Value = packageId;

            XmlNode organisations = manifest.DocumentElement["organizations"];
            XmlAttribute organisationsAttr = organisations.Attributes["default"];
            organisationsAttr.Value = organizationId;

            XmlNode organisation = organisations["organization"];
            XmlAttribute organisationId = organisation.Attributes["identifier"];
            organisationId.Value = organizationId;

            XmlNode trainningTitle = organisation["title"];
            trainningTitle.InnerText = trainningName;

            XmlNode courseTitle = organisation["item"]["title"];
            courseTitle.InnerText = courseName;

            XmlNode subTitle = organisation["item"]["item"]["title"];
            subTitle.InnerText = courseHeader;

            manifest.Save(manifestPath);
        }

        /// <summary>
        /// Removes a folder and all its content.
        /// </summary>
        /// <param name="folderPath"></param>
        private static void ClearFolder(string folderPath)
        {
            var di = new DirectoryInfo(folderPath);

            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                dir.Delete(true);
            }
        }

        /// <summary>
        /// Copies a whole directory.
        /// </summary>
        /// <param name="sourceDir"></param>
        /// <param name="destinationDir"></param>
        /// <param name="recursive"></param>
        private static void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
        {
            // Get information about the source directory
            var dir = new DirectoryInfo(sourceDir);

            // Check if the source directory exists
            if (!dir.Exists)
                throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");

            // Cache directories before we start copying
            DirectoryInfo[] dirs = dir.GetDirectories();

            // Create the destination directory
            Directory.CreateDirectory(destinationDir);

            // Get the files in the source directory and copy to the destination directory
            foreach (FileInfo file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                file.CopyTo(targetFilePath);
            }

            // If recursive and copying subdirectories, recursively call this method
            if (recursive)
            {
                foreach (DirectoryInfo subDir in dirs)
                {
                    string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                    CopyDirectory(subDir.FullName, newDestinationDir, true);
                }
            }
        }
    }
}