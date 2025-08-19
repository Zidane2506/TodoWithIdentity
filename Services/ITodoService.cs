using System.Collections.Generic;
using System.Threading.Tasks;
using NetCoreIdentity.DTO;

namespace NetCoreIdentity.Services
{
    public interface ITodoService
    {
        Task<TodoDto> CreateAsync(CreatedTodoDto dto, string createdBy);
        Task<IEnumerable<TodoDto>> GetAllAsync();
        Task<TodoDto?> GetByIdAsync(int id);
        Task<TodoDto?> UpdateAsync(int id, UpdateTodoDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
