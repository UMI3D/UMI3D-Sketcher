using System.Collections.Generic;
using System.Threading.Tasks;

namespace Intraverse.Common.Services
{
    public interface IUserService
    {
        /// <summary>
        /// Gets a list of all connected users.
        /// </summary>
        /// <returns></returns>
        Task<List<IUser>> GetConnectedUsersAsync();

        /// <summary>
        /// Asynchronously retrieves the unique identifier of the organization associated with the specified user on the Intraverse platform.
        /// </summary>
        /// <param name="user">The user whose associated organization's identifier is to be retrieved. Cannot be <see langword="null"/>.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the unique identifier of the
        /// organization.</returns>
        Task<int> GetOrganizationIdAsync(IUser user);

        /// <summary>
        /// Asynchronously retrieves the Intraverse ID associated with the specified user on the Intraverse platform.
        /// </summary>
        /// <param name="user">The user for whom the Intraverse ID is to be retrieved. Cannot be <see langword="null"/>.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the Intraverse ID as a string.</returns>
        Task<string> GetIntraverseIdAsync(IUser user);
    }
}
