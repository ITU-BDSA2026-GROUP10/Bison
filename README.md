# Bison.CLI

This is our Command Line version of Bison. Below there will be a guide on how to run the application.

## How to run the application
Start by opening a terminal window and redirect your current working directory, to the one listed below.
> cd src/Bison.CSVDBService

Then run the following command in your terminal:
> dotnet run

This ensures that the minimal Web API is hosted, to be able to run other command line commands.

Open up a new terminal window and redirect your current working directory, to the one listed below.
> cd src/Bison.CLI

To read all observations stored in the CSV database, run:
> dotnet run -- read

To add a observation to the CSV Database, state the text and location:
> dotnet run -- observe "your observation" "your location"

To add a comment to and observation, state the comment and observation id:
> dotnet run -- comment "your comment" "the observation id integer"

To display all observations tied to a specific location:
> dotnet run -- location "the location"

To add a proposal to an observation, state the proposed taxon id and the observation id:
> dotnet run -- proposal "taxon id" "observation id"

To display all comments for a certain observation, state the observation id:
> dotnet run -- discussion "observation id"

To display all proposals for a certain observation, state the observation id:
> dotnet run -- proposals "observation id"

## How to run tests
Since some of our integration test, uses the localhost to check HTTP request, we need to have the application running in order to run tests.

Open a terminal window and redirect your current working directory to:
> cd src/Bison

Run the following command:
> dotnet run

Open a new terminal window, and redirect your current working directory to:
> cd test/Bison

Then run the following command:
> dotnet test

