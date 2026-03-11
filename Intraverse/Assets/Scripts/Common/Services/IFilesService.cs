namespace Intraverse.Common.Services
{
    /// <summary>
    /// Define a file abstraction.
    /// </summary>
    public interface IFile
    {
        string MediaType { get; }
        string FileName { get; }

        System.IO.Stream OpenReadStream();
        void CopyTo(System.IO.Stream target);
        System.Threading.Tasks.Task CopyToAsync(System.IO.Stream target);
    }

    /// <summary>
    /// Service to manage files.
    /// </summary>
    public interface IFilesService
    {
        IFile GetFile(string key);

        System.IO.Stream OpenReadStream(string key) => GetFile(key).OpenReadStream();

        void CopyTo(string key, System.IO.Stream target) => GetFile(key).CopyTo(target);

        System.Threading.Tasks.Task CopyToAsync(string key, System.IO.Stream target) => GetFile(key).CopyToAsync(target);
    }
}