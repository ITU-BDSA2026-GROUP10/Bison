::: titlepage
**Bison Project Report**

------------------------------------------------------------------------

**ITU BDSA 2026 Group 10**

Louise Binau \| lobi@itu.dk \| github:Lobi-itu\
Raamin Raza \| rraz@itu.dk \| github:raamin0003\
Signe Byskov de Laurent Schramm \| sibs@itu.dk \| github:signe1408\
Sofie Lentz Helt \| lesh@itu.dk \| github:lesh-itu\
Tekla Svane \| tesv@itu.dk \| github:tklsvn

[Bison - Azure Website
Link](https://bdsagroup10bison2026.azurewebsites.net/)

21 December 2026
:::

# Introduction

The purpose of this project was to design an interactive application
simulating an online posting forum aimed at the ornithologist
interested. The focus was therefore to allow users to post their
observations, comment, and even post a proposal to a taxon type. The
application includes several features built on top, such as picking your
favorite bird observations, posting pictures, and deleting ones posts.

# Design and Architecture of *Bison*

In the following section, we will walk through Bison. We will cover
everything from the architecture, how user activities work throughout
the system, as well as the technologies used in our dotnet project.

## Domain model

In our application, we needed to store and load our data. To be able to
manage the translation of the data and the connection to the database,
the object-relational mapper (ORM) Entity Framework Core (EF Core) was
used. It was primarily used to solve one of our main problems:
Formatting data in a suitable format that the database can understand.
This was implemented using domain models. Domain models are used to
model the database [^1]. The domain model includes modeling a user as an
Author model, who can post different types of Post models such as
Observation model, Comment model and Proposal model. The Observations
and Proposals can include the Taxon model which represents the bird.
Then the ASP.NET Core IdentityUser is a model which our ApplicationUser
model inherits from. See details on the domain model below in figure
[1](#fig:domain){reference-type="ref+label" reference="fig:domain"}.

<figure id="fig:domain" data-latex-placement="H">
<img src="./images/DomainDiagramPackageClass.png"
style="width:100.0%" />
<figcaption>Domain Model Diagram showing Bison.Core Models and Identity
from ASP.NET</figcaption>
</figure>

### Entity Framework Core

When interacting with a database, you have to write SQL statements, have
a connection to the application, and handle the result of these SQL
queries. This can often turn into unstructured code with many security
aspects that need to be handled. Here, we used EF Core to handle the
interaction with the database and mapping data responses to classes and
objects. This not only gives the database access code more structure,
but also handles some security aspects such as SQL injection attacks.
Our application uses Language Integrated Query (LINQ), which has a
high-level abstraction that transforms `C#` language into SQL by using
prepared statements and parameterization. LINQ protects our application
from SQL injection attacks since no raw SQL statements are used [^2].

### Usage of Domain Models

The domain model holds the keys, constraints, and relationships for a
specific part of the application, serving as the representation of
tables in the relational database. In our case, domain models are used
to represent entities in applications such as authors, observations, and
taxons. That is, if a Plain Old Class Objects (POCO) entity is nullable
in the domain model, it should also be nullable in the database. This
enforces the domain model to model not only entities in the database but
also constraints. This means that you can define whether or not an
object is nullable or by default set to something. This creates a good
and clear structure for accessing data in the database. EF Core also
makes it easy to update whenever any changes are applied to the model.
[^3]. Though one of EF Core's main advantages is it's ability to handle
interactions with the database and making sure the domain model stays
consistent with the database, this also means that the database and the
domain model are very tightly coupled. This meant that every time
something changed in our domain model, we had to update our entire
database, which sometimes lead to issues during merges.

### Saving Data in Application

A domain model consists of POCO entities, here `DbContext` is used,
which configures EF Core and accesses the database through dependency
injections. All POCO entities are represented as a `DbSet` in the
context. In our application, we also seed the database to give initial
data whenever there is a fresh migration or whenever we delete the
database. Whenever a change is applied to the domain model, such as
`NOT NULL` constraints, new migrations need to be applied. Since
migrations create an internal representation of the database, any
updates or deletions to the domain model require new migrations to allow
EF Core to work. In other words, our domain model is tied to a specific
version of the database. These migrations hold information about
attributes, entities, and constraints, so the schema holds the expected
entities in the data model [^4].

The correlation between EF Core, POCO entities, Domain Models, and
Context creates an application able to translate data, maintain a
suitable format, and consistency of which constraints entities are
expected in database based on application code. This creates an
application that efficiently interacts with a database, whilst
protecting it from SQL injection attacks and maintaining efficient
queries.

### ASP.NET Identity

ASP.NET Core Identity is used to handle user registration,
authentication, and authorization. Our `ApplicationUser` entity inherits
from `IdentityUser` while our `Author` entity represents the user within
our domain. They are associated through the email where the email from
`ApplicationUser` is used to retrieve the corresponding `Author` entity.

!!Der skal være et diagram der viser dette!!

## Architecture - In the small

Our program was modeled after the Onion Architecture. The Onion
Architecture is a software architecture that values loose coupling and
separation of concerns in an attempt to keep maintainability and testing
easy. The main idea of the Onion Architecture is to have the code split
into different layers, like an onion, and only have the layers depend on
layers closer towards the core than themselves. This means that the
innermost layer depends only on itself, the next layer depends on the
core, and so on.

The core is where we keep our domain model, which are the classes used
when making the tables for the database. Classes in the domain model can
be dependent on other classes from the domain model (for example, all
our `Posts` have an `Author` and an `Observation` can have a `Taxon`),
but they never depend on anything outside of the core.[^5]

The next layer is where we have our repository patterns. The repository
patterns are directly dependent on the core and contain all the logic to
access the data. We have a repository for each aggregate, as is
recommended in Microsofts Documentation [^6]. This is to further
separate concerns and keep loose coupling. In order to minimize
unnecessary data being sent around the application, the repositories
convert all their results from LINQ queries into Data Transfer Objects
(DTOs). DTOs are made up of only simple types as they are meant to be
light weight and only include data that are relevant for the
repositories and User Interface. Another benefit of using DTOs is that
they help with loose coupling between the layers of the application[^7].

The service layer is used to connect the User Interface layer and the
repository layer[^8]. In our application each repository has it's own
service, however the services might query multiple repositories. The
service layer is where we make new instances of our domain models,
however the part where we add to the database is kept in the
repositories. As mentioned above, when services receive data from the
repositories they do so in the form of DTOs, these are then transformed
into instances of `ObservationViewModel`s which hold even less data than
DTOs and only have information needed for the User Interface.

In the outermost layer, we have the presentation layer, or the User
Interface layer. The User Interface layer uses Razor pages, where each
endpoint in the application has it's own page. For each page there are
two files: `.cshtml` file, also called view, which holds all information
about how the page should look and be structured, and a `.cshtml.cs`
file, also known as the viewmodel, which holds all page handlers. The
page handlers receive different inputs, such as requests for URLs or
data posted to forms, from the user, which it uses to send requests to
the service layer, and then uses the responses from the service layer to
generate webpages for the browser that users can interact with[^9]. This
way the view model do not handle any business logic themselves and they
do not handle how information is shown rather, they are only in charge
of getting the information to be shown to the user and sending data from
the user into the service layer. The view, on the other hand, is only
responsible for structuring the visual aspects of the webpage.

When implementing the Onion Architecture, a big focus was put on each
layer not having external dependencies and only communicating with the
layer directly inside it. This was done to minimize coupling so that
each layer was easy to replace or refactor when necessary. This also
made testing easier, since the database could be traded for an in-memory
testing database, and repositories could be switched for mock
repositories used only for testing [^10].

DOBBEL CHECK - Mangler multiplicties

<figure id="fig:placeholder" data-latex-placement="H">
<img src="./images/OnionArchitecture.png" style="width:100.0%" />
<figcaption>Onion Architecture</figcaption>
</figure>

Above is an illustration, showing how our architecture works and
communicate within each layer.

## Architecture of deployed application

Our Bison Application is a client-server application, which means http
request get send by each client requesting to the Web Server, which then
answers the request while querying the database. The client can also be
redirected to GitHubs OAuth page, if they choose to login with GitHub.
See the Deployment Diagram in figure
[3](#fig:deployToAzure){reference-type="ref+label"
reference="fig:deployToAzure"} for details.

<figure id="fig:deployToAzure" data-latex-placement="H">
<img src="./images/DeploymentDiagram.png" style="width:100.0%" />
<figcaption>Deployment Diagram</figcaption>
</figure>

## User Activities

Bison is a user interactive application, where users can contribute. A
user can do multiple things while visiting the application, some of
these are dependent on whether the user is authorized. In the following,
we will explain how these user activities work and contribute to the
application.

To handle requests made by users, our application uses page handlers.
Page handlers are a way to create arguments for the HTTP request and
also handle the responsibility of a request.

When a user first accesses the application, they are shown the public
timeline where they also have the option to filter posts by taxon. In
the navigation bar, they have the option to log in if they have used
Bison before, or register themselves as a user if they have not used it
before.

After a user is authenticated, they now have the option to post an
observation if they navigate to the page called *My Observations*. When
making an observation, the user has the option to include a photo,
license, and/or taxon.

If a user clicks on the \"see comments and proposals\" link on a given
observation, they are now shown more details about an observation
including comments and proposals of the observation. This is also the
page where the user can decide to post a comment or make a proposal to
the observation.

<figure id="fig:placeholder" data-latex-placement="H">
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
attributes needed for the action are present [^11].

***Identity***

The Identity package from ASP.NET Core is the provided template for the
register, login and logout features and include models of user data to
include in the applications db context. When a user registers their
profile in our application the data is kept in the identity roles, which
are then used to determine authentication and authorization.

***OAuth***

Bison also allows you to log in using OAuth, which authorizes users
through their GitHub account. This gives Bison access to some
information from the GitHub account without giving Bison the password
[^12].

### Posting to Bison

Another great use case for page handlers, for post requests, is their
belonging responsibilities, such as:

1.  Checking whether a request is valid

2.  Applying business logic to request

3.  Choosing the correct response to the request

This allows us to check certain things on each request from a user
trying to post something, such as whether a user is authenticated for
certain actions, such as accessing certain pages, posting or saving
observations. Our application requires a user to be authenticated and
not deleted in order to post on Bison, regardless of it being proposals,
comments, or an observation.

Page handlers also give a certain control over which endpoint a user
gets redirected to. This can also be customized according to whether or
not the request could be successfully executed. Using this, users can be
informed about whether a request is executed as expected [^13].

When storing and loading data, all the work is not only happening in the
view model. This process is viewed throughout all architecture layers.
Since we need to store new data in the database, whenever a user
*creates* new data, we need to traverse data through the layers in the
architecture. The responsibility of writing and saving user-created data
is done through EF Core (*Introduced in section 2.1.1*). EF Core can
save to the database through `DbContext` class and the methods
`_context.Observations.AddAsync(obs)` writes an object to the database,
and `_context.SaveChanges()` saves changes applied to the database.
Although EF Core carries the responsibility of writing to the database,
this also had to fit in with our architecture (*Explained in section
2.2*), our Repository Pattern has the responsibility to write
user-created data to the database [^14]. To summarize how this fits into
the onion architecture, our view model sends user defined data to the
service layer. The service layer transform these data into a suitable
form for the domain models' POCO entities, whereas the repository uses
these POCO entities to write user-created data to the database. This
provides a certain security in user inputs.

### Saving observations

Saving observations, or rather favoring specific observations once a
user is logged in, is a way for a user to keep an overview of their
favorite posts, perhaps if they have a favorite bird. The user clicks
'save' to favor an observation and this will make the observation show
up on a different page 'My Favorites' for the user to come back to, or
the user can click 'unsave' to remove it again. See more on this feature
in section 2.5.

### Forgetting a user

A user can choose to be forgotten from our application in one of two
ways. Either they choose to anonymize their posts so that they are not
traced back to them. This changes their username to \"DeletedUser\", but
keeps their observations, comments, and proposals up for other users to
see their content. Or they can choose to remove their posts from our
application, such that they will not show up for anyone to see. This
also changes their username, and while their posts are not technically
deleted from the database, their posts are set to deleted so all LINQ
queries getting posts from the database filters those posts out.

Preferably a user would be logged out of the application after they
chose 'forget me', however due to trouble with scaffolding ASP.NET Core
identity pages, we found a creative solution that instead prevents a
deleted user from doing anything they would only be allowed to do as an
authorized user. This means that while the links for navigating to other
pages such as 'My observations' are still in the header, the user will
only see a client error page and their only viable option to become a
functioning user again is to logout and register themselves again.

For this reason, we have two diagrams showing how an authorized user
deletes or anonymizes their posts and a diagram showing what a deleted
user can do.

![image](./images/sequenceDiagramForgetMeAnonym.png){width="1\\columnwidth"}

The diagram above is for an authorized user who chose to anonymize their
posts. As seen, only once the database has been updated through the
respective methods in the post repository, does the user get redirected
to the public timeline.

![image](./images/sequenceDiagramForgetMeDeleteAll.png){width="1\\columnwidth"}

The diagram above is of the other scenario where the authorized user
wants to delete all their posts. Here, more services and repositories
are in place, but again the user is first redirected after all calls
complete.

![image](./images/DeletedUserSequenceDiagram.png){width="1\\columnwidth"}

Finally, the above diagram shows that a deleted user, while still able
to click on pages, will be shown a NotFound page when it is not the
public page or the logout functionality.

## Sequence of functionality/calls trough Bison

When using Bison, all pages being loaded, buttons clicked and forms
submitted is handled as `HTTP requests`, these request are being handled
throughout the onion architecture. That is, when a user trigger's an
`OnGet()` request, this will trigger calls throughout the entire
application, in both service layer and repository pattern. The diagram
below shows the scenario of an unauthorized user using Bison.

<figure id="fig:placeholder" data-latex-placement="H">
<img src="./images/SequenceDiagramForUnathorizedUser.png"
style="width:100.0%" />
<figcaption>Sequence diagram for unauthorized user</figcaption>
</figure>

## Own Feature

For our feature, we added a `Save` button to observations, which allows
authenticated users to add any observation they like, including their
own observations, to their personal `My Favorites` page. This allows
users to access posts they might want to revisit later more easily. Once
the user clicks the `Save` button, it will change to `Unsave`. If the
user clicks the `Unsave` button, the observation is removed from the
`My Favorites` page.

![image](./images/SaveButtonPNG.png){width="1\\columnwidth"}

![image](./images/UnsaveButtonPNG.png){width="1\\columnwidth"}

This means a post can be in one of two states: a saved state where the
post is in the user's favorites list, or an unsaved state where it is
not.

<figure id="fig:placeholder" data-latex-placement="H">
<img src="./images/StateMachineFavoritePosts.png"
style="width:100.0%" />
<figcaption>State machine diagram for saving and unsaving
posts</figcaption>
</figure>

To implement this feature, we followed our existing onion architecture.
In `Bison.Core` we extended the domain model for `Author` by adding a
list of IDs representing the author's favorite observations. In
`Bison.Infrastructure` we extended the existing repository and service
with methods to add, remove, and get favorite observations. Following
our later refactoring, these methods are now located in
`ObservationRepository.cs` and `ObservationService.cs`. In `Bison.Web`
we added `MyFavorites.cshmtl` and to display the user-saved
observations. The feature interacts with existing features such as the
public timeline, the user timeline, the observation details page, the
filtered page, and the *about me* page, as users can save and unsave
observations directly from these pages. The `OnPost` handlers call the
service methods to add or remove favorite observations, while the
`OnGet` handler on the `My Favorites` page gets the user's saved
observations through the service layer.

![image](./images/SequenceDiagramForMyFavorites.png){width="1\\columnwidth"}

The above diagram shows how well different actions are executed in my
favorites, if checks like authorization are successful. Here, the user
is placed on public timeline and saves a post; if a user were to be
placed on user timeline, this would happen in the same exact way. The
only main difference here is that the page returned is public timeline
instead of user timeline.

Throughout the development process, we used pair programming. We also
used GitHub Actions workflows to support our CI/CD process. By
automatically building the project and running tests, our CI workflows
helped us detect errors and verify that the new feature did not break
existing functionality.

# Process

In this following section, we will describ how our different processes
in the Bison application works. We will go in depth with our workflows,
deployment, and how our development process have worked from creation of
issue to deployment.

## Build, test, release, and deployment

Building and testing are performed in one workflow. Whenever a pull
request is made to the branch `beforeDeployment` or pushes in general
are made. This helps us to diagnose whether the code fits in with our
current logic.

Testing is used to verify software quality and increase confidence in
the final product. The testing strategy was to test that the software is
working as intended. The tests are supported by mocks and stubs as well
as running on an in memory database to protect the integrity of the
application's data[^15]. Using the in memory database provided by EF
Core tests can manipulate, create, and delete data without affecting the
data in the application's `DBContext`. It has it's limitation however,
testing will not be done on big data sets since it needs to be manually
appended to the database. Therefore, if the program were to scale up
above the scope it is at in this state, testing on the applications real
data provides more confidence in the software quality, but that is not
what the in memory database is intended for[^16]. For this application
and the scope this strategy provided enough confidence.

The test suite includes unit tests, integration tests, and end to end
tests, and we aimed to have the recommended distribution of tests of 80%
unit tests, 15% integration tests and 5% end to end tests[^17], where
fluent assertions were included when possible. The testing strategy
included regression testing to learn from bugs in the program in order
not to reintroduce them. We structured tests with the *Arrange Act
Assert* pattern for readability[^18].This was development testing. We
also included input fuzzing testing in the program version `Bison.CLI`
before re-factorizing to the Bison version we currently have. To further
improve the test suite of the current application, we would also include
input fuzzing for the client inputs from the posts and other forms.

To test Bison's web User Interface we also made playwright tests. These
were meant to simulate a user's experience using Bison and included
accessibility tests using axe-core. By having playwright tests with axe
we for example, found that the color of timestamps on observations had
poor contrast with the background of observations, making them hard to
read for people with vision impairments. We also found that there were
missing roles and labels which made it difficult for screen readers to
understand the page. This led us to changing the given CSS and adding
the appropriate roles and attributes. For example, we added an
`aria-label` to the taxon drop-down which helps users with
screen-readers understand the functionality of it.[^19]

![image](./images/activityDiagramBuildAndTestWorkflowGit.png){width="1\\columnwidth"}

Tests are automated through workflows; see diagram above to see a UML
activity diagram of how our Bison applications is built and tested. The
singular job running in the workflow includes several steps to set up
dotnet, dafny, and playwright; hereafter, one step restores dependencies
before the steps to build and test can run. If any of these steps fail,
the workflow ends and returns the error message.

![image](./images/ReleaseWorkflowUMLDiagramActivity.png){width="1\\columnwidth"}

Releasing versions of the applications is automated with a workflow
which accepts versioning tags that include a 'v' and 3 characters
separated by '.', see the activity diagram of the workflow showing how
the application is released above. The job includes several steps which
build, tests, and publish the application version. If the workflow
passes, a zip file of the version of the application will be included in
the release.

![image](./images/publishAndDeployUMLActivityDiagramWorkflow.png){width="1\\columnwidth"}
Deploying to azure is automated in a workflow; see the activity diagram
above illustrating how the application is built and deployed to azure.
The job 'deploy' depends on the job 'build' in order to run, so if build
fails, the deploy job will not run. If the 'deploy' job runs and passes,
the provided azure website is updated with the new application version.

## Team work

Mostly, our teamwork has consisted of pair programming and mob
programming. This had the consequence of few comments on pull requests
and issues since much of the communication has been in-person. The team
work on GitHub was centralized, and the git branching strategy was
ideally trunk based whenever possible, where one trunk is considered at
most one week, or if a pull request had been created but not necessarily
accepted yet. In some instances the collaboration worked more like a
feature based team work, which gave us some drawbacks such as difficult
merges. To remedy these issues, we made a habit of always merging main
into our branch before pull requests and merges were allowed.

Near the end of the project, we created a branch called "before
deployment\". This was then used, as if it were the main branch, which
mitigated any possible issues we might have had with deploying to the
azure website. In this way, we only deployed a few times instead of
every time we merged with main due to a workflow which we had set to
deploy automatically for each merge with main.

The reason for this approach was that our group had exceeded our
deployment quota twice in the span of two weeks on two separate Azure
accounts, in hope that it would reduce the possibility of running out of
credits or quota again. Though this went against the goal of not having
long-lived feature branches, we found it better than the alternative,
especially since the deprecation of `.NET 8` made it significantly
harder to set up Azure the second time. An alternative solution could
have been to move the entire application to `.NET 10`, but as we were in
the final part of the project and weren't sure how much we would have to
change our existing code, we decided against it. Since the branch
functioned as a main branch for a time, we simply used the trunk based
branching technique on this branch.

![image](./images/WorkflowOfDeployment.png){width="1\\columnwidth"}

The above illustration shows how our development process worked. This is
from creating an issue to the final deployed application.

To make work visible, we had a project board containing all pull
requests and issues, so we had an overview of what needed to be done and
what we were each doing. The writing of the issues was often done
together as pairs or mobs on one computer.

INSERT PICTURE OF PROJECT BOARD HERE

As can be seen in the project board above, the functionality of the
Forget Me feature is a little incomplete as a user does not get logged
out of the application when pressing the Forget Me button. However, when
the button is pressed, a user will not be able to do anything that an
authenticated user can do, e.g. posting observations/comments/proposals
nor accessing the *About Me* and *My Favorites* pages.

## How to make Bison work locally

First, clone the GitHub repository by writing 'git clone' in terminal,
and then the link for the repository.\
To make Bison work locally, downloading all the necessary software is
important. One also needs the client secret to run locally as the option
to log in through GitHub was part of the project requirements. If you do
not have the client id and the client secret comment out lines 53-66 in
Program.cs and line 7 in Bison.Web.csproj. This will get the application
to run however, it will also result in the option to log in with GitHub
not being available. After those requirements are met, navigate to the
root folder and write '`dotnet run --project src/Bison.Web`' in the
terminal.

## How to run test suite locally

In this section, we will describe how to run test suite locally on two
different versions of our application:

- *Bison.CLI*: First version of Bison running solely on the command
  line.

- *Bison*: Finished application, with web app, database and EF Core
  integrated.

### Bison.CLI

When using our Command Line version of Bison, running the test suite
needs some precision. First, you need to open two terminal windows and
have a current working directory in `Bison` (*in both terminal
windows*). To run tests first, type `dotnet run` in the first terminal
window and then type `dotnet test` in the second window. The reason for
this approach when running tests is that some integration tests use
localhost to check `HTTP status codes`.

### Bison

To run all tests for Bison, simply write 'dotnet test' after directing
your current working directory to `Bison/root`. If playwright is not
installed nor updated, then download with the following instructions
[^20].

- `dotnet tool install --global Microsoft.Playwright.CLI`

- `playwright install`

One of our playwright tests is skipped by default. This is because it
tests registering a new user on Bison. However, this can only be done
once since an email from a user must be unique. In attempt to solve
this, we attempted to make it so that the database is deleted after
running the test, however, this was not possible on windows since the
database is required for the other tests to run concurrently. To run
this specific test, you therefore need to go into file
`EndToEndTests.cs` found in the directory and comment out line 30:
`[Ignore("Process cannot access database because it is being used by another process (windows)")]`.
If you would like to run this test more than once, you must also delete
the database `mybison.db` before running the test. Alternatively, if you
are using a Mac you can comment in line 96 in the same test: which makes
the test delete the file by itself.

### Type of test

Throughout the application we use different types of testing concepts,
as mentioned earlier (*see section 3.1*):

- *Regression testing*

- *Arrange Act Assert*

- *Fuzz testing*

- *Playwright tests*

#### *Regression testing*

Our application uses regression testing to ensure that a bug does not
reappear. This means a test for a certain bug is added to the test
suite, when a bug occurs. By testing this way, every pull request will
be checked for this bug in the test suite, making the issue not
re-appear in the application.

#### *Arrange Act Assert*

For testing, we used the *Arrange, Act, Assert* pattern. This way you
can have a clear structure for constructing tests.

#### *Fuzz testing*

In Bison.CLI we constructed an end-to-end test that randomizes input.
This way, you could conclude that no matter input size, the application
runs correctly.

#### *Playwright tests*

Playwright tests gives the ability to create a sequence of actions on
the User Interface and check if it works as expected. These tests have
also given us insight in some points where the user experience needed to
be improved, such as our accessibility (*mentioned in section 3.1*)

# Ethics

In this section we will go over ethics, we will talk about linking to
sources in code, which license we chose for our software and why, and go
in depth with our use of Large Language Models throughout the
development process.

## Sources

Sources are linked in comments in the code where they are relevant if
the sources are not provided by the course. When the sources the course
provided were relevant for the project in any way, they were not linked,
since they are already linked in presentations and project reading
pages.

## License

Our Bison application uses the MIT license to allow use and more of the
software. This is a popular license, and .NET has the same[^21]. This
only requires copyright preservation and license notice in case of use.
The license was chosen partially because of it's popularity and
partially because of it's simplicity and permissiveness.

## LLMs, ChatGPT, CoPilot, and others

Through the project, our direct use of Large Language Models (LLM) has
been limited. Among the group members, there was an important
conversation early in the project. Here, our thoughts about LLM's were
discussed, and an agreement was established. We wanted to strive for a
project development free of LLM's. This decision was made mainly to
support our own learning journey without conflicting thoughts about
whether or not the usage of it was correct.

Although there have been minor instances of direct usage. For complex
git problems, here we needed to use the `git reset --hard <commit-hash>`
command. LLM's was used for problems in this manner, due to not knowing
which commands existed or was most suitable for solving specific git
problems. All of this was done in a way that ensured we would have
further understanding of what this certain command does and verified
it's sources. A second instance of LLM direct use, was shortly for help
with the `FilterBy` function in Dafny, however, we ended up not using
the code in the final project, as we got more help on our original
attempt from the Teaching Assistants. We initially forgot to add the LLM
as a co-author in the commit, so we made a comment in the code crediting
the LLM in a second commit. However, as stated, this code is not part of
the final project. The third and final type of direct LLM usage is the
Google AI Overview (Gemini), which has been helpful when looking for
simple examples or specific terminal commands. This was mostly used not
as a conscious choice, but solely because search engines and their
incorporation of Artificial Intelligence were not disused by our group.

Although we have been using LLM's directly, as explained above. Some of
the usage is also indirect; here we refer to dialogues with other
groups. When we encountered a more technical issue, such as Azure or
OAuth problems, we asked peers who have been struggling with the same
issues. Whenever something might have helped us solve these technical
issues, we cannot be sure whether this knowledge from our peers is
acquired from LLM usage, articles, or course material.

So, based on this, we refer to two types of LLM usage, direct and
indirect. To clarify, direct usage is whenever we made a deliberate
choice to use LLM's as a learning tool and never to generate code used
in the application. Indirect usage occurs whenever we have obtained
knowledge from peers, where it cannot be verified where the knowledge
originates.

# Conclusion, Limitations and Reflections

in conclusion, Bison is a well functioning application for users to post
about birds, with extra features such as favoring posts, with only
little room for improvements. We have fulfilled most project
requirements but there could be several improvements to the project such
as including logging with ILogger and solving more warnings.

[^1]: Andrew Lock. ASP.NET Core in action. 3rd. Manning Publications,
    2023, Chapter 12

[^2]: Brian Vermeer. Preventing SQL injection in C with Entity
    Framework. 2024. url:
    https://snyk.io/blog/preventing-sql-injection-entity-framework/
    (visited on 12/16/2026)

[^3]: Domain Modeling, 2025, url:
    https://www.geeksforgeeks.org/software-engineering/software-engineering-domain-modeling/
    (visited on 12/16/2026)

[^4]: Andrew Lock. ASP.NET Core in action. 3rd. Manning Publications,
    2023, Chapter 12

[^5]: Tapas Pal. Understanding Onion Architecture. 2021. url:
    https://www.codeguru.com/csharp/understanding-onion-architecture/#what-are-some-problems-with-onion-architecture
    (visited on 19/12/2026)

[^6]: Microsoft. Design the infrastructure persistence layer. 2023. url:
    https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design
    (visited on 19/12/2026)

[^7]: Amr Saafan. ASP.NET MVC: Understanding the Purpose of Data
    Transfer Objects (DTOs). MANGLER ÅRSTAL. url:
    https://www.nilebits.com/blog/aspnet-mvc-data-transfer-objects/
    (visited on 19/12/2026)

[^8]: Tapas Pal. Understanding Onion Architecture. 2021. url:
    https://www.codeguru.com/csharp/understanding-onion-architecture/#what-are-some-problems-with-onion-architecture
    (visited on 19/12/2026)

[^9]: Andrew Lock. ASP.NET Core in action. 3rd. Manning Publications,
    2023, Chapter 13

[^10]: Onion Architecture explained --- Building maintainable software.
    2020. url:
    https://marcoatschaefer.medium.com/onion-architecture-explained-building-maintainable-software-54996ff8e464.
    Visited on: 20/12-2026

[^11]: ModelState Validation in ASP.NET Core Web App API, 2026, url:
    https://code-maze.com/aspnetcore-modelstate-validation-web-api/
    (visited on 12/17/2026)

[^12]: OAuth: https://en.wikipedia.org/wiki/OAuth

[^13]: Andrew Lock. ASP.NET Core in action. 3rd. Manning Publications,
    2023, Chapter 15

[^14]: Andrew Lock. ASP.NET Core in action. 3rd. Manning Publications,
    2023, Chapter 12

[^15]: In memory database provided by EF Core chapter 12 in ASP.NET Core
    in Action by Lock, Andrew

[^16]: https://blog.joaograssi.com/limitations-ef-core-in-memory-database-providers/

[^17]: T. Winters et al. Software Engineering at Google:
    https://abseil.io/resources/swe-book/html/ch11.html

[^18]: Mark Seemann: Code That Fits in Your Head:

[^19]: https://developer.mozilla.org/en-US/docs/Web/Accessibility/ARIA/Reference/Attributes/aria-label

[^20]: Stackoverflow.com, *Unable to install playwright on a Windows due
    to not recognizing argument*

[^21]: https://choosealicense.com/licenses/mit/
