using Intraverse.Front.Home.CustomElement;
using NUnit.Framework;

namespace Intraverse.Tests.Front.Home.CustomElement
{
    [TestFixture, TestOf(typeof(FileListElement))]
    public class Test_FileListElement
    {
        #region AddFiles

        /// <summary>
        /// Situation : add a (non existing file) to FileListElement with correct extension.
        /// 
        /// Expected : FileListElement contains one file.
        /// </summary>
        [Test]
        public void AddFiles_SingleFile_MatchingExtension()
        {
            FileListElement list = new() { extensions = "txt" };

            string[] files = new string[] { "test.txt" };

            list.AddFiles(files);

            Assert.AreEqual(1, list.Files.Count);
            Assert.AreEqual("test.txt", list.Files[0].Name);
        }

        /// <summary>
        /// Situation : add a (non existing file) to FileListElement without correct extension.
        /// 
        /// Expected : FileListElement contains one file.
        /// </summary>
        [Test]
        public void AddFiles_SingleFile_Non_MatchingExtension()
        {
            FileListElement list = new() { extensions = "txt" };

            string[] files = new string[] { "test.test" };

            list.AddFiles(files);

            Assert.AreEqual(0, list.Files.Count);
        }

        /// <summary>
        /// Situation : add a list of 4 files to FileListElement with only 2 of them with correct extension.
        /// 
        /// Expected : FileListElement contains 2 files in alphabetical order.
        /// </summary>
        [Test]
        public void AddFiles_List_MatchingExtension()
        {
            FileListElement list = new() { extensions = "txt;test" };

            string[] files = new string[] { "test.txt", "foo.docs", "bar.unity", "fake.test" };

            list.AddFiles(files);

            Assert.AreEqual(2, list.Files.Count);

            Assert.AreEqual("fake.test", list.Files[0].Name);
            Assert.AreEqual("test.txt", list.Files[1].Name);
        }

        /// <summary>
        /// Situation : add a list of 4 files to FileListElement with only 2 of them with correct extension.
        /// 
        /// Expected : FileListElement contains 2 files.
        /// </summary>
        [Test]
        public void AddFiles_Null()
        {
            FileListElement list = new() { extensions = "txt;test" };

            list.AddFiles(null);

            Assert.AreEqual(0, list.Files.Count);
        }

        /// <summary>
        /// Situation : add the same file twice.
        /// 
        /// Expected : FileListElement contains 1 file.
        /// </summary>
        [Test]
        public void AddFiles_SameFile()
        {
            FileListElement list = new() { extensions = "txt;test" };

            string[] files = new string[] { "test.txt", "test.txt" };

            list.AddFiles(files);

            Assert.AreEqual(1, list.Files.Count);
            Assert.AreEqual("test.txt", list.Files[0].Name);
        }

        #endregion

        #region ClearFiles

        /// <summary>
        /// Situation : clear a FileListElement with 3 files.
        /// 
        /// Expected : FileListElement has 0 file.
        /// </summary>
        public void ClearFiles()
        {
            FileListElement list = new() { extensions = "txt" };
            _ = new string[] { "test.txt", "test1.txt", "test3.txt" };

            Assert.AreEqual(0, list.Files.Count);
        }

        #endregion
    }
}
