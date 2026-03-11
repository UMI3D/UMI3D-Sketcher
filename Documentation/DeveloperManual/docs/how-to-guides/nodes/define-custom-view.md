# Custom View

To create a custom view for your node, you have to declare it in your controller :

```cs
protected override void DefineNode()
{
     this.Node.CustomViewType = "NameOfYourCustomViewClass";
}
```
This property can not be changed at runtime.

Your class name must be complete, it must contain namespace and assembly name. To get all this information you can use Type.AssemblyQualifiedType like this :

```cs
protected override void DefineNode()
{
     this.Node.CustomViewType = typeof(MyCustomNodeView).AssemblyQualifiedName;
}
```

Your custom view class must inherits from `GraphNodeElement`.