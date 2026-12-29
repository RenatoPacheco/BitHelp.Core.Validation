# BitHelp.Core.Validation

[![Licensed under the MIT License](https://img.shields.io/badge/License-MIT-blue.svg)](./LICENSE)
[![Integration Tests](https://github.com/RenatoPacheco/BitHelp.Core.Validation/workflows/Integration%20Tests/badge.svg)](https://github.com/RenatoPacheco/BitHelp.Core.Validation/actions/workflows/integration-tests.yml)
[![NuGet](https://img.shields.io/nuget/v/BitHelp.Core.Validation.svg)](https://nuget.org/packages/BitHelp.Core.Validation)
[![Nuget](https://img.shields.io/nuget/dt/BitHelp.Core.Validation.svg)](https://nuget.org/packages/BitHelp.Core.Validation)
[![codecov](https://codecov.io/gh/RenatoPacheco/BitHelp.Core.Validation/branch/master/graph/badge.svg?token=6YLN9GKD8X)](https://codecov.io/gh/RenatoPacheco/BitHelp.Core.Validation)
[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=RenatoPacheco_BitHelp.Core.Validation&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=RenatoPacheco_BitHelp.Core.Validation)

This project facilitates the validation of an entity's properties.

# Getting Started

## Installation process

This package is available through Nuget Packages: https://www.nuget.org/packages/BitHelp.Core.Validation

**Nuget**
```
Install-Package BitHelp.Core.Validation
```

**.NET CLI**
```
dotnet add package BitHelp.Core.Validation
```

## Latest releases

## Release 1.1.2

- fix: Publish symbols package (.snupkg) together with the NuGet package
- fix: Publish workflow packs only the library and uses actions/checkout and actions/setup-dotnet v5

## Release 1.1.1

- feat: Increase in test coverage
- fix: Publish workflow, using NuGet trusted publishing and pinned action versions

## Release 1.1.0

- feat: Add ValidationCode and ValidationMessage.Code, derived from ValidationType
- feat: Add ValidationType Unauthenticated, Forbidden and Empty
- feat: Add AddUnauthenticated, AddForbidden and AddEmpty to ValidationNotification
- feat: Add HasUnauthenticatedNotification, HasForbiddenNotification and HasEmptyNotification
- feat: Add AddUnauthenticatedNotification, AddForbiddenNotification and AddEmptyNotification
- feat: Add InheritItemNotifications and InheritItemsNotifications
- fix: Text fixes

To read about other releases, access [RELEASES.md](https://github.com/RenatoPacheco/BitHelp.Core.Validation/blob/master/RELEASES.md)

# Build and Test

Using Visual Studio Code, you can build and test the project from the terminal.

## Build and restore the project

```
dotnet restore
dotnet build --no-restore
```

## Tests

```
dotnet test --no-build --verbosity normal
```

## Report Generator

[Coverlet] is used as a package in the test project to generate the test coverage file. However, to generate a report, the [Report Generator] must be installed on your computer, in this case globally. In this project, I am using version 4.8.6.

```	
dotnet tool install --global dotnet-reportgenerator-globaltool --version 4.8.6
```

## Coverage

To generate the test report, run the command below:

```
rm -rf ./coverage ./test/bin ./src/bin ./TestResults
dotnet restore
dotnet build --no-restore
dotnet test --no-build --verbosity=normal --collect:"XPlat Code Coverage" --results-directory ./coverage
reportgenerator "-reports:coverage/**/coverage.cobertura.xml" "-targetdir:coverage/report" -reporttypes:Html
```

After execution, the test report will be available in **./coverage/report**.

To avoid running each command manually every time you want to generate the report, I created **./buildReport.sh** to simplify the process. Just run the shell script below:

```	
./buildReport.sh
```

[Visual Studio]:<https://visualstudio.microsoft.com/>
[.Net Core 3.1]:<https://docs.microsoft.com/en-us/dotnet/core/whats-new/dotnet-core-3-1>
[.NET 5]:<https://docs.microsoft.com/en-us/dotnet/core/whats-new/dotnet-5>
[Report Generator]:<https://github.com/danielpalme/ReportGenerator>
[Coverlet]:<https://github.com/coverlet-coverage/coverlet>
[shields.io]:<https://shields.io/category/coverage>