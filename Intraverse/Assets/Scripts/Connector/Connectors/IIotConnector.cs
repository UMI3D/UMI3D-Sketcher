using DigitalTwinMaker.Scene;
using System;
using System.Collections;
using System.Collections.Generic;



namespace DigitalTwinMaker.Connector
{

    public interface IIotConnector : IDataSourceConnector
    {
        IEnumerator GetThings(Action<List<GenericThing>> onSuccess, Action<WebRequestError> onError);

        IEnumerator GetThingProperties(GenericThing thing, Action onSuccess, Action<WebRequestError> onError);

        IEnumerator GetThingPropertyValue(GenericThing thing, GenericTopic topic, Action onSuccess, Action<WebRequestError> onError);

        IEnumerator PostThingInteraction(GenericThing thing, GenericTopic topic, string action);
    }

}