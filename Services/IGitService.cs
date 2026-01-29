using BlazorApp.Models;

namespace BlazorApp.Services
{
    public interface IGitService {
    // Fetches a list of commits for a specific repo and branch reference
    Task<List<CommitModel>> GetCommitsAsync(string repoId, string branch);
    Task<List<ContributionModel>> GetYearlyContributionsAsync(string repoId);
    }
}
