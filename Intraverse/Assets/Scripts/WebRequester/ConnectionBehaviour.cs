using System;
using UnityEngine.Networking;

public abstract class ConnectionBehaviour
{
    public abstract void ConnectToDomain(string domain, Action<string> onSuccess);

    public abstract void PrepareWebRequest(UnityWebRequest webRequest, string data);
}

