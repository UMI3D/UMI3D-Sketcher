using DigitalTwinMaker.Scene;
using System;
using System.Collections;
using System.Collections.Generic;



namespace DigitalTwinMaker.Connector
{

    public interface IDataSourceConnector : IConnector
    {
        IEnumerator GetDataSources(Action<List<DataSource>> onSuccess, Action<WebRequestError> onError);

        IEnumerator GetDataSourceProperties(DataSource dataSource, Action onSuccess, Action<WebRequestError> onError);

        IEnumerator GetDataSourcePropertyValue(DataSource dataSource, DataEntry dataEntry, Action onSuccess, Action<WebRequestError> onError);

        IEnumerator PostDataSourceInteraction(DataSource dataSource, DataEntry dataEntry, string action);

        void WaitForDataSource(string dataSourceName, Action<DataSource> callback);
    }

}