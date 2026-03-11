using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Implementation.Controller.Node.Object.Properties;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Linq;
using umi3d.edk.interaction;
using UnityEngine;
using static umi3d.edk.interaction.UMI3DInteractable;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Properties
{
    [TestFixture, TestOf(typeof(ListenToHoverNode))]
    public class ListenToHoverNode_Test : AbstractUMI3DBusinessNodeTest
    {
        private ListenToHoverNode listenToHoverNode;

        private GraphAnchor triggerStartListeningInput;
        private GraphAnchor triggerStopListeningInput;
        private GraphAnchor objectInput;

        private GraphAnchor triggerOutput;
        private bool wasTriggerOutputCalled;

        private GraphAnchor triggerOnHoverEnterOutput;
        private bool wasTriggerOnHoverEnterOutputCalled;

        private GraphAnchor triggerOnHoverExitOutput;
        private bool wasTriggerOnHoverExitOutputCalled;

        private GraphAnchor userOutput;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();

            this.listenToHoverNode = new(this.graphControllerMock.Object, this.loggerMock.Object, this.umi3dServerMock.Object);

            // inputs
            this.triggerStartListeningInput = this.listenToHoverNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == ListenToHoverNode.START_LISTENING_TRIGGER_ANCHOR_LABEL);
            this.triggerStopListeningInput = this.listenToHoverNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == ListenToHoverNode.STOP_LISTENING_TRIGGER_ANCHOR_LABEL);

            this.objectInput = this.listenToHoverNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == ListenToHoverNode.OBJECT_LISTENED_ANCHOR_LABEL);

            // outputs
            this.triggerOutput = this.listenToHoverNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            this.triggerOutput.AddTriggerOutputListener(() => { this.wasTriggerOutputCalled = true; });

            this.triggerOnHoverEnterOutput = this.listenToHoverNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == ListenToHoverNode.ON_HOVER_ENTER_TRIGGER_OUT_ANCHOR_LABEL);
            this.triggerOnHoverEnterOutput.AddTriggerOutputListener(() => { this.wasTriggerOnHoverEnterOutputCalled = true; });

            this.triggerOnHoverExitOutput = this.listenToHoverNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == ListenToHoverNode.ON_HOVER_EXIT_TRIGGER_OUT_ANCHOR_LABEL);
            this.triggerOnHoverExitOutput.AddTriggerOutputListener(() => { this.wasTriggerOnHoverExitOutputCalled = true; });

            this.userOutput = this.listenToHoverNode.Outputs.First(x => x.AnchorType is AnchorType.ValueOut && x.Name == ListenToHoverNode.USER_OUT_ANCHOR_LABEL);
        }

        #endregion Setup

        #region OnTrigger

        /// <summary>
        /// Given a null object as input,
        /// when the node is trigged to start to listen to hover,
        /// then node is skipped, a message is logged and output listeners are called.
        /// </summary>
        [Test]
        public void OnTriggerStartListening_NullObject()
        {
            // GIVEN
            AbstractAsset asset = null;
            this.objectInput.Value = asset;

            this.loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => this.triggerStartListeningInput.OnTrigger?.Invoke(this.triggerStartListeningInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
        }

        /// <summary>
        /// Given valid inputs,
        /// when the node is trigged to start to listen to hover,
        /// then an interactable is created or got and listeners are added to it.
        /// </summary>
        [Test]
        public void OnTriggerStartListening()
        {
            // GIVEN
            AbstractAsset asset = new GameObject("Mock asset").AddComponent<TwinAsset>();
            this.objectInput.Value = asset;

            this.loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => this.triggerStartListeningInput.OnTrigger?.Invoke(this.triggerStartListeningInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);

            Assert.IsTrue(asset.gameObject.TryGetComponent(out UMI3DInteractable interactable));

            Assert.IsFalse(this.wasTriggerOnHoverEnterOutputCalled);
            interactable.onHoverEnter.Invoke(new HoverEventContent(new(), new()));
            Assert.IsTrue(this.wasTriggerOnHoverEnterOutputCalled);

            Assert.IsFalse(this.wasTriggerOnHoverExitOutputCalled);
            interactable.onHoverExit.Invoke(new HoverEventContent(new(), new()));
            Assert.IsTrue(this.wasTriggerOnHoverExitOutputCalled);

            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);

            // teardown
            UnityEngine.Object.DestroyImmediate(asset);
        }

        /// <summary>
        /// Given a null object as input and that the node is not listening,
        /// when the node is trigged to stop to listen to hover,
        /// then nothing is done.
        /// </summary>
        [Test]
        public void OnTriggerStopListening_NotListening_NullObject()
        {
            // GIVEN
            AbstractAsset asset = null;
            this.objectInput.Value = asset;

            this.loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => this.triggerStopListeningInput.OnTrigger?.Invoke(this.triggerStopListeningInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsFalse(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }

        /// <summary>
        /// Given a null object as input and that the node is listening,
        /// when the node is trigged to stop to listen to hover,
        /// then node is skipped, a message is logged and output listeners are not called.
        /// </summary>
        [Test]
        public void OnTriggerStopListening_NullObject()
        {
            // GIVEN
            AbstractAsset asset = new GameObject("Mock asset").AddComponent<TwinAsset>();
            this.objectInput.Value = asset;

            this.loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // start listening
            this.triggerStartListeningInput.OnTrigger?.Invoke(this.triggerStartListeningInput, null);

            this.objectInput.Value = null;

            this.wasTriggerOutputCalled = false;
            this.wasTriggerOnHoverEnterOutputCalled = false;
            this.wasTriggerOnHoverExitOutputCalled = false;

            // WHEN
            TestDelegate action = () => this.triggerStopListeningInput.OnTrigger?.Invoke(this.triggerStopListeningInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsFalse(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
        }

        /// <summary>
        /// Given a valid inputs and that the node is listening,
        /// when the node is trigged to stop to listen to hover,
        /// then node stops to listen to interactable events and output listeners are not called.
        /// </summary>
        [Test]
        public void OnTriggerStopListening()
        {
            // GIVEN
            AbstractAsset asset = new GameObject("Mock asset").AddComponent<TwinAsset>();
            this.objectInput.Value = asset;

            this.loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // start listening
            this.triggerStartListeningInput.OnTrigger?.Invoke(this.triggerStartListeningInput, null);

            this.wasTriggerOutputCalled = false;
            this.wasTriggerOnHoverEnterOutputCalled = false;
            this.wasTriggerOnHoverExitOutputCalled = false;

            // WHEN
            TestDelegate action = () => this.triggerStopListeningInput.OnTrigger?.Invoke(this.triggerStopListeningInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsFalse(this.wasTriggerOutputCalled);

            Assert.IsTrue(asset.gameObject.TryGetComponent(out UMI3DInteractable interactable));

            Assert.IsFalse(this.wasTriggerOnHoverEnterOutputCalled);
            interactable.onHoverEnter.Invoke(new HoverEventContent(new(), new()));
            Assert.IsFalse(this.wasTriggerOnHoverEnterOutputCalled);

            Assert.IsFalse(this.wasTriggerOnHoverExitOutputCalled);
            interactable.onHoverExit.Invoke(new HoverEventContent(new(), new()));
            Assert.IsFalse(this.wasTriggerOnHoverExitOutputCalled);

            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }

        #endregion OnTrigger
    }
}