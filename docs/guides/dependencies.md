# Dependencies

This guide lists the dependencies of `POC.Ajax` and explains how to update the front-end libraries.

---

## Server

- Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation
- Microsoft.VisualStudio.Azure.Containers.Tools.Targets
- Microsoft.VisualStudio.Web.CodeGeneration.Design

---

## Front-end

- Bootstrap
- jQuery

### Updating a library

Change its version in `src/POC.Ajax/libman.json` and run in the same folder:

```powershell
dotnet tool install -g Microsoft.Web.LibraryManager.Cli
libman restore
```

In Visual Studio, right-click `libman.json` and select "Restore Client-Side Libraries" instead of running the commands.

---

## Tests

- coverlet.collector
- Microsoft.AspNetCore.Mvc.Testing
- Microsoft.NET.Test.Sdk
- Microsoft.Playwright
- NUnit
- NUnit.Analyzers
- NUnit3TestAdapter
