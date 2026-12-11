# GT Practical
Written using:
+ C#
+ ASP.NET Core
+ SQLite

## Task 1: Database
[Scripts](Wiremit/Scripts)

Assumption: Transfers are made via API calls therefore sample transfers were not hardcoded.

[Models](Wiremit/Models)

## Task 2: Fix the fee calculation 
[Services - Fee calculation](https://github.com/henryManyanye/WiremitSln--GT-PRAC/blob/3f45543bb464f353d3387aba02d83a9089515c31/Wiremit/Services/TransferService.cs#L303) 

[Unit Tests](https://github.com/henryManyanye/WiremitSln--GT-PRAC/blob/b85c2fc42fd4e51624c8c72bcf2f7ea91f8fe492/WiremitTests/TestTransfersController.cs#L49)

## Task 3: API (this was my core focus since it's the core of the service)
[Controller](Wiremit/TransfersController.cs)

<img width="1400" height="701" alt="image" src="https://github.com/user-attachments/assets/697dc0e1-e394-469d-9921-8f96c322fbac" />


[Transfer class](Wiremit/Models/Transfer.cs)

[Tests](WiremitTests/TestTransfersController.cs)

## Task 4: Run it anywhere
[Docker](Dockerfile)

[Github Workflow](.github/workflows)

### How to run on development machine 
```
git clone https://github.com/henryManyanye/WiremitSln--GT-PRAC.git

cd WiremitSln--GT-PRAC/Wiremit

dotnet run
```
Swagger is available at /swagger

Scalar is available at /scalar

Consult [Schema](Wiremit/Scripts/schema.sql) before testing API routes

## Challenges faced
+ No access to a machine than runs Docker so I tried using a VM on Azure but it didn't work since there is no access to Hyper-V from the VM. I ended up testing the DockerFile on Azure Cloud Shell. I also tried on Github Codespaces but the issue of port redirection was making it unclear whether the DockerFile is perfect
+ .NET 10 is unpredictable when it comes to Sqlite
+ NSwag package doesn't work perfectly on .NET 10 when the API is hosted online (it works fine locally though):
  <img width="1397" height="643" alt="image" src="https://github.com/user-attachments/assets/0f59e9b8-5250-416c-8dcf-c7c8da9ef309" />

  ## What was left
  + UI - Reason is because I thought for now we can work with Swagger to test the APIs

