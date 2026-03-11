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
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Moq;
using NUnit.Framework;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node
{
    /// <summary>
    /// Abstract class for all node tests.
    /// </summary>
    public abstract class AbstractNodeTest
    {
        protected Mock<IGraphController> graphControllerMock;
        protected Mock<IDreamtimeLogger> loggerMock;

        [SetUp]
        public virtual void SetUp()
        {
            graphControllerMock = new();
            graphControllerMock.Setup(x => x.Graph).Returns(new Graph());
            graphControllerMock.Setup(x => x.Context).Returns(true);

            loggerMock = new();
        }

        [TearDown]
        public virtual void TearDown()
        {
            // nothing
        }
    }
}