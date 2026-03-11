using DigitalTwinMaker.UI;
using System;
using UnityEngine.Networking;

public class LoginPasswordConnectionBehaviour : ConnectionBehaviour
{
    private readonly bool forceJson;
    private readonly Action<string, string> userPassword;

    public LoginPasswordConnectionBehaviour(bool forceJson = false, Action<string, string> userPassword = null)
        : base()
    {
        this.forceJson = forceJson;
        this.userPassword = userPassword;
    }

    private string CreateData(string login, string password)
    {
        string data = login + "§" + password;
        return data;
    }

    private string CreateAuthentication(string login, string password)
    {
        string auth = login + ":" + password;
        auth = System.Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(auth));
        auth = "Basic " + auth;
        return auth;
    }

    public override void ConnectToDomain(string domain, Action<string> onSuccess)
    {
        Action<string, string> OnConnect = (string login, string password) => { this.userPassword?.Invoke(login, password); onSuccess.Invoke(CreateData(login, password)); };

        UIManager.Instance.OpenLoginPopUp(OnConnect);
    }

    public override void PrepareWebRequest(UnityWebRequest webRequest, string data)
    {
        string[] split = data.Split('§');

        this.userPassword?.Invoke(split[0], split[1]);

        webRequest.SetRequestHeader("AUTHORIZATION", CreateAuthentication(split[0], split[1]));

        if (this.forceJson)
        {
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("Accept", "application/json");
        }
    }
}