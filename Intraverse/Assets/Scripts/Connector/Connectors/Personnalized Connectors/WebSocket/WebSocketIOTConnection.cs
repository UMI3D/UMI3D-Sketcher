
using Gfi.Utils.Json;
using MainThreadDispatcher;
using System.Collections;
using System.Collections.Generic;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace Gfi.DTM.Websocket
{

    public class WebSocketIOTConnection : WebSocketBehavior
    {

        public WebSocketConnector iotConnector;

        //on user quit
        protected override void OnClose(CloseEventArgs e)
        {
        }

        //on user send message
        protected override void OnMessage(MessageEventArgs e)
        {
            UnityMainThreadDispatcher.Instance().Enqueue(OnTopicReceived(e.Data));
        }

        private IEnumerator OnTopicReceived(string data)
        {
            var jobj = JSONObject.Create(data);
            if (jobj.IsArray)
            {
                var topics = Gfi.Utils.Json.JsonUtility.DeserializeIEnumerable(jobj.list, typeof(List<WebsocketTopic>)) as List<WebsocketTopic>;
                foreach (WebsocketTopic topic in topics)
                    this.iotConnector.OnMessage(topic);
            }
            else
                this.iotConnector.OnMessage(Gfi.Utils.Json.JsonUtility.Deserialize(jobj, typeof(WebsocketTopic)) as WebsocketTopic);
            yield return null;
        }

        //on user connect
        protected override void OnOpen()
        {
            //_id = genId();
            //UnityMainThreadDispatcher.Instance().Enqueue(UMI3D.UserManager.OnConnection(this));
        }
    }
}