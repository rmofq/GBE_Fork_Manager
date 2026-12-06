# Contributing

## Shared Workflow Source

For work in this local workspace, use the shared baseline at `../GITHUB_FLOW_TEMPLATE.md` and follow this project-specific adaptation. Project commands and constraints below refine the template. The shared template is outside this repository, so this guide remains self-contained for other contributors; keep it synchronized when the template's workflow changes.

## Repository

- GitHub repository: `rmofq/GBE_Fork_Manager`
- Default branch: `main`
- Pull requests are required. Do not push directly to `main`.
- Use short-lived branches named `feature/<name>`, `fix/<name>`, `refactor/<name>`, `docs/<name>`, `test/<name>`, or `chore/<name>`.
- Squash-merge approved pull requests unless the repository maintainers specify otherwise.

## Authentication

- Configure `gh` or Git Credential Manager to use an authorized PAT through a secure credential flow. Do not pass the token as a command-line argument or embed it in a remote URL.
- For REST API requests only, use a least-privilege token held securely and supplied through `GITHUB_TOKEN`.
- Never commit, print, hardcode, or place credentials in a remote URL. If a token is exposed, revoke and replace it immediately.
- REST requests must use `Authorization: Bearer ${GITHUB_TOKEN}`. Never put the token value in commands, documentation, or logs.

## Workflow

1. Inspect `git status`, the current branch, and the diff before changing anything. Preserve existing local changes.
2. Fetch and update `main` when the working tree is clean and the local branch can be fast-forwarded safely:

   ```sh
   git fetch origin
   git switch main
   git pull --ff-only origin main
   ```

3. Create a feature branch from the updated `main`:

   ```sh
   git switch -c <type>/<descriptive-name>
   ```

4. Keep changes focused and follow `AGENTS.md` and existing module ownership. Assess `CHANGELOG.md` for every PR; add an `Unreleased` entry for meaningful user-facing, behavior, test, tooling, or workflow changes. If no entry is appropriate, explain why in the PR description. Change version metadata only for an approved release.
5. Run validation before requesting review:

   ```sh
   dotnet build GBE_Fork_Manager.csproj
   dotnet test Tests/GBE_Fork_Manager.Tests.csproj
   ```

6. Review `git status` and `git diff`; stage only intended files. Commit with a concise message such as `fix: correct generator preflight handling`.
7. Push the feature branch and open a PR. Prefer GitHub CLI:

   ```sh
   git push -u origin <branch>
   gh pr create --base main --head <branch> --title "<PR title>" --body "<PR description>"
   ```

8. Review the diff and CI results, address requested changes, and obtain any required approval. Run the local build and tests. Only after the PR is intentionally ready, enable automatic squash merging:

   ```sh
   gh pr merge <PR_NUMBER> --auto --squash
   ```

   Do not bypass failed or pending requirements. With no required checks, GitHub may merge immediately or reject auto-merge because the PR is already clean; configure a required check if deferred merging is desired. Run the command only after review and local validation. After GitHub reports the PR merged, update local `main` with `git pull --ff-only origin main` and verify the working tree.

## Build and Release

- Build: `dotnet build GBE_Fork_Manager.csproj`
- Tests: `dotnet test Tests/GBE_Fork_Manager.Tests.csproj`
- Changelog: add a concise entry to `CHANGELOG.md` for user-visible features, fixes, or behavior changes. Match the existing release heading format, `## [VERSION] - YYYY-MM-DD`; do not invent a release version/date for an ordinary PR.
- Version: update version metadata only when the change is part of an approved release. No project-file version property or automated versioning command is currently documented.
- Publish: no current publish command is documented. Verify the maintained packaging procedure before publishing; do not overwrite the existing `Release/` artifacts without confirming the intended output.
- The changelog records a historical standalone Windows x64 output, but it does not specify the exact publish flags or asset-upload procedure.

## Auto-Merge Requirements

- GitHub repository setting **Allow auto-merge** must be enabled.
- This repository currently has no `.github/workflows` CI checks and `main` is unprotected. GitHub may merge a clean PR immediately or reject queuing auto-merge when no requirements remain. Run the documented local build/tests and review the PR before invoking the command; add required CI checks for a deferred automatic merge.
- Branch protection and CI are optional safeguards for this personal project. Add them if GitHub-enforced pull-request or status-check gates are desired; do not configure nonexistent checks as required.

## Completion Report

Report the changed files, validation results, commit hash, PR URL and merge status, release version/URL if applicable, and remaining issues. Do not claim a build, test, merge, or release succeeded unless it was verified. Never expose credentials. Ask before destructive or high-risk operations.
