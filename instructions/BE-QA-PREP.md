# Backend QA / Test Assessment Preparation

Prepare your local machine so you can rapidly explore, execute, and extend automated tests around an existing .NET backend codebase.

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

You will be given an instruction sheet with some context, a general task description, and acceptance criteria to test against. 

You will be asked to:

- Examine an existing backend codebase (already compiles) that you will have to clone from GitHub.
- Design and implement additional automated tests targeting existing requirements.
- Perform exploratory / adversarial testing to surface unknown or latent issues.
- Reason aloud about risk areas, potential edge conditions, and improvement opportunities in test coverage.

## 6. Environment Validation Checklist

Before the session starts confirm:

- `dotnet test` runs successfully on a sample project.
- You can debug a single test and hit breakpoints.
- You can send an HTTP request to a locally running .NET API and inspect JSON responses.

Bring curiosity. The assessment emphasizes how you explore, hypothesize, and validate not just writing happy-path tests. Thinking outside the box is also important.
