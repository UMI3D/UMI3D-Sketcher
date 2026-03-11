using Intraverse.Common.Services;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Controller.Node
{
    [TestFixture, TestOf(typeof(RemoteGraphNode))]
    public class Test_RemoteGraphNode : AbstractNodeTester
    {
        private RemoteGraphNode remoteGraphNode;

        // # inputs
        // no inputs, listen to a manager

        // # outputs
        private bool wasTriggerOutputCalled;

        private GraphAnchor descriptionInput, send, completed, error, errorMessage;
        private int defaultInputCount;
        private int defaultOutputCount;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();

            this.remoteGraphNode = new RemoteGraphNode(this.graphControllerMock.Object);

            this.graphControllerMock.Setup(x => x.Context).Returns(true);

            //Inputs
            this.send = this.remoteGraphNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == RemoteGraphNode.TRIGGER_IMPUT_ANCHOR_LABEL);
            this.descriptionInput = this.remoteGraphNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == RemoteGraphNode.GRAPH_DESCRIPTION_IMPUT_ANCHOR_LABEL);
            this.defaultInputCount = 2;

            //Outputs
            this.completed = this.remoteGraphNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == RemoteGraphNode.COMPLETED_OUTPUT_ANCHOR_LABEL);
            this.error = this.remoteGraphNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == RemoteGraphNode.ERROR_OUTPUT_ANCHOR_LABEL);
            this.errorMessage = this.remoteGraphNode.Outputs.First(x => x.AnchorType is AnchorType.ValueOut && x.Name == RemoteGraphNode.ERROR_MESSAGE_OUTPUT_ANCHOR_LABEL);
            this.defaultOutputCount = 3;

            this.wasTriggerOutputCalled = false;
        }

        #endregion Setup

        #region RemoteGraphDescription

        ///// <summary>
        ///// Given a null description,
        ///// when the description is set,
        ///// then the node name is DEFAULT_GRAPH_NAME. and inputs and out count are default
        ///// </summary>
        [Test]
        public void NullDescription()
        {
            // GIVEN
            RemoteGraphDescription remoteGraphDescription = null;

            // WHEN
            this.descriptionInput?.Trigger(remoteGraphDescription);

            // THEN
            Assert.AreEqual(RemoteGraphNode.DEFAULT_GRAPH_NAME, this.remoteGraphNode.Node.Name);
            Assert.AreEqual(this.defaultInputCount, this.remoteGraphNode.Node.Inputs.Count);
            Assert.AreEqual(this.defaultOutputCount, this.remoteGraphNode.Node.Outputs.Count);
        }

        ///// <summary>
        ///// Given a description with null field,
        ///// when the description is set,
        ///// then the node name is DEFAULT_GRAPH_NAME. and inputs and out count are default
        ///// </summary>
        [Test]
        public void EmptyDescription()
        {
            // GIVEN
            RemoteGraphDescription remoteGraphDescription = new()
            {
                name = null,
                inputs = null,
                outputs = null
            };

            // WHEN
            this.descriptionInput?.Trigger(remoteGraphDescription);

            // THEN
            Assert.AreEqual(RemoteGraphNode.DEFAULT_GRAPH_NAME, this.remoteGraphNode.Node.Name);
            Assert.AreEqual(this.defaultInputCount, this.remoteGraphNode.Node.Inputs.Count);
            Assert.AreEqual(this.defaultOutputCount, this.remoteGraphNode.Node.Outputs.Count);
        }

        ///// <summary>
        ///// Given a description with a random name, random input and output,
        ///// when the description is set,
        ///// then the node is set according to description
        ///// </summary>
        [Test]
        public void Description_Random_SeveralInputsAndOutputs(
            [Random(0, 10, 1)] int nameLength,
            [Random(0, 10, 10)] int inputCount,
            [Random(0, 10, 10)] int outputCount)
        => Description(nameLength, inputCount, outputCount);

        ///// <summary>
        ///// Given a description with a random name, random input and output,
        ///// when the description is set,
        ///// then the node is set according to description
        ///// </summary>
        [Test]
        public void Description_Random_SeveralName(
            [Random(0, 10, 10)] int nameLength,
            [Random(0, 10, 1)] int inputCount,
            [Random(0, 10, 1)] int outputCount)
        => Description(nameLength, inputCount, outputCount);

        ///// <summary>
        ///// Given a description with a random name, random input and output,
        ///// when the description is set,
        ///// then the node is set according to description
        ///// </summary>
        private void Description(int nameLength, int inputCount, int outputCount)
        {
            // GIVEN
            RemoteGraphDescription remoteGraphDescription = new()
            {
                name = RandomStringGenerator.Generate(nameLength),
                inputs = new(),
                outputs = new()
            };

            for (int i = 0; i < inputCount; i++)
                remoteGraphDescription.inputs.Add(
                    new RemoteVariableDescription
                    {
                        id = 0,
                        name = RandomStringGenerator.Generate(10),
                        type = typeof(int).AssemblyQualifiedName
                    }
                    );

            for (int j = 0; j < outputCount; j++)
                remoteGraphDescription.outputs.Add(
                    new RemoteVariableDescription
                    {
                        id = 0,
                        name = RandomStringGenerator.Generate(10),
                        type = typeof(int).AssemblyQualifiedName
                    }
                    );

            // WHEN
            this.descriptionInput?.Trigger(remoteGraphDescription);

            // THEN
            Assert.AreEqual(remoteGraphDescription.name, this.remoteGraphNode.Node.Name);
            Assert.AreEqual(this.defaultInputCount + remoteGraphDescription.inputs.Count, this.remoteGraphNode.Node.Inputs.Count);
            Assert.AreEqual(this.defaultOutputCount + remoteGraphDescription.outputs.Count, this.remoteGraphNode.Node.Outputs.Count);

            foreach (RemoteVariableDescription input in remoteGraphDescription.inputs)
            {
                GraphAnchor anchor = this.remoteGraphNode.Inputs.FirstOrDefault(x => x.AnchorType is AnchorType.ValueIn && x.Name == input.name);
                Assert.IsNotNull(anchor);
                Assert.AreEqual(input.type, anchor.Type);
            }

            foreach (RemoteVariableDescription output in remoteGraphDescription.outputs)
            {
                GraphAnchor anchor = this.remoteGraphNode.Outputs.FirstOrDefault(x => x.AnchorType is AnchorType.ValueOut && x.Name == output.name);
                Assert.IsNotNull(anchor);
                Assert.AreEqual(output.type, anchor.Type);
            }
        }

        public static class RandomStringGenerator
        {
            private static readonly System.Random random = new();

            /// <summary>
            /// Generates a random string of the specified length using alphanumeric characters.
            /// </summary>
            /// <param name="length">The length of the random string to generate.</param>
            /// <returns>A random alphanumeric string of the specified length.</returns>
            /// <exception cref="ArgumentOutOfRangeException">Thrown when the specified length is less than or equal to zero.</exception>
            public static string Generate(int length)
            {
                if (length == 0)
                    return "";

                if (length <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");
                }

                const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
                StringBuilder result = new(length);

                for (int i = 0; i < length; i++)
                {
                    result.Append(chars[random.Next(chars.Length)]);
                }

                return result.ToString();
            }
        }

        #endregion

        #region Call
        ///// <summary>
        ///// Given a description with a random name, random input and output,
        ///// when the send input is called and the node receives an answer,
        ///// then the outputs are set according to the answer
        ///// </summary>
        [Test]
        public void Description_Random_Name_When_Send(
            [Random(1, 10, 1)] int nameLength,
            [Random(1, 10, 1)] int inputCount,
            [Random(1, 10, 5)] int outputCount)
        => Call(nameLength, inputCount, outputCount);

        private void Call(int nameLength, int inputCount, int outputCount)
        {
            // GIVEN
            RemoteGraphDescription remoteGraphDescription = new()
            {
                name = RandomStringGenerator.Generate(nameLength),
                inputs = new(),
                outputs = new()
            };

            for (int i = 0; i < inputCount; i++)
            {
                remoteGraphDescription.inputs.Add(
                    new RemoteVariableDescription
                    {
                        id = 0,
                        name = RandomStringGenerator.Generate(10),
                        type = typeof(int).AssemblyQualifiedName
                    }
                );
            }

            for (int j = 0; j < outputCount; j++)
            {
                remoteGraphDescription.outputs.Add(
                    new RemoteVariableDescription
                    {
                        id = (ulong)j,
                        name = RandomStringGenerator.Generate(10),
                        type = typeof(int).AssemblyQualifiedName
                    }
                    );
            }

            this.descriptionInput?.Trigger(remoteGraphDescription);
            bool completedCalled = false;

            void CompletedCalled() { completedCalled = true; }

            this.remoteGraphRunnerMock
                .Setup(service => service.ExecuteGraph(It.IsAny<RemoteGraphData>(), It.IsAny<IEnumerable<(string, IFile)>>()))
                .ReturnsAsync(new RemoteGraphAnswer()
                {
                    Output = remoteGraphDescription.outputs.Select(r => new RemoteVariableData()
                    {
                        id = r.id.ToString(),
                        value = (r.id + 42).ToString()
                    }).ToList()
                });

            this.completed.AddTriggerOutputListener(CompletedCalled);

            // WHEN
            this.send?.OnTrigger?.Invoke(this.send, null);

            //THEN
            Assert.AreEqual(true, completedCalled);
            foreach (GraphAnchor output in this.remoteGraphNode.Outputs.Skip(3))
            {
                KeyValuePair<ulong, GraphAnchor> kp = this.remoteGraphNode.MapsVariableOutputId.First(kp => kp.Value == output);
                Assert.NotNull(kp.Value);
                Assert.AreEqual(kp.Key + 42, output.Value);
            }
        }

        ///// <summary>
        ///// Given a description with a random name, random input and output,
        ///// when the send input is call and the node receive an answer ,
        ///// then the outputs are set according to the answer
        ///// </summary>
        [Test]
        public void Description_Random_Name_When_Send_Fail(
            [Random(1, 10, 1)] int nameLength,
            [Random(1, 10, 1)] int inputCount,
            [Random(1, 10, 5)] int outputCount)
        => Call_Fail(nameLength, inputCount, outputCount);

        private void Call_Fail(int nameLength, int inputCount, int outputCount)
        {
            // GIVEN
            RemoteGraphDescription remoteGraphDescription = new()
            {
                name = RandomStringGenerator.Generate(nameLength),
                inputs = new(),
                outputs = new()
            };

            for (int i = 0; i < inputCount; i++)
                remoteGraphDescription.inputs.Add(
                    new RemoteVariableDescription
                    {
                        id = 0,
                        name = RandomStringGenerator.Generate(10),
                        type = typeof(int).AssemblyQualifiedName
                    }
                    );

            for (int j = 0; j < outputCount; j++)
                remoteGraphDescription.outputs.Add(
                    new RemoteVariableDescription
                    {
                        id = 0,
                        name = RandomStringGenerator.Generate(10),
                        type = typeof(int).AssemblyQualifiedName
                    }
                    );

            this.descriptionInput?.Trigger(remoteGraphDescription);
            for (int i = 1; i < this.remoteGraphNode.Outputs.Count; i++)
            {
                this.remoteGraphNode.Outputs[i].Id = (ulong)i;
            }

            bool errorCalled = false;

            void ErrorCalled() { errorCalled = true; }

            this.remoteGraphRunnerMock
                .Setup(service => service.ExecuteGraph(It.IsAny<RemoteGraphData>(), It.IsAny<IEnumerable<(string, IFile)>>()))
                .ReturnsAsync(null as RemoteGraphAnswer);

            this.error.AddTriggerOutputListener(ErrorCalled);

            // WHEN
            this.send?.OnTrigger?.Invoke(this.send, null);

            //THEN

            Assert.AreEqual(true, errorCalled);
            Assert.AreEqual("Content is null", this.errorMessage.Value);
        }

        #endregion call
    }
}