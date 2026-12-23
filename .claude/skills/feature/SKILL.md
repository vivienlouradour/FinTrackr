---
name: feature
description: Take a feature specification to working code in FinTrackr - questions, an implementation plan submitted to the user, then the implementation once the plan is approved. Use when the user gives a feature specification or asks to plan or implement a feature. Not for small fixes, questions or tooling changes.
argument-hint: "<specification or path to a file>"
---

Specification given by the user (may be empty, then use the conversation): `$ARGUMENTS`

Read [.agents/skills/feature/SKILL.md](../../../.agents/skills/feature/SKILL.md) and follow it. The instructions live there so that every agent shares them: edit that file, not this one.

In Claude Code, do steps 1 to 3 in plan mode: enter it with `EnterPlanMode`, ask questions with `AskUserQuestion`, and submit the plan with `ExitPlanMode`.

Once the plan is approved, create the worktree with `EnterWorktree`, then check that its branch has the expected name and starts from `origin/main`; fix it before the first change if not.
