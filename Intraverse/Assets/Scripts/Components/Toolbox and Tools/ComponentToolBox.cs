using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;
using UnityEngine.Events;

public abstract class ComponentToolBox : AbstractComponent
{
    private readonly List<ComponentToolBoxItem> items = new List<ComponentToolBoxItem>();

    private readonly Dictionary<ComponentToolBoxItem, AbstractInteraction> selectInteractions = new Dictionary<ComponentToolBoxItem, AbstractInteraction>();

    /// <summary>
    /// Stores selected objects by users.
    /// </summary>
    private readonly Dictionary<UMI3DCollaborationUser, HashSet<AbstractAsset>> itemsSelected = new Dictionary<UMI3DCollaborationUser, HashSet<AbstractAsset>>();

    private readonly Dictionary<int, EditionToolbox> toolboxes = new Dictionary<int, EditionToolbox>();
    private readonly List<int> orderToolboxes = new List<int>();

    private Toolbox toolbox = null;
    private GlobalTool tool = null;

    private bool isDefaultSelection = true;
    private bool isDefaultCustomTool = false;
    private EditionTool defaultTool = null;
    private bool isFlat = false;

    //protected bool isDefaultToolbox = true;

    private readonly Dictionary<UMI3DUser, EditionTool> currentUsedToolForUser = new Dictionary<UMI3DUser, EditionTool>();

    private Color selfHighlightColor = Color.blue;

    private Color othersHighlightColor = Color.green;
    private MaterialOverrider selfHighlightMaterial = null;
    private MaterialOverrider othersHighlightMaterial = null;

    protected int idGenerator = 0;

    public OnSelectionChanged OnSelectionChanged = new OnSelectionChanged();

    private readonly HashSet<UMI3DUser> onSelectionChangedSuscribers = new HashSet<UMI3DUser>();

    public ComponentToolBox()
    {

    }

    #region Before/At Initialisation

    public override void Init()
    {
        base.Init();
    }

