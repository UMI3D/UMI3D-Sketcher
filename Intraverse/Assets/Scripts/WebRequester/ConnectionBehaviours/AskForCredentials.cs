using System;
using UnityEngine;

public class AskForCredentials : MonoBehaviour
{
    public Action<string, string> OnConfirm;

    private string Login;
    private string Password;

    public void OnLoginEnter(string s)
    {
        Login = s;
    }

    public void OnPasswordEnter(string s)
    {
        Password = s;
    }

    public void Confirm()
    {
        OnConfirm.Invoke(Login, Password);
        Destroy(gameObject);
    }

    public static GameObject CreateInstance()
    {
        var go = GameObject.FindGameObjectWithTag("UICanvas");
        return (GameObject)Instantiate(Resources.Load("AskForCredentials"), go.transform);
    }
}
