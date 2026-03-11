using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.EventModule.Common
{
    [Serializable]
    public class IntraverseEvent
    {
        public ulong? Id { get; set; }

        public string Name { get; set; }

        public bool canBeDeletedByUser = true;
        public bool canBeModifiedByUser = true;

        [JsonIgnore]
        internal Action<List<object>> send;

        public List<(Type valueType, string name)> awaitedValues;

        public event Action<List<object>> OnInvoke;

        public IntraverseEvent(string name, Action<List<object>> send, List<(Type, string)> awaitedValues, bool canBeDeletedByUser, bool canBeModifiedByUser)
        {
            this.Name = name;
            this.awaitedValues = awaitedValues;

            this.canBeDeletedByUser = canBeDeletedByUser;
            this.canBeModifiedByUser = canBeModifiedByUser;

            this.send = send ?? Called;
        }

        public IntraverseEvent()
        {
            this.Name ??= string.Empty;
            this.send = Called;
            this.awaitedValues ??= new();
        }

        public bool ContentEquals(IntraverseEvent other)
        {
            if (this.Name != other.Name)
                return false;
            else if (this.awaitedValues.Count != other.awaitedValues.Count)
                return false;

            for (int i = 0; i < this.awaitedValues.Count; i++)
            {
                if (this.awaitedValues[i].valueType != other.awaitedValues[i].valueType)
                    return false;

                if (this.awaitedValues[i].name != other.awaitedValues[i].name)
                    return false;
            }

            return true;
        }

        public void Send(List<object> parameters)
        {
            try
            {
                this.send?.Invoke(parameters);
            }
            catch (Exception e)
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogException(e);
#endif
            }
        }

        public void Called(List<object> parameters) => OnInvoke?.Invoke(parameters);

        public override string ToString() => $"[{GetType().ToString().Split(".").Last()}] Id : {this.Id}, name : {this.Name}";
    }
}