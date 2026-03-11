using DigitalTwinMaker.Connector;
using Dreamtime.Pose;
using Newtonsoft.Json;
using System.IO;
using umi3d.common.userCapture.description;
using umi3d.edk;
using UnityEngine;

/// <summary>
/// Loader for UMI3D Pose file resources.
/// </summary>
public class LocalPoseLoader : ILocalLoader
{
    public const string POSE_EXTENSION = ".umi3dpose";

    public bool CanLoadExtension(string extension)
    {
        return (extension == POSE_EXTENSION);
    }

    private static readonly JsonSerializerSettings serializationSettings = new JsonSerializerSettings()
    {
        MissingMemberHandling = MissingMemberHandling.Error,
        TypeNameHandling = TypeNameHandling.None
    };

    /// <summary>
    /// Read the content of a pose file and return a pose resource object.
    /// </summary>
    /// <param name="filePath"></param>
    /// <param name="poseResource"></param>
    /// <returns></returns>
    public bool TryLoadPose(string filePath, out PoseResource poseResource)
    {
        try
        {
            bool isFullPath = Path.IsPathFullyQualified(filePath); //paths loaded from standard poses are full because they are not stored in the same place
            string fullPath = isFullPath ? filePath : inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, UMI3DServer.privateDataPath, LocalLibrary.defaultFormat, filePath);
            string fileContent = File.ReadAllText(fullPath);
            PoseDto pose = JsonConvert.DeserializeObject<PoseDto>(fileContent, serializationSettings);

            string poseName = GetPoseName(fullPath);

            poseResource = new(pose, poseName);
            return true;
        }
        catch (System.Exception e) when (e is IOException or JsonSerializationException)
        {
            Debug.LogException(e);
            poseResource = null;
            return false;
        }
    }

    /// <summary>
    /// Extract pose name from its path.
    /// </summary>
    /// <param name="filePath"></param>
    /// <returns></returns>
    public string GetPoseName(string filePath)
    {
        string poseName = Path.GetFileName(filePath).Replace(POSE_EXTENSION, "");
        if (poseName.Length > 0)
            poseName = poseName[0..1].ToUpper() + ((poseName.Length > 1) ? poseName[1..] : "");
        return poseName;
    }
}