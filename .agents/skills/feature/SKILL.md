---
name: feature
description: Take a feature specification to working code in FinTrackr - questions, an implementation plan submitted to the user, then the implementation once the plan is approved. Use when the user gives a feature specification or asks to plan or implement a feature. Not for small fixes, questions or tooling changes.
---

# Implement a feature

Specification: the one the user gave, as text or as a file. If there is none, ask for it and stop.

Talk to the user in their language. Until the plan is approved, do not change any file, create a branch or install anything.

## 1. Understand

- Read `AGENTS.md`, then `sources/backend/AGENTS.md` and `sources/webapp/AGENTS.md` for each side the feature touches.
- Read the existing code the feature extends, and its tests. Look for something to reuse before planning something new.
- Compare the specification with the code and the rules. Note what is missing, ambiguous or contradictory.

## 2. Ask

Ask only what changes the plan and cannot be found in the code: business rules, edge cases, what happens to existing data. Group the questions and give a recommended answer to each. For the rest, choose the simplest option and list it in the plan as an assumption.

For anything involving money, make sure these are settled when they apply: rounding, currency, fees, sign of quantities, and time zone of dates.

## 3. Submit the plan

Present the plan in the conversation; do not write it to the repository. Keep it short enough to be read in full, and leave out sections that do not apply:

1. **Goal**: what the user will be able to do, in one or two sentences.
2. **Data**: entities, fields, relations, delete behavior, migration, effect on existing data.
3. **API**: for each endpoint, the method, route, request, response and errors.
4. **Screens**: route, content, actions, states, phone and desktop layouts, spartan components to use or add.
5. **Tests**: the cases that will be covered, including the calculations with example values.
6. **Steps**: the order of the work, with the main files.
7. **Assumptions and exceptions**: choices made without asking, any departure from an `AGENTS.md` rule and why, any new package.
8. **Out of scope**: what a reader could expect but will not be done.

If the feature is too large to review in one pull request, propose a split and plan only the first part.

Then **stop and wait for the user**. Only a clear approval starts the implementation. A question, a remark or a correction is not one: answer it, update the plan, show what changed and wait again.

When a correction would also apply to future features, propose adding it to the matching `AGENTS.md`.

## 4. Implement

- Check `git status` in the user's checkout. Uncommitted changes there will not be in the worktree: if some belong to the feature, ask the user what to do with them before starting. Never move, commit or delete them yourself.
- Work in a dedicated git worktree, on a branch `feature/<short-name>` created from an up-to-date `origin/main`, unless the user says otherwise. If the session is already in a worktree, use it. Leave the user's checkout as it is.
- Install the dependencies in the worktree (`npm ci` in `sources/webapp`) if the feature touches the frontend.
- Do the backend first, with its tests, then the frontend against the real API.
- Follow the plan. If it turns out to be wrong on data, the API contract or visible behavior, stop and ask. Decide smaller details yourself and report them.

## 5. Verify

- Build, format and test each side you changed, with the commands in its `AGENTS.md`.
- For screens, run the API and the webapp and go through the feature in a browser: phone and desktop, light and dark, empty and error states. Use a separate database for test data, as described in the backend `AGENTS.md`, never the user's. If port 4200 or 5212 is taken by a server you did not start, do not stop it: use other ports, without committing that change.
- Go through the plan point by point and compare it with the result.

## 6. Report

Say what now works, what departs from the plan and why, what was verified and how, and what was not. Give the branch and the path of the worktree. Then ask the user whether to commit and open the pull request, and wait for the answer.

## 7. Open the pull request

Only after a clear yes:

1. Commit the files of the feature, and nothing else.
2. Follow the `create-pr` skill (`.agents/skills/create-pr/SKILL.md`), which pushes the branch and creates the pull request.

Never merge. Keep the worktree until the user says the pull request is done, for review corrections.
