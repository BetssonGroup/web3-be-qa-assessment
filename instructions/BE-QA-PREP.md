# Backend Engineer / Backend QA Assessment Preparation

Prepare your local machine so you can rapidly explore, run, test, and extend an existing .NET backend codebase as part of a combined assessment for Backend Engineer and Backend QA roles.

## 1. Platform & Runtime

- Install .NET8 SDK from https://dotnet.microsoft.com/download.
- Verify with: `dotnet --info` (ensure SDK8.x present).
- Windows, macOS, or Linux are all acceptable; use a recent OS version kept up to date.

## 2. IDE / Editors

Whichever you are most comfortable with:

- Visual Studio2022 (community edition is fine) with .NET + Testing workloads.
- or VS Code with C# Dev Kit extension.

## 4. Git & Version Control

- You will be asked to clone a repository for the assessment.

## 5. Assessment

This project is a combined assessment for both Backend Engineer and Backend QA candidates.

You will be given an instruction sheet with context, a general task description, and acceptance criteria. Depending on the role emphasis, you may be expected to demonstrate backend engineering skills, backend QA skills, or a combination of both.

You may be asked to:

- Examine an existing backend codebase (already compiles) that you will have to clone from GitHub.
- Read and interpret requirements, behavior, and acceptance criteria from both an implementation and validation perspective.
- Design, implement, or extend backend code where needed to satisfy the requested behavior.
- Design and implement automated tests targeting both stated requirements and likely edge conditions.
- Perform exploratory / adversarial testing to surface unknown or latent issues.
- Explain tradeoffs, risk areas, and improvement opportunities in the implementation and in the test strategy.

## 6. Environment Validation Checklist

Before the session starts confirm:

- `dotnet test` runs successfully on a sample project.
- You can debug a single test and hit breakpoints.
- You can send an HTTP request to a locally running .NET API and inspect JSON responses.

Bring curiosity. The assessment emphasizes how you explore, reason, implement, hypothesize, and validate. Strong candidates will show both sound backend engineering judgment and a disciplined QA mindset appropriate to the role focus.
