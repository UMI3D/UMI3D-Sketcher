using DigitalTwinMaker.Connector;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using umi3d.edk;
using UnityEngine;
using UnityEngine.TestTools;

namespace Intraverse.Tests.Back.Connector
{
    [TestFixture, TestOf(typeof(LocalLibrary))]
    public class Test_LocalLibrary
    {
        private const string IMPORTED_FOLDER_NAME = "imported";

        private const string IMPORT_FOLDER_NAME = "Imported Asset/";

        private const string PRIVATE_FOLDER_NAME = "private";

        private const string FORMAT_NAME = "default";

        private LocalLibrary localLibrary;

        private GameObject go;

        private HashSet<string> createdFiles = new();

        private string GetImportedFilePath(string originalFile)
        {
            return Path.Combine(GetImportedDirectory(), Path.GetFileName(originalFile));
        }

        private string GetImportedDirectory()
        {
            return Path.Combine(Application.dataPath,
                UMI3DServer.dataPath,
                PRIVATE_FOLDER_NAME,
                FORMAT_NAME,
                IMPORTED_FOLDER_NAME,
                IMPORT_FOLDER_NAME);
        }

        [SetUp]
        public void Setup()
        {
            this.go = new GameObject("Test_LocalLibrary");
            this.localLibrary = this.go.AddComponent<LocalLibrary>();
        }

        /// <summary>
        /// Basic tests, more should be added
        /// </summary>
        #region Tests 

        [TearDown]
        public void TearDown()
        {
            this.localLibrary = null;
            GameObject.DestroyImmediate(this.go);

            foreach (string file in this.createdFiles)
            {
                if (File.Exists(file))
                    File.Delete(file);
            }

            this.createdFiles.Clear();

            if (Directory.Exists(GetImportedDirectory()))
            {
                foreach (string file in Directory.GetFiles(GetImportedDirectory()))
                {
                    File.Delete(file);
                }
            }
        }

        /// <summary>
        /// GIVEN : import a single file
        /// 
        /// THEN : the file is correctly imported and onSuccess is raised.
        /// </summary>
        /// <returns></returns>
        [UnityTest]
        public IEnumerator ImportFiles_SingleFile()
        {
            Debug.Log(LogAssert.ignoreFailingMessages);

            // Setup
            bool success = false;
            bool error = false;

            System.Action onSuccess = () => success = true;
            System.Action onFailure = () => error = true;

            string tmpFile = Path.GetTempFileName();
            this.createdFiles.Add(tmpFile);

            // Action
            yield return this.localLibrary.ImportFiles(new List<ImportFileInfo>() {
                new()
                {
                    path = tmpFile,
                    formatFolder = FORMAT_NAME,
                    isPublic = false,
                    type = ResourceInformation.RESOURCETYPE.Resource,
                    fileDestination = IMPORT_FOLDER_NAME
                }
            }, onSuccess, onFailure);

            // Assert
            Assert.IsTrue(success);
            Assert.IsFalse(error);

            string expectedFile = GetImportedFilePath(tmpFile);
            Assert.AreEqual(1, this.localLibrary.resources.Count);
            int nbOfFiles = Directory.GetFiles(GetImportedDirectory()).Length;
            Assert.AreEqual(1, nbOfFiles, "Directory " + GetImportedDirectory() + " has " + nbOfFiles + "files");
            Assert.IsTrue(File.Exists(expectedFile), "File " + expectedFile + " was not created");
        }

        /// <summary>
        /// GIVEN : import a null list of files
        /// 
        /// THEN : nothing should be imported and onFailure must be raised.
        /// </summary>
        /// <returns></returns>
        [UnityTest]
        public IEnumerator ImportFiles_NullFiles()
        {
            // Setup 
            bool success = false;
            bool error = false;

            System.Action onSuccess = () => success = true;
            System.Action onFailure = () => error = true;

            // Action
            LogAssert.ignoreFailingMessages = true;
            yield return this.localLibrary.ImportFiles(null, onSuccess, onFailure);

            // Assert
            Assert.IsFalse(success);
            Assert.IsTrue(error);

            Assert.AreEqual(0, this.localLibrary.resources.Count);

            if (Directory.Exists(GetImportedDirectory()))
            {
                int nbOfFiles = Directory.GetFiles(GetImportedDirectory()).Length;
                Assert.AreEqual(0, nbOfFiles, "Directory " + GetImportedDirectory() + " has " + nbOfFiles + "files");
            }
        }

        /// <summary>
        /// GIVEN : import a file which doesn't exist.
        /// 
        /// THEN : nothing should be imported and onFailure must be raised.
        /// </summary>
        /// <returns></returns>
        [UnityTest]
        public IEnumerator ImportFiles_NonExistingFile()
        {
            // Setup
            bool success = false;
            bool error = false;

            System.Action onSuccess = () => success = true;
            System.Action onFailure = () => error = true;

            // Action
            LogAssert.ignoreFailingMessages = true;
            yield return this.localLibrary.ImportFiles(new List<ImportFileInfo>() {
                new()
                {
                    path = "Foo/Bar.txt",
                    formatFolder = FORMAT_NAME,
                    isPublic = false,
                    type = ResourceInformation.RESOURCETYPE.Resource,
                    fileDestination = IMPORT_FOLDER_NAME
                }
            }, onSuccess, onFailure);

            yield return null;
            yield return null;

            // Assert
            Assert.IsFalse(success);
            Assert.IsTrue(error);
            Assert.AreEqual(0, this.localLibrary.resources.Count);

            if (Directory.Exists(GetImportedDirectory()))
            {
                int nbOfFiles = Directory.GetFiles(GetImportedDirectory()).Length;
                Assert.AreEqual(0, nbOfFiles, "Directory " + GetImportedDirectory() + " has " + nbOfFiles + " files");
            }
        }

        #endregion
    }
}
