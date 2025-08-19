using Microsoft.EntityFrameworkCore;
using NetCoreIdentity.DTO;
using NetCoreIdentity.Entity;
using NetCoreIdentity.DbContext;

namespace NetCoreIdentity.Services
{
    public class TodoService : ITodoService
    {
        private readonly AuthDbContext _context;

        public TodoService(AuthDbContext context)
        {
            _context = context;
        }

        public async Task<TodoDto> CreateAsync(CreatedTodoDto dto, string createdBy)
        {
            var todo = new Todo
            {
                Name = dto.Name,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            await _context.Todos.AddAsync(todo);
            await _context.SaveChangesAsync(); // <- wajib supaya data tersimpan

            return new TodoDto
            {
                Id = todo.Id,
                Name = todo.Name,
                Description = todo.Description,
                CreatedAt = todo.CreatedAt,
                CreatedBy = todo.CreatedBy
            };
        }

        public async Task<IEnumerable<TodoDto>> GetAllAsync()
        {
            return await _context.Todos
                .Select(todo => new TodoDto
                {
                    Id = todo.Id,
                    Name = todo.Name,
                    Description = todo.Description,
                    CreatedAt = todo.CreatedAt,
                    CreatedBy = todo.CreatedBy
                })
                .ToListAsync();
        }

        public async Task<TodoDto?> GetByIdAsync(int id)
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null) return null;

            return new TodoDto
            {
                Id = todo.Id,
                Name = todo.Name,
                Description = todo.Description,
                CreatedAt = todo.CreatedAt,
                CreatedBy = todo.CreatedBy
            };
        }

        public async Task<TodoDto?> UpdateAsync(int id, UpdateTodoDto dto)
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null) return null;

            todo.Name = dto.Name;
            todo.Description = dto.Description;

            await _context.SaveChangesAsync();

            return new TodoDto
            {
                Id = todo.Id,
                Name = todo.Name,
                Description = todo.Description,
                CreatedAt = todo.CreatedAt,
                CreatedBy = todo.CreatedBy
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null) return false;

            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
