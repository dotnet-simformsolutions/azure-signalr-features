# Introduction 
QuickChat is a real-time chat application built with Azure SignalR and ASP.NET Core MVC targeting .NET 9. 
It leverages Azure SignalR for scalable messaging and integrates Application Insights for monitoring. 
The project demonstrates modern web development practices with Razor Pages and MVC architecture.

# Getting Started

## Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/)
- Azure account (for SignalR integration, optional)

## Installation
1. Clone the repository:
2. Open the solution in Visual Studio 2022.
3. Restore NuGet packages. 

## Setting up Azure SignalR Service

To use Azure SignalR for scalable real-time messaging, follow these steps:

1. **Create an Azure SignalR Service instance:**
- Go to the [Azure Portal](https://portal.azure.com/).
- Click **Create a resource** > **Web** > **SignalR Service**.
- Fill in the required details (Subscription, Resource Group, Service Name, Location, Pricing Tier).
- Click **Review + create** and then **Create**.

2. **Get the Connection String:**
- After deployment, navigate to your SignalR Service resource.
- In the left menu, select **Keys**.
- Copy the **Primary Connection String**.

3. **Configure the Connection String in your project:**
- In your project's `appsettings.json`, add connection string in here:
  ```json
  {
    "Azure": {
      "SignalR": {
        "ConnectionString": "<Your Azure SignalR Connection String>"
      }
    }
  }

4. Build and run the project:
   - In Visual Studio 2022, press `F5` or select **Debug > Start Debugging**.
   - Or use the .NET CLI:
     ```bash
     dotnet run
     ```