using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using umi3d.edk;
using umi3d.edk.collaboration;

[AssetPath("Components/Filter")]
[ComponentLabel("User Filter")]
public class ComponentUserFilter : AbstractComponent, IMultiEditable
{

    UserFilterFilter filter = new();
    UserFilterCase filterCase
    {
        get => this.filter?.filterCase ?? UserFilterCase.All;
        set
        {
            if (this.filter is not null)
                this.filter.filterCase = value;
        }
    }

    AbstractAsset asset;

    public override AbstractComponentMessage GetInformation()
    {
        return new UserFilterMessage
        {
            filter = this.filterCase,
        };
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        PlayAPI.onUMI3DStopped.RemoveListener(RemoveFilter);
        PlayAPI.onUMI3DLaunched.RemoveListener(AddFilter);
        RemoveFilter();
        this.asset = null;
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);
        this.asset = collection as AbstractAsset;

        PlayAPI.onUMI3DStopped.AddListener(RemoveFilter);
        PlayAPI.onUMI3DLaunched.AddListener(AddFilter);
    }

    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
    }

    public override bool CanBeAddedTo(IComponentCollection collection)
    {
        return (collection is AbstractAsset) && base.CanBeAddedTo(collection);
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is UserFilterMessage ufm)
        {
            this.filterCase = ufm.filter;

            PlayAPI.OnComponentModified(this);
        }
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentUserFilter();
    }

    void AddFilter()
    {
        if (this.asset != null)
        {
            foreach (UMI3DMediaEntity e in this.asset.GetComponents<UMI3DMediaEntity>())
            {
                e.AddConnectionFilter(this.filter);
            }
        }
    }

    void RemoveFilter()
    {
        if (this.asset != null)
        {
            foreach (UMI3DMediaEntity e in this.asset.GetComponents<UMI3DMediaEntity>())
            {
                e.AddConnectionFilter(this.filter);
            }
        }
    }

    public class UserFilterFilter : UMI3DUserFilter
    {
        public UserFilterCase filterCase = UserFilterCase.All;

        public bool Accept(UMI3DUser user)
        {
            return this.filterCase switch
            {
                UserFilterCase.None => false,
                UserFilterCase.All => true,
                UserFilterCase.RealUser => user is UMI3DCollaborationUser,
                UserFilterCase.DistantServer => user is UMI3DServerUser,
                _ => error(this.filterCase),
            };
        }

        private bool error(UserFilterCase filterCase)
        {
            Console.Log($"Missing case for {filterCase} in filter. The filter accept all users by default", LOG_SEVERITY.Medium);
            return true;
        }
    }
}

public class UserFilterMessage : AbstractComponentMessage
{
    public UserFilterCase filter;
}

public enum UserFilterCase
{
    None = 0,
    All = 1,
    RealUser = 2,
    DistantServer = 3,
}
