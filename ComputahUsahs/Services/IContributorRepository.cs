using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;

namespace ComputahUsahs.Services;

public interface IContributorRepository
{
    Task<ICollection<Contributor>> ReadAllAsync(int projectId);
    Task<Contributor?> ReadAsync(string userId, int projectId);
    Task<Contributor> CreateAsync(Contributor contributor);
    Task<bool> UpdateRoleAsync(string userId, int projectId, ContributorRole role);
    Task<bool> DeleteAsync(string userId, int projectId);
    Task<bool> StatusAsync(string userId, int projectId);

}