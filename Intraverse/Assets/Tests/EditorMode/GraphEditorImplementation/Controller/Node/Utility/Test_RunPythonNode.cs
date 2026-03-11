using DigitalTwinMaker;
using Intraverse.Common.Services;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Utility;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Utility
{
    [TestFixture, TestOf(typeof(RunPythonNode))]
    public class Test_RunPythonNode : AbstractIntraverseNodeTester
    {
        private RunPythonNode node;

        private GraphAnchor triggerInAnchor;
        private GraphAnchor scriptAnchor;
        private GraphAnchor triggerOutAnchor;

        private bool wasTriggerOutputCalled;

        private Mock<IPythonRunner> pythonRunnerMock;
        private Mock<IProxyConfiguration> serviceConfigurationServiceMock;
        private Mock<IUserTokenService> userTokenServiceMock;
        private Mock<IApiKeyService> apiKeyServiceMock;

        public override void SetUp()
        {
            base.SetUp();

            this.pythonRunnerMock = new();
            this.serviceConfigurationServiceMock = new();
            this.userTokenServiceMock = new();

            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IPythonRunner))).Returns(this.pythonRunnerMock.Object);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IUserTokenService))).Returns(this.userTokenServiceMock.Object);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IProxyConfiguration))).Returns(this.serviceConfigurationServiceMock.Object);

            this.node = new RunPythonNode(this.graphControllerMock.Object);

            this.triggerInAnchor = this.node.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == string.Empty);
            this.scriptAnchor = this.node.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == RunPythonNode.SCRIPT_ANCHOR_LABEL);
            this.triggerOutAnchor = this.node.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == string.Empty);
            this.triggerOutAnchor.AddTriggerOutputListener(() => { this.wasTriggerOutputCalled = true; });
        }

        [Test]
        public void IsOnlyFunctions_JulienScript()
        {
            string script = "\"\"\"\r\nNœud CollabToKB_Local - Récupère les fichiers JSON d'un dossier local et les transforme en Metadata.\r\n\r\nCe nœud :\r\n1. Instancie IntraverseService avec les paramètres fournis (uniquement user_token)\r\n2. Lit les fichiers JSON depuis un dossier local\r\n3. Pour chaque fichier (collaborator) :\r\n   - Crée un AddonData avec tag \"collaborator\"\r\n   - Crée des AddonData pour les skills (tag \"skill\") en évitant les doublons\r\n   - Crée des AddonData pour les projets (tag \"experience\")\r\n   - Crée des Edges pour les relations collaborator -> skill et collaborator -> experience\r\n\"\"\"\r\nfrom typing import List, Dict, Any, Optional, Tuple\r\nimport asyncio\r\nimport json\r\nimport os\r\nfrom connectors.intraverse_service import IntraverseService\r\nfrom connectors.metadata.models.addon_data import AddonData\r\nfrom connectors.metadata.models.graph_edge import GraphEdge\r\n\r\n\r\nasync def CollabToKB_Local(\r\n    proxy_url: str,\r\n    metadata_url: str,\r\n    portal_url: str,\r\n    user_token: str,\r\n    local_folder_path: str,\r\n    kb_id: str,\r\n    api_key: Optional[str] = None\r\n) -> Tuple[bool, int, int, List[str]]:\r\n    pass";
            Assert.IsTrue(this.node.IsOnlyFunctions(script));
        }

        [Test]
        public void IsOnlyFunctions_NonFunctionScript()
        {
            string script = "print('Hello World')";
            Assert.IsFalse(this.node.IsOnlyFunctions(script));
        }

        [Test]
        public void IsOnlyFunctions_EmptyScript()
        {
            string script = "";
            Assert.IsFalse(this.node.IsOnlyFunctions(script));
        }

        [Test]
        public void IsOnlyFunctions_MultipleFunctions()
        {
            string script = @"
def a():
    pass
def b():
    pass
";
            Assert.IsTrue(this.node.IsOnlyFunctions(script));
        }

        [Test]
        public void IsOnlyFunctions_FunctionWithCodeOutside()
        {
            string script = @"
def a():
    pass
print('outside')
";
            Assert.IsFalse(this.node.IsOnlyFunctions(script));
        }

        [Test]
        public void IsOnlyFunctions_FunctionWithInLineCode()
        {
            string script = @"
def a(): print('outside')
";
            Assert.IsTrue(this.node.IsOnlyFunctions(script));
        }

        // Assign python
        [Test]
        public void OnAssignScript()
        {
            // GIVEN
            string script = "print(\"test\")";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) => { });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);

            // THEN
            Assert.AreEqual(script, this.scriptAnchor.Value);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // Execute simple python
        [Test]
        public void OnTriggerSimplePython()
        {
            // GIVEN
            string script = "print(\"test\")";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) => { });
            this.pythonRunnerMock.Setup(p => p.Run(script, It.IsAny<List<object>>()))
                .Returns((string script, List<object> args) => { return new(); });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);
            this.triggerInAnchor.OnTrigger?.Invoke(this.triggerInAnchor, null);

            // THEN
            Assert.IsTrue(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // Execute simple python function
        [Test]
        public void OnTriggerSimpleFunction()
        {
            // GIVEN
            string script = "def f(): print(\"test\")";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) => { });
            this.pythonRunnerMock.Setup(p => p.Run(script, It.IsAny<List<object>>()))
                .Returns((string script, List<object> args) => { return new(); });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);
            this.triggerInAnchor.OnTrigger?.Invoke(this.triggerInAnchor, null);

            // THEN
            Assert.IsTrue(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }

        // Assign one parametter
        [Test]
        public void OnAssignFunctionWithOneParameter()
        {
            // GIVEN
            string script = "def f(p : int): print(p)";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    inParams.Add(("p", typeof(int)));
                });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);

            // THEN
            Assert.AreEqual(3, this.node.Inputs.Count); // trigger + script + 1 parameter
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // Execute python function with a parameter
        [Test]
        public void OnTriggerFunctionWithOneParameter()
        {
            // GIVEN
            string script = "def f(p : int): print(p)";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    inParams.Add(("p", typeof(int)));
                });
            this.pythonRunnerMock.Setup(p => p.Run(script, It.IsAny<List<object>>()))
                .Returns((string script, List<object> args) => { return new(); });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);
            this.triggerInAnchor.OnTrigger?.Invoke(this.triggerInAnchor, null);

            // THEN
            Assert.IsTrue(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // Assign multiple parameters
        [Test]
        public void OnAssignFunctionWithMultipleParameters()
        {
            // GIVEN
            string script = "def f(p : int, a : str): print(p)";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    inParams.Add(("p", typeof(int)));
                    inParams.Add(("a", typeof(string)));
                });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);

            // THEN
            Assert.AreEqual(4, this.node.Inputs.Count); // trigger + script + 2 parameter
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // Execute python function with parameters
        [Test]
        public void OnTriggerFunctionWithMultipleParameters()
        {
            // GIVEN
            string script = "def f(p : int, a : int): p + a";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    inParams.Add(("p", typeof(int)));
                    inParams.Add(("a", typeof(int)));
                });
            this.pythonRunnerMock.Setup(p => p.Run(script, It.IsAny<List<object>>()))
                .Returns((string script, List<object> args) => { return new(); });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);
            this.triggerInAnchor.OnTrigger?.Invoke(this.triggerInAnchor, null);

            // THEN
            Assert.IsTrue(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // From on input to multiple
        [Test]
        public void OnAddingParameters()
        {
            // GIVEN
            string script = "def f(p : int): print(p)";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    inParams.Add(("p", typeof(int)));
                });
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);
            UnityEngine.Debug.Log(this.node.Inputs.Count);
            UnityEngine.Debug.Log(this.node.IsOnlyFunctions(script));
            foreach (GraphAnchor i in this.node.Inputs)
            {
                UnityEngine.Debug.Log(i.Name);
            }

            Assert.AreEqual(3, this.node.Inputs.Count);

            string script2 = "def f(p : int, a : str): print(p)";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script2, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script2, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    inParams.Add(("p", typeof(int)));
                    inParams.Add(("a", typeof(string)));
                });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script2);

            // THEN
            Assert.AreEqual(4, this.node.Inputs.Count);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // From multiple input to one
        [Test]
        public void OnReducingParameters()
        {
            // GIVEN
            string script = "def f(p : int, a : str): print(p)";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    inParams.Add(("p", typeof(int)));
                    inParams.Add(("a", typeof(string)));
                });
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);
            Assert.AreEqual(4, this.node.Inputs.Count);
            string script2 = "def f(p : int): print(p)";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script2, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script2, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    inParams.Add(("p", typeof(int)));
                });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script2);

            // THEN
            Assert.AreEqual(3, this.node.Inputs.Count);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // Verify parameters Types
        [Test]
        public void VerifyParametersTypes()
        {
            // GIVEN
            string script = "def f(p : int, a : str, b : bool, c : float): print(p)";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    inParams.Add(("p", typeof(int)));
                    inParams.Add(("a", typeof(string)));
                    inParams.Add(("b", typeof(bool)));
                    inParams.Add(("c", typeof(float)));
                });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);

            // THEN
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, this.node.Inputs[2].Type);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, this.node.Inputs[3].Type);
            Assert.AreEqual(typeof(bool).AssemblyQualifiedName, this.node.Inputs[4].Type);
            Assert.AreEqual(typeof(float).AssemblyQualifiedName, this.node.Inputs[5].Type);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }

        // Assign one return value
        [Test]
        public void OnAssignFunctionWithOneReturnValue()
        {
            // GIVEN
            string script = "def f() -> int: return 5";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    outParams.Add(("Result", typeof(int)));
                });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);

            // THEN
            Assert.AreEqual(2, this.node.Outputs.Count); // trigger + 1 return value
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // Execute python function and get a return value
        [Test]
        public void OnTriggerFunctionWithOneReturnValue()
        {
            // GIVEN
            string script = "def f() -> int: return 5";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    outParams.Add(("Result", typeof(int)));
                });
            this.pythonRunnerMock.Setup(p => p.Run(script, It.IsAny<List<object>>()))
                .Returns((string script, List<object> args) => { return new() { 5 }; });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);
            this.triggerInAnchor.OnTrigger?.Invoke(this.triggerInAnchor, null);

            // THEN
            Assert.AreEqual(5, this.node.Outputs[1].Value);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // Assign multiple return values
        [Test]
        public void OnAssignFunctionWithMultipleReturnValue()
        {
            // GIVEN
            string script = @"from typing import Tuple
def f() -> Tuple[int, int]: return 5, 3";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    outParams.Add(("Result1", typeof(int)));
                    outParams.Add(("Result2", typeof(int)));
                });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);

            // THEN
            Assert.AreEqual(3, this.node.Outputs.Count); // trigger + 2 return value
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // Execute python function and get return values
        [Test]
        public void OnTriggerFunctionWithMultipleReturnValue()
        {
            // GIVEN
            string script = @"from typing import Tuple
def f() -> Tuple[int, int]: return 5, 3";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    outParams.Add(("Result1", typeof(int)));
                    outParams.Add(("Result2", typeof(int)));
                });
            this.pythonRunnerMock.Setup(p => p.Run(script, It.IsAny<List<object>>()))
                .Returns((string script, List<object> args) => { return new() { 5, 3 }; });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);
            this.triggerInAnchor.OnTrigger?.Invoke(this.triggerInAnchor, null);

            // THEN
            Assert.AreEqual(5, this.node.Outputs[1].Value);
            Assert.AreEqual(3, this.node.Outputs[2].Value);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // From one output to multiple
        [Test]
        public void OnAddingReturnValue()
        {
            // GIVEN
            string script = "def f() -> int: return 5";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    outParams.Add(("Result", typeof(int)));
                });
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);
            Assert.AreEqual(2, this.node.Outputs.Count);
            string script2 = @"from typing import Tuple
