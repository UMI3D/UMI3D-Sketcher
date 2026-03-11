/*
Copyright 2019 - 2024 Inetum

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

using DigitalTwinMaker;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node
{
    /// <summary>
    /// Abstract class for all node tests.
    /// </summary>
    public abstract class AbstractIntraverseNodeTester : AbstractNodeTester
    {

        protected new Mock<IIntraverseLogger> loggerMock;

        public override void SetUp()
        {
            base.SetUp();
            this.graphControllerMock.Setup(x => x.Context).Returns(true);
            this.loggerMock = new();
            this.graphControllerMock.Setup(x => x.Logger).Returns(this.loggerMock.Object);
        }

        public override void TearDown()
        {
            base.TearDown();
#if UNITY_REFERENCES
            foreach (GameObject go in GraphEditorController.globalAssetsCreated)
            {
                if (go)
                {
                    GameObject.DestroyImmediate(go);
                }
            }

            GraphEditorController.globalAssetsCreated.Clear();
#endif
        }
    }
}