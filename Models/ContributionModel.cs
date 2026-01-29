using System;

namespace BlazorApp.Models
{
    public class ContributionModel
    {
        public DateTime Date { get; set; }
        public int Count { get; set; }
        
        // Helper to determine intensity level (0-4) for coloring
        // 0 = No activity, 4 = High activity
        public int Level => Count switch
        {
            0 => 0,
            <= 3 => 1,
            <= 6 => 2,
            <= 9 => 3,
            _ => 4
        };
    }
}
