using Intraverse.EventModule;
using Intraverse.EventModule.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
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

        private ProcessOperationEvent(string name, List<(Type, string)> awaitedValues) : base(name, null, awaitedValues, false, false)
        {
        }

        public ProcessOperationEvent() : base()
        {
            this.canBeDeletedByUser = false;
            this.canBeModifiedByUser = false;
        }

        public static ProcessOperationEvent GetOrCreateOperationEvent(AbstractProcessOperation operation, ulong id)
        {
            IInternalEventController eventController = EventModuleController.Controller as IInternalEventController;
            ProcessOperationEvent n = eventController.GetEventsOfType<ProcessOperationEvent>().Where(e => e.Id == id).FirstOrDefault();

            List<(Type, string)> awaitedValues = new() { (typeof(UMI3DUser), "User"), (typeof(uint), "Bone Type"), (typeof(Vector3), "Bone Position"), (typeof(Quaternion), "Bone Rotation") };

            if (n is null)
            {
                n = new ProcessOperationEvent(operation.name, awaitedValues);
                n.Id = (eventController as IntraverseEventManager).Register(n);
            }
            else
            {
                eventController.ForceSetEventName(n, operation.name);
                eventController.ForceSetEventAwaitedValues(n, awaitedValues);
            }

            n.Helper = operation;

            return n;
        }
    }
}
