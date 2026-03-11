using Intraverse.EventModule.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Xml.Linq;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller
{
    public class ProcessOperationEvent : EventModule.Common.IntraverseEvent
    {
        public static readonly List<(Type type, string name, object defaultValue)> argumentDescription = new()
        {
            (typeof(UMI3DUser), "User", null),
            (typeof(uint), "Bone Type", 0),
            (typeof(Vector3), "Bone Position", Vector3.zero),
            (typeof(Quaternion), "Bone Rotation", Quaternion.identity)
        };

        [JsonIgnore]
        public IInteractionWithHelper Helper { get; internal set; }

        private ProcessOperationEvent(string name, List<(Type, string)> awaitedValues) : base(name, null, awaitedValues)
        {
        }

        public ProcessOperationEvent() : base()
        {

        }

        public static ProcessOperationEvent GetOrCreateOperationEvent(AbstractProcessOperation operation, ulong id)
        {
            ProcessOperationEvent n = EventModuleController.Controller.GetEntity<ProcessOperationEvent>(id);

            List<(Type, string)> awaitedValues = new() { (typeof(UMI3DUser), "User"), (typeof(uint), "Bone Type"), (typeof(Vector3), "Bone Position"), (typeof(Quaternion), "Bone Rotation") };

            if (n is null)
            {
                n = new ProcessOperationEvent(operation.name, awaitedValues);
            }
            else
            {
                n.Name = operation.name;
                n.awaitedValues = awaitedValues;
            }

            n.Helper = operation;

            return n;
        }
    }
}
