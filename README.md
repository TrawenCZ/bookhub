# BookHub

> 💡 This project was created as an assignment for the "System Development in C#/.NET" course at FI MUNI.

A digital platform for the company called "BookHub", a company that sells books of various genres. The platform facilitates easy browsing and purchase of books, letting customers sort and filter by authors, publishers, and genres. Customers can create accounts, review their purchase history, rate books, and make wishlists. Administrators have privileges to update book details, manage user accounts, and regulate book prices.

## Quick Start 🛠️

> ⚠️ Please note that this application requires .NET and its Entity Framework Tools package, both version 8.0 or newer. You can check .NET version by running `dotnet --version` command and Entity Framework Tools package version with `dotnet ef --version` command. It also requires Docker to be installed and running on your machine. If you don't have Docker installed, you can download it from [Docker's official website](https://www.docker.com/products/docker-desktop).
>
> To install .NET, visit Microsoft's [official website](https://dotnet.microsoft.com/en-us/download) and follow the instructions. To install Entity Framework Tools package, run `dotnet tool install --global dotnet-ef`.

This section will walk you through starting the application in Development mode. If you have **Package Manager Console** (PMC), there may be listed shorter PMC alternatives of the same command:

1. 📜 Check if your computer has and trusts development **SSL certificate**. This command will check if certificate is present and trusted - and if not, it tries to create and trust a new one: 
    ```powershell
    (dotnet dev-certs https --check --trust) -OR (dotnet dev-certs https --trust) 2>$1 > $null
    ```

2. 🌱 Initialize database. Run this to **apply the migrations** and initialize database along with the data (this action may take a while):
    
    ```powershell
    dotnet ef database --project=WebAPI update
    ```

    <details>
    <summary>PMC Alternative</summary>

    ```powershell
    Update-Database
    ```

    </details>
    <br />

3. ⚙️ Add application **launch configuration** to `WebAPI/Properties/launchSettings.json` file. 

    > You can either do it manually by copying code from `File Content` section (and create both the `Properties` directory and `launchSettings.json` file yourself), or running the command from the `Command` section. Of course, feel free to modify the content to suit your needs.

    <details>
    <summary><b>File Content</b></summary>

    ```json
    {
      "profiles": {
        "WebAPI": {
          "commandName": "Project",
          "launchBrowser": true,
          "launchUrl": "swagger",
          "environmentVariables": {
            "ASPNETCORE_ENVIRONMENT": "Development"
          },
          "applicationUrl": "https://localhost:64053;http://localhost:64054"
        }
      }
    }
    ```

    </details>

    <details>
    <summary><b>Command</b></summary>

    ```powershell
     md WebApi/Properties 2>$1 > $null ; echo '{
      "profiles": {
        "WebAPI": {
          "commandName": "Project",
          "launchBrowser": true,
          "launchUrl": "swagger",
          "environmentVariables": {
            "ASPNETCORE_ENVIRONMENT": "Development"
          },
          "applicationUrl": "https://localhost:64053;http://localhost:64054"
        }
      }
    }' > WebApi/Properties/launchSettings.json
    ```

    </details>
    <br />

    You should also provide development app setings file for the WebAPI and WebMVC projects. You can start with it by creating it out of **example files** with:

    ```powershell
    Copy-Item WebAPI/appsettings.Development.json.example WebAPI/appsettings.Development.json
    ```

    and

    ```powershell
    Copy-Item WebMVC/appsettings.Development.json.example WebMVC/appsettings.Development.json
    ```

    Then, you can modify the [`WebAPI/appsettings.Development.json`](./WebAPI/appsettings.Development.json) and [`WebMVC/appsettings.Development.json`](./WebMVC/appsettings.Development.json) files to suit your needs.

    <br />


4. 🐋 Startup required database and log storage as a pre-configured Docker container.
    First of all, initialize the `.env` file with the following command. You should modify the content as it contains database credentials, but it will work fine with the default values:
    > 🗒️ These credentials **need to be the same** as in the `WebAPI/appsettings.Development.json` file!

    ```powershell
    Copy-Item .env.example .env
    ```

    The databases should automatically start up before the application if you're **developing in VisualStudio**.
    <details>
    <summary>If not, start the containers containing databases with this command:</summary>

    ```powershell
    docker compose -f docker-compose-dev.yml up -d
    ```

    </details>
    <br />

5. 🚀 **Start the application** through your IDE (select **WebMVC** as startup project). 
    <br />
    <br />

    If you are not using IDE, you can also start it with .NET watch command.
    <details>
    <summary>.NET WebMVC watch command</summary>

    ```powershell
    dotnet watch --project=WebMVC
    ```
    </details>
    <br />


    🗒️ If you aim to only use backend part of this application, select WebAPI as startup project. Again, if not in IDE, you can use this command:

    <details>
    <summary>.NET WebAPI watch command</summary>

    ```powershell
    dotnet watch --project=WebAPI
    ```
    </details>
    <br />


## Project Structure 🧱

The solution consists of these projects:

###  DataAccessLayer[🔗](./DataAccessLayer) 
- This project serves as a layer just above the database, providing communication with database through Entity Framework. 
-  [Entities](./DataAccessLayer/Models/) directory contains classes that represent database tables.
-  [DataGenerator](./DataAccessLayer/Data/DataGenerator.cs) class is used to seed the database with initial data (leverages the [Bogus](https://github.com/bchavez/Bogus) library).
-  [BookHubDbContext](./DataAccessLayer/Data/BookHubDbContext.cs) class is the main entry point for database communication.

### WebAPI[🔗](./WebAPI)
- This project is the main entry point of the application, providing RESTful API endpoints for the frontend.
- [Middlewares](./WebAPI/Middlewares/) directory contains custom middlewares for request data validation and manipulation.
- [Controllers](./WebAPI/Controllers) store endpoint definitions and their logic for each entity.

### BusinessLayer[🔗](./BusinessLayer)
- This project contains the business logic of the application, serving as a bridge between the API and the database.
- [Services](./BusinessLayer/Services) directory contains classes that implement business logic for each entity.
- [DTOs](./BusinessLayer/DTOs) directory contains classes that represent data transfer objects for each entity.
- [Mappers](./BusinessLayer/Mappers) directory contains classes that map entities to DTOs and vice versa.
- [Utils](./BusinessLayer/Utils) directory contains utility classes for various purposes.

### Infrastructure[🔗](./Infrastructure)
- This project contains classes that provide infrastructure services for the application.
- [Repository](./Infrastructure/Repository) directory contains classes that implement the repository pattern for each entity.
- [UnitOfWork](./Infrastructure/UnitOfWork) class is used to manage transactions across multiple repositories.

### WebMVC[🔗](./WebMVC)
- This project is the frontend of the application, providing a user interface for customers and administrators.
- [Controllers](./WebMVC/Controllers) directory contains controller classes that handle user requests.
- [Views](./WebMVC/Views) directory contains Razor views that render HTML content for the user interface.
- [Models](./WebMVC/Models) directory contains classes that represent data for the views.
- [wwwroot](./WebMVC/wwwroot) directory contains static files like CSS, JavaScript, and images.

### BusinessLayer.Tests[🔗](./BusinessLayer.Tests)
- This project contains unit tests for the business logic of the application.
- [Services](./BusinessLayer.Tests/Services) directory contains test classes for service classes.

### BookHub.Shared[🔗](./BookHub.Shared)
- This project contains shared classes that are used across multiple projects.

### BookHub.sln[🔗](./BookHub.sln)
- This file is the solution file that contains references to all projects in the solution.

## Data Model 🗃️

An Entity Relationships Diagram that illustrates the underlying data model in the application.

![ERD](/assets/erd.jpg)


## Action Model 🖱️

A Use Case Diagram that illustrates available actions for different actors using the application.

![UCD](/assets/ucd.jpg)

