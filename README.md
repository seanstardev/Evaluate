# Evaluate

A small expression-evaluator presentation for the Sony technical exercise.
Sean wrote the original evaluator. OpenAI Codex subsequently fixed the parser and arithmetic and added regression tests. The shared presentation shows the
evaluation outcome, fault description and recorded calculation stages.

[Try Evaluate in your browser](https://seanstar.co.uk/Evaluate/)

![Evaluate application showing an expression, its result and calculation stages](snap.png)

## Build and run

From this repository root, using .NET SDK 9.0.102 or a later 9.0.1xx patch:

```powershell
dotnet restore source/Evaluate.sln
dotnet build source/Evaluate.sln -c Debug --no-restore
dotnet run --project source/Evaluate.App.Avalonia
```

The desktop application targets Windows and requires Microsoft Edge WebView2 Runtime.
The presentation files are copied beside the executable in `Web/`.
In Visual Studio, use Evaluate.App.Avalonia as the startup project.

## Run the assignment examples and regression tests

```powershell
dotnet test source/Evaluate.Tests/Evaluate.Tests.csproj
```

`Evaluate.Tests` uses xUnit and appears in the solution/Test Explorer. Its theory
covers the five assignment-table examples in left-to-right mode: four successful numeric results and
the expected failure for the missing closing bracket. The invalid example has no
numeric expectation because the assignment lists its result as N/A.
`Evaluate.Rmvc` grants this test assembly internal access through InternalsVisibleTo.

The evaluator reads unsigned decimal integer literals and binary operators.
Parentheses group calculations. The default mode evaluates left to right.
Unchecking Left to right gives multiplication and division precedence.
Integer division truncates towards zero. A malformed expression, division by
zero or an out-of-range 32-bit literal or intermediate result returns a fault.
Tests include 4,000 small three-operand cases across both modes.

## Publish the website

```powershell
./source/Evaluate.App.Web/Publish.ps1
```

The script creates a timestamped `artifacts/web/` directory under this repository.
Upload **all contents of its wwwroot directory**, including `.htaccess`, `_framework`
and licences, into the website's `/Evaluate/` directory. `index.html` sits directly
inside that directory. The app runs client-side; no server-side .NET or Node service
is needed. Test through an HTTP(S) static server, rather than opening index.html
directly from disk. An explicit new `-OutputDirectory` is supported.

The folder-local Apache configuration supplies WASM/JavaScript MIME types. If the
host prohibits `.htaccess`, configure equivalent MIME types through hosting settings.
This first scaffold uses the existing .NET 9 toolchain; moving to a supported SDK
and runtime is a follow-up before treating it as a maintained production release.

## Source map

| Project | Responsibility |
| --- | --- |
| Evaluate.Rmvc | Model, commands, stateless mediators and immutable contracts; .NET Standard 2.0 |
| Evaluate.App.Core | Four view adapters, bridge and standalone HTML/CSS/JS; .NET Standard 2.0 |
| Evaluate.App.Avalonia | Windows native WebView shell and desktop lifecycle |
| Evaluate.App.Web | Browser .NET WebAssembly shell and static publishing |
| Evaluate.Tests | xUnit coverage of the assignment examples, with internal access to Evaluate.Rmvc |

Start at `source/Evaluate.Rmvc/CommandBase.cs`, `Facade.cs` and
`Rmvc/Model/Expression/ExpressionModel.cs`. The complete presentation lives in
`source/Evaluate.App.Core/Web/index.html`, `app.css` and `app.js`.

Input changes submit one command through ExpressionMediator. That command calls
ExpressionModel and forwards its immutable EvaluationResultDto through ResultMediator.
The fault description appears beside the Fail pill and clears on new input or success.
Successful results show their recorded stages in a numbered list beneath the
answer. Each row highlights the supplied character range in the original before
and after strings, with an arrow between them. Editing the input clears old stages.
The renderer rejects results for older input revisions. Whitespace normalisation is
display-only: the original text reaches the model and remains in the input field.
The banner has its own ITitleBannerView contract, adapter and mediator.

All assistant scratch, internal checks and evidence are in the ignored root `.tmp.ai/`.
The test provider relaxed the original AI restriction following discussion with Sean;
the application scaffold is AI-assisted and the test file records the later AI-assisted evaluator changes.

See [third-party notices](THIRD-PARTY-NOTICES.md).

## Scaffold verification

Debug and Release solution builds pass with zero warnings/errors. Temporary checks
cover the RMVC journey and published browser input/result delivery, rapid edits,
stale-result rejection, empty input, literal rendering and narrow-screen layout.
The native Windows app has been checked for rendering, input and clean shutdown.
The maintained C# checker passes its documented mechanical subset for all 33
handwritten production and scratch-check C# files; actor ownership, retained-input
guards, result immutability, lifetimes and rendered layout were also reviewed manually.

Browser publishing succeeds with known RMVC/Newtonsoft IL2104 and System.Data
IL2026 trim-analysis warnings. This is a tested initial scaffold, not AOT/trim
certification.
