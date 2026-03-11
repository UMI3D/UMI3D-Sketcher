using System;
using System.Linq;
using umi3d.edk;
using umi3d.edk.collaboration;
using static Intraverse.GraphEditor.Common.GraphObjectConverter;

namespace Intraverse.GraphEditor.Implementation
{
    public class UMI3DUserObjectConverter : GraphObjectConverterModule
    {
        public override bool CanHandle(Type from, Type to)
        {
            if (typeof(UMI3DUser).IsAssignableFrom(to)
                && typeof(IUser).IsAssignableFrom(from))
                return true;

            if (typeof(IUser).IsAssignableFrom(to)
                && typeof(UMI3DUser).IsAssignableFrom(from))
                return true;

            return false;
        }

        public override object TryConvert(object value)
        {
            if (value is UMI3DUser user)
                return new IntraverseUser(user);

            if (value is IUser iUser)
                return UMI3DCollaborationServer.Collaboration.Users.FirstOrDefault(u => u.Id() == iUser.Id);

            return null;
        }
    }
}