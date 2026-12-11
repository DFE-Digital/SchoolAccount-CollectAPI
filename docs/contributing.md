# Contributing

This guide covers how to branch, commit, and raise pull requests on this repository, and how branch naming links work
back to Jira.

## Branch naming

Branch from `main` using the convention:

- `<type>` - Either task, feature or bugfix.
- `<Jira-key>` - This is the Jira issue id e.g. `SAB-123` and what links with the branch.
- `<short-description>` - A few words describing the change.

### Good

```text
task/SAB-123-fix-login-redirect
feature/SAB-456-add-school-search-feature
```

### Avoid

```text
task/fix-login-redirect         # no issue key — won't link to Jira
feature/SAB-456                 # no description — hard to scan in a branch list
my-branch                       # no type prefix, no key
```

### Why the Jira key matters

An integration between both Github and Jira exist for this repository. The integration scans branch names, commit
messages, pull request titles and descriptions for anything matching the Jira issue key pattern (PROJECT-NUMBER) and
automatically links it to the matching ticket.

If the key is missing, malformed, or uses a project prefix that doesn't exist in Jira, nothing links — the ticket won't
show the branch, commit, or PR. Include the key in the branch name as the minimum needed to make linking work.

## Commits

- Group files that share a concern or belong to the same change into one commit; keep unrelated changes in separate
  commits.
- Commit often - small, focused commits are easier to review, revert, and understand than large ones.
- Write a clear message - a short summary line explaining what changed and why. Use the imperative mood ("Add", "Fix",
  "Update"), and keep the summary under 72 characters. Add a description after a blank line to explain the change
  further.
- Leave the Jira key out of the summary line, where it uses up space needed to describe the change. Put it in the
  description instead, which still links the commit to the Jira issue.

### Good

```text
Add null reference check on login redirect

Users without an organisation were sent to an error page after signing in.

SAB-123
```

### Avoid

```text
fixed stuff                                          # doesn't say what changed
WIP                                                  # doesn't say what changed
SAB-123 Add null reference check on login redirect   # Jira key uses up the summary line
Changed the login controller and tidied the CSS      # unrelated changes in one commit
```

For further guidance on [how to write a good commit message](https://cbea.ms/git-commit/).

## Pull requests (PR)

1. Open a PR in the [github project repository](https://github.com/DFE-Digital/SchoolAccount-CollectAPI/pulls) against main
2. Keep the PR focused on a single ticket where possible
3. Write the PR title like a commit summary (e.g. Add school search filter). Leave the Jira key out, because the title
   becomes the commit summary when the PR is squash merged
4. Add a description explaining what the PR does, along with the Jira key and the acceptance criteria from the associated
   ticket
5. Tests are written and pass for the changes, maintaining at least 70% code coverage
6. Build workflow passes 
7. PR is reviewed by a team member
8. Squash and commit merging is preferred following the commit message guidance
