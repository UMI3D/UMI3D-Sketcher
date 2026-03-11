using DigitalTwinMaker;
using Intraverse.Common.Logging;
using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Implementation.Controller
{
    /// <summary>
    /// A class to use <see cref="GraphVariable"/> to generate <see cref="Parameter"/>.
    /// </summary>
    public class GraphVariableParametersManager
    {
        #region Fields

        private readonly IGenericLogger logger;

        private readonly IGraphEditorController controller;

        private readonly IParametersManager parametersManager;

        private readonly Dictionary<ulong, (GraphVariable variable, Parameter parameter)> parameters = new();

        public IReadOnlyDictionary<ulong, (GraphVariable variable, Parameter parameter)> Parameters => this.parameters;

        #endregion

        #region Methods

        public GraphVariableParametersManager(IGenericLogger logger, IGraphEditorController controller, IParametersManager parametersManager)
        {
            this.logger = logger;
            this.controller = controller;
            this.parametersManager = parametersManager;
        }

        public void SetVariable(GraphVariable variable)
        {
            if (variable == null)
            {
                throw new ArgumentException("Must not be null", nameof(variable));
            }

            if (this.parameters.ContainsKey(variable.Id))
            {
                if (!variable.IsLaunchParameter) // Delete parameter
                {
                    Parameter parameter = this.parameters[variable.Id].parameter;
                    parameter.callback = null;
                    parameter.update = null;
                    this.parametersManager.RemoveRequiredParameter(parameter);
                    this.parameters.Remove(variable.Id);
                }
                else // Update parameter
                {
                    Parameter parameter = this.parameters[variable.Id].parameter;
                    parameter.name = variable.Name;
                }
            }
            else if (variable.IsLaunchParameter) // Create parameter
            {
                Parameter parameter = new(variable.Name,
                    false,
                    Parameter.ParameterType.String,
                    false,
                    (value) => OnParameterUpdated(variable, value));

                parameter.update += (value) => OnParameterUpdated(variable, value);
                this.parameters.Add(variable.Id, (variable, parameter));
                this.parametersManager.AddRequiredParameter(parameter);
            }
        }

        private void OnParameterUpdated(GraphVariable variable, ParameterValue value)
            => this.controller.GlobalVariableChanged(variable.Id, ObjectSerializer.Deserialize(variable.Type, value.GetValue()));

        public void Reset()
        {
            foreach ((GraphVariable _, Parameter p) in this.parameters.Values)
            {
                this.parametersManager.RemoveRequiredParameter(p);
                p.callback = p.update = null;
            }

            this.parameters.Clear();
        }
    }

    #endregion
}