using Domain.Entities;

namespace Infrastructure.Repositories.Interfaces;

public interface IUsuarioRepository
{
    Task Create(Usuario usuario);
    Task<Usuario?> GetById(int id);
    Task<Usuario?> GetByEmail(string email);
    Task<Usuario?> GetByGoogleId(string googleId);
    void Update(Usuario usuario);
    Task SaveChangesAsync();
}
