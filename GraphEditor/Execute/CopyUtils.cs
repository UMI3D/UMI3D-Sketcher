static class CopyUtils {
    internal static void Copy(string executionDirectory, string sourceDirectory, string destinationDirectory)
    {
        Console.WriteLine($"exeDir: {executionDirectory}");

        // Define source and destination directories relative to the executable
        sourceDirectory = Path.Combine(executionDirectory, sourceDirectory);
        destinationDirectory = Path.Combine(executionDirectory, destinationDirectory);

        // Normalize paths
        sourceDirectory = Path.GetFullPath(sourceDirectory);
        destinationDirectory = Path.GetFullPath(destinationDirectory);

        Console.WriteLine($"from: {sourceDirectory}");
        Console.WriteLine($"to: {destinationDirectory}");


        try
        {
            // Create destination directory if it doesn't exist
            if (!Directory.Exists(destinationDirectory))
            {
                Directory.CreateDirectory(destinationDirectory);
                Console.WriteLine($"Created destination directory: {destinationDirectory}");
            }

            // Clear destination directory
            CleanFolder(destinationDirectory);
            Console.WriteLine("Cleared destination directory.");

            CopyCsFilesRecursively(sourceDirectory, destinationDirectory);

            Console.WriteLine("Copied .cs files with folder hierarchy preserved.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void CopyCsFilesRecursively(string sourceDirectory, string destinationDirectory, bool isRoot = true)
    {
        // Check if current folder contains .asmdef and it's not the root
        if (!isRoot && Directory.GetFiles(sourceDirectory, "*.asmdef").Any())
        {
            Console.WriteLine($"Skipped folder with .asmdef: {sourceDirectory}");
            return;
        }

        // Ensure destination directory exists
        if (!Directory.Exists(destinationDirectory))
            Directory.CreateDirectory(destinationDirectory);

        // Copy .cs files in the current directory
        foreach (string csFile in Directory.GetFiles(sourceDirectory, "*.cs"))
        {
            string fileName = Path.GetFileName(csFile);
            string destPath = Path.Combine(destinationDirectory, fileName);
            File.Copy(csFile, destPath);
        }

        // Recurse into subdirectories
        foreach (string subDir in Directory.GetDirectories(sourceDirectory))
        {
            string subDirName = Path.GetFileName(subDir);
            string newDestDir = Path.Combine(destinationDirectory, subDirName);
            CopyCsFilesRecursively(subDir, newDestDir, false);
        }
    }

    internal static void CleanFolder(string folderPath)
    {
        if (Directory.Exists(folderPath))
        {
            foreach (string file in Directory.GetFiles(folderPath))
            {
                File.Delete(file);
            }
            foreach (string dir in Directory.GetDirectories(folderPath))
            {
                Directory.Delete(dir, true);
            }
        }
    }
}
