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
        Domain = domain;
        Request = request;
        Behaviour = behaviour;
        OnSuccess = onSuccess;
        OnError = onError;
    }



    private void OnFinishedNewCredentials(string data)
    {
        NewCredentialsEntered = true;

        Authenticate = data;
    }

    private IEnumerator AskForNewCredentials()
    {
        NewCredentialsEntered = false;

        Behaviour.ConnectToDomain(Domain, OnFinishedNewCredentials);

        while (!NewCredentialsEntered)
            yield return null;
    }

    private IEnumerator GetAuthentication()
    {
        if (PlayerPrefs.HasKey(Domain))
            Authenticate = PlayerPrefs.GetString(Domain);
        else
        {
            yield return AskForNewCredentials();
            PlayerPrefs.SetString(Domain, Authenticate);
        }
    }

    private IEnumerator CreateRequest()
    {
        string url = Domain + Request;
        WebRequest = UnityWebRequest.Get(url);
        WebRequest.certificateHandler = new AcceptAllCertificates();

        yield return GetAuthentication();

        Behaviour.PrepareWebRequest(WebRequest, Authenticate);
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
