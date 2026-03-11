using Gfi.Utils.Json;
using inetum.unityUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Networking;

namespace DigitalTwinMaker
{
    public interface IParametersManager
    {
        void AddRequiredParameter(Parameter parameter);

        void RemoveRequiredParameter(Parameter parameter);
    }

    public class ParametersManager : SingleBehaviour<ParametersManager>, IParametersManager
    {
        #region Fields

        private List<Parameter> requiredParameters = new();

        private List<ParameterValue> valuesReceived = new();

        private string url = null;

        internal string Url => this.url;

        #endregion

        #region Add and Remove

        public void AddRequiredParameter(Parameter parameter)
        {
            if (this.requiredParameters.Contains(parameter))
                return;

            this.requiredParameters.Add(parameter);

            if (this.valuesReceived.Count > 0)
            {
                ParameterValue value = this.valuesReceived.FirstOrDefault(v => v.name == parameter.name);

                if (value != null)
                    parameter.callback?.Invoke(value);
            }
        }

        public void RemoveRequiredParameter(Parameter parameter)
        {
            this.requiredParameters.Remove(parameter);
        }

        #endregion

        #region Json

        public string GetJsonDescription()
        {
            if (this.requiredParameters.Count == 0)
                return null;

            JSONObject jsonObject = new(JSONObject.Type.ARRAY);

            foreach (Parameter parameter in this.requiredParameters)
            {
                jsonObject.Add(parameter.ToJson());
            }

            return jsonObject.ToString();
        }

        #endregion

        #region Pull Parameters

        public void SetUrlToPullParameters(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return;

            this.url = url;
        }

        public void PullParameters()
        {
            if (this.url == null)
                return;

            StartCoroutine(PullParametersCoroutine());
        }

        private IEnumerator PullParametersCoroutine()
        {
            using (var webRequest = new UnityWebRequest(this.url, UnityWebRequest.kHttpVerbGET))
            {
                webRequest.SetRequestHeader("Content-Type", "application/json");
                webRequest.SetRequestHeader("Accept", "application/json");

                webRequest.downloadHandler = new DownloadHandlerBuffer();

                yield return webRequest.SendWebRequest();

                if (webRequest.error != null)
                {
                    Console.Log($"Failed to pull parameters (Error : <b>{webRequest.responseCode}</b>) on <b>{this.url}</b> :\n{webRequest.downloadHandler.text}", LOG_SEVERITY.High);
                }
                else
                {
                    if (webRequest.responseCode == 200)
                    {
                        try
                        {
                            var response = new JSONObject(webRequest.downloadHandler.text);

                            ParameterValue parameterValue = null;
                            foreach (JSONObject value in response.list)
                            {
                                parameterValue = ParameterValue.GetParameterValue(value);

                                this.valuesReceived.Add(parameterValue);

                                this.requiredParameters.FirstOrDefault(p => p.name == parameterValue.name)?.callback?.Invoke(parameterValue);
                            }
                        }
                        catch (Exception e)
                        {
                            Console.Log($"Failed to parse json parameters \n<i>{webRequest.downloadHandler.text}</i>\n{e.Message} : {e.StackTrace}", LOG_SEVERITY.High);
                        }
                    }
                    else if (webRequest.responseCode == 204)
                    {
                        Console.Log($"No Parameters entered for this session.", LOG_SEVERITY.Comment);
                    }
                    else
                    {
                        Console.Log($"Response code not implemented while pulling parameters : <b>{webRequest.responseCode}</b>. Body : \n{webRequest.downloadHandler.text}.", LOG_SEVERITY.Comment);
                    }
                }
            }
        }

        #endregion

        public bool UpdateParameter(JSONObject value)
        {
            var parameterValue = ParameterValue.GetParameterValue(value);

            Parameter param = this.requiredParameters.FirstOrDefault(p => p.name == parameterValue.name);
            if (param == null || param?.update == null)
                return false;

            param?.update(parameterValue);
            return true;
        }

        public void ResetTwin()
        {
            this.requiredParameters.Clear();
        }
    }

    public class Parameter
    {
        public enum ParameterType { Int, String, User };

        public string name;
        public ParameterType type;
        public bool isList;
        public bool isMandatory;

        public Action<ParameterValue> callback;
        public Action<ParameterValue> update;

        public Parameter(string name, bool isMandatory, ParameterType type, bool isList, Action<ParameterValue> callback)
        {
            this.name = name;
            this.isMandatory = isMandatory;
            this.type = type;
            this.isList = isList;
            this.callback = callback;
        }

        public JSONObject ToJson()
        {
            JSONObject jobj = new();

            jobj.AddField("name", this.name);
            jobj.AddField("type", TypeToString());
            jobj.AddField("mandatory", this.isMandatory);

            return jobj;
        }

        private string TypeToString()
        {
            string str = (this.isList) ? "list<" : "";

            switch (this.type)
            {
                case ParameterType.Int:
                    str += "int";
                    break;
                case ParameterType.String:
                    str += "string";
                    break;
                case ParameterType.User:
                    str += "user";
                    break;

            }

            if (this.isList)
                str += ">";

            return str;
        }
    }

    public abstract class ParameterValue
    {
        public string name;

        protected ParameterValue(JSONObject json)
        {
            this.name = json.GetField("name").str;
        }

        public static ParameterValue GetParameterValue(JSONObject json)
        {
            if (json.GetField("name") == null || json.GetField("value") == null)
                return null;

            if (json.GetField("value").IsArray)
                return new ListParameterValue(json);

            if (json.GetField("value").IsString)
                return new StringParameterValue(json);

            return null;
        }

        public abstract string GetValue();

        public abstract List<string> GetListValue();
    }

    public class StringParameterValue : ParameterValue
    {
        protected string value = null;

        public StringParameterValue(JSONObject json)
            : base(json)
        {
            this.value = json.GetField("value").str;
        }

        public override string GetValue()
        {
            return this.value;
        }

        public override List<string> GetListValue()
        {
            return null;
        }
    }

    public class ListParameterValue : ParameterValue
    {
        protected List<string> values = null;

        public ListParameterValue(JSONObject json)
            : base(json)
        {
            this.values = new List<string>();

            foreach (JSONObject jsonListObject in json.GetField("value").list)
            {
                this.values.Add(jsonListObject.str);
            }
        }

        public override string GetValue()
        {
            return null;
        }

        public override List<string> GetListValue()
        {
            return this.values;
        }
    }
}