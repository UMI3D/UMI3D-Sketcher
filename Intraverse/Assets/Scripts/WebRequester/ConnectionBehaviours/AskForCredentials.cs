using System;
using UnityEngine;

public class AskForCredentials : MonoBehaviour
{
    public Action<string, string> OnConfirm;

    private string Login;
    private string Password;

    public void OnLoginEnter(string s)
    {
        this.Login = s;
    }

    public void OnPasswordEnter(string s)
    {
        this.Password = s;
    }

    public void Confirm()
    {
        this.OnConfirm.Invoke(this.Login, this.Password);
        Destroy(this.gameObject);
    }

    public static GameObject CreateInstance()
    {
        var go = GameObject.FindGameObjectWithTag("UICanvas");
        return (GameObject)Instantiate(Resources.Load("AskForCredentials"), go.transform);
    }
}
