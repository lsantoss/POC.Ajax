<div align="center">

  # POC.Ajax

  An example of an ASP.NET Core MVC application that uses Ajax and Partial Views to list, create, edit and delete customers without reloading the page.

  [![Build & Test](https://img.shields.io/github/actions/workflow/status/lsantoss/POC.Ajax/build_and_test.yml?branch=main&label=build%20%26%20test&logo=github&logoColor=white)](https://github.com/lsantoss/POC.Ajax/actions/workflows/build_and_test.yml)
  ![.NET](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)
  ![Language](https://img.shields.io/badge/language-C%23-239120?logo=csharp&logoColor=white)
  ![Type](https://img.shields.io/badge/type-Web%20Application-lightgrey)
  ![License](https://img.shields.io/badge/license-MIT-green)
</div>

---

## Dependencies

### Server

- Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation
- Microsoft.VisualStudio.Azure.Containers.Tools.Targets
- Microsoft.VisualStudio.Web.CodeGeneration.Design

### Front-end

- Bootstrap
- jQuery

#### Updating a library

Change its version in `src/POC.Ajax/libman.json` and run in the same folder:

```powershell
dotnet tool install -g Microsoft.Web.LibraryManager.Cli
libman restore
```

In Visual Studio, right-click `libman.json` and select "Restore Client-Side Libraries" instead of running the commands.

### Tests

- coverlet.collector
- Microsoft.AspNetCore.Mvc.Testing
- Microsoft.NET.Test.Sdk
- Microsoft.Playwright
- NUnit
- NUnit.Analyzers
- NUnit3TestAdapter

## First run on a new machine

Trust the HTTPS development certificate and create the folder that Docker reads it from:

```powershell
dotnet dev-certs https --trust
New-Item -ItemType Directory -Force "$env:APPDATA\ASP.NET\Https"
```

## Running

### Source code

Select one of the options in Visual Studio or VS Code:

- Project: runs on the local machine
- Docker: runs in a container and requires Docker to be running. In VS Code, it also requires the Container Tools extension (`ms-azuretools.vscode-containers`)

### Published image

Only requires Docker. Opens at http://localhost:5000:

```powershell
docker run --rm -p 5000:8080 ghcr.io/lsantoss/poc-ajax
```

## Testing

1. Build the solution and install the browser used by the E2E tests, once per machine and again when the `Microsoft.Playwright` package is updated:

    ```powershell
    dotnet build
    powershell -ExecutionPolicy Bypass -File test/Test.E2E/bin/Debug/net11.0/playwright.ps1 install --only-shell chromium
    ```

2. Run the unit, integration and E2E tests:

    ```powershell
    dotnet test
    ```
