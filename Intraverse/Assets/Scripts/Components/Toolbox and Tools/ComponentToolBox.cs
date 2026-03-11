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
    private readonly List<ComponentToolBoxItem> items = new();

    private readonly Dictionary<ComponentToolBoxItem, AbstractInteraction> selectInteractions = new();

    /// <summary>
    /// Stores selected objects by users.
    /// </summary>
    private readonly Dictionary<UMI3DCollaborationUser, HashSet<AbstractAsset>> itemsSelected = new();

    private readonly Dictionary<int, EditionToolbox> toolboxes = new();
    private readonly List<int> orderToolboxes = new();

    private Toolbox toolbox = null;
    private GlobalTool tool = null;

    private bool isDefaultSelection = true;
    private bool isDefaultCustomTool = false;
    private EditionTool defaultTool = null;
    private bool isFlat = false;

    //protected bool isDefaultToolbox = true;

    private readonly Dictionary<UMI3DUser, EditionTool> currentUsedToolForUser = new();

    private Color selfHighlightColor = Color.blue;

    private Color othersHighlightColor = Color.green;
    private MaterialOverrider selfHighlightMaterial = null;
    private MaterialOverrider othersHighlightMaterial = null;

    protected int idGenerator = 0;

    public OnSelectionChanged OnSelectionChanged = new();

    private readonly HashSet<UMI3DUser> onSelectionChangedSuscribers = new();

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
        this.itemsSelected.Clear();

        foreach (EditionToolbox toolbox in this.toolboxes.Values)
            transaction.AddIfNotNull(UnsetToolbox(toolbox));

        foreach (UMI3DUser user in UMI3DServer.Instance.Users())
        {
            if (this.currentUsedToolForUser.TryGetValue(user, out EditionTool et))
            {
                if (et == null)
                    transaction.AddIfNotNull(RemoveDefaultSelectionOnAllItem(user));
                else
                    transaction.AddIfNotNull(UndeployTool(et, user, false));
            }
        }

        if (this.isFlat)
        {
            //TransactionManager.Add(tool.GetDeleteEntity(), true, 0);

            RemoveUMI3DTool(this.tool);
            this.tool = null;
        }
        else
        {
            transaction.AddIfNotNull(this.toolbox.GetDeleteEntity());

            RemoveUMI3DToolbox(this.toolbox);
            this.toolbox = null;
        }

        UMI3DCollaborationServer.Instance.OnUserJoin.RemoveListener(OnUserJoin);
        UMI3DCollaborationServer.Instance.OnUserActive.RemoveListener(OnUserActive);
        UMI3DCollaborationServer.Instance.OnUserLeave.RemoveListener(OnUserLeave);
    }

    #endregion

    #region Setup

    public void OnUserJoin(UMI3DUser user)
    {
        if (user is UMI3DCollaborationUser u)
        {
            if (!this.itemsSelected.ContainsKey(u))
            {
                this.itemsSelected.Add(u, new HashSet<AbstractAsset>());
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

        if (this.isDefaultCustomTool)
            transaction.AddIfNotNull(DeployTool(this.defaultTool, user));
        else if (this.isDefaultSelection)
            transaction.AddIfNotNull(SetDefaultSelectionOnAllItem(user));

        TransactionHelper.Dispatch(transaction);
    }

    public void OnUserLeave(UMI3DUser user)
    {
        Transaction transaction = TransactionHelper.Create(true);

        if (this.currentUsedToolForUser.TryGetValue(user, out EditionTool et))
        {
            if (et != null)
                transaction.AddIfNotNull(UndeployTool(et, user, false));
            else
                transaction.AddIfNotNull(RemoveDefaultSelectionOnAllItem(user));
        }

        transaction.AddIfNotNull(UnselectAll(user as UMI3DCollaborationUser));
        this.itemsSelected.Remove(user as UMI3DCollaborationUser);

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

        this.toolbox = AddUMI3DToolbox<Toolbox>();
        this.toolbox.Display.name = GetMenuName();

        transaction.AddIfNotNull(this.toolbox.GetLoadEntity());

        TransactionHelper.Dispatch(transaction);

        foreach (UMI3DCollaborationUser user in UMI3DServer.Instance.Users())
            this.itemsSelected.Add(user, new HashSet<AbstractAsset>());

        UMI3DCollaborationServer.Instance.OnUserJoin.AddListener(OnUserJoin);
        UMI3DCollaborationServer.Instance.OnUserActive.AddListener(OnUserActive);
        UMI3DCollaborationServer.Instance.OnUserLeave.AddListener(OnUserLeave);
    }

    #endregion

    #region Public Accessibility

    public int GetNewId()
    {
        return this.idGenerator++;
    }

    public abstract ComponentToolBox GetSingleton();

    public abstract void SetSingleton(ComponentToolBox toolBox);

    public abstract System.Type GetToolBoxItemType();

    public abstract string GetMenuName();

    public T AddUMI3DInteraction<T>(ComponentToolBoxItem item = null) where T : AbstractInteraction
    {
        return ((item == null) ? this.collection as AbstractAsset : item.GetAsset()).gameObject.AddComponent<T>();
    }

    public void RemoveUMI3DInteraction(AbstractInteraction interaction, ComponentToolBoxItem item = null)
    {
        Object.Destroy(interaction);
    }

    public T AddUMI3DToolbox<T>() where T : Toolbox
    {
        T toolbox = (this.collection as AbstractAsset).gameObject.AddComponent<T>();

        return toolbox;
    }

    public void RemoveUMI3DToolbox(Toolbox toolbox)
    {
        Object.Destroy(toolbox);
    }

    public T AddUMI3DTool<T>() where T : GlobalTool
    {
        T toolbox = (this.collection as AbstractAsset).gameObject.AddComponent<T>();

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

        this.items.Add(item);

        foreach (UMI3DUser user in UMI3DServer.Instance.Users())
        {
            if (this.currentUsedToolForUser.TryGetValue(user, out EditionTool et))
            {
                if (et != null)
                    operations.AddRange(et.Deploy(this, item, user));
                else if (this.isDefaultCustomTool)
                    operations.AddRange(this.defaultTool.Deploy(this, item, user));
                else if (this.isDefaultSelection)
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

        this.items.Remove(item);

        foreach (UMI3DUser user in UMI3DServer.Instance.Users())
        {
            if (this.currentUsedToolForUser.TryGetValue(user, out EditionTool et))
            {
                if (et != null)
                    operations.AddRange(et.Undeploy(this, item, user));
                else if (this.isDefaultCustomTool)
                    operations.AddRange(this.defaultTool.Undeploy(this, item, user));
                else if (this.isDefaultSelection)
                    operations.Add(RemoveDefaultSelectionOnItem(item, user));
            }
        }

        return null;
    }

    public List<Operation> DeployTool(EditionTool tool, UMI3DUser user)
    {
        var operations = new List<Operation>();

        if (this.currentUsedToolForUser.TryGetValue(user, out EditionTool et))
        {
            if (et != null)
                operations.AddRange(UndeployTool(et, user, false));
            else if (this.isDefaultCustomTool)
                operations.AddRange(UndeployTool(this.defaultTool, user, false));
            else if (this.isDefaultSelection)
                operations.AddRange(RemoveDefaultSelectionOnAllItem(user));
        }

        operations.AddRange(tool.Deploy(this, user));

        this.currentUsedToolForUser[user] = tool;

        return operations;
    }

    public List<Operation> UndeployTool(EditionTool tool, UMI3DUser user, bool setDefaultTool = true)
    {
        var operations = new List<Operation>();

        if (tool != null)
        {
            if (this.currentUsedToolForUser.TryGetValue(user, out EditionTool et) && et != null)
                operations.AddRange(et.Undeploy(this, user));

            this.currentUsedToolForUser[user] = null;

            if (setDefaultTool)
            {
                if (this.isDefaultSelection)
                    operations.AddRange(SetDefaultSelectionOnAllItem(user));
                else if (this.isDefaultCustomTool)
                    operations.AddRange(DeployTool(this.defaultTool, user));
            }
        }

        return operations;
    }

    public EditionTool GetEditionTool(int id)
    {
        EditionTool t;
        foreach (EditionToolbox toolbox in this.toolboxes.Values)
        {
            t = toolbox.GetEditionTool(id);
            if (t != null)
                return t;
        }

        return null;
    }

    public EditionToolbox GetEditionToolBoxOf(EditionTool tool)
    {
        foreach (EditionToolbox toolbox in this.toolboxes.Values)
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

        if (this.itemsSelected.TryGetValue(user, out HashSet<AbstractAsset> itemsSelectedByUser))
        {
            if (itemsSelectedByUser.Add(asset))
            {
                //Set up outliner mats.
                Outliner.highlightColor = this.selfHighlightColor;

                if (this.selfHighlightMaterial == null)
                {
                    this.selfHighlightMaterial = Outliner.GetOutlineOverrider();
                    operations.Add(this.selfHighlightMaterial.newMaterial.GetLoadEntity());

                    UMI3DScene scene = UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>();
                    if (!scene.PreloadedMaterials.Contains(Outliner.outlineMat))
                        scene.PreloadedMaterials.Add(Outliner.outlineMat);
                }

                Outliner.otherHighlightColor = this.othersHighlightColor;

                if (this.othersHighlightMaterial == null)
                {
                    this.othersHighlightMaterial = Outliner.GetOtherOutlineOverrider();

                    operations.Add(this.othersHighlightMaterial.newMaterial.GetLoadEntity());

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
                        operations.Add(a.subModel.objectMaterialOverriders.Add(user, this.selfHighlightMaterial));

                        Operation op = a.subModel.objectMaterialOverriders.Add(this.othersHighlightMaterial);
                        op?.users.Remove(user);
                        operations.Add(op);

                        operations.Add(a.subModel.objectMaterialsOverrided.SetValue(true));

                    }

                    if (a.model != null)
                    {
                        operations.Add(a.model.objectMaterialOverriders.Add(user, this.selfHighlightMaterial));

                        Operation op = a.model.objectMaterialOverriders.Add(this.othersHighlightMaterial);
                        op?.users.Remove(user);
                        operations.Add(op);

                        operations.Add(a.model.objectMaterialsOverrided.SetValue(true));

                    }

                    if (!itemsSelectedByUser.Contains(a))
                        itemsSelectedByUser.Add(a);
                }

                if (this.onSelectionChangedSuscribers.Contains(user))
                    this.OnSelectionChanged.Invoke(user, this.itemsSelected[user]);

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
        if (this.itemsSelected.TryGetValue(user, out HashSet<AbstractAsset> itemsSelectedByUser))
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

                        Operation op1 = a.subModel.objectMaterialOverriders.Remove(this.othersHighlightMaterial);
                        operations.Add(op1);
                    }

                    if (a.model != null)
                    {
                        operations.Add(a.model.objectMaterialsOverrided.SetValue(false));

                        operations.Add(a.model.objectMaterialOverriders.Sync(user, true));

                        Operation op1 = a.model.objectMaterialOverriders.Remove(this.othersHighlightMaterial);
                        operations.Add(op1);
                    }

                    if (itemsSelectedByUser.Contains(a))
                        itemsSelectedByUser.Remove(a);
                }

                if (this.onSelectionChangedSuscribers.Contains(user))
                    this.OnSelectionChanged.Invoke(user, this.itemsSelected[user]);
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

        foreach (UMI3DCollaborationUser user in this.itemsSelected.Keys)
        {
            operations.AddRange(UnselectAll(user));
        }

        return operations;
    }

    public List<Operation> UnselectAll(UMI3DCollaborationUser user)
    {
        var operations = new List<Operation>();

        if (this.itemsSelected.ContainsKey(user))
        {
            foreach (AbstractAsset item in this.itemsSelected[user].ToList())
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
        if (this.itemsSelected.ContainsKey(user))
        {
            return this.itemsSelected[user].Contains(asset);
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
        foreach (UMI3DCollaborationUser u in this.itemsSelected.Keys.Where(k => k != user))
        {
            if (this.itemsSelected[u].Contains(asset))
            {
                return true;
            }
        }

        return false;
    }

    public void SuscribeToOnSelected(UMI3DUser user)
    {
        if (!this.onSelectionChangedSuscribers.Contains(user))
            this.onSelectionChangedSuscribers.Add(user);
    }

    public void UnSuscribeToOnSelected(UMI3DUser user)
    {
        if (this.onSelectionChangedSuscribers.Contains(user))
            this.onSelectionChangedSuscribers.Remove(user);
    }

    public HashSet<AbstractAsset> GetAllSelected(UMI3DCollaborationUser user)
    {
        if (this.itemsSelected.ContainsKey(user))
        {
            return this.itemsSelected[user];
        }
        else
        {
            Debug.LogError("Error : no selected item container created for this user, this should not happened");
            return null;
        }
    }

    public List<ComponentToolBoxItem> GetAllItems()
    {
        return this.items;
    }

    public Toolbox GetToolbox()
    {
        return this.toolbox;
    }

    public GlobalTool GetTool()
    {
        return this.tool;
    }

    public EditionTool GetDefaultTool()
    {
        return this.defaultTool;
    }

    public bool IsFlat()
    {
        return this.isFlat;
    }

    #endregion

    #region Private Accessibility

    private List<Operation> SetDefaultSelectionOnAllItem(UMI3DUser user)
    {
        var operations = new List<Operation>();

        this.currentUsedToolForUser[user] = null;

        foreach (ComponentToolBoxItem item in this.items)
            operations.AddRange(SetDefaultSelectionOnItem(item, user));

        return operations;
    }

    private List<Operation> SetDefaultSelectionOnItem(ComponentToolBoxItem item, UMI3DUser user)
    {
        List<Operation> ops = new();

        UMI3DInteractable interactable = item.GetInteractable();
        interactable.Display.name = "Asset";

        if (!this.selectInteractions.ContainsKey(item) || this.selectInteractions[item] == null)
        {
            UMI3DEvent umi3dEvent = AddUMI3DInteraction<UMI3DEvent>(item);
            this.selectInteractions[item] = umi3dEvent;
            umi3dEvent.Display.name = "Select";
            umi3dEvent.onTrigger.AddListener(OnPick);

            ops.Add(umi3dEvent.GetLoadEntity());
            ops.Add(interactable.objectInteractions.Add(user, umi3dEvent));
        }
        else
            ops.Add(interactable.objectInteractions.Add(user, this.selectInteractions[item]));

        return ops;
    }

    private List<Operation> RemoveDefaultSelectionOnAllItem(UMI3DUser user)
    {
        var operations = new List<Operation>();

        foreach (ComponentToolBoxItem item in this.items)
            operations.Add(RemoveDefaultSelectionOnItem(item, user));

        return operations;
    }

    private Operation RemoveDefaultSelectionOnItem(ComponentToolBoxItem item, UMI3DUser user)
    {
        UMI3DInteractable interactable = item.GetInteractable();

        Operation operation;

        operation = interactable.objectInteractions.Remove(user, this.selectInteractions[item]);

        bool b = true;
        foreach (UMI3DUser u in UMI3DServer.Instance.Users())
        {
            if (user != u)
            {
                if (this.currentUsedToolForUser.TryGetValue(u, out EditionTool et))
                {
                    if (et == null)
                        b = false;
                }
            }
        }

        if (b && !this.isDefaultSelection)
        {
            RemoveUMI3DInteraction(this.selectInteractions[item]);

            this.selectInteractions.Remove(item);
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

            if (this.itemsSelected.TryGetValue(user, out HashSet<AbstractAsset> itemsSelectedByUser))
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

        if (b != this.isDefaultSelection)
        {
            this.isDefaultSelection = b;

            if (this.isDefaultSelection)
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

        if (b != this.isDefaultCustomTool)
        {
            this.isDefaultCustomTool = b;

            if (this.isDefaultCustomTool)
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

        if (i != ((this.defaultTool == null) ? -1 : this.defaultTool.id))
        {
            if (i == -1)
            {
                this.defaultTool = null;
            }
            else
            {
                this.defaultTool = null;

                foreach (EditionToolbox toolbox in this.toolboxes.Values)
                {
                    this.defaultTool = toolbox.GetEditionTool(i);
                    if (this.defaultTool != null)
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

        if (color != this.selfHighlightColor)
        {
            this.selfHighlightColor = color;
            this.selfHighlightColor.a = 1f;

            if (this.selfHighlightMaterial != null)
            {
                operations.Add((this.selfHighlightMaterial.newMaterial as PBRMaterial)?.objectBaseColorFactor.SetValue(this.selfHighlightColor));
            }

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetSelfHighlightColorRed(float f)
    {
        var operations = new List<Operation>();

        if (f != this.selfHighlightColor.r)
        {
            this.selfHighlightColor.r = f;
            this.selfHighlightColor.a = 1f;

            if (this.selfHighlightMaterial != null)
            {
                UpdateOverrider(this.selfHighlightMaterial, this.selfHighlightColor, operations);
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

        if (f != this.selfHighlightColor.g)
        {
            this.selfHighlightColor.g = f;
            this.selfHighlightColor.a = 1f;

            if (this.selfHighlightMaterial != null)
            {
                UpdateOverrider(this.selfHighlightMaterial, this.selfHighlightColor, operations);
            }

            PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetSelfHighlightColorBlue(float f)
    {
        var operations = new List<Operation>();

        if (f != this.selfHighlightColor.b)
        {
            this.selfHighlightColor.b = f;
            this.selfHighlightColor.a = 1f;

            if (this.selfHighlightMaterial != null)
            {
                UpdateOverrider(this.selfHighlightMaterial, this.selfHighlightColor, operations);
            }

            PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetOthersHighlightColor(Color color, bool updatePlayAPI = true)
    {
        var operations = new List<Operation>();

        if (color != this.othersHighlightColor)
        {
            this.othersHighlightColor = color;
            this.othersHighlightColor.a = 1f;

            if (this.othersHighlightMaterial != null)
            {
                UpdateOverrider(this.othersHighlightMaterial, this.othersHighlightColor, operations);
            }

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetOthersHighlightColorRed(float f)
    {
        var operations = new List<Operation>();

        if (f != this.othersHighlightColor.r)
        {
            this.othersHighlightColor.r = f;
            this.othersHighlightColor.a = 1f;

            if (this.othersHighlightMaterial != null)
            {
                UpdateOverrider(this.othersHighlightMaterial, this.othersHighlightColor, operations);
            }

            PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetOthersHighlightColorGreen(float f)
    {
        var operations = new List<Operation>();

        if (f != this.othersHighlightColor.g)
        {
            this.othersHighlightColor.g = f;
            this.othersHighlightColor.a = 1f;

            if (this.othersHighlightMaterial != null)
            {
                UpdateOverrider(this.othersHighlightMaterial, this.othersHighlightColor, operations);
            }

            PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public List<Operation> SetOthersHighlightColorBlue(float f)
    {
        var operations = new List<Operation>();

        if (f != this.othersHighlightColor.b)
        {
            this.othersHighlightColor.b = f;
            this.othersHighlightColor.a = 1f;

            if (this.othersHighlightMaterial != null)
            {
                UpdateOverrider(this.othersHighlightMaterial, this.othersHighlightColor, operations);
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
                this.orderToolboxes.Add(toolbox.id);
                operations.AddRange(toolbox.SetInformation(this, info));
                operations.AddRange(toolbox.SetUMI3DCounterpart(this));
            }
            else
            {
                var toolbox = new EditionToolbox(this, info.label);
                this.toolboxes.Add(toolbox.id, toolbox);
                this.orderToolboxes.Add(toolbox.id);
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

                if (this.defaultTool != null && toolbox.GetEditionTool(this.defaultTool.id) != null)
                    operations.AddRange(SetDefaultTool(-1, false));

                operations.AddRange(toolbox.GetRemovedFromToolbox(this));

                this.toolboxes.Remove(id);
                this.orderToolboxes.Remove(id);
            }
        }

        // Check if order has changed

        bool hasChanged = false;
        for (int i = 0; i < this.orderToolboxes.Count; i++)
        {
            if (this.orderToolboxes[i] != toolboxes[i].id)
                hasChanged = true;
        }

        if (hasChanged)
        {
            this.orderToolboxes.Clear();
            foreach (InformationEditionToolbox info in toolboxes)
                this.orderToolboxes.Add(info.id);

            foreach (EditionToolbox toolbox in this.toolboxes.Values)
                operations.AddRange(toolbox.RemoveUMI3DCounterpart(this));

            foreach (int id in this.orderToolboxes)
                operations.AddRange(this.toolboxes[id].SetUMI3DCounterpart(this));
        }

        if (updatePlayAPI)
            PlayAPI.OnComponentModified(this);

        return operations;
    }

    public List<Operation> SetIsFlat(bool b, bool updatePlayAPI = true)
    {
        var operations = new List<Operation>();

        if (b != this.isFlat)
        {
            foreach (EditionToolbox toolbox in this.toolboxes.Values)
                operations.AddRange(toolbox.RemoveUMI3DCounterpart(this));

            this.isFlat = b;

            if (this.isFlat)
            {
                operations.Add(this.toolbox.GetDeleteEntity());

                RemoveUMI3DToolbox(this.toolbox);
                this.toolbox = null;

                this.tool = AddUMI3DTool<GlobalTool>();
                this.tool.Display.name = GetMenuName();

                //TransactionManager.Add(tool.GetLoadEntity(), true, 0);
                Debug.LogError("When flat, UMI3DTool is added but cannot exist alone. To modify when tool can exist alone.");
            }
            else
            {
                //TransactionManager.Add(tool.GetDeleteEntity(), true, 0);

                RemoveUMI3DTool(this.tool);
                this.tool = null;

                this.toolbox = AddUMI3DToolbox<Toolbox>();
                this.toolbox.Display.name = GetMenuName();

                operations.Add(this.toolbox.GetLoadEntity());
            }

            foreach (int id in this.orderToolboxes)
                operations.AddRange(this.toolboxes[id].SetUMI3DCounterpart(this));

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
                this.idGenerator = msg.idGenerator;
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

        foreach (int id in this.orderToolboxes)
            toolboxInformations.Add(this.toolboxes[id].GetInformation());

        return new InformationToolBoxMessage
        {
            isDefaultSelection = this.isDefaultSelection,
            isDefaultCustomTool = this.isDefaultCustomTool,
            selfHighlightColor = this.selfHighlightColor,
            othersHighlightColor = this.othersHighlightColor,

            isFlat = this.isFlat,
            toolboxes = toolboxInformations,

            //isDefaultToolbox = isDefaultToolbox,

            idGenerator = this.idGenerator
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
    public List<InformationEditionToolbox> toolboxes = new();
}

public class InformationToolBoxMessage : AbstractComponentMessage
{
    public bool isDefaultSelection = true;
    public bool isDefaultCustomTool = false;
    public SerializableColor selfHighlightColor = Color.blue;
    public SerializableColor othersHighlightColor = Color.green;

    public bool isFlat = false;
    public List<InformationEditionToolbox> toolboxes = new();

    public bool isDefaultToolbox = true;

    public int idGenerator = 0;
}

public class OnSelectionChanged : UnityEvent<UMI3DCollaborationUser, HashSet<AbstractAsset>>
{

}