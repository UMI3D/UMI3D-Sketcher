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

using Intraverse.GraphEditor.Controller.Node.Umi3d;
using Moq;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node
{
    /// <summary>
    /// Abstract class for all UMI3D business nodes.
    /// </summary>
    public abstract class AbstractUMI3DBusinessNodeTest : AbstractIntraverseNodeTester
    {
        protected UMI3DEnvironment environmentFake;

        protected Mock<IUMI3DServer> umi3dServerMock;
        protected Mock<ITransactionDispatcher> transactionDispatcherMock;

        public override void SetUp()
        {
            base.SetUp();
            this.environmentFake = new GameObject("environment mock").AddComponent<UMI3DEnvironment>();
            _ = UMI3DEnvironment.Instance; // cannot always inject mock and init method is not always public

            this.umi3dServerMock = new();
            this.transactionDispatcherMock = new();
        }

        public override void TearDown()
        {
            base.TearDown();
            UnityEngine.Object.DestroyImmediate(this.environmentFake.gameObject);
        }
    }
}