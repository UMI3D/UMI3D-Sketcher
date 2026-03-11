using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public enum WebRequestError { WrongCredentials, CredentialsExpired, WrongDomainOrInternetOut, WrongDomainPath, FailedToAnalyze }

public class WebRequestHandler
{
    private readonly string Domain;
    private readonly string Request;
    private readonly ConnectionBehaviour Behaviour;
    private readonly Action<string> OnSuccess;
    private readonly Action<WebRequestError> OnError;

    private readonly GameObject AskForCredentialsGameObject;
    private bool NewCredentialsEntered = false;
    private readonly string Login;
    private readonly string Password;

    private UnityWebRequest WebRequest;
    private string Authenticate;

    private WebRequestHandler(string domain, string request, ConnectionBehaviour behaviour, Action<string> onSuccess, Action<WebRequestError> onError)
    {
        this.Domain = domain;
        this.Request = request;
        this.Behaviour = behaviour;
        this.OnSuccess = onSuccess;
        this.OnError = onError;
    }

    private void OnFinishedNewCredentials(string data)
    {
        this.NewCredentialsEntered = true;

        this.Authenticate = data;
    }

    private IEnumerator AskForNewCredentials()
    {
        this.NewCredentialsEntered = false;

        this.Behaviour.ConnectToDomain(this.Domain, OnFinishedNewCredentials);

        while (!this.NewCredentialsEntered)
            yield return null;
    }

    private IEnumerator GetAuthentication()
    {
        if (PlayerPrefs.HasKey(this.Domain))
            this.Authenticate = PlayerPrefs.GetString(this.Domain);
        else
        {
            yield return AskForNewCredentials();
            PlayerPrefs.SetString(this.Domain, this.Authenticate);
        }
    }

    private IEnumerator CreateRequest()
    {
        string url = this.Domain + this.Request;
        this.WebRequest = UnityWebRequest.Get(url);
        this.WebRequest.certificateHandler = new AcceptAllCertificates();

        yield return GetAuthentication();

        this.Behaviour.PrepareWebRequest(this.WebRequest, this.Authenticate);
    }

    // isHttpError (401 Unauthorized) : Wrong password - login
    // isNetworkError (Unknown Error) : Wrong domain - No internet
    // isHttpError (500 Internet Server Error) : Wrong Request

    public static IEnumerator RequestFor(string domain, string request, ConnectionBehaviour behaviour, Action<string> onSuccess, Action<WebRequestError> onError)
    {
        var requestHandler = new WebRequestHandler(domain, request, behaviour, onSuccess, onError);

        yield return requestHandler.CreateRequest();

        yield return requestHandler.WebRequest.SendWebRequest();

        if (requestHandler.WebRequest.isHttpError)
        {
            if (requestHandler.WebRequest.error.Contains("401")) // Unauthorized : Wrong Login - Password or Credentials Expired
            {
                PlayerPrefs.DeleteKey(domain);

                if (requestHandler.NewCredentialsEntered) // Wrong login - password
                    onError(WebRequestError.WrongCredentials);
                else // Login - password token expired
                    onError(WebRequestError.CredentialsExpired);
            }
            else if (requestHandler.WebRequest.error.Contains("500")) // Internal Server Error : Wrong Request
                onError(WebRequestError.WrongDomainPath);
        }
        else if (requestHandler.WebRequest.isNetworkError) // Wrong URL(Domain) or internet connection out
            onError(WebRequestError.WrongDomainOrInternetOut);
        else
            onSuccess.Invoke(requestHandler.WebRequest.downloadHandler.text);
    }

    public static void ResetCache()
    {
        PlayerPrefs.DeleteAll();
    }

    public static void ResetCache(string domain)
    {
        PlayerPrefs.DeleteKey(domain);
    }
}
