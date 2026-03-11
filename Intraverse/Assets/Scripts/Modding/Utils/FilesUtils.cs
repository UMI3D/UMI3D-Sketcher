using DigitalTwinMaker;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEngine;

namespace Dreamtime.Modding
{
    public static class FilesUtils
    {
        /// <summary>
        /// Returns a relative path string from a full path based on a base path
        /// provided.
        /// </summary>
        /// <param name="fullPath">The path to convert. Can be either a file or a directory</param>
        /// <param name="basePath">The base path on which relative processing is based. Should be a directory.</param>
        /// <returns>
        /// String of the relative path.
        /// 
        /// Examples of returned values:
        ///  test.txt, ..\test.txt, ..\..\..\test.txt, ., .., subdir\test.txt
        /// </returns>
        public static string GetRelativePath(string fullPath, string basePath)
        {
            // Require trailing backslash for path
            if (!basePath.EndsWith("\\"))
                basePath += "\\";

            var baseUri = new Uri(basePath);
            var fullUri = new Uri(fullPath);

            Uri relativeUri = baseUri.MakeRelativeUri(fullUri);

            // Uri's use forward slashes so convert back to backward slashes
            return relativeUri.ToString().Replace("/", "\\");
        }

        public static void ClearDir(string path)
        {
            if (Directory.Exists(path))
            {
                var di = new DirectoryInfo(path);

                foreach (FileInfo file in di.GetFiles())
                    File.Delete(file.FullName);

                foreach (DirectoryInfo directory in di.GetDirectories())
                    ClearDir(directory.FullName);

                Directory.Delete(path);
            }
        }

        public static void WriteDirInZipArchive(ZipArchive zip, string fullpath, string dest, List<string> ExtensionExcluded)
        {
            if (Directory.Exists(fullpath))
            {
                var di = new DirectoryInfo(fullpath);
                if (dest != "")
                {
                    dest += "/";
                    zip.CreateEntry(dest);
                }

                foreach (FileInfo file in di.EnumerateFiles())
                {
                    if (!ExtensionExcluded.Any(s => s == file.Extension))
                    {
                        string path = dest + file.Name;
                        zip.CreateEntryFromFile(file.FullName, path);
                    }
                }

                foreach (DirectoryInfo dir in di.EnumerateDirectories())
                {
                    string path = dest + dir.Name;
                    WriteDirInZipArchive(zip, dir.FullName, path + "/", ExtensionExcluded);
                }
            }
        }

        public static void WriteDirInZipArchive(ZipArchive zip, string fullpath, string dest)
        {
            WriteDirInZipArchive(zip, fullpath, dest, new List<string>());
        }

        public static IEnumerator UnzipEntries(IEnumerable<ZipArchiveEntry> entries, string zipPath, string dest, IProgress<long> progress, Action<List<string>> onSuccess, Action onFailure, float nextTimeCheck, bool checkforExtension = true, bool matchPath = false, int toTrim = -1)
        {
            var files = new List<string>();
            long count = 0;

            foreach (ZipArchiveEntry e in entries)
            {
                string filePath = matchPath ? e.FullName : e.Name;
                //UnityEngine.Debug.Log($"{filePath} {toTrim}");
                if (toTrim >= 0 && filePath.Length > toTrim)
                    filePath = filePath[toTrim..];
                string fileFullPath = Path.GetFullPath(Path.Combine(dest, filePath));

                // get the file attributes for file or directory
                string ext = Path.GetExtension(fileFullPath);
                if ((checkforExtension && (ext == null || ext.Length == 0)) || fileFullPath.EndsWith("/") || fileFullPath.EndsWith(@"\"))
                {
                    Directory.CreateDirectory(fileFullPath);
                }
                else
                {
                    if (File.Exists(fileFullPath))
                    {
                        onFailure?.Invoke();

                        yield break;
                    }

                    using (FileStream fs = File.Create(fileFullPath))
                    using (var writer = new BinaryWriter(fs))
                    using (Stream stream = e.Open())
                    {
                        byte[] bytes = new byte[2048];
                        int numbytes;

                        while ((numbytes = stream.Read(bytes, 0, 2048)) > 0)
                        {
                            writer.Write(bytes, 0, numbytes);

                            count += numbytes;

                            if (Time.realtimeSinceStartup >= nextTimeCheck)
                            {
                                progress.Report(count);

                                yield return null;

                                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;
                            }
                        }

                        files.Add(fileFullPath);
                    }
                }
            }

            progress.Report(count);

            onSuccess?.Invoke(files);
        }

        public static void CreateDirectory(string directory)
        {
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public static void ClearOrCreateDirectory(string directory)
        {
            if (Directory.Exists(directory))
            {
                var di = new DirectoryInfo(directory);
                foreach (FileInfo file in di.GetFiles())
                {
                    File.SetAttributes(file.FullName, FileAttributes.Normal);
                    file.Delete();
                }

                foreach (DirectoryInfo dir in di.GetDirectories())
                {
                    dir.Delete(true);
                }
            }
            else
            {
                Directory.CreateDirectory(directory);
            }
        }

        public static IEnumerable<TResult> Merge<TFirst, TSecond, TResult>(this IEnumerable<TFirst> first,
    IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> operation)
        {
            using (IEnumerator<TFirst> iter1 = first.GetEnumerator())
            {
                using (IEnumerator<TSecond> iter2 = second.GetEnumerator())
                {
                    while (iter1.MoveNext())
                    {
                        if (iter2.MoveNext())
                        {
                            yield return operation(iter1.Current, iter2.Current);
                        }
                        else
                        {
                            yield return operation(iter1.Current, default);
                        }
                    }

                    while (iter2.MoveNext())
                    {
                        yield return operation(default, iter2.Current);
                    }
                }
            }
        }

        public static bool FirstTo<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, (bool, TResult)> operation, out TResult result)
        {
            using (IEnumerator<TSource> iter = source.GetEnumerator())
            {
                while (iter.MoveNext())
                {
                    (bool, TResult) c = operation(iter.Current);
                    if (c.Item1)
                    {
                        result = c.Item2;
                        return c.Item1;
                    }
                }
            }

            result = default;
            return false;
        }

        public static T Clamp<T>(T value, T min, T max)
    where T : System.IComparable<T>
        {
            if (value.CompareTo(max) > 0)
                return max;
            if (value.CompareTo(min) < 0)
                return min;
            return value;
        }
    }
}