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

## About

`POC.Ajax` is a proof of concept of **Ajax with Partial Views** in ASP.NET Core MVC. The server renders the HTML of each screen, and JavaScript only replaces the content of the page with it. The data of the forms is sent as JSON.

This is a simple alternative to a JavaScript framework: the application feels like a single page, but the screens are still ordinary Razor views.

The customer registration demonstrates how to:

- Load a Partial View and replace only part of the page
- Send and receive JSON
- Validate a form loaded with Ajax using the rules of the view model, with all the messages in one toast
- Display a loader during the requests and ignore repeated clicks
- Display the messages of the server, including the validation and "not found" ones

The customers are kept in memory, so they are lost when the application stops.

**References:**

- Partial Views in ASP.NET Core: [Partial views](https://learn.microsoft.com/aspnet/core/mvc/views/partial)
- Function used in the requests: [jQuery.ajax()](https://api.jquery.com/jQuery.ajax/)
- Organization of the JavaScript code: [JavaScript modules](https://developer.mozilla.org/docs/Web/JavaScript/Guide/Modules)

---

## Documentation

### Getting Started

How to run the published image or the source code, and how to run the tests: [Getting Started](docs/guides/getting-started.md)

### Dependencies

Full list of dependencies, and how to update the front-end libraries: [Dependencies](docs/guides/dependencies.md)
