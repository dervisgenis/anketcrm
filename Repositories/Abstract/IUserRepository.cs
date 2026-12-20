using Internet_1.Models.Entities;
using Internet_1.ViewModels;

namespace Internet_1.Repositories.Abstract;

/// <summary>
/// AspNetUsers tablosunun repository sözleşmesi.
/// Kullanıcı ekleme, şifre ve rol işlemleri Identity'nin UserManager'ı ile yapılır;
/// bu repository listeleme ve toplu silme gibi sorgular içindir.
/// </summary>
public interface IUserRepository : IRepository<User>
{
    Task<List<UserListItemViewModel>> GetListAsync(string? search, string? role);
    Task DeleteWithDetailsAsync(int id);
}
