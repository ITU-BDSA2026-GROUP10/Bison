::: titlepage
**Bison Project Report**

------------------------------------------------------------------------

**ITU BDSA 2026 Group 10**

Louise Binau \| lobi@itu.dk \| github:Lobi-itu\
Raamin Raza \| rraz@itu.dk \| github:raamin0003\
Signe Byskov de Laurent Schramm \| sibs@itu.dk \| github:signe1408\
Sofie Lentz Helt \| lesh@itu.dk \| github:lesh-itu\
Tekla Svane \| tesv@itu.dk \| github:tklsvn

[[Bison - Azure Website
Link]{.underline}](https://bdsagroup10bison2026.azurewebsites.net/)

21 December 2026
:::

# Introduction

The purpose of this project was to design an application of an online
posting forum aimed at the ornithology interested. The focus was to
allow users to post observations, comments, and proposals. The
application includes several features built on top, such as picking your
favorite observations, filtering posts by taxon, and deleting one's
profile and accompanying posts.

# Design and Architecture of *Bison*

In the following section, we will walk through Bison. We will cover
everything from the architecture, how user activities work throughout
the system, as well as the technologies used in our .NET project.

## Domain model

<figure id="fig:domain" data-latex-placement="H">
<img src="./images/DomainDiagramPackageClass.png"
style="width:100.0%" />
<figcaption>Domain Model Diagram showing Bison.Core Models and Identity
from ASP.NET</figcaption>
</figure>

In our application, we needed to store and load our data. To be able to
manage the translation of the data and the connection to the database,
the object-relational mapper Entity Framework Core (EF Core) was used.
Its primary use was converting the data into a suitable format that the
database could understand. This was implemented with domain models.
Domain models are used to model the database[^1]. This means it holds
the keys, constraints, and relationships for a specific part of the
application, serving as the representation of tables from the relational
database. It includes modeling a user as an Author, who can post
different types of Post models such as an Observation, Comment, and
Proposal. The Observations and Proposals can include a Taxon model which
represents different species of birds. The ASP.NET Core IdentityUser is
a model which our ApplicationUser inherits from as described in
[2.1.3](#sec:identity){reference-type="ref+label"
reference="sec:identity"}. See details on domain model in
[1](#fig:domain){reference-type="ref+label" reference="fig:domain"}.

### Entity Framework Core {#sec:efcore}

When interacting with a database, you have to write SQL statements, have
a connection to the application, and handle the result of the SQL
queries. Here, we used EF Core to handle the interactions with the
database and mapping data responses to classes and objects. This not
only gives the database access code more structure, but also protects
against SQL injection attacks. Our application uses Language Integrated
Query (LINQ), which has a high-level abstraction that transforms `C#`
language into SQL by using prepared statements and parameterization,
which protects against SQL injections[^2]. One of EF Core's main
advantages is its ability to handle interactions with the database and
making sure the domain model stays consistent, this also means that the
database and the domain model are very tightly coupled. Meaning that
every time something changed in our domain model, we had to update our
entire database, which sometimes lead to issues during merges.

### Saving Data in Application

A domain model consists of Plain Old Class Objects (POCO), here
`DbContext` is used, which configures EF Core and accesses the database
through dependency injections. All POCO entities are represented as a
`DbSet` in the `DbContext`. Whenever a change is applied to the domain
model, such as `NOT NULL` constraints, new migrations need to be
applied. These migrations hold information about attributes, entities,
and constraints, so the schema holds the expected entities in the data
model[^3].

### ASP.NET Identity {#sec:identity}

ASP.NET Core Identity is used to handle user registration,
authentication, and authorization. Our `ApplicationUser` entity inherits
from `IdentityUser` while our `Author` entity represents the user within
our domain. They are associated through the email where the email from
`ApplicationUser` is used to retrieve the corresponding `Author` entity.

## Architecture - In the small {#sec:onion}

Our program was modeled after the Onion Architecture. The Onion
Architecture is a software architecture that values loose coupling and
separation of concerns in an attempt to keep maintainability and testing
easy.

`Bison.Core` is where we keep our domain model, which are the classes
used when making the tables for the database. Classes in the domain
model can be dependent on other classes from the domain model (for
example, all our `Posts` have an `Author`), but they never depend on
anything outside of the core.[^4]

The next layer is `Bison.Infrastructure` where we have our Repository
Pattern. The repositories are directly dependent on the Core and contain
all the logic to access data. We have a repository for each aggregate,
as is recommended in Microsoft's Documentation[^5]. This is to further
separate concerns and keep loose coupling. In order to minimize
unnecessary data being sent around the application, the repositories
convert all their results from LINQ statements into Data Transfer
Objects (DTOs). DTOs are made up of only simple types as they are meant
to be light weight and only include the data used in the repositories
and user interface (UI). They also help with loose coupling between the
layers of the application[^6].

The service layer is used to connect the UI layer and the repository
layer[^7]. The service layer is where new instances of the domain models
are made, however, the part where they are added to the database is kept
in the repositories. As mentioned above, when services receive data from
the repositories they do so in the form of DTOs, these are then
transformed into instances of `ObservationViewModel`s which hold even
less data than DTOs and only have information needed for the UI.

In the outermost layer `Bison.Web`, we have the presentation layer, or
the UI layer. The UI layer uses Razor pages, where each endpoint in the
application has its own page. For each page there are two files: a
`.cshtml` file, also called view, which holds all information about how
the page should look and be structured, and a `.cshtml.cs` file, also
known as the page model, which holds all page handlers. The page
handlers receive different user inputs, which it uses to send requests
to the service layer, and then uses the responses from the service layer
to generate web-pages for the browser, that users can interact with[^8].
This way the page models do not handle any business logic themselves or
how information is shown rather, they are only in charge of getting the
information to be shown to the user and sending data from the user into
the service layer. The view, on the other hand, is only responsible for
the visual aspects of the webpage.

When implementing the Onion Architecture, a big focus was put on each
layer not having external dependencies and only communicating with the
layer directly inside it. This was done to minimize coupling so that
each layer was easy to replace or refactor when necessary. This also
made testing easier, since the database could be traded for an in-memory
testing database, and repositories could be switched for mock
repositories used only for testing.

<figure id="fig:onion:)" data-latex-placement="H">
<img src="./images/OnionArchitecture.png" style="width:100.0%" />
<figcaption>Onion Architecture</figcaption>
</figure>

[2](#fig:onion:)){reference-type="ref+label" reference="fig:onion:)"}
shows how our architecture works and communicate within each layer.

## Architecture of deployed application

Bison is a client-server application, which means `HTTP` requests get
send by clients requesting access to the Web Server, which then answers
the request while querying the database. The client can also be
redirected to GitHub's OAuth page, if they choose to login with GitHub.
See the deployment diagram in
[3](#fig:deployToAzure){reference-type="ref+label"
reference="fig:deployToAzure"} for details.

<figure id="fig:deployToAzure" data-latex-placement="H">
<img src="./images/DeploymentDiagram.png" style="width:100.0%" />
<figcaption>Deployment diagram</figcaption>
</figure>

## User Activities

Users can do many things while visiting Bison. Some of these depend on
whether the user is authenticated and authorized. In the following, we
will explain how these user activities work and contribute to the
application.

When a user first accesses the application, they are shown the public
timeline where they also have the option to filter posts by taxon. In
the navigation bar, they have the option to log in if they have used
Bison before, or register themselves as a user if they have not.

After a user is authenticated and authorized, they now have the option
to post an observation if they navigate to the page `My Observations`.
When making an observation, the user has the option to include a photo,
license, and/or taxon.

If a user clicks on the `see comments and proposals` link on a given
observation, they are now shown the comments and proposals of the
observation. Authenticated users also have the option to post their own
comments and proposals to the observation.

<figure id="fig:usecaseauth" data-latex-placement="H">
<img src="./images/Use case.png" style="width:100.0%" />
<figcaption>Use case diagram for unauthenticated and authenticated
users</figcaption>
</figure>

### Logging in

Whenever a user logs into Bison, multiple parameters are used, such as

- *Page handlers*

- *Model states*

- *Identity*

- *OAuth*

***Model States***

Alongside page handlers, our view model uses model states for logging
in. Here we check `if (ModelState.IsValid)` this ensures that all
attributes needed for the action are present[^9].

***Identity***

The Identity package from ASP.NET provides templates for the register,
login, and logout features. As described in
[2.1.3](#sec:identity){reference-type="ref+label"
reference="sec:identity"} it is used to handle authentication and
authorization.

***OAuth***

Bison also allows you to log in using OAuth, which authorizes users
through their GitHub account. This gives Bison access to some
information from the GitHub account without giving away the
password[^10].

### Saving observations

Once a user is logged in they can save observations, or rather favor
specific observations when clicking `Save` on an observation. This is
not a download feature and instead will make the observation show up on
a different page, `My Favorites`, for the user to come back to, or the
user can click `Unsave` to remove it again. See more on this feature in
[2.6](#sec:ownfeature){reference-type="ref+label"
reference="sec:ownfeature"}.

### Forgetting a user {#sec:forgetme}

<figure id="fig:activityforgetme" data-latex-placement="H">
<img src="./images/UserLoggingInAndDeletingProfileActivityDiagram.png"
style="width:100.0%" />
<figcaption>Activity diagram for user logging in and deleting their
profile</figcaption>
</figure>

<figure id="fig:forgetmeanonym" data-latex-placement="H">
<img src="./images/sequenceDiagramForgetMeAnonym.png"
style="width:90.0%" />
<figcaption>Sequence Diagram showing an authorized user that will
anonymize all their posts</figcaption>
</figure>

<figure id="fig:deleteall" data-latex-placement="H">
<img src="./images/sequenceDiagramForgetMeDeleteAll.png"
style="width:100.0%" />
<figcaption>Sequence diagram showing an authorized user deleting all
their posts</figcaption>
</figure>

As shown in [5](#fig:activityforgetme){reference-type="ref+label"
reference="fig:activityforgetme"} a user can choose to be forgotten from
our application in one of two ways. Either they choose to anonymize
their posts so that they cannot be traced back to them. See
[6](#fig:forgetmeanonym){reference-type="ref+label"
reference="fig:forgetmeanonym"}. This changes their username to
`DeletedUser`, but keeps their observations, comments, and proposals up
for others to see. Or they can choose to remove their posts from our
application, so they will not show up for anyone to see. This also
changes their username, and while their posts are not technically
deleted from the database, their posts are set to deleted so all LINQ
queries getting posts from the database filters those posts out. See
[7](#fig:deleteall){reference-type="ref+label"
reference="fig:deleteall"}.

Preferably a user would be logged out of the application after they
chose 'forget me', however, due to trouble with scaffolding ASP.NET Core
identity pages, we found a creative solution that instead prevents a
deleted user from doing anything they would only be allowed to do as an
authorized user. This means that while the links for navigating to other
pages such as `My observations` are still in the header, the user will
only see a client error page and their only viable option to become a
functioning user again is to logout and register themselves again. See
[8](#fig:deleteduser){reference-type="ref+label"
reference="fig:deleteduser"}.

<figure id="fig:deleteduser" data-latex-placement="H">
<img src="./images/DeletedUserSequenceDiagram.png"
style="width:60.0%" />
<figcaption>Diagram showing what happens for a deleted user tries to
access each page in the application</figcaption>
</figure>

## Sequence of functionality/calls trough Bison

<figure id="fig:unauthuser" data-latex-placement="H">
<img src="./images/SequenceDiagramForUnathorizedUser.png"
style="width:100.0%" />
<figcaption>Sequence diagram for unauthorized user on the public
timeline</figcaption>
</figure>

When using Bison, all pages being loaded, buttons clicked, and forms
submitted are handled as `HTTP requests`, these request get handled
throughout the Onion Architecture. That is, when a user sends an
`OnGet()` request, this will trigger calls throughout the entire
application, in both service layer and repository pattern. The diagram
in [9](#fig:unauthuser){reference-type="ref+label"
reference="fig:unauthuser"} shows the scenario of an unauthorized user
sending a HTTP request to Bison where the public page is returned to the
user.

### Handling user requests

Page handlers are primarily used to handle user requests. Their main
responsibilities are:

1.  Checking whether a request is valid

2.  Applying business logic to a request

3.  Choosing the correct response to the request

This allows us to check whether a user is authenticated and authorized
before they can access a specific page or post a new observation. As
Bison requires users to be authenticated, authorized and not deleted in
order to post new content.

Page handlers also give more control over which endpoint a user gets
redirected to. This can be customized according to whether or not the
request could be successfully executed. Using this, users can be
informed about whether a request is executed as expected[^11].

When a user creates a post on Bison the data is passed through multiple
layers in our Onion Architecture as described in
[2.2](#sec:onion){reference-type="ref+label" reference="sec:onion"}. The
responsibility of writing and saving user-created data is done through
EF Core as introduced in [2.1.1](#sec:efcore){reference-type="ref+label"
reference="sec:efcore"}. EF Core can save to the database through
`DBContext` class. The methods can write an object to the database, and
`_context.SaveChanges()` saves changes applied to the database. Our
Repository Pattern has the responsibility to write user-created data to
the database[^12].

## Own Feature {#sec:ownfeature}

For our feature, we added a `Save` button to observations, which allows
authenticated users to add any observation they like, including their
own observations, to their personal `My Favorites` page. This allows
users to access posts they might want to revisit later more easily. Once
the user clicks the `Save` button, see
[10](#fig:savebutton){reference-type="ref+label"
reference="fig:savebutton"}, it will change to `Unsave`, see
[11](#fig:unsavebutton){reference-type="ref+label"
reference="fig:unsavebutton"}. If the user clicks the `Unsave` button,
the observation is removed from the `My Favorites` page.

<figure id="fig:savebutton" data-latex-placement="H">
<img src="./images/SaveButtonPNG.png" style="width:80.0%" />
<figcaption>Save button on observation</figcaption>
</figure>

<figure id="fig:unsavebutton" data-latex-placement="H">
<img src="./images/UnsaveButtonPNG.png" style="width:80.0%" />
<figcaption>Unsave button on observation</figcaption>
</figure>

This means a post can be in one of two states: a saved state where the
post is in the user's favorites list, or an unsaved state where it is
not. See [12](#fig:statefavorites){reference-type="ref+label"
reference="fig:statefavorites"}.

<figure id="fig:statefavorites" data-latex-placement="H">
<img src="./images/StateMachineFavoritePosts.png" style="width:70.0%" />
<figcaption>State machine diagram for saving and unsaving
posts</figcaption>
</figure>

To implement this feature, we followed our existing onion architecture.
In `Bison.Core` we extended the domain model for `Author` by adding a
list of IDs representing the author's favorite observations. In
`Bison.Infrastructure` we extended the existing observation repository
and -service with methods to add, remove, and get favorite observations.
In `Bison.Web` we added `MyFavorites.cshmtl` and to display the
user-saved observations. The feature interacts with existing features on
all our other pages, so that users can save and unsave observations
directly from all pages. The `OnPost` handlers call the service methods
to add or remove favorite observations, while the `OnGet` handler on the
`My Favorites` page gets the user's saved observations through the
service layer.

The diagram in [13](#fig:myfavoritesSequence){reference-type="ref+label"
reference="fig:myfavoritesSequence"} shows how different actions related
to a user's favorite observations are executed, if checks like
authorization are successful. Here, the user is placed on public
timeline and saves a post. If a user were to be placed on user timeline,
this would happen in the same exact way. The only main difference here
is that the page returned is public timeline instead of user timeline.

<figure id="fig:myfavoritesSequence" data-latex-placement="H">
<img src="./images/SequenceDiagramForMyFavorites.png"
style="width:100.0%" />
<figcaption>Sequence Diagram of <em>My Favorites</em></figcaption>
</figure>

Throughout the development process, we used GitHub Actions workflows to
support our CI/CD process. By automatically building the project and
running tests, our CI workflows helped us detect errors and verify that
the new feature did not break existing functionality.

# Process

In this following section, we will describe how the different processes
in Bison works. We will go in depth with our workflows, deployment, and
how our development process have worked from creation of issue to
deployment.

## Build, test, release, and deployment

Building and testing are performed in one workflow. Whenever a pull
request is made to the branch `beforeDeployment` or the `main` branch.
This helps us to determine whether new code fits in with our current
logic.

Testing is used to verify software quality and increase confidence in
the final product. The testing strategy was to test if the software was
working as intended. The tests are supported by mocks and stubs as well
as running on an in memory database to protect the integrity of the
application's data[^13]. Using the in memory database provided by EF
Core tests can manipulate, create, and delete data without affecting the
data in the application's `DBContext`. However, it has its limitations,
as testing will not be done on big data sets since it needs to be
manually added to the database. Therefore, if the program were to scale
up, testing on the applications real data would provide more confidence
in the software quality.[^14]. For this application and scope, this
strategy provided enough confidence.

The test suite includes unit tests, integration tests, and end to end
tests, and we aimed to have the recommended distribution of tests of 80%
unit tests, 15% integration tests, and 5% end to end tests[^15], where
fluent assertions were included when possible. The testing strategy
included regression testing to learn from bugs in the program in order
to not reintroduce them. We structured tests with the *Arrange Act
Assert (AAA)* pattern for readability[^16].This was development testing.
We also included input fuzzing testing in the program version
`Bison.CLI` before re-factoring to the Bison version we currently have.
To further improve the test suite of the current application, we would
have also included input fuzzing for the client inputs from the posts
and other forms.

To test Bison's web user interface we also made Playwright tests. These
were meant to simulate a user's experience using Bison and included
accessibility tests using axe-core. By having Playwright tests with axe
we for example found that the color of timestamps on observations had
poor contrast with the background of observations, making them hard to
read for people with vision impairments. We also found that there were
missing roles and labels which made it difficult for screen readers to
understand certain parts of our pages. This led us to changing the given
CSS and adding the appropriate roles and attributes. For example, we
added an `aria-label` to the taxon drop-down to help users with
screen-readers better understand the functionality of it.[^17]

<figure id="fig:buildandtestworkflow" data-latex-placement="H">
<img src="./images/activityDiagramBuildAndTestWorkflowGit.png"
style="width:70.0%" />
<figcaption>Activity diagram of build and test workflow</figcaption>
</figure>

Tests are automated through workflows; see diagram in
[14](#fig:buildandtestworkflow){reference-type="ref+label"
reference="fig:buildandtestworkflow"} to see a UML activity diagram of
how our Bison applications is built and tested. The singular job running
in the workflow includes several steps to set up dotnet, dafny, and
playwright. Hereafter, dependencies are restored before the steps to
build and test can run. If any of these steps fail, the workflow ends
and returns an error message.

<figure id="fig:releaseworkflow" data-latex-placement="H">
<img src="./images/ReleaseWorkflowUMLDiagramActivity.png"
style="width:70.0%" />
<figcaption>Activity diagram of release workflow</figcaption>
</figure>

Releasing versions of the applications is automated with a workflow
which accepts versioning tags that include a 'v' and 3 characters
separated by '.', see the activity diagram of the workflow showing how
the application is released in
[15](#fig:releaseworkflow){reference-type="ref+label"
reference="fig:releaseworkflow"}. The job includes several steps which
build, tests, and publish the application version. If the workflow
passes, a zip file of the version of the application will be included in
the release.

<figure id="fig:publishanddeploy" data-latex-placement="H">
<img src="./images/publishAndDeployUMLActivityDiagramWorkflow.png"
style="width:80.0%" />
<figcaption>Activity diagram of publish and deploy workflow</figcaption>
</figure>

Deploying to Azure is automated in a workflow as seen in the activity
diagram in [16](#fig:publishanddeploy){reference-type="ref+label"
reference="fig:publishanddeploy"} illustrating how the application is
built and deployed to Azure. The job 'deploy' depends on the job 'build'
in order to run, so if build fails, the deploy job will not run. If the
'deploy' job runs and passes, the provided Azure website is updated with
the new application version.

## Team work

Mostly, our teamwork has consisted of pair programming and mob
programming. This had the consequence of fewer comments on pull requests
and issues since much of the communication and code reviews have been
in-person. We attempted to follow a trunk based branching strategy,
where a trunk typically lasted at most one week. In some instances the
collaboration worked more like a feature based branching, which gave us
some drawbacks such as difficult merges. To remedy these issues, we made
a habit of always merging main into our branch before pull requests and
merges were allowed.

Near the end of the project, we created a branch called
`beforeDeployment`. Which was used, as if it was the main branch, which
mitigated any possible issues we might have had with deploying to the
Azure website. In this way, we only deployed a few times instead of
every time we merged with main due to a workflow we had set to deploy
automatically for each merge with main as seen in
[16](#fig:publishanddeploy){reference-type="ref+label"
reference="fig:publishanddeploy"}.

The reason for this approach was that our group had exceeded our
deployment quota twice in a short time span, in the hope that it would
reduce the possibility of running out of credits or quota again. Though
this went against the goal of not having long-lived feature branches, we
found it better than the alternative. Especially since the deprecation
of .NET 8 made it significantly harder to set up Azure the second time.
An alternative solution could have been to move the application to .NET
10, but as we were in the final part of the project and weren't sure,
how much we would have to change our existing code, we decided against
it. Since the branch functioned as a main branch for a time, we simply
used the trunk based branching technique on this branch.

<figure id="fig:workflowofdeployment" data-latex-placement="H">
<img src="./images/WorkflowOfDeployment.png" style="width:100.0%" />
<figcaption>Deployment illustrated in activity diagram of
Workflow</figcaption>
</figure>

The illustration in
[17](#fig:workflowofdeployment){reference-type="ref+label"
reference="fig:workflowofdeployment"} shows how our development process
worked. This is from creating an issue to the final deployed
application.

To make work visible and give an overview of what needed to be done and
what we were each doing, we had a project board containing all pull
requests and issues. The writing of the issues was often done together
as pairs or mobs on one computer.

As can be seen in the project board in
[18](#fig:projectboard){reference-type="ref+label"
reference="fig:projectboard"}, and as mentioned in
[2.4.3](#sec:forgetme){reference-type="ref+label"
reference="sec:forgetme"}, the functionality of the Forget Me feature is
a little incomplete as a user does not get logged out of the application
when pressing the Forget Me button. However, when the button is pressed,
a user will not be able to do anything that an authenticated user can
do, e.g. posting observations, comments, proposals or accessing the
`My Observations`, `About Me` and `My Favorites` pages.

<figure id="fig:projectboard" data-latex-placement="H">
<img src="./images/ProjectBoard.png" style="width:100.0%" />
<figcaption>Project Board</figcaption>
</figure>

## How to make Bison work locally

- Clone the GitHub repository using:

  - `git clone https://github.com/ITU-BDSA2026-GROUP10/Bison.git`

To make Bison work locally, downloading all the necessary software is
important. One also needs the client secret to run locally as the option
to log in through GitHub was part of the project requirements.

- If the client id and client secret are unavailable:

  - Comment out lines 53-66 in `Program.cs`

  - Comment out line 7 in `Bison.Web.csproj`

This allows the application to run, however, it will also result in the
option to log in with GitHub not being available.

- Navigate to the root folder of the project (`Bison`)

- Run: `dotnet run --project src/Bison.Web`

- Copy the localhost link and insert it in your browser

- Then you will see the Bison application

## How to run test suite locally

In this section, we will describe how to run test suite locally on the
two different versions of our application:

- *Bison.CLI*: First version of Bison running solely on the command
  line.

- *Bison*: Finished web application

### Bison.CLI

**To run all tests for Bison.CLI:**

- Open two terminal windows

- Navigate to the root folder of the project (in both terminal windows)

- Run: `dotnet run` in the first window

- Run: `dotnet test` in the second window

The reason for this approach when running tests is that some integration
tests use localhost to check `HTTP status codes`.

### Bison

**To run all tests for Bison:**

- If Playwright is not installed or updated, install it with[^18]:

  - `dotnet tool install --global Microsoft.Playwright.CLI`

  - `playwright install`

- Navigate to the root folder of the project

- Run: `dotnet test`

One of our playwright tests is skipped by default. This is because it
tests registering a new user on Bison. However, this can only be done
once since an email from a user must be unique. In attempt to solve
this, we attempted to make it so that the database is deleted after
running the test, however, this was not possible on Windows since the
database is required for the other tests to run concurrently. To run
this specific test, you therefore need to go into the file
`EndToEndTests.cs` found in the directory and comment out line 30:
`[Ignore("Process cannot access database because it is being used by another process (windows)")]`.
If you would like to run this test more than once, you must also delete
the database `mybison.db` found in the directory before running the
test. Alternatively, if you are using a Mac you can comment in line 96
in the same test: which makes the test delete the file by itself.

### Type of test

Throughout the application we use different types of testing concepts,
as mentioned earlier (*see section 3.1*):

- *Regression testing*

- *Arrange Act Assert*

- *Fuzz testing*

- *Playwright tests*

***Regression testing***

Our application uses regression testing to ensure that a bug does not
reappear. This means a test for a certain bug is added to the test
suite, if it occurs.

***Arrange Act Assert***

For testing, we used the *Arrange, Act, Assert* pattern. This way you
can have a clear structure for constructing tests.

***Fuzz testing***

In Bison.CLI we constructed an end-to-end test that randomizes input.
This way, you could conclude that no matter input size or content, the
application runs correctly.

***Playwright tests***

Playwright tests give the ability to create a sequence of actions on the
user interface and check if it works as expected. These tests have also
given us insight in some points where the user experience needed to be
more accessible (*mentioned in section 3.1*).

# Ethics

In this section we will cover ethics, we will talk about linking to
sources in code, which license we chose for our software, and go in
depth with our use of Large Language Models (LLMs) throughout the
development process.

## Sources

Sources are linked in comments in the code where they are relevant if
the sources are not provided by the course. When the sources the course
provided were relevant for the project, they were not linked, since they
are already linked in presentations and project reading pages.

## License

Our Bison application uses the MIT license to allow use and more of the
software. This is a popular license, and .NET has the same[^19]. This
only requires copyright preservation and license notice in case of use.
The license was chosen due to its popularity, simplicity and
permissiveness.

## LLMs, ChatGPT, CoPilot, and others

Through the project, our direct use of Large Language Models (LLMs) has
been limited. We wanted to strive for a project development free of
LLMs. This decision was made mainly to support our own learning without
conflicting thoughts about whether or not the usage of it was correct.

This said, there has been minor instances of direct usage. For complex
git problems, we occasionally used LLMs to find out which commands
existed and could help solve our problems. All of this was done in a way
that ensured we would have further understanding of what the certain
command did and verified its sources. A second instance of direct use of
LLMs, was for help with the `FilterBy` function in Dafny, however, we
ended up not using the code in the final project, as we got more help on
our original attempt from the teaching assistants. We initially forgot
to add the LLM as a co-author in the commit, so we made a comment in the
code crediting the LLM in a second commit. However, as stated, this code
is not part of the final project. The third and final type of direct LLM
usage is the Google AI Overview (Gemini), which was helpful when looking
for simple examples or specific terminal commands. This was mostly used
not as a conscious choice, but solely because search engines and their
incorporation of Artificial Intelligence were not discussed by our
group.

Although we have been using LLM's directly, as explained above. Some of
our usage is also indirect; here we refer to dialogues with other
groups. When we encountered a more technical issue, such as Azure or
OAuth problems, we asked peers who had been struggling with the same
issues. Whenever something might have helped us solve these technical
issues, we cannot be sure whether this knowledge from our peers is
acquired from LLM usage, articles, or course material.

So, based on this, we refer to two types of LLM usage, direct and
indirect. To clarify, direct usage is whenever we made a deliberate
choice to use LLMs as a learning tool and not to generate code used in
the application. Indirect usage occurs whenever we have obtained
knowledge from peers, where it cannot be verified where the knowledge
originates.

# Conclusion, Limitations and Reflections

In conclusion, Bison is an application for users to post about birds,
with extra features such as favoring posts, with room for some
improvements. One requirement was to log a user out after they had been
deleted, but this is not in the app directly, instead a deleted user is
not capable of doing the same actions as a non-deleted user.

As such, we have fulfilled most project requirements but there could be
several improvements to the project such as including logging with
`ILogger`$<$`T`$>$ and solving more warnings. Security aspects could
also be more improved with scaffolding the ASP.NET Identity pages and
creating roles for authorization. The test suite could be improved with
more types of test for different aspects of the application and more
playwright tests would create more confidence in the UI of Bison.

Overall, all major functionalities are implemented and tested, so we are
confident in the application and its abilities.

[^1]: Andrew Lock. *ASP.NET Core in action*. 3rd. Manning Publications,
    2023, Chapter 12

[^2]: Brian Vermeer. *Preventing SQL injection in C with Entity
    Framework*. 30/07/2024. URL:
    https://snyk.io/blog/preventing-sql-injection-entity-framework/
    (visited on 16/12/2026)

[^3]: Andrew Lock. *ASP.NET Core in action*. 3rd. Manning Publications,
    2023, Chapter 12

[^4]: Tapas Pal. *Understanding Onion Architecture*. 21/12/2021. URL:
    https://www.codeguru.com/csharp/understanding-onion-architecture/#what-are-some-problems-with-onion-architecture
    (visited on 19/12/2026)

[^5]: Microsoft. *Design the infrastructure persistence layer*.
    21/02/2023. URL:
    https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design
    (visited on 19/12/2026)

[^6]: Amr Saafan. *ASP.NET MVC: Understanding the Purpose of Data
    Transfer Objects (DTOs)*. URL:
    https://www.nilebits.com/blog/aspnet-mvc-data-transfer-objects/
    (visited on 19/12/2026)

[^7]: Tapas Pal. *Understanding Onion Architecture.* 21/12/2021. URL:
    https://www.codeguru.com/csharp/understanding-onion-architecture/#what-are-some-problems-with-onion-architecture
    (visited on 19/12/2026)

[^8]: Andrew Lock. *ASP.NET Core in action*. 3rd. Manning Publications,
    2023, Chapter 13

[^9]: Code Maze. *ModelState Validation in ASP.NET Core Web App API*,
    12/09/2026. URL:
    https://code-maze.com/aspnetcore-modelstate-validation-web-api/
    (visited on 17/12/2026)

[^10]: Wikipedia. *OAuth*. 22/11/2026. URL:
    https://en.wikipedia.org/wiki/OAuth (visited on 20/12/2026)

[^11]: Andrew Lock. *ASP.NET Core in action*. 3rd. Manning Publications,
    2023, Chapter 15

[^12]: Andrew Lock. *ASP.NET Core in action*. 3rd. Manning Publications,
    2023, Chapter 12

[^13]: In memory database provided by EF Core chapter 12 in *ASP.NET
    Core in Action* by Lock, Andrew

[^14]: Joao Grassi's blog. *Limitations of the EF Core in-memory
    database providers*. URL:
    https://blog.joaograssi.com/limitations-ef-core-in-memory-database-providers/
    (visited on 20/12/2026)

[^15]: Adam Bender & Tom Manshreck. *Testing Overview*. URL:
    https://abseil.io/resources/swe-book/html/ch11.html (visited on
    20/12/2026)

[^16]: Eduard Kamburjan: Analysis, Design and Software Architecture
    (BDSA). *Week 3 slides*.

[^17]: MDN contributors. *ARIA: aria-label attribute*. 19/09/2025. URL
    https://developer.mozilla.org/en-US/docs/Web/Accessibility/ARIA/Reference/Attributes/aria-label
    (visited on 17/12/2026)

[^18]: Stackoverflow.com, *Unable to install playwright on a Windows due
    to not recognizing argument*. URL:
    https://stackoverflow.com/questions/75011395/unable-to-install-playwright-on-a-windows-due-to-not-recognizing-argument
    (visited on 20/12/2026)

[^19]: Choose A license. *MIT License*. URL:
    https://choosealicense.com/licenses/mit/ (visited on 20/12/2026)
