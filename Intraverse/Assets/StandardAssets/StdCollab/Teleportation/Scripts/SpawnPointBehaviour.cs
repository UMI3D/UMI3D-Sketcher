using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

public class SpawnPointBehaviour : MonoBehaviour
{
    public bool mostImportantSpawnPoint;

    private static readonly List<SpawnPointBehaviour> spawnPoints = new List<SpawnPointBehaviour>();
    private static SpawnPointBehaviour currentSpawnPoint = null;

    private float nextCheck = 0f;

    private void Start()
    {
        spawnPoints.Add(this);

        if (currentSpawnPoint == null || !currentSpawnPoint.mostImportantSpawnPoint)
        {
            UMI3DEnvironment.objectStartPosition.SetValue(transform.position);
            UMI3DEnvironment.objectStartOrientation.SetValue(transform.rotation);
            currentSpawnPoint = this;
        }
    }

    private void Update()
    {
        if (currentSpawnPoint == this && Time.realtimeSinceStartup > nextCheck)
        {
            nextCheck = Time.realtimeSinceStartup + 1f;

            UMI3DEnvironment.objectStartPosition.SetValue(transform.position);
            UMI3DEnvironment.objectStartOrientation.SetValue(transform.rotation);
        }
    }

    private void OnDestroy()
    {
        spawnPoints.Remove(this);

        if (currentSpawnPoint == this)
        {
            if (spawnPoints.Count > 0)
            {
                currentSpawnPoint = spawnPoints[spawnPoints.Count - 1];

                UMI3DEnvironment.objectStartPosition.SetValue(currentSpawnPoint?.transform.position ?? Vector3.zero);
                UMI3DEnvironment.objectStartOrientation.SetValue(currentSpawnPoint?.transform.rotation ?? Quaternion.identity);
            }
            else
            {
                currentSpawnPoint = null;

                UMI3DEnvironment.objectStartPosition.SetValue(Vector3.zero);
                UMI3DEnvironment.objectStartOrientation.SetValue(Quaternion.identity);
            }
        }
    }
}
