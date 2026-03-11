using DigitalTwinMaker;
using Dreamtime.Modding;
using Intraverse.Back.SaveUpdater;
using Intraverse.Common;
using Intraverse.Front.Home.CustomElement;
using Newtonsoft.Json;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.UIElements;

namespace Intraverse.Tests.Back.SaveUpdater
{
    [TestFixture, TestOf(typeof(SaveUpdaterController))]
    public class Test_SaveUpdaterController
    {
        private SaveUpdaterController controller;

        private List<string> fakeAddons = new();
        private List<string> fakeSaves = new();

        private class OldTwinData
        {
            public string VERSION = "";
        }

        #region Setup

        private string TempFolder
        {
            get
            {
                string temFolder = Path.Combine(Path.GetTempPath(), "Intraverse/");

                if (!Directory.Exists(temFolder))
                    Directory.CreateDirectory(temFolder);

                return temFolder;
            }
        }

        [SetUp]
        public void SetUp()
        {
            VisualElement root = new();

            FileListElement addonsList = new() { name = SaveUpdaterController.ADDONS_LIST_NAME };
            root.Add(addonsList);
            FileListElement savesList = new() { name = SaveUpdaterController.SAVES_LIST_NAME };
            root.Add(savesList);
            Toggle toggle = new() { name = SaveUpdaterController.UPDATE_VERSION_TOGGLE_NAME };
            root.Add(toggle);
            Toggle createBackup = new() { name = SaveUpdaterController.CREATE_BACKUP_TOGGLE_NAME };
            root.Add(createBackup);
            Button updateSave = new() { name = SaveUpdaterController.UPDATE_SAVE_BUTTON_NAME };
            root.Add(updateSave);
            Label label = new() { name = SaveUpdaterController.LOG_LABEL_NAME };
            root.Add(label);
            ProgressBar progress = new() { name = SaveUpdaterController.PROGRESS_BAR_NAME };
            root.Add(progress);

            this.controller = new SaveUpdaterController(root);

            if (Directory.Exists(this.TempFolder))
            {
                foreach (string f in Directory.GetFiles(this.TempFolder))
                {
                    File.Delete(f);
                }
            }

            this.fakeAddons.Clear();
            this.fakeSaves.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (string item in this.fakeAddons)
            {
                File.Delete(item);
            }

            foreach (string item in this.fakeSaves)
            {
                File.Delete(item);
            }

            this.fakeAddons.Clear();
            this.fakeSaves.Clear();

            this.controller = null;
        }

        private (string path, string id) CreateFakeAddon(string name, string id, string version)
        {
            string tempFilePath = Path.Combine(this.TempFolder, name + AddonAndModConst.AddonZipExtension);

            using (var fileStream = new FileStream(tempFilePath, FileMode.CreateNew))
            {
                using (var archive = new ZipArchive(fileStream, ZipArchiveMode.Create))
                {
                    ZipArchiveEntry zipArchiveEntry =
                        archive.CreateEntry(id + AddonAndModConst.AddonExtension, CompressionLevel.Fastest);

                    Addon addon = new() { addonId = id, addonName = name, addonVersion = version };
                    string addonData = JsonConvert.SerializeObject(addon, Formatting.Indented);
                    byte[] bytes = Encoding.ASCII.GetBytes(addonData);

                    using (Stream zipStream = zipArchiveEntry.Open())
                    {
                        zipStream.Write(bytes, 0, bytes.Length);
                    }
                }
            }

            this.fakeAddons.Add(tempFilePath);

            return (tempFilePath, id);
        }

        private string CreateFakeSave(string name, List<(string, string)> addonPaths, string loaderVersion, bool oldSaveSystem = false)
        {
            string tempFilePath = Path.Combine(this.TempFolder, name + ".dtm");

            string twinFile = Path.GetTempFileName();

            if (!oldSaveSystem)
            {
                TwinData.SceneData data = new() { Version = loaderVersion, SketcherVersion = "x.x.x" };
                File.WriteAllText(twinFile, JsonConvert.SerializeObject(data, Formatting.Indented, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    TypeNameHandling = TypeNameHandling.All
                }));
            }
            else
            {
                OldTwinData data = new() { VERSION = loaderVersion };
                File.WriteAllText(twinFile, JsonConvert.SerializeObject(data));
            }

