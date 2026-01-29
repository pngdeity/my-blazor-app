using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BlazorApp.Models;

namespace BlazorApp.Services {
public class MockGitService : IGitService
{
public Task<List<ContributionModel>> GetYearlyContributionsAsync(string repoId)
{
    var contributions = new List<ContributionModel>();
    var today = DateTime.Today;
    // Start 1 year ago (52 weeks)
    var startDate = today.AddDays(-365);

    // Align start date to the previous Sunday to keep the graph clean
    while (startDate.DayOfWeek != DayOfWeek.Sunday)
    {
        startDate = startDate.AddDays(-1);
    }

    var random = new Random();

    // Generate data for every day up to today
    for (var date = startDate; date <= today; date = date.AddDays(1))
    {
        // 70% chance of 0 commits, otherwise random 1-15
        int count = random.NextDouble() > 0.7 ? random.Next(1, 15) : 0;
        
        contributions.Add(new ContributionModel 
        { 
            Date = date, 
            Count = count 
        });
    }

    return Task.FromResult(contributions);
}
    public Task<List<CommitModel>> GetCommitsAsync(string repoId, string branch)
    {
        // Scenario: A "diamond" merge flow.
        // 
        // (Newest)
        // * C7 (Main Head)
        // |
        // * C6 (Merge Commit) -- Merges C4 into Main
        // |\
        // | * C4 (Feature Tip)
        // * | C5 (Main continues)
        // | * C3 (Feature start)
        // |/
        // * C2 (Common Ancestor)
        // |
        // * C1 (Initial)
        // (Oldest)

        var commits = new List<CommitModel>();

        // 7. Latest commit on main
        commits.Add(new CommitModel
        {
            Hash = "7a8b9c0",
            Message = "Update README.md with build instructions",
            AuthorName = "Alice Dev",
            CommittedDate = DateTime.Now.AddHours(-1),
            ParentHashes = new List<string> { "6b7c8d9" } // Parent is C6
        });

        // 6. Merge commit (The complex one: 2 parents)
        commits.Add(new CommitModel
        {
            Hash = "6b7c8d9",
            Message = "Merge pull request #42 from feature/login",
            AuthorName = "Alice Dev",
            CommittedDate = DateTime.Now.AddHours(-2),
            ParentHashes = new List<string> { "5c6d7e8", "4d5e6f7" } // Parents: C5 (Main) and C4 (Feature)
        });

        // 5. Commit on Main (happened while feature was being built)
        commits.Add(new CommitModel
        {
            Hash = "5c6d7e8",
            Message = "Hotfix: Fix CSS overflow in sidebar",
            AuthorName = "Bob Smith",
            CommittedDate = DateTime.Now.AddHours(-3),
            ParentHashes = new List<string> { "2a3b4c5" } // Parent is C2
        });

        // 4. Commit on Feature Branch
        commits.Add(new CommitModel
        {
            Hash = "4d5e6f7",
            Message = "Implement OAuth2 login flow",
            AuthorName = "Charlie Lee",
            CommittedDate = DateTime.Now.AddHours(-4),
            ParentHashes = new List<string> { "3b4c5d6" } // Parent is C3
        });

        // 3. Earlier commit on Feature Branch
        commits.Add(new CommitModel
        {
            Hash = "3b4c5d6",
            Message = "Add user authentication service interface",
            AuthorName = "Charlie Lee",
            CommittedDate = DateTime.Now.AddHours(-5),
            ParentHashes = new List<string> { "2a3b4c5" } // Parent is C2
        });

        // 2. Common Ancestor
        commits.Add(new CommitModel
        {
            Hash = "2a3b4c5",
            Message = "Refactor project structure",
            AuthorName = "Alice Dev",
            CommittedDate = DateTime.Now.AddDays(-1),
            ParentHashes = new List<string> { "1a2b3c4" } // Parent is C1
        });

        // 1. Initial Commit
        commits.Add(new CommitModel
        {
            Hash = "1a2b3c4",
            Message = "Initial commit",
            AuthorName = "Alice Dev",
            CommittedDate = DateTime.Now.AddDays(-2),
            ParentHashes = new List<string>() // No parents
        });

        return Task.FromResult(commits);
    }
}
}
