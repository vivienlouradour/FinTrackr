---
name: create-pr
description: Create a GitHub pull request targeting main from a branch, using the repository's PR template. Use only when the user explicitly asks to create or open a PR; never on your own initiative after finishing a task.
---

# Create a pull request

Branch to use: the one the user gave, otherwise the current branch.

Being asked for the PR covers renaming an unpushed branch (step 1), pushing it and creating the PR. It does not cover committing, merging, or enabling auto-merge: never do those here.

## 1. Check the branch

Run `git fetch origin`, then look at `git status` and the branch's position relative to `origin/<branch>` and `origin/main`.

- Branch is `main`, or has no commits ahead of `origin/main`: stop and say so.
- Uncommitted changes on the branch: leave them alone, and mention in the final answer that they are not in the PR.
- Branch missing on `origin`: check its name (see below), then `git push -u origin <branch>`.
- Local is ahead: `git push -u origin <branch>`.
- Local is behind: use the remote state, without pulling.
- Local and remote have diverged: stop and ask. Never force-push.

If an open PR already exists for the branch (`gh pr list --head <branch> --base main --state open`), give its link and stop. Do not edit it unless asked.

**Branch name**: `<type>/<short-description>`, in English and kebab-case, with a prefix from the table in step 2, for example `fix/settings-error-messages`.

- Not on `origin` yet and without a known prefix, such as a generated `claude/*` name: choose the type now from `git diff origin/main...<branch>`, then run `git branch -m <branch> <new-name>` before the first push. Describe the change, and drop any generated suffix. Use the new name as `<branch>` in every following step.
- New name already taken, locally or on `origin`: pick another one. Never overwrite a branch.
- Already on `origin`: keep the name, even without a known prefix, unless the user asks to rename it.

## 2. Choose the title and type

Read the whole change, not just the last commit: `git log origin/main..origin/<branch>` and `git diff origin/main...origin/<branch>`.

**Title**: short, in English, describing the overall change. No `[Tech]`, `[Feature]` or similar prefix: labels carry that information.

**Type**: exactly one. It is only carried by the label (step 4): do not repeat it in the body.

| Label            | Branch       | Nature of the change                                 |
| ---------------- | ------------ | ---------------------------------------------------- |
| `type: feature`  | `feature/*`  | New or extended behavior for the user or API clients |
| `type: fix`      | `fix/*`      | Corrects a wrong behavior                            |
| `type: refactor` | `refactor/*` | Restructures code without changing its behavior      |
| `type: tech`     | `tech/*`     | Tooling, dependencies, CI, configuration             |
| `type: docs`     | `docs/*`     | Documentation only                                   |
| `type: test`     | `test/*`     | Tests only                                           |

Start from the branch name, then check it against the diff. If they clearly disagree, or the branch has no known prefix, follow the main purpose of the diff and say so in the report.

Check that the label exists with `gh label list --limit 100`. Never create a label or use one that is not in that list. If it is missing, create the PR without it and report the PR as not fully classified.

Never set `area: *` labels: GitHub Actions derives them from the changed files (`.github/labeler.yml`).

## 3. Write the body

Start from [.github/pull_request_template.md](../../../.github/pull_request_template.md), read at the time of use. Write in English.

- Keep every heading, in order, and remove the HTML comments.
- Never use checkboxes (`- [ ]`), in any section: GitHub counts them as tasks and shows a progress counter in the PR list.
- Always fill in `Summary`. Fill in another section only if it tells the reviewer something useful; otherwise leave it empty under its heading, with no "N/A" or filler. A small PR may have only a summary.
- Be as concise and technical as possible: one or two sentences for `Summary`, then short bullets. No marketing tone, and no paraphrase of the diff line by line.
- Name what is touched: components, classes, endpoints, migrations, configuration keys, packages. Say what was added, changed or removed.
- Use Markdown where it makes the text faster to read: `code` for identifiers and paths, **bold** for the component a bullet is about, a table to compare or list many items, a fenced block for a request or command, a Mermaid diagram for a non-trivial flow. Do not add formatting for decoration.
- Fill in `Screenshots` whenever the PR changes what the webapp displays, as described below. Otherwise leave it empty.
- State only what the diff or this conversation supports. In `Tests`, separate what was run from what is left to do, and never claim that something was tested if it was not.
- End the body with the line `_Generated by AI_`, on its own after the last section. It replaces any default attribution line of the tool you run in: add no tool name, link or emoji.

Save the body as UTF-8 in a temporary file outside the repository.

### Screenshots

The repository is public: never capture the user's real data. Use an empty or test database, as described in `sources/backend/AGENTS.md`.

Serve the webapp from the branch, with the API if the page needs it. If port 4200 is taken by a server you did not start, use another port. Then save each capture as a PNG in the folder of the body file:

```
npx --yes playwright screenshot --channel=chrome --viewport-size=1280,800 --color-scheme=light --lang=en --wait-for-selector=h1 http://localhost:4200/<route> <folder>/<name>.png
```

- `--channel` uses the installed browser: `chrome` or `msedge`. Do not download another one.
- Take the main changed screens only, four images at most, covering phone (`375,812`) and desktop (`1280,800`), light and dark between them.
- Wait for a selector that only exists once the page is ready, then open each image and check it before using it.
- Reference each image in the section with a relative path and a useful alternative text: `![Settings on desktop, light theme](./settings-desktop-light.png)`. Step 4 uploads it.
- Stop the servers you started, and never commit the images.

If a capture is not possible, leave the section empty and tell the user why.

## 4. Create the PR

```
gh pr create --base main --head <branch> --title "<title>" --body-file <file> --label "type: <type>"
```

Add `--attach <folder>/<name>.png` for each screenshot: `gh` uploads the file and replaces its path in the body. If `gh pr create --help` does not list `--attach`, `gh` is too old: leave `Screenshots` empty and tell the user to update it.

If an upload fails, the PR is still created and `gh` exits with an error: do not create it again. Retry with `gh pr edit <number> --body-file <file>` and the same `--attach` options.

Create a regular PR, not a draft unless asked. Never run `gh pr merge`, with or without `--auto`.

If `gh` is missing or not authenticated, do not install it or look for a token. Push the branch, then give the user this link with URL-encoded values, so that they only have to click "Create pull request":

```
https://github.com/<owner>/<repo>/compare/main...<branch>?expand=1&title=<title>&body=<body>&labels=<label>
```

In that case `gh` cannot check for an existing PR either: say so, and say clearly that the PR is not created yet.

## 5. Check the result

Run `gh pr view <number> --json labels,body`.

- **Type**: exactly one `type: *` label must be present. If it is missing, add it with `gh pr edit <number> --add-label "type: <type>"`. Until it is there, the PR is not fully classified.
- **Area**: added by the `area-labels` check, usually within a minute. If it is still running, wait and look once more, then report it as pending. If it failed, report the error; do not add the labels by hand. No `area: *` label is normal when only files outside every area changed, such as the root documentation.
- **Screenshots**: every image must point to a GitHub URL, with no local path left.

## 6. Report

Give the PR link, its title, its labels, and anything the user needs to act on (renamed branch, uncommitted changes, missing screenshot, missing label).
