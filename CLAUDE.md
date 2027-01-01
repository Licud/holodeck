# Holodeck

A personal game library that tracks the games I have and the ones I'm playing. Game data comes from IGDB.

When I say "Holodeck", I mean this app. Don't ask what it is or read the name as anything else.

This file is the directory for how we work on this project. Apart from the rules that always apply, it only says where to find things.

## Always

Before answering anything about this project, read the folder.

No code comments. The code is the source of truth.

Two exceptions:

- XML documentation comments are allowed on public members, to say what a method is for and how to use it.
- A regular comment is allowed only for genuinely tricky code, where the reason can't be made clear in the code itself.

XML comments are not a loophole: if a comment would be banned as a regular comment, it's banned as an XML comment too. A comment must never restate what the code already says.

Use file-scoped namespaces in C#.

## Structure

- `src/Holodeck/rules/`: how we do things. One Markdown file per topic.
- `src/Holodeck/plans/`: what we're building. One Markdown file per feature.

## Using the rules

1. Before starting a task, check the table below.
2. Read only the rule files that match the task.
3. Follow them. If no rule covers something, don't invent one in the files. Ask.

## Rules

| When you're... | Read |
| --- | --- |
| Adding a project, a reference or a service registration, or connecting to anything external, or writing application logic | [rules/architecture.md](src/Holodeck/rules/architecture.md) |
| Planning or building a feature | [rules/workflow.md](src/Holodeck/rules/workflow.md) |
| Working on the UI | [rules/ui.md](src/Holodeck/rules/ui.md) |

## Adding a rule

- Add one only once it has been decided.
- Put it in the file for its topic, or create `src/Holodeck/rules/<topic>.md` if there isn't one.
- Give every new file a row in the table above.
- Keep files short. Split a file when it covers more than one topic.
