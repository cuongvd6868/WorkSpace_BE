using WorkSpace.Commom.Ipl;
using WorkSpace.Model;

namespace WorkSpace.Repositories
{
    public interface IWorkSpacesRepository : IGenericRepository<WorkSpaces>
    {
       
        Task<IEnumerable<WorkspaceImage>> GetWorkspaceImagesAsync(int workspaceId);
    }
}
