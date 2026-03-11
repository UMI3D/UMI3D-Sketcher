using DigitalTwinMaker;
using dtm.process.variable;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ProcessVariablesManager
{
    #region Fields

    public static Dictionary<ulong, IAbstractProcessVariable> Variables { get; private set; } = new Dictionary<ulong, IAbstractProcessVariable>();

    #endregion

    public static IAbstractProcessVariable GetProcessVariable(ulong id)
    {
        if (Variables.ContainsKey(id))
            return Variables[id];
        else
            return null;
    }

    public static ProcessScore GetProcessScore(ulong id)
    {
        if (Variables.ContainsKey(id))
            return Variables[id] as ProcessScore;
        else
            return null;
    }

    public static ProcessTimer GetProcessTimer(ulong id)
    {
        if (Variables.ContainsKey(id))
            return Variables[id] as ProcessTimer;
        else
            return null;
    }

    public static void EditVariable(ulong id, ProcessVariableMessage message)
    {
        if (Variables.ContainsKey(id))
        {
            Variables[id].ReceiveMessage(message);
        }
        else
        {
            Console.LogError("Impossible to edit process variable because no variable found with id " + id, LOG_SEVERITY.High);
        }
    }

    public static void RegisterProcessVariable(IAbstractProcessVariable variable)
    {
        if (Variables.ContainsKey(variable.Id))
        {
            Debug.LogError("Impossible to register variable with id " + variable.Id + " because another one already exists with this id");
        }
        else
        {
            Variables.Add(variable.Id, variable);
        }
    }

    public static void DeleteProcessVariable(ulong id)
    {
        if (!Variables.ContainsKey(id))
        {
            Debug.LogError("Impossible to delete variable " + id + " because it does not exist for the manager");
        }
        else
        {
            Variables[id].Delete();
        }
    }

    /// <summary>
    /// Clears all <see cref="AbstractProcessVariable{T}"/> of the project.
    /// </summary>
    public static void Clear()
    {
        foreach (IAbstractProcessVariable variable in Variables.Values.ToArray())
            variable.Delete();
        Variables.Clear();
    }

    /// <summary>
    /// Generates a unique id for a <see cref="AbstractProcessVariable{T}"/>.
    /// </summary>
    /// <returns></returns>
    public static ulong GenerateProcessVariableID()
    {
        ulong value = dtm.graph.GraphGeneratorId.LongRandom(100010);
        var currentIds = Variables.Keys.ToList();
        while (currentIds.Contains(value)) value = dtm.graph.GraphGeneratorId.LongRandom(100010);
        return value;
    }
}

