using umi3d.edk;

public class AllUserButOneFilter : ConnectionLoadFilter
{
    public UMI3DUser user;

    public override bool Accept(UMI3DUser user)
    {
        return user != this.user;
    }
}