            using (var fileStream = new FileStream(tempFilePath, FileMode.CreateNew))
            {
                using (var archive = new ZipArchive(fileStream, ZipArchiveMode.Create))
                {
                    foreach ((string path, string id) in addonPaths)
                    {
                        archive.CreateEntryFromFile(path, "mod\\" + id + AddonAndModConst.AddonZipExtension);
                    }

                    if (oldSaveSystem)
                        archive.CreateEntryFromFile(twinFile, "twins\\" + MemoryField.OLD_TWIN_NAME);
                    else
                        archive.CreateEntryFromFile(twinFile, "twins\\" + MemoryField.TWIN_NAME);
                }
            }

            File.Delete(twinFile);

            this.fakeSaves.Add(tempFilePath);

            return tempFilePath;
        }

        private Addon GetAddonFromSave(ZipArchive saveArchive, string addonId)
        {
            string modName = "mod\\" + addonId + AddonAndModConst.AddonZipExtension;
            ZipArchiveEntry entry = saveArchive.GetEntry(modName);
            entry ??= saveArchive.GetEntry(modName.Replace("\\", "/"));
            Assert.NotNull(entry, "Mod not found " + modName);

            using Stream stream = entry.Open();
            using ZipArchive addon = new(stream);

            ZipArchiveEntry dataEntry = addon.GetEntry(addonId + AddonAndModConst.AddonExtension);
            Assert.NotNull(dataEntry);

            using var addonDataStream = new StreamReader(dataEntry.Open());
            string data = addonDataStream.ReadToEnd();

            return JsonConvert.DeserializeObject<Addon>(data);
        }

        private (string loaderVersion, string sketcherVersion) GetSaveVersion(ZipArchive saveArchive)
        {
            string entryPath = "twins\\" + MemoryField.TWIN_NAME;
            ZipArchiveEntry entry = saveArchive.GetEntry(entryPath);
            entry ??= saveArchive.GetEntry(entryPath.Replace("\\", "/"));

            if (entry == null)
            {
                string oldEntryPath = "twins\\" + MemoryField.OLD_TWIN_NAME;

                entry = saveArchive.GetEntry(oldEntryPath);
                entry ??= saveArchive.GetEntry(oldEntryPath.Replace("\\", "/"));

                using StreamReader stream = new(entry.Open());
                string data = stream.ReadToEnd();

                return (JsonConvert.DeserializeObject<OldTwinData>(data).VERSION, string.Empty);
            }
            else
            {
                using StreamReader stream = new(entry.Open());
                string data = stream.ReadToEnd();
                TwinData.SceneData sceneData = JsonConvert.DeserializeObject<TwinData.SceneData>(data);
                return (sceneData.Version, sceneData.SketcherVersion);
            }
        }

        #endregion

        #region

        /// <summary>
        /// GIVEN : a save with an addon Test version 1.0.
        /// 
        /// WHEN : UpdateSavesAsync() 
        /// 
        /// THEN : a save with an addon Test version 1.1.
        /// </summary>
        [Test]
        public async Task UpdateSaveAsync_SingleAddon()
        {
            List<(string path, string id)> addons = new();
            addons.Add(CreateFakeAddon("Test_1_0", "com.inetum.test", "1.0"));
            string save = CreateFakeSave("TestSave", addons, "0.5.0");

            (string newAddonPath, string _) = CreateFakeAddon("Test_1_1", "com.inetum.test", "1.1");

            await this.controller.UpdateSavesAsync(
                new List<FileInfo>() { new(newAddonPath) },
                new List<FileInfo>() { new(save) });

            using ZipArchive saveArchive = ZipFile.Open(save, ZipArchiveMode.Read);
            Assert.AreEqual(2, saveArchive.Entries.Count);

            Addon addonData = GetAddonFromSave(saveArchive, "com.inetum.test");

            Assert.NotNull(addonData);
            Assert.AreEqual("Test_1_1", addonData.addonName);
            Assert.AreEqual("com.inetum.test", addonData.addonId);
            Assert.AreEqual("1.1", addonData.addonVersion);
        }

