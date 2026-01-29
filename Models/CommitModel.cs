using System;
using System.Collections.Generic;

namespace BlazorApp.Models
{
    public class CommitModel
    {
        /// <summary>
        /// The full SHA-1 hash of the commit.
        /// </summary>
        public string Hash { get; set; } = string.Empty;

        /// <summary>
        /// A convenient read-only property to get the first 7 characters of the hash.
        /// </summary>
        public string ShortHash => !string.IsNullOrEmpty(Hash) && Hash.Length > 7 
            ? Hash.Substring(0, 7) 
            : Hash;

        /// <summary>
        /// The commit log message.
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// The name of the author.
        /// </summary>
        public string AuthorName { get; set; } = string.Empty;

        /// <summary>
        /// The email of the author (useful for generating avatars like Gravatar).
        /// </summary>
        public string AuthorEmail { get; set; } = string.Empty;

        /// <summary>
        /// The timestamp when the commit was created.
        /// </summary>
        public DateTime CommittedDate { get; set; }

        /// <summary>
        /// A list of parent commit hashes. 
        /// 0 parents = Initial commit.
        /// 1 parent = Regular commit.
        /// 2+ parents = Merge commit.
        /// </summary>
        public List<string> ParentHashes { get; set; } = new List<string>();
    }
}