def f() -> Tuple[int, int]: return 5, 3";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script2, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script2, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    outParams.Add(("Result1", typeof(int)));
                    outParams.Add(("Result2", typeof(int)));
                });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script2);

            // THEN
            Assert.AreEqual(3, this.node.Outputs.Count);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // From multiple output to one
        [Test]
        public void OnReducingReturnValue()
        {
            // GIVEN
            string script = @"from typing import Tuple
def f() -> Tuple[int, int]: return 5, 3";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    outParams.Add(("Result1", typeof(int)));
                    outParams.Add(("Result2", typeof(int)));
                });
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);
            Assert.AreEqual(3, this.node.Outputs.Count);
            string script2 = "def f() -> int: return 5";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script2, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script2, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    outParams.Add(("Result", typeof(int)));
                });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script2);

            // THEN
            Assert.AreEqual(2, this.node.Outputs.Count);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }
        // Verify return values Types
        [Test]
        public void VerifyReturnValuesTypes()
        {
            // GIVEN
            string script = @"from typing import Tuple
def f() -> Tuple[int, str, bool, float]: return 5, ""hello"", True, 3.14";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    outParams.Add(("Result1", typeof(int)));
                    outParams.Add(("Result2", typeof(string)));
                    outParams.Add(("Result3", typeof(bool)));
                    outParams.Add(("Result4", typeof(float)));
                });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);

            // THEN
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, this.node.Outputs[1].Type);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, this.node.Outputs[2].Type);
            Assert.AreEqual(typeof(bool).AssemblyQualifiedName, this.node.Outputs[3].Type);
            Assert.AreEqual(typeof(float).AssemblyQualifiedName, this.node.Outputs[4].Type);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }

        // Send a variable and get it after
        [Test]
        public void SetAndGetVariable()
        {
            // GIVEN
            string script = "def f(i : int) -> int: return i";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) =>
                {
                    inParams.Add(("i", typeof(int)));
                    outParams.Add(("Result", typeof(int)));
                });
            int value = 4;
            this.pythonRunnerMock.Setup(p => p.Run(script, It.IsAny<List<object>>()))
                .Returns((string script, List<object> args) => { return args; });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);
            this.node.Inputs[2].OnTrigger?.Invoke(this.node.Inputs[2], value);
            this.triggerInAnchor.OnTrigger?.Invoke(this.triggerInAnchor, null);

            // THEN
            Assert.AreEqual(value, this.node.Outputs[1].Value);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }

        // Throw exeption when writing bad script
        [Test]
        public void OnBadAssignThrowExeption()
        {
            // GIVEN
            string script = "def f(qqqq : qqqq): qqqqq";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(script, It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) => { throw new PythonRunnerException(""); });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);

            // THEN
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }
        // Throw exeption when executing bad script
        [Test]
        public void OnBadTriggerThrowExeption()
        {
            // GIVEN
            string script = "def f(qqqq : qqqq): qqqqq";
            this.pythonRunnerMock.Setup(p => p.GetFunctionParameters(It.IsAny<string>(), It.IsAny<List<(string, Type)>>(), It.IsAny<List<(string, Type)>>()))
                .Callback((string script, List<(string, Type)> inParams, List<(string, Type)> outParams) => { throw new PythonRunnerException(""); });
            this.pythonRunnerMock.Setup(p => p.Run(It.IsAny<string>(), It.IsAny<List<object>>()))
                .Callback((string script, List<object> args) => { throw new PythonRunnerException(""); });

            // WHEN
            this.scriptAnchor.OnTrigger?.Invoke(this.scriptAnchor, script);
            this.triggerInAnchor.OnTrigger?.Invoke(this.triggerInAnchor, null);

            // THEN
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Exactly(2));
        }
    }
}