        /// <summary>
        /// GIVEN : a save with addons : Test(1.0), Fake(1.0), Foo(2.0).
        /// 
        /// WHEN : Updates with Test(2.0), Foo(3.0) and Bar(4.0).
        /// 
        /// THEN : a save with addons : Test(2.0), Fake(1.0), Foo(3.0).
        /// </summary>
        [Test]
        public async Task UpdateSaveAsync_SeveralAddons()
        {
            // Setup
            List<(string path, string id)> addons = new();
            addons.Add(CreateFakeAddon("Test_1_0", "com.inetum.test", "1.0"));
            addons.Add(CreateFakeAddon("Fake_1_0", "com.inetum.fake", "1.0"));
            addons.Add(CreateFakeAddon("Foo_2_0", "com.inetum.foo", "2.0"));

            string save = CreateFakeSave("TestSave", addons, "0.5.0");

            (string newTestAddon, string _) = CreateFakeAddon("Test_2_0", "com.inetum.test", "2.0");
            (string newFooAddon, string _) = CreateFakeAddon("Foo_3_0", "com.inetum.foo", "3.0");
            (string newBarAddon, string _) = CreateFakeAddon("Bar_4_0", "com.inetum.bar", "4.0");

            // Action
            await this.controller.UpdateSavesAsync(
                new List<FileInfo>() {
                    new(newTestAddon),
                    new(newFooAddon),
                    new(newBarAddon)
                },
                new List<FileInfo>() { new(save) });

            // Assert
            using ZipArchive saveArchive = ZipFile.Open(save, ZipArchiveMode.Read);
            Assert.AreEqual(4, saveArchive.Entries.Count);

            Addon testAddonData = GetAddonFromSave(saveArchive, "com.inetum.test");
            Assert.NotNull(testAddonData);
            Assert.AreEqual("Test_2_0", testAddonData.addonName);
            Assert.AreEqual("com.inetum.test", testAddonData.addonId);
            Assert.AreEqual("2.0", testAddonData.addonVersion);

            Addon fakeAddonData = GetAddonFromSave(saveArchive, "com.inetum.fake");
            Assert.NotNull(fakeAddonData);
            Assert.AreEqual("Fake_1_0", fakeAddonData.addonName);
            Assert.AreEqual("com.inetum.fake", fakeAddonData.addonId);
            Assert.AreEqual("1.0", fakeAddonData.addonVersion);

            Addon fooAddonData = GetAddonFromSave(saveArchive, "com.inetum.foo");
            Assert.NotNull(fooAddonData);
            Assert.AreEqual("Foo_3_0", fooAddonData.addonName);
            Assert.AreEqual("com.inetum.foo", fooAddonData.addonId);
            Assert.AreEqual("3.0", fooAddonData.addonVersion);
        }

