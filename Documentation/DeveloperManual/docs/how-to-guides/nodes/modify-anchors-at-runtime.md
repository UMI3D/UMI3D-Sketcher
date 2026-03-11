# Modify anchors at runtime

## Anchor properties

It's possible to change anchor properties at runtime :

```cs
GraphAnchor input = this.Inputs[2];

input.ValueInteractable = false;
input.ValueDisplayed = false;
input.Type = typeof(int).AssemblyQualifiedName;
input.Name = "Int";

// 2. Node responsibility to delete input.Links if required (optional)
foreach (GraphLink link in input.Links)
{
    GraphAnchor from = this.GraphController.Entities.GetEntity<GraphAnchor>(link.From),
        to = this.GraphController.Entities.GetEntity<GraphAnchor>(link.To);
    if (!GraphObjectConverter.CanCreateLink(from, to))
        this.GraphControllerController.DeleteLink(this.GraphController.Graph.Id, link.Id);
}

// 3. Notify view
NotifyViewSetEntity(input);
```

In this example, we change third input properties : it's no longer interactable, value is no longer displayed and its type changes to integer.
We also delete links which are no longer compatible.

## Number of inputs/outputs

This is an example showing how to change the number of outputs :

``` cs
private void SetOutputCount(int nbOfOutputs)
{
    // Update number of outputs
    List<GraphAnchor> newOutputs = new();

    // 1. Use already created output or create new ones.
    for (int i = 0; i < nbOfOutputs; i++)
    {
        if (i < this.Outputs.Count)
        {
            newOutputs.Add(this.Outputs[i]);
        }
        else
        {
            GraphAnchor newAnchor = CreateTriggerOutAnchor(i.ToString()).Build();
            newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);
            newOutputs.Add(newAnchor);
        }
    }

    // 2. If required delete useless anchors and links associated to them.
    for (int i = val; i < this.Outputs.Count; i++)
    {
        foreach (GraphLink link in this.Outputs[i].Links.ToArray())
        {
            this.GraphControllerController.DeleteLink(this.GraphController.Graph.Id, link.Id);
        }

        if (this.Outputs[i].Id != 0)
            this.GraphController.Unregister(this.Outputs[i].Id);
    }

    // 3. Update model
    this.InternalOutputs = newOutputs;

    // 4. Notify view
    NotifyViewSetEntity(this.Node);
}
```
