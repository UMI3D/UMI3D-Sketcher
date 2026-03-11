using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;

namespace DigitalTwinMaker.Inspector
{
    public interface IHierarchySearchStrategy
    {
        public void Search(string search, CustomHierarchy hierarchy, IEnumerable<AssetGraphPanel> panels);

        public string SearchTag();
    }

    /// <summary>
    /// Search <see cref="AssetGraphPanel"/> by their component type names.
    /// </summary>
    public class SearchByComponentStrategy : IHierarchySearchStrategy
    {
        public void Search(string search, CustomHierarchy hierarchy, IEnumerable<AssetGraphPanel> panels)
        {
            if (search.StartsWith(SearchTag()))
                search = search[SearchTag().Length..];

            foreach (AssetGraphPanel panel in panels)
            {
                foreach (Scene.AbstractComponent component in panel.Components.Values)
                {
                    if (System.Text.RegularExpressions.Regex.IsMatch(component.GetType().ToString(), search, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        //currentCustomHierarchyAssetsDisplayed.Add(panel);
                        hierarchy.root.AddChild(new AssetHierarchyNode(hierarchy, panel));
                        break;
                    }
                }
            }
        }

        public string SearchTag() => "component:";
    }

    /// <summary>
    /// Search <see cref="AssetGraphPanel"/> by their operation names.
    /// </summary>
    public class SearchByOperationStrategy : IHierarchySearchStrategy
    {
        public void Search(string search, CustomHierarchy hierarchy, IEnumerable<AssetGraphPanel> panels)
        {
            if (search.StartsWith(SearchTag()))
                search = search[SearchTag().Length..];

            foreach (AssetGraphPanel panel in panels)
            {
                foreach (AbstractComponentMessage componentInfo in panel.Components.Values.Select(c => c.GetInformation()).Where(info => info is InformationManipulationMessage))
                {
                    bool found = false;
                    foreach (InformationManipulationOperationMessage operation in (componentInfo as InformationManipulationMessage).operations)
                    {
                        if (System.Text.RegularExpressions.Regex.IsMatch(operation.name, search, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                        {
                            //currentCustomHierarchyAssetsDisplayed.Add(panel);
                            hierarchy.root.AddChild(new AssetHierarchyNode(hierarchy, panel));
                            found = true;
                            break;
                        }
                    }

                    if (found)
                        break;
                }
            }
        }

        public string SearchTag() => "operation:";
    }

    /// <summary>
    /// Search <see cref="AssetGraphPanel"/> by their names.
    /// </summary>
    public class SearchByName : IHierarchySearchStrategy
    {
        public void Search(string search, CustomHierarchy hierarchy, IEnumerable<AssetGraphPanel> panels)
        {
            foreach (AssetGraphPanel panel in panels)
            {
                if (System.Text.RegularExpressions.Regex.IsMatch(panel.GetName(), search, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                {
                    hierarchy.root.AddChild(new AssetHierarchyNode(hierarchy, panel));
                }
            }
        }

        public string SearchTag() => string.Empty;
    }
}