        /// <summary>
        /// GIVEN : a save with addons : Test(1.0), Fake(1.0)
        /// and a save with addons Fake(1.0), Foo(1.0)
        /// 
        /// WHEN : Updates with Fake(2.0), Foo(2.0).
        /// 
        /// THEN : a save with addons : Test(1.0), Fake(2.0) 
        /// and a save with addons Fake(2.0), Foo(2.0)
        /// </summary>
        [Test]
        public async Task Update_SaveAsync_SeveralSaves_SeveralAddons()
        {
            // Setup
            (string, string) addonTest_1_0 = CreateFakeAddon("Test_1_0", "com.inetum.test", "1.0");
            (string, string) addonFake1_0 = CreateFakeAddon("Fake_1_0", "com.inetum.fake", "1.0");
            (string, string) addonFake2_0 = CreateFakeAddon("Fake_2_0", "com.inetum.fake", "2.0");
            (string, string) addonFoo1_0 = CreateFakeAddon("Foo_1_0", "com.inetum.foo", "1.0");
            (string, string) addonFoo2_0 = CreateFakeAddon("Foo_2_0", "com.inetum.foo", "2.0");

            string save1 = CreateFakeSave("Save1", new() { addonTest_1_0, addonFake1_0 }, "0.5.0");
            string save2 = CreateFakeSave("Save2", new() { addonFake1_0, addonFoo1_0 }, "0.5.0");

            // Action
            await this.controller.UpdateSavesAsync(
                new List<FileInfo>() {
                    new(addonFake2_0.Item1),
                    new(addonFoo2_0.Item1) },
                new List<FileInfo>()
                {
                    new(save1),
                    new(save2),
                });

            //Assert
            using ZipArchive save1Archive = ZipFile.Open(save1, ZipArchiveMode.Read);
            Assert.AreEqual(3, save1Archive.Entries.Count);

            Addon testAddonData = GetAddonFromSave(save1Archive, "com.inetum.test");
            Assert.NotNull(testAddonData);
            Assert.AreEqual("Test_1_0", testAddonData.addonName);
            Assert.AreEqual("com.inetum.test", testAddonData.addonId);
            Assert.AreEqual("1.0", testAddonData.addonVersion);

            Addon fakeAddonData = GetAddonFromSave(save1Archive, "com.inetum.fake");
            Assert.NotNull(fakeAddonData);
            Assert.AreEqual("Fake_2_0", fakeAddonData.addonName);
            Assert.AreEqual("com.inetum.fake", fakeAddonData.addonId);
            Assert.AreEqual("2.0", fakeAddonData.addonVersion);

            using ZipArchive save2Archive = ZipFile.Open(save2, ZipArchiveMode.Read);
            Assert.AreEqual(3, save2Archive.Entries.Count);

            Addon fooAddonData = GetAddonFromSave(save2Archive, "com.inetum.foo");
            Assert.NotNull(fooAddonData);
            Assert.AreEqual("Foo_2_0", fooAddonData.addonName);
            Assert.AreEqual("com.inetum.foo", fooAddonData.addonId);
            Assert.AreEqual("2.0", fooAddonData.addonVersion);

            Addon fakeAddonData2 = GetAddonFromSave(save2Archive, "com.inetum.fake");
            Assert.NotNull(fakeAddonData2);
            Assert.AreEqual("Fake_2_0", fakeAddonData2.addonName);
            Assert.AreEqual("com.inetum.fake", fakeAddonData2.addonId);
            Assert.AreEqual("2.0", fakeAddonData2.addonVersion);
        }

        /// <summary>
        /// GIVEN : a save created before 2.10 with a loader version 0.4.0
        /// 
        /// WHEN : UpdateSavesVersionAsync()
        /// 
        /// THEN : a save created before 2.10 with a loader version 0.5.0
        /// </summary>
        [Test]
        public async Task UpdateSaveAsync_Version_OldSystem()
        {
            string save = CreateFakeSave("OldSave", new(), "0.4.0", true);

            await this.controller.UpdateSavesVersionAsync(new List<string> { save });

            using ZipArchive saveArchive = ZipFile.Open(save, ZipArchiveMode.Read);
            Assert.AreEqual(1, saveArchive.Entries.Count);

            (string loaderVersion, string _) = GetSaveVersion(saveArchive);
            Assert.AreEqual(new ConfigManagerZip().currentInOutVersion, loaderVersion);
        }

        /// <summary>
        /// GIVEN : a save created with 2.10+ with a loader version 0.4.1
        /// 
        /// WHEN : UpdateSavesVersionAsync()
        /// 
        /// THEN : a save created with 2.10+ with a loader version 0.5.0
        /// </summary>
        [Test]
        public async Task UpdateSaveAsync_Version()
        {
            string save = CreateFakeSave("New save", new(), "0.4.0");

            await this.controller.UpdateSavesVersionAsync(new List<string> { save });

            using ZipArchive saveArchive = ZipFile.Open(save, ZipArchiveMode.Read);
            Assert.AreEqual(1, saveArchive.Entries.Count);

            (string loaderVersion, string sketcherVersion) = GetSaveVersion(saveArchive);
            Assert.AreEqual(new ConfigManagerZip().currentInOutVersion, loaderVersion);
            Assert.AreEqual(SketcherVersion.VERSION, sketcherVersion);
        }

        #endregion
    }
}
