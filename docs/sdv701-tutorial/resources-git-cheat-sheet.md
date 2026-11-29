<!-- Source: https://nmit-github.github.io/SDV701/docs/resources/git-cheat-sheet (saved 2026-11-25) -->

# Git Cheat Sheet

## Basics

Use this handy git cheat sheet guide to enhance your workflow. This Git cheat sheet saves you time when you just can't remember what a command is or don't want to use git help in the command line.

| Command | Description |
|---|---|
| `git init <directory>` | Create empty Git repo in specified directory. Run with no arguments to initialize the current directory as a git repository. |
| `git clone <repo>` | Clone repo located at `<repo>` onto local machine. Original repo can be located on the local filesystem or on a remote machine via HTTP or SSH. |
| `git config user.name <name>` | Define author name to be used for all commits in current repo. Developers commonly use --global flag to set config options for current user. |
| `git add <directory>` | Stage all changes in `<directory>` for the next commit. Replace `<directory>` with a `<file>` to change a specific file. |
| `git commit -m "<message>"` | Commit the staged snapshot, but instead of launching a text editor, use `<message>` as the commit message. |
| `git status` | List which files are staged, unstaged, and untracked. |
| `git log` | Display the entire commit history using the default format. For customization see additional options. |
| `git diff` | Show unstaged changes between your index and working directory. |

## Undoing Changes

| Command | Description |
|---|---|
| `git revert <commit>` | Create new commit that undoes all of the changes made in `<commit>` , then apply it to the current branch. |
| `git reset <file>` | Remove `<file>` from the staging area, but leave the working directory unchanged. This unstages a file without overwriting any changes. |
| `git clean -n` | Shows which files would be removed from working directory. Use the `-f` flag in place of the `-n` flag to execute the clean. |

## Configuration

| Command | Description |
|---|---|
| `git config --global <br />user.name <name>` | Define the author name to be used for all commits by the current user. |
| `git config --global <br />user.email <email>` | Define the author email to be used for all commits by the current user. |
| `git config --global<br/>alias. <alias-name><br /><git-command>` | Create shortcut for a Git command. E.g. alias.glog “log --graph --oneline” will set ”git glog” equivalent to ”git log --graph --oneline. |
| `git config --system core.editor` | Set text editor used by commands for all users on the machine. `<editor>` arg should be the command that launches the desired editor (e.g., vi). |
| `git config --global --edit` | Open the global configuration file in a text editor for manual editing. |

Source: Atlassian. (2021, February 5). *Git cheat sheet | Atlassian Git Tutorial*. Atlassian. [https://www.atlassian.com/git/tutorials/atlassian-git-cheatsheet](https://www.atlassian.com/git/tutorials/atlassian-git-cheatsheet)
