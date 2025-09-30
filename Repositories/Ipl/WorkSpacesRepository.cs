using WorkSpace.Data;
using WorkSpace.Model;
using Microsoft.EntityFrameworkCore;
using WorkSpace.Commom.Ipl;

namespace WorkSpace.Repositories.Ipl
{
    public class WorkSpacesRepository : BaseGenericRepository<WorkSpaces>, IWorkSpacesRepository
    {
        public WorkSpacesRepository(AppDbContext _context) : base(_context)
        {
            
        }
        public async Task<IEnumerable<WorkspaceImage>> GetWorkspaceImagesAsync(int workspaceId)
        {
            return await _context.WorkspaceImages
                .Where(wi => wi.WorkspaceId == workspaceId)
                .ToListAsync();
        }      
    }
}
