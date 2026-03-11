using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace DigitalTwinMaker
{
    public class ActionLog
    {
        protected static Dictionary<string, ActionLog> Singletons = new();
        protected static string Separator = ",";
        public static bool Logging = false;
        public static bool IsNetworkLogs = false;

        public static string EmptyString { get; protected set; } = PrepareString(string.Empty, false, false);

        protected string id;
        protected string[] headers;

        protected string path;
        protected string directoryName;

        protected Queue<string> waitList = new();
        protected bool waitCoroutineLaunched = false;

        #region Static Functions

        /// <summary>
        /// Get the ActionLog linked to this id.
        /// </summary>
        /// <param name="id">Id of the log.</param>
        /// <param name="headers">Headers of the logs (not prepared).</param>
        /// <returns></returns>
        public static ActionLog GetActionLog(string id, ref string[] headers)
        {
            if (!Singletons.ContainsKey(id))
                Singletons.Add(id, CreateActionLog(id, ref headers));

            return Singletons[id];
        }

        protected static ActionLog CreateActionLog(string id, ref string[] headers)
        {
            if (IsNetworkLogs)
                return new ActionNetworkLog(id, ref headers);

            return new ActionLog(id, ref headers);
        }

        /// <summary>
        /// Need data formated for UTF-8. Headers must not be prepared.
        /// </summary>
        /// <param name="id">Id of the log.</param>
        /// <param name="headers">Headers of the logs (not prepared).</param>
        /// <param name="datas">Data to log.</param>
        public static void Log(string id, ref string[] headers, params string[] datas)
        {
            if (Logging)
                GetActionLog(id, ref headers).Log(datas);
        }

        protected static DateTime origin = new(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        public static double ConvertToUnixTimestamp(DateTime date)
        {
            return Math.Floor((date.ToUniversalTime() - origin).TotalMilliseconds);
        }

        public static string PrepareString(string str, bool replaceLineBreak, bool replaceQuote)
        {
            if (replaceLineBreak)
                str = str.Replace("\n", "\\n");

            if (replaceQuote)
                str = str.Replace("\"", "\\\"");

            return "\"" + str + "\"";
        }

        public static string PrepareString(object obj, bool replaceLineBreak, bool replaceQuote)
        {
            return PrepareString(obj.ToString(), replaceLineBreak, replaceQuote);
        }

        public static string PrepareFloat(float f)
        {
            return f.ToString().Replace(',', '.');
        }

        public static string PrepareDouble(double d)
        {
            return d.ToString().Replace(',', '.');
        }

        public static string PrepareBool(bool b)
        {
            return b ? "True" : "False";
        }

        #endregion

        #region Class Functions

        public ActionLog(string id, ref string[] headers)
        {
            this.id = id;

            this.headers = new string[headers.Length];

            for (int i = 0; i < headers.Length; i++)
            {
                this.headers[i] = PrepareString(headers[i], true, false);
            }

            string appRoot = System.IO.Path.GetFullPath(UnityEngine.Application.dataPath + "/../");

            this.path = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.logsPath, id + ".log");
            this.directoryName = Path.GetDirectoryName(this.path);
        }

        /// <summary>
        /// Log datas to the logging file.
        /// </summary>
        public virtual void Log(params string[] datas)
        {
            if (!Logging)
                return;

            if (!Directory.Exists(this.directoryName))
                Directory.CreateDirectory(this.directoryName);

            string str = string.Join(Separator, datas) + "\n";

            try
            {
                File.AppendAllText(this.path, str);
            }
            catch
            {
                this.waitList.Enqueue(str);

                if (!this.waitCoroutineLaunched)
                    TwinPlayer.StartCoroutine(WaitForFileToOpen());
            }
        }

        protected IEnumerator WaitForFileToOpen()
        {
            this.waitCoroutineLaunched = true;

            while (this.waitList.Count > 0)
            {
                yield return new WaitForSecondsRealtime(1f);

                try
                {
                    while (this.waitList.Count > 0)
                    {
                        File.AppendAllText(this.path, this.waitList.Peek());

                        this.waitList.Dequeue();
                    }

                    this.waitList.Clear();
                }
                catch
                {

                }
            }

            this.waitCoroutineLaunched = false;
        }

        #endregion
    }

    public class ActionNetworkLog : ActionLog
    {
        public static int MaxSize = 15000000 / sizeof(char); // 15 Mégaoctet (max: 30) divisé par le nombre d'octet d'un char.
        public static int CharSize = sizeof(char);
        public static float maxSecondsBetweenSends = 30f;
        public static float nextSend = 0f;

        protected static int CurrentSize = 0;
        protected static bool InitiatedNetworkLogs = false;

        public static string Experience = "";
        public static string Version = "";
        public static string Instance = "";
        public static string Url = "";
        public static string CreateTableEndPoint = "/insert/header";
        public static string SendDataEndPoint = "/insert/data";

        public static readonly string ExperienceField = "experience";
        public static readonly string VersionField = "version";
        public static readonly string InstanceField = "instance";
        public static readonly string TablesDataField = "tablesData";
        public static readonly string TableField = "table";
        public static readonly string HeaderField = "header";
        public static readonly string DataField = "data";

        protected bool tableCreated = false;

        public ActionNetworkLog(string id, ref string[] headers)
            : base(id, ref headers)
        {
            TwinPlayer.StartCoroutine(CreateTable());

            if (!InitiatedNetworkLogs)
            {
                InitiatedNetworkLogs = true;

                TwinPlayer.StartCoroutine(SendDataTimer());
                PlayAPI.onReset.AddListener(OnReset);
            }
        }

        /// <summary>
        /// Log datas to the logging file.
        /// </summary>
        public override void Log(params string[] datas)
        {
            if (!Logging)
                return;

            string str = string.Join(Separator, datas).Replace("\\", "\\\\").Replace("\"", "\\\"");
            this.waitList.Enqueue(str);

            if (this.tableCreated)
            {
                CurrentSize += str.Length * CharSize;

                if (CurrentSize >= MaxSize)
                    SendData();
            }
        }

        protected JSONObject GetDataInformation()
        {
            var jobj = new JSONObject();
            jobj.AddField(TableField, this.id);

            var jarray = JSONObject.Create(JSONObject.Type.ARRAY);
            foreach (string str in this.waitList)
                jarray.Add(str);

            jobj.AddField(DataField, jarray);

            return jobj;
        }

        protected void EmptyData()
        {
            this.waitList.Clear();
        }

        private static void OnReset()
        {
            TwinPlayer.StartCoroutine(SendDataTimer());
        }

        protected static void SendData()
        {
            //Debug.Log("Try to send data (CurrentSize : <b>" + CurrentSize + "</b>).");

            nextSend = Time.realtimeSinceStartup + maxSecondsBetweenSends;

            if (CurrentSize == 0)
                return;

            var jobj = new JSONObject();
            jobj.AddField(ExperienceField, Experience);
            jobj.AddField(VersionField, Version);
            jobj.AddField(InstanceField, Instance);

            var jarray = JSONObject.Create(JSONObject.Type.ARRAY);
            foreach (ActionLog actionLog in Singletons.Values)
            {
                if (actionLog is ActionNetworkLog log && log.tableCreated && log.waitList.Count > 0)
                {
                    jarray.Add(log.GetDataInformation());

                    log.EmptyData();
                }
            }

            CurrentSize = 0;

            jobj.AddField(TablesDataField, jarray);

            TwinPlayer.StartCoroutine(SendData(System.Text.Encoding.UTF8.GetBytes(jobj.ToString())));
        }

        #region Coroutines

        protected IEnumerator CreateTable()
        {
            //Debug.Log("Create Table <b>" + id + "</b>");

            using (var webRequest = new UnityWebRequest(Url + CreateTableEndPoint, UnityWebRequest.kHttpVerbPOST))
            {
                webRequest.SetRequestHeader("Content-Type", "application/json");

                //webRequest.SetRequestHeader("Authorization", "Bearer " + token);

                var jobj = new JSONObject();
                jobj.AddField(ExperienceField, Experience);
                jobj.AddField(VersionField, Version);
                jobj.AddField(InstanceField, Instance);

                var jarray = JSONObject.Create(JSONObject.Type.ARRAY);
                var jobj2 = new JSONObject();
                jobj2.AddField(TableField, this.id);
                jobj2.AddField(HeaderField, string.Join(Separator, this.headers).Replace("\\", "\\\\").Replace("\"", "\\\""));

                jarray.Add(jobj2);

                jobj.AddField(TablesDataField, jarray);

                byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jobj.ToString());

                webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);

                yield return webRequest.SendWebRequest();

                //Debug.Log("Successfully Sent table <b>" + id + "</b>");

                if (webRequest.error != null)
                {
                    Console.Log($"Network Error while creating ActionNetworkLog of id {this.id}, retrying to create. Message : {webRequest.error}", LOG_SEVERITY.Medium);

                    yield return new WaitForSeconds(5f);

                    TwinPlayer.StartCoroutine(CreateTable());
                }
                else
                {
                    if (webRequest.responseCode == 200)
                    {
                        //Debug.Log("Successfully created table <b>" + id + "</b>");

                        this.tableCreated = true;

                        foreach (string str in this.waitList)
                            CurrentSize += str.Length * CharSize;
                    }
                    else
                    {
                        Console.Log($"API Error with an unknown code while creating ActionNetworkLog of id {this.id}, retrying to create. Error code ({webRequest.responseCode}), Message : {webRequest.downloadHandler.text}", LOG_SEVERITY.Medium);

                        yield return new WaitForSeconds(5f);

                        TwinPlayer.StartCoroutine(CreateTable());
                    }
                }
            }
        }

        protected static IEnumerator SendData(byte[] dataToSend)
        {
            //Debug.Log("Send Data (<b>" + dataToSend.Length + " bytes</b>).");

            using (var webRequest = new UnityWebRequest(Url + SendDataEndPoint, UnityWebRequest.kHttpVerbPOST))
            {
                webRequest.SetRequestHeader("Content-Type", "application/json");

                //webRequest.SetRequestHeader("Authorization", "Bearer " + token);

                webRequest.uploadHandler = new UploadHandlerRaw(dataToSend);

                yield return webRequest.SendWebRequest();

                if (webRequest.error != null)
                {
                    Console.Log($"Network Error while sending data, retrying to send. Message : {webRequest.error}", LOG_SEVERITY.Medium);

                    yield return new WaitForSeconds(5f);

                    TwinPlayer.StartCoroutine(SendData(dataToSend));
                }
                else
                {
                    if (webRequest.responseCode == 200)
                    {
                        // Everything went well.
                        //Debug.Log("Everything went well when sending data.");
                    }
                    else
                    {
                        Console.Log($"Network Error while sending data, retrying to send. Error code ({webRequest.responseCode}), Message : {webRequest.downloadHandler.text}", LOG_SEVERITY.Medium);

                        yield return new WaitForSeconds(5f);

                        TwinPlayer.StartCoroutine(SendData(dataToSend));
                    }
                }
            }
        }

        protected static IEnumerator SendDataTimer()
        {
            nextSend = Time.realtimeSinceStartup + maxSecondsBetweenSends;

            while (true)
            {
                while (nextSend > Time.realtimeSinceStartup)
                {
                    yield return new WaitForSecondsRealtime(nextSend - Time.realtimeSinceStartup);
                }

                SendData();
            }
        }

        #endregion
    }
}