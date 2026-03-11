using umi3d.edk;

namespace Intraverse.GraphEditor.Implementation
{
    public class IntraverseUser : IUser
    {
        private readonly UMI3DUser user;
        public IntraverseUser(UMI3DUser user)
        {
            this.user = user;
        }
        public ulong Id => this.user.Id();
    }
}