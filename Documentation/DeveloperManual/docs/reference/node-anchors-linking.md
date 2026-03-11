# Node Anchors Linking

Here are the rules governing the creation of links between two node anchors named `from` and `to`.
These rules are used if both anchors do not define `GraphAnchor.canLink` or if theirs methods return null.

Required :

- `from` and `to` must be not null
- `from.AnchorType` must be `AnchorType.ValueOut` and `to.AnchorType` must be `AnchorType.ValueIn`
 OR `from.AnchorType` must be `AnchorType.TriggerOu`t and `to.AnchorType` must be AnchorType.TriggerIn
- `from.Type` and `to.Type` must be not null

Then one of these condition must be true :

- `from.Type` is `to.Type` or a subclass of it
- it exists a `GraphObjectConverterModule` [that can convert](graph-object-converter.md) `from.Type` to `to.Type`,
- `from.Type` is an `IEnumerable` of `to.Type` or vice versa.
