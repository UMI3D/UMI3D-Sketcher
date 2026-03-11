using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Implementation.Controller.Node.Object.Properties;
using Moq;
using NUnit.Framework;
using System.Linq;
using umi3d.edk;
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

            listenToHoverNode = new(graphControllerMock.Object, loggerMock.Object, umi3dServerMock.Object);

            // inputs
            triggerStartListeningInput = listenToHoverNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == ListenToHoverNode.START_LISTENING_TRIGGER_ANCHOR_LABEL);
            triggerStopListeningInput = listenToHoverNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == ListenToHoverNode.STOP_LISTENING_TRIGGER_ANCHOR_LABEL);

            objectInput = listenToHoverNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == ListenToHoverNode.OBJECT_LISTENED_ANCHOR_LABEL);

            // outputs
            triggerOutput = listenToHoverNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            triggerOutput.AddTriggerOutputListener(() => { wasTriggerOutputCalled = true; });

            triggerOnHoverEnterOutput = listenToHoverNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == ListenToHoverNode.ON_HOVER_ENTER_TRIGGER_OUT_ANCHOR_LABEL);
            triggerOnHoverEnterOutput.AddTriggerOutputListener(() => { wasTriggerOnHoverEnterOutputCalled = true; });

            triggerOnHoverExitOutput = listenToHoverNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == ListenToHoverNode.ON_HOVER_EXIT_TRIGGER_OUT_ANCHOR_LABEL);
            triggerOnHoverExitOutput.AddTriggerOutputListener(() => { wasTriggerOnHoverExitOutputCalled = true; });

            userOutput = listenToHoverNode.Outputs.First(x => x.AnchorType is AnchorType.ValueOut && x.Name == ListenToHoverNode.USER_OUT_ANCHOR_LABEL);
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
            objectInput.Value = asset;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => triggerStartListeningInput.OnTrigger?.Invoke(triggerStartListeningInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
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
            objectInput.Value = asset;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => triggerStartListeningInput.OnTrigger?.Invoke(triggerStartListeningInput, null);



            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);

            Assert.IsTrue(asset.gameObject.TryGetComponent(out UMI3DInteractable interactable));

            Assert.IsFalse(wasTriggerOnHoverEnterOutputCalled);
            interactable.onHoverEnter.Invoke(new HoverEventContent(new(), new()));
            Assert.IsTrue(wasTriggerOnHoverEnterOutputCalled);

            Assert.IsFalse(wasTriggerOnHoverExitOutputCalled);
            interactable.onHoverExit.Invoke(new HoverEventContent(new(), new()));
            Assert.IsTrue(wasTriggerOnHoverExitOutputCalled);

            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);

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
            objectInput.Value = asset;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => triggerStopListeningInput.OnTrigger?.Invoke(triggerStopListeningInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsFalse(wasTriggerOutputCalled);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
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
            objectInput.Value = asset;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // start listening
            triggerStartListeningInput.OnTrigger?.Invoke(triggerStartListeningInput, null);

            objectInput.Value = null;

            wasTriggerOutputCalled = false;
            wasTriggerOnHoverEnterOutputCalled = false;
            wasTriggerOnHoverExitOutputCalled = false;

            // WHEN
            TestDelegate action = () => triggerStopListeningInput.OnTrigger?.Invoke(triggerStopListeningInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsFalse(wasTriggerOutputCalled);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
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
            objectInput.Value = asset;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // start listening
            triggerStartListeningInput.OnTrigger?.Invoke(triggerStartListeningInput, null);

            wasTriggerOutputCalled = false;
            wasTriggerOnHoverEnterOutputCalled = false;
            wasTriggerOnHoverExitOutputCalled = false;

            // WHEN
            TestDelegate action = () => triggerStopListeningInput.OnTrigger?.Invoke(triggerStopListeningInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsFalse(wasTriggerOutputCalled);

            Assert.IsTrue(asset.gameObject.TryGetComponent(out UMI3DInteractable interactable));

            Assert.IsFalse(wasTriggerOnHoverEnterOutputCalled);
            interactable.onHoverEnter.Invoke(new HoverEventContent(new(), new()));
            Assert.IsFalse(wasTriggerOnHoverEnterOutputCalled);

            Assert.IsFalse(wasTriggerOnHoverExitOutputCalled);
            interactable.onHoverExit.Invoke(new HoverEventContent(new(), new()));
            Assert.IsFalse(wasTriggerOnHoverExitOutputCalled);

            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }

        #endregion OnTrigger
    }
}