    public override IEnumerable<AbstractComponent> GetDependencies()
    {
        return new List<AbstractComponent>();
    }

    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
    }

    public override bool CanBeAddedTo(IComponentCollection collection)
    {
        return (GetSingleton() == null);
    }

    #endregion

    #region Value/DataEntry/DataSource

    public override void OnValueChange()
    {

    }

    public override void OnDataEntryChange(DataEntry entry)
    {

    }

    public override void OnDataSourceRemovedFromParents(DataSource dataSource)
    {

    }

    public override void OnDataEntryDeleted(DataEntry entry)
    {

    }

    #endregion

    #region On Component Deleted

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        SetSingleton(null);

        transaction.AddIfNotNull(UnselectAll());
        itemsSelected.Clear();

        foreach (EditionToolbox toolbox in toolboxes.Values)
            transaction.AddIfNotNull(UnsetToolbox(toolbox));

        foreach (UMI3DUser user in UMI3DServer.Instance.Users())
        {
            if (currentUsedToolForUser.TryGetValue(user, out EditionTool et))
            {
                if (et == null)
                    transaction.AddIfNotNull(RemoveDefaultSelectionOnAllItem(user));
                else
                    transaction.AddIfNotNull(UndeployTool(et, user, false));
            }
        }

        if (isFlat)
        {
            //TransactionManager.Add(tool.GetDeleteEntity(), true, 0);

            RemoveUMI3DTool(tool);
            tool = null;
        }
        else
        {
            transaction.AddIfNotNull(toolbox.GetDeleteEntity());

            RemoveUMI3DToolbox(toolbox);
            toolbox = null;
        }
        UMI3DCollaborationServer.Instance.OnUserJoin.RemoveListener(OnUserJoin);
        UMI3DCollaborationServer.Instance.OnUserActive.RemoveListener(OnUserActive);
        UMI3DCollaborationServer.Instance.OnUserLeave.RemoveListener(OnUserLeave);
    }

    #endregion

    #region Setup

    public void OnUserJoin(UMI3DUser user)
    {
        var u = user as UMI3DCollaborationUser;
        if (u != null)
        {
            if (!itemsSelected.ContainsKey(u))
            {
                itemsSelected.Add(u, new HashSet<AbstractAsset>());
            }
            else
            {
                Debug.LogError("Internal error");
            }
        }
        else
        {
            Console.Log("Error : User is not a Collaboration User. Call an UMI3D Expert.", LOG_SEVERITY.High);
        }

    }

    public void OnUserActive(UMI3DUser user)
    {
        Transaction transaction = TransactionHelper.Create(true);

        if (isDefaultCustomTool)
            transaction.AddIfNotNull(DeployTool(defaultTool, user));
        else if (isDefaultSelection)
            transaction.AddIfNotNull(SetDefaultSelectionOnAllItem(user));

        TransactionHelper.Dispatch(transaction);
    }

    public void OnUserLeave(UMI3DUser user)
    {
        Transaction transaction = TransactionHelper.Create(true);

        if (currentUsedToolForUser.TryGetValue(user, out EditionTool et))
        {
            if (et != null)
                transaction.AddIfNotNull(UndeployTool(et, user, false));
            else
                transaction.AddIfNotNull(RemoveDefaultSelectionOnAllItem(user));
        }

        transaction.AddIfNotNull(UnselectAll(user as UMI3DCollaborationUser));
        itemsSelected.Remove(user as UMI3DCollaborationUser);

        TransactionHelper.Dispatch(transaction);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        SetSingleton(this);

        Transaction transaction = TransactionHelper.Create(true);

        foreach (AbstractComponent component in TwinPlayer.Instance.GetAllComponents())
        {
            if (component.GetType() == GetToolBoxItemType())
                transaction.AddIfNotNull((component as ComponentToolBoxItem).OnToolBoxAdded(this));
        }

        toolbox = AddUMI3DToolbox<Toolbox>();
        toolbox.Display.name = GetMenuName();

        transaction.AddIfNotNull(toolbox.GetLoadEntity());

        TransactionHelper.Dispatch(transaction);

        foreach (UMI3DCollaborationUser user in UMI3DServer.Instance.Users())
            itemsSelected.Add(user, new HashSet<AbstractAsset>());

        UMI3DCollaborationServer.Instance.OnUserJoin.AddListener(OnUserJoin);
        UMI3DCollaborationServer.Instance.OnUserActive.AddListener(OnUserActive);
        UMI3DCollaborationServer.Instance.OnUserLeave.AddListener(OnUserLeave);
    }

    #endregion

    #region Public Accessibility

    public int GetNewId()
    {
        return idGenerator++;
    }

    public abstract ComponentToolBox GetSingleton();

    public abstract void SetSingleton(ComponentToolBox toolBox);

    public abstract System.Type GetToolBoxItemType();

    public abstract string GetMenuName();

    public T AddUMI3DInteraction<T>(ComponentToolBoxItem item = null) where T : AbstractInteraction
    {
        return ((item == null) ? collection as AbstractAsset : item.GetAsset()).gameObject.AddComponent<T>();
    }

    public void RemoveUMI3DInteraction(AbstractInteraction interaction, ComponentToolBoxItem item = null)
    {
        Object.Destroy(interaction);
    }

    public T AddUMI3DToolbox<T>() where T : Toolbox
    {
        T toolbox = (collection as AbstractAsset).gameObject.AddComponent<T>();

        return toolbox;
    }

    public void RemoveUMI3DToolbox(Toolbox toolbox)
    {
        Object.Destroy(toolbox);
    }

    public T AddUMI3DTool<T>() where T : GlobalTool
    {
        T toolbox = (collection as AbstractAsset).gameObject.AddComponent<T>();

        return toolbox;
    }

    public void RemoveUMI3DTool(GlobalTool tool)
    {
        Object.Destroy(tool);
    }

    public List<Operation> AddItem(ComponentToolBoxItem item)
    {
        if (item is null)
            return null;

        var operations = new List<Operation>();

        items.Add(item);

        foreach (UMI3DUser user in UMI3DServer.Instance.Users())
        {
            if (currentUsedToolForUser.TryGetValue(user, out EditionTool et))
            {
                if (et != null)
                    operations.AddRange(et.Deploy(this, item, user));
                else if (isDefaultCustomTool)
                    operations.AddRange(defaultTool.Deploy(this, item, user));
                else if (isDefaultSelection)
                    operations.AddRange(SetDefaultSelectionOnItem(item, user));
            }
        }

        return null;
    }

    public List<Operation> RemoveItem(ComponentToolBoxItem item)
    {
        if (item is null)
            return null;

        var operations = new List<Operation>();

        items.Remove(item);

        foreach (UMI3DUser user in UMI3DServer.Instance.Users())
        {
            if (currentUsedToolForUser.TryGetValue(user, out EditionTool et))
            {
                if (et != null)
                    operations.AddRange(et.Undeploy(this, item, user));
                else if (isDefaultCustomTool)
                    operations.AddRange(defaultTool.Undeploy(this, item, user));
                else if (isDefaultSelection)
                    operations.Add(RemoveDefaultSelectionOnItem(item, user));
            }
        }

        return null;
    }

    public List<Operation> DeployTool(EditionTool tool, UMI3DUser user)
    {
        var operations = new List<Operation>();

        if (currentUsedToolForUser.TryGetValue(user, out EditionTool et))
        {
            if (et != null)
                operations.AddRange(UndeployTool(et, user, false));
            else if (isDefaultCustomTool)
                operations.AddRange(UndeployTool(defaultTool, user, false));
            else if (isDefaultSelection)
                operations.AddRange(RemoveDefaultSelectionOnAllItem(user));
        }

        operations.AddRange(tool.Deploy(this, user));

        currentUsedToolForUser[user] = tool;

        return operations;
    }

    public List<Operation> UndeployTool(EditionTool tool, UMI3DUser user, bool setDefaultTool = true)
    {
        var operations = new List<Operation>();

        if (tool != null)
        {
            if (currentUsedToolForUser.TryGetValue(user, out EditionTool et) && et != null)
                operations.AddRange(et.Undeploy(this, user));

            currentUsedToolForUser[user] = null;

            if (setDefaultTool)
            {
                if (isDefaultSelection)
                    operations.AddRange(SetDefaultSelectionOnAllItem(user));
                else if (isDefaultCustomTool)
                    operations.AddRange(DeployTool(defaultTool, user));
            }
        }

        return operations;
    }

    public EditionTool GetEditionTool(int id)
    {
        EditionTool t;
        foreach (EditionToolbox toolbox in toolboxes.Values)
        {
            t = toolbox.GetEditionTool(id);
            if (t != null)
                return t;
        }



        return null;
    }

    public EditionToolbox GetEditionToolBoxOf(EditionTool tool)
    {
        foreach (EditionToolbox toolbox in toolboxes.Values)
        {
            if (toolbox.GetEditionTool(tool.id) != null)
            {
                return toolbox;
            }
        }

        return null;
    }

    /*public void SetToolbox(EditionToolbox toolbox)
    {
        if (toolbox != null && !toolbox.IsUMI3DCounterpartSet())
            toolbox.SetUMI3DCounterpart(this);
    }*/

    public List<Operation> UnsetToolbox(EditionToolbox toolbox)
    {
        return (toolbox != null && toolbox.IsUMI3DCounterpartSet()) ? toolbox.RemoveUMI3DCounterpart(this) : null;
    }

    /// <summary>
    /// Selects <see cref="asset"/> and all its children.
    /// </summary>
    /// <param name="asset"></param>
    /// <param name="user"></param>
    /// <returns></returns>
    public List<Operation> Select(AbstractAsset asset, UMI3DCollaborationUser user)
    {
        var operations = new List<Operation>();

        if (itemsSelected.TryGetValue(user, out HashSet<AbstractAsset> itemsSelectedByUser))
        {
            if (itemsSelectedByUser.Add(asset))
            {
                //Set up outliner mats.
                Outliner.highlightColor = selfHighlightColor;

                if (selfHighlightMaterial == null)
                {
                    selfHighlightMaterial = Outliner.GetOutlineOverrider();
                    operations.Add(selfHighlightMaterial.newMaterial.GetLoadEntity());

                    UMI3DScene scene = UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>();
                    if (!scene.PreloadedMaterials.Contains(Outliner.outlineMat))
                        scene.PreloadedMaterials.Add(Outliner.outlineMat);
                }

                Outliner.otherHighlightColor = othersHighlightColor;

                if (othersHighlightMaterial == null)
                {
                    othersHighlightMaterial = Outliner.GetOtherOutlineOverrider();

                    operations.Add(othersHighlightMaterial.newMaterial.GetLoadEntity());

                    UMI3DScene scene = UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>();
                    if (!scene.PreloadedMaterials.Contains(Outliner.otherOutlineMat))
                        scene.PreloadedMaterials.Add(Outliner.otherOutlineMat);
                }

                List<AbstractAsset> assetAndChildren = asset.GetChildsRecursive().Where(a => !itemsSelectedByUser.Contains(a)).ToList().ConvertAll(a => a as AbstractAsset);
                assetAndChildren.Add(asset);

                foreach (AbstractAsset a in assetAndChildren)
                {
                    // set an outline color for the user who selected and another color for the others
                    if (a.subModel != null)
                    {
                        operations.Add(a.subModel.objectIgnoreModelMaterialOverride.SetValue(true));
                        operations.Add(a.subModel.objectMaterialOverriders.Add(user, selfHighlightMaterial));

                        Operation op = a.subModel.objectMaterialOverriders.Add(othersHighlightMaterial);
                        op?.users.Remove(user);
                        operations.Add(op);

                        operations.Add(a.subModel.objectMaterialsOverrided.SetValue(true));

                    }

                    if (a.model != null)
                    {
                        operations.Add(a.model.objectMaterialOverriders.Add(user, selfHighlightMaterial));

                        Operation op = a.model.objectMaterialOverriders.Add(othersHighlightMaterial);
                        op?.users.Remove(user);
                        operations.Add(op);

                        operations.Add(a.model.objectMaterialsOverrided.SetValue(true));

                    }

                    if (!itemsSelectedByUser.Contains(a))
                        itemsSelectedByUser.Add(a);
                }

                if (onSelectionChangedSuscribers.Contains(user))
                    OnSelectionChanged.Invoke(user, itemsSelected[user]);

            }
        }
        else
        {
            Debug.LogError("Error : no selected item container created for this user, this must not happened");
        }

        return operations;
    }

    /// <summary>
    /// UnSelects <see cref="asset"/> and all its children.
    /// </summary>
    /// <param name="asset"></param>
    /// <param name="user"></param>
    /// <returns></returns>
    public List<Operation> Unselect(AbstractAsset asset, UMI3DCollaborationUser user)
    {
        var operations = new List<Operation>();
        if (itemsSelected.TryGetValue(user, out HashSet<AbstractAsset> itemsSelectedByUser))
        {
            if (itemsSelectedByUser.Remove(asset))
            {

                List<AbstractAsset> assetAndChildren = asset.GetChildsRecursive().ToList().ConvertAll(a => a as AbstractAsset);
                assetAndChildren.Add(asset);

                foreach (AbstractAsset a in assetAndChildren)
                {
                    if (a.subModel != null)
                    {
                        operations.Add(a.subModel.objectIgnoreModelMaterialOverride.SetValue(false));
                        operations.Add(a.subModel.objectMaterialsOverrided.SetValue(false));

                        operations.Add(a.subModel.objectMaterialOverriders.Sync(user, true));

                        Operation op1 = a.subModel.objectMaterialOverriders.Remove(othersHighlightMaterial);
                        operations.Add(op1);
                    }

                    if (a.model != null)
                    {
                        operations.Add(a.model.objectMaterialsOverrided.SetValue(false));

                        operations.Add(a.model.objectMaterialOverriders.Sync(user, true));

                        Operation op1 = a.model.objectMaterialOverriders.Remove(othersHighlightMaterial);
                        operations.Add(op1);
                    }

                    if (itemsSelectedByUser.Contains(a))
                        itemsSelectedByUser.Remove(a);
                }

                if (onSelectionChangedSuscribers.Contains(user))
                    OnSelectionChanged.Invoke(user, itemsSelected[user]);
            }

            return operations;
        }
        else
        {
            Debug.LogError("Error : no selected item container created for this user, this should not happened");
            return null;
        }
    }

    public List<Operation> UnselectAll()
    {
        var operations = new List<Operation>();

        foreach (UMI3DCollaborationUser user in itemsSelected.Keys)
        {
            operations.AddRange(UnselectAll(user));
        }

        return operations;
    }

    public List<Operation> UnselectAll(UMI3DCollaborationUser user)
    {
        var operations = new List<Operation>();

        if (itemsSelected.ContainsKey(user))
        {
            foreach (AbstractAsset item in itemsSelected[user].ToList())
            {
                operations.AddRange(Unselect(item, user) ?? new List<Operation>());
            }
        }
        else
        {
            Debug.LogError("Error : no selected item container created for this user, this should not happened");
        }

        return operations;
    }

    /// <summary>
    /// Returns true if <paramref name="user"/> selected <paramref name="asset"/>.
    /// </summary>
    /// <param name="asset"></param>
    /// <param name="user"></param>
    /// <returns></returns>
    public bool IsSelected(AbstractAsset asset, UMI3DCollaborationUser user)
    {
        if (itemsSelected.ContainsKey(user))
        {
            return itemsSelected[user].Contains(asset);
        }
        else
        {
            Debug.LogError("Error : no selected item container created for this user, this should not happened");
            return false;
        }
    }

    /// <summary>
    /// Returns true if at least one user different from <paramref name="user"/> selected <paramref name="asset"/>.
    /// </summary>
    /// <param name="asset"></param>
    /// <returns></returns>
    public bool IsSelectedByAnother(AbstractAsset asset, UMI3DCollaborationUser user)
    {
        foreach (UMI3DCollaborationUser u in itemsSelected.Keys.Where(k => k != user))
        {
            if (itemsSelected[u].Contains(asset))
            {
                return true;
            }
        }

        return false;
    }

    public void SuscribeToOnSelected(UMI3DUser user)
    {
        if (!onSelectionChangedSuscribers.Contains(user))
            onSelectionChangedSuscribers.Add(user);
    }

    public void UnSuscribeToOnSelected(UMI3DUser user)
    {
        if (onSelectionChangedSuscribers.Contains(user))
            onSelectionChangedSuscribers.Remove(user);
    }

    public HashSet<AbstractAsset> GetAllSelected(UMI3DCollaborationUser user)
    {
        if (itemsSelected.ContainsKey(user))
        {
            return itemsSelected[user];
        }
        else
        {
            Debug.LogError("Error : no selected item container created for this user, this should not happened");
            return null;
        }
    }

    public List<ComponentToolBoxItem> GetAllItems()
    {
        return items;
    }

    public Toolbox GetToolbox()
    {
        return toolbox;
    }

    public GlobalTool GetTool()
    {
        return tool;
    }

    public EditionTool GetDefaultTool()
    {
        return defaultTool;
    }

    public bool IsFlat()
    {
        return isFlat;
    }

    #endregion

    #region Private Accessibility

    private List<Operation> SetDefaultSelectionOnAllItem(UMI3DUser user)
    {
        var operations = new List<Operation>();

        currentUsedToolForUser[user] = null;

        foreach (ComponentToolBoxItem item in items)
            operations.AddRange(SetDefaultSelectionOnItem(item, user));

        return operations;
    }

    private List<Operation> SetDefaultSelectionOnItem(ComponentToolBoxItem item, UMI3DUser user)
    {
        List<Operation> ops = new List<Operation>();

        UMI3DInteractable interactable = item.GetInteractable();
        interactable.Display.name = "Asset";

        if (!selectInteractions.ContainsKey(item) || selectInteractions[item] == null)
        {
            UMI3DEvent umi3dEvent = AddUMI3DInteraction<UMI3DEvent>(item);
            selectInteractions[item] = umi3dEvent;
            umi3dEvent.Display.name = "Select";
            umi3dEvent.onTrigger.AddListener(OnPick);

            ops.Add(umi3dEvent.GetLoadEntity());
            ops.Add(interactable.objectInteractions.Add(user, umi3dEvent));
        }
        else
            ops.Add(interactable.objectInteractions.Add(user, selectInteractions[item]));

        return ops;
    }

    private List<Operation> RemoveDefaultSelectionOnAllItem(UMI3DUser user)
    {
        var operations = new List<Operation>();

        foreach (ComponentToolBoxItem item in items)
            operations.Add(RemoveDefaultSelectionOnItem(item, user));

        return operations;
    }

    private Operation RemoveDefaultSelectionOnItem(ComponentToolBoxItem item, UMI3DUser user)
    {
        UMI3DInteractable interactable = item.GetInteractable();

        Operation operation;

        operation = interactable.objectInteractions.Remove(user, selectInteractions[item]);

        bool b = true;
        foreach (UMI3DUser u in UMI3DServer.Instance.Users())
        {
            if (user != u)
            {
                if (currentUsedToolForUser.TryGetValue(u, out EditionTool et))
                {
                    if (et == null)
                        b = false;
                }
            }
        }

        if (b && !isDefaultSelection)
        {
            RemoveUMI3DInteraction(selectInteractions[item]);

            selectInteractions.Remove(item);
        }

        return operation;
    }

    private void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        UMI3DAbstractNode node = UMI3DCollaborationEnvironment.GetEntityInstance<UMI3DAbstractNode>(interaction.hoveredId);
        var user = interaction.user as UMI3DCollaborationUser;

        AbstractAsset item = node?.GetComponentInParent<AbstractAsset>();

        if (item != null && user != null)
        {
            if (IsSelectedByAnother(item, user))
            {
                Console.Log("Object <b>" + item.Label + "</b> already selected by another user.", LOG_SEVERITY.Low);
                return;
            }

            if (itemsSelected.TryGetValue(user, out HashSet<AbstractAsset> itemsSelectedByUser))
            {
                Transaction transaction = TransactionHelper.Create(true);

                if (itemsSelectedByUser.Contains(item))
                    transaction.AddIfNotNull(Unselect(item, user));
                else
                    transaction.AddIfNotNull(Select(item, user));

                TransactionHelper.Dispatch(transaction);
            }
            else
            {
                Debug.LogError("Error : no selected item container created for this user, this must not happen");
            }
        }
        else
        {
            if (node == null)
                Console.Log("Select Interaction with an object that could not be found with UMI3DEnvironment.GetEntity. Call an UMI3D Expert. ID : <b>" + interaction.hoveredId + "</b>", LOG_SEVERITY.Medium);
            else if (user == null)
                Console.Log("Error : User is not a Collaboration User. Call an UMI3D Expert.", LOG_SEVERITY.High);
            else
                Console.Log("Select Interaction with a UMI3DObject that doesn't have an AbstractAsset on it. Call a DTM Expert. Object Name : <b>" + node.name + "</b>  | ID : <b>" + interaction.hoveredId + "</b>", LOG_SEVERITY.Medium);
        }
    }

    #endregion

    #region Setters

    public List<Operation> SetDefaultSelection(bool b, bool updatePlayAPI = true)
    {
        var operations = new List<Operation>();

        if (b != isDefaultSelection)
        {
            isDefaultSelection = b;

            if (isDefaultSelection)
            {
                operations.AddRange(SetDefaultCustomTool(false, false));
            }

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetDefaultCustomTool(bool b, bool updatePlayAPI = true)
    {
        var operations = new List<Operation>();

        if (b != isDefaultCustomTool)
        {
            isDefaultCustomTool = b;

            if (isDefaultCustomTool)
            {
                operations.AddRange(SetDefaultSelection(false, false));
            }
            else
            {
                operations.AddRange(SetDefaultTool(-1, false));
            }

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetDefaultTool(int i, bool updatePlayAPI = true)
    {
        var operations = new List<Operation>();

        if (i != ((defaultTool == null) ? -1 : defaultTool.id))
        {
            if (i == -1)
            {
                defaultTool = null;
            }
            else
            {
                defaultTool = null;

                foreach (EditionToolbox toolbox in toolboxes.Values)
                {
                    defaultTool = toolbox.GetEditionTool(i);
                    if (defaultTool != null)
                        break;
                }
            }

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetSelfHighlightColor(Color color, bool updatePlayAPI = true)
    {
        var operations = new List<Operation>();

        if (color != selfHighlightColor)
        {
            selfHighlightColor = color;
            selfHighlightColor.a = 1f;

            if (selfHighlightMaterial != null)
            {
                operations.Add((selfHighlightMaterial.newMaterial as PBRMaterial)?.objectBaseColorFactor.SetValue(selfHighlightColor));
            }

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetSelfHighlightColorRed(float f)
    {
        var operations = new List<Operation>();

        if (f != selfHighlightColor.r)
        {
            selfHighlightColor.r = f;
            selfHighlightColor.a = 1f;

            if (selfHighlightMaterial != null)
            {
                UpdateOverrider(selfHighlightMaterial, selfHighlightColor, operations);
            }

            PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public void UpdateOverrider(MaterialOverrider overrider, Color color, List<Operation> operations)
    {
        if (overrider.newMaterial.objectShaderProperties.GetValue().ContainsKey("_Color"))
            operations.Add(overrider.newMaterial.objectShaderProperties.SetValue("_Color", color.Dto()));
        else
        {
            operations.Add(overrider.newMaterial.objectShaderProperties.Add("_Color", color.Dto()));
        }
    }


    public List<Operation> SetSelfHighlightColorGreen(float f)
    {
        var operations = new List<Operation>();

        if (f != selfHighlightColor.g)
        {
            selfHighlightColor.g = f;
            selfHighlightColor.a = 1f;

            if (selfHighlightMaterial != null)
            {
                UpdateOverrider(selfHighlightMaterial, selfHighlightColor, operations);
            }

            PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetSelfHighlightColorBlue(float f)
    {
        var operations = new List<Operation>();

        if (f != selfHighlightColor.b)
        {
            selfHighlightColor.b = f;
            selfHighlightColor.a = 1f;

            if (selfHighlightMaterial != null)
            {
                UpdateOverrider(selfHighlightMaterial, selfHighlightColor, operations);
            }

            PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetOthersHighlightColor(Color color, bool updatePlayAPI = true)
    {
        var operations = new List<Operation>();

        if (color != othersHighlightColor)
        {
            othersHighlightColor = color;
            othersHighlightColor.a = 1f;

            if (othersHighlightMaterial != null)
            {
                UpdateOverrider(othersHighlightMaterial, othersHighlightColor, operations);
            }

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetOthersHighlightColorRed(float f)
    {
        var operations = new List<Operation>();

        if (f != othersHighlightColor.r)
        {
            othersHighlightColor.r = f;
            othersHighlightColor.a = 1f;

            if (othersHighlightMaterial != null)
            {
                UpdateOverrider(othersHighlightMaterial, othersHighlightColor, operations);
            }

            PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetOthersHighlightColorGreen(float f)
    {
        var operations = new List<Operation>();

        if (f != othersHighlightColor.g)
        {
            othersHighlightColor.g = f;
            othersHighlightColor.a = 1f;

            if (othersHighlightMaterial != null)
            {
                UpdateOverrider(othersHighlightMaterial, othersHighlightColor, operations);
            }

            PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetOthersHighlightColorBlue(float f)
    {
        var operations = new List<Operation>();

        if (f != othersHighlightColor.b)
        {
            othersHighlightColor.b = f;
            othersHighlightColor.a = 1f;

            if (othersHighlightMaterial != null)
            {
                UpdateOverrider(othersHighlightMaterial, othersHighlightColor, operations);
            }

            PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetToolboxes(List<InformationEditionToolbox> toolboxes, bool updatePlayAPI = true)
    {
        var operations = new List<Operation>();

        //isDefaultToolbox = false;

        var ids = this.toolboxes.Keys.ToList();
        foreach (InformationEditionToolbox info in toolboxes)
        {
            if (info.id != -1 && this.toolboxes.ContainsKey(info.id))
            {
                ids.Remove(info.id);
                operations.AddRange(this.toolboxes[info.id].SetInformation(this, info));
            }
            else if (info.id != -1)
            {
                var toolbox = new EditionToolbox(this, info.label, info.id);
                this.toolboxes.Add(toolbox.id, toolbox);
                orderToolboxes.Add(toolbox.id);
                operations.AddRange(toolbox.SetInformation(this, info));
                operations.AddRange(toolbox.SetUMI3DCounterpart(this));
            }
            else
            {
                var toolbox = new EditionToolbox(this, info.label);
                this.toolboxes.Add(toolbox.id, toolbox);
                orderToolboxes.Add(toolbox.id);
                info.id = toolbox.id;
                operations.AddRange(toolbox.SetInformation(this, info));
                operations.AddRange(toolbox.SetUMI3DCounterpart(this));
            }
        }

        // If ids left, it means the toolbox has been deleted.

        if (ids.Count > 0)
        {
            foreach (int id in ids)
            {
                EditionToolbox toolbox = this.toolboxes[id];

                if (defaultTool != null && toolbox.GetEditionTool(defaultTool.id) != null)
                    operations.AddRange(SetDefaultTool(-1, false));

                operations.AddRange(toolbox.GetRemovedFromToolbox(this));

                this.toolboxes.Remove(id);
                orderToolboxes.Remove(id);
            }
        }

        // Check if order has changed

        bool hasChanged = false;
        for (int i = 0; i < orderToolboxes.Count; i++)
        {
            if (orderToolboxes[i] != toolboxes[i].id)
                hasChanged = true;
        }

        if (hasChanged)
        {
            orderToolboxes.Clear();
            foreach (InformationEditionToolbox info in toolboxes)
                orderToolboxes.Add(info.id);

            foreach (EditionToolbox toolbox in this.toolboxes.Values)
                operations.AddRange(toolbox.RemoveUMI3DCounterpart(this));

            foreach (int id in orderToolboxes)
                operations.AddRange(this.toolboxes[id].SetUMI3DCounterpart(this));
        }

        if (updatePlayAPI)
            PlayAPI.OnComponentModified(this);

        return operations;
    }

    public List<Operation> SetIsFlat(bool b, bool updatePlayAPI = true)
    {
        var operations = new List<Operation>();

        if (b != isFlat)
        {
            foreach (EditionToolbox toolbox in toolboxes.Values)
                operations.AddRange(toolbox.RemoveUMI3DCounterpart(this));

            isFlat = b;

            if (isFlat)
            {
                operations.Add(toolbox.GetDeleteEntity());

                RemoveUMI3DToolbox(toolbox);
                toolbox = null;


                tool = AddUMI3DTool<GlobalTool>();
                tool.Display.name = GetMenuName();

                //TransactionManager.Add(tool.GetLoadEntity(), true, 0);
                Debug.LogError("When flat, UMI3DTool is added but cannot exist alone. To modify when tool can exist alone.");
            }
            else
            {
                //TransactionManager.Add(tool.GetDeleteEntity(), true, 0);

                RemoveUMI3DTool(tool);
                tool = null;

                toolbox = AddUMI3DToolbox<Toolbox>();
                toolbox.Display.name = GetMenuName();

                operations.Add(toolbox.GetLoadEntity());
            }

            foreach (int id in orderToolboxes)
                operations.AddRange(toolboxes[id].SetUMI3DCounterpart(this));

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    #endregion

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        Transaction transaction = TransactionHelper.Create(true);

        switch (message)
        {
            case InformationToolBoxMessage msg:
                //isDefaultToolbox = msg.isDefaultToolbox;
                transaction.AddIfNotNull(SetIsFlat(msg.isFlat, false));
                //if (!isDefaultToolbox)
                //{
                idGenerator = msg.idGenerator;
                transaction.AddIfNotNull(SetToolboxes(msg.toolboxes, false));
                //}
                transaction.AddIfNotNull(SetDefaultSelection(msg.isDefaultSelection, false));
                transaction.AddIfNotNull(SetDefaultCustomTool(msg.isDefaultCustomTool, false));
                transaction.AddIfNotNull(SetSelfHighlightColor(msg.selfHighlightColor, false));
                transaction.AddIfNotNull(SetOthersHighlightColor(msg.othersHighlightColor, false));

                PlayAPI.OnComponentModified(this);
                break;
            //case SetDefaultSelectionToolBoxMessage msg:
            //    transaction.AddIfNotNull(SetDefaultSelection(msg.isDefaultSelection));
            //    break;
            case SetDefaultCustomToolToolBoxMessage msg:
                transaction.AddIfNotNull(SetDefaultCustomTool(msg.isDefaultCustomTool));
                break;
            case SetSelfHighlightColorToolBoxMessage msg:
                transaction.AddIfNotNull(SetSelfHighlightColor(msg.highlightColor));
                break;
            case SetSelfHighlightColorRedToolBoxMessage msg:
                transaction.AddIfNotNull(SetSelfHighlightColorRed(msg.red));
                break;
            case SetSelfHighlightColorGreenToolBoxMessage msg:
                transaction.AddIfNotNull(SetSelfHighlightColorGreen(msg.green));
                break;
            case SetSelfHighlightColorBlueToolBoxMessage msg:
                transaction.AddIfNotNull(SetSelfHighlightColorBlue(msg.blue));
                break;
            case SetOthersHighlightColorToolBoxMessage msg:
                transaction.AddIfNotNull(SetOthersHighlightColor(msg.highlightColor));
                break;
            case SetOthersHighlightColorRedToolBoxMessage msg:
                transaction.AddIfNotNull(SetOthersHighlightColorRed(msg.red));
                break;
            case SetOthersHighlightColorGreenToolBoxMessage msg:
                transaction.AddIfNotNull(SetOthersHighlightColorGreen(msg.green));
                break;
            case SetOthersHighlightColorBlueToolBoxMessage msg:
                transaction.AddIfNotNull(SetOthersHighlightColorBlue(msg.blue));
                break;
            case SetToolboxToolBoxMessage msg:
                transaction.AddIfNotNull(SetToolboxes(msg.toolboxes));
                transaction.AddIfNotNull(SetIsFlat(msg.isFlat));
                break;
            default:
                Console.Log(new MessageUnknownForComponent(message, this), false);
                break;
        }

        TransactionHelper.Dispatch(transaction);
    }

    public override AbstractComponentMessage GetInformation()
    {
        var toolboxInformations = new List<InformationEditionToolbox>();

        foreach (int id in orderToolboxes)
            toolboxInformations.Add(toolboxes[id].GetInformation());

        return new InformationToolBoxMessage
        {
            isDefaultSelection = isDefaultSelection,
            isDefaultCustomTool = isDefaultCustomTool,
            selfHighlightColor = selfHighlightColor,
            othersHighlightColor = othersHighlightColor,

            isFlat = isFlat,
            toolboxes = toolboxInformations,

            //isDefaultToolbox = isDefaultToolbox,

            idGenerator = idGenerator
        };
    }
}
/*
public class SetDefaultSelectionToolBoxMessage : AbstractComponentMessage
{
    public bool isDefaultSelection;
}*/

public class SetDefaultCustomToolToolBoxMessage : AbstractComponentMessage
{
    public bool isDefaultCustomTool;
}

public class SetDefaultToolToolBoxMessage : AbstractComponentMessage
{
    public int defaultTool;
}

public class SetSelfHighlightColorToolBoxMessage : AbstractComponentMessage
{
    public SerializableColor highlightColor;
}

public class SetSelfHighlightColorRedToolBoxMessage : AbstractComponentMessage
{
    public float red;
}

public class SetSelfHighlightColorGreenToolBoxMessage : AbstractComponentMessage
{
    public float green;
}

public class SetSelfHighlightColorBlueToolBoxMessage : AbstractComponentMessage
{
    public float blue;
}

public class SetOthersHighlightColorToolBoxMessage : AbstractComponentMessage
{
    public SerializableColor highlightColor;
}

public class SetOthersHighlightColorRedToolBoxMessage : AbstractComponentMessage
{
    public float red;
}

public class SetOthersHighlightColorGreenToolBoxMessage : AbstractComponentMessage
{
    public float green;
}

public class SetOthersHighlightColorBlueToolBoxMessage : AbstractComponentMessage
{
    public float blue;
}

public class SetToolboxToolBoxMessage : AbstractComponentMessage
{
    public bool isFlat = false;
    public List<InformationEditionToolbox> toolboxes = new List<InformationEditionToolbox>();
}

public class InformationToolBoxMessage : AbstractComponentMessage
{
    public bool isDefaultSelection = true;
    public bool isDefaultCustomTool = false;
    public SerializableColor selfHighlightColor = Color.blue;
    public SerializableColor othersHighlightColor = Color.green;

    public bool isFlat = false;
    public List<InformationEditionToolbox> toolboxes = new List<InformationEditionToolbox>();

    public bool isDefaultToolbox = true;

    public int idGenerator = 0;
}

public class OnSelectionChanged : UnityEvent<UMI3DCollaborationUser, HashSet<AbstractAsset>>
{

}