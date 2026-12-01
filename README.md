# Mushroom Finder

## 1. Project Overview
Mushroom Finder is an ASP.NET Core Razor Pages application for mushroom identification support, searchable mushroom data, and community discussion.

This README documents the **current implementation on master** and separates implemented functionality from original design intent.

## 2. Application Features
### Mushroom Identification
- Route: `/Identifier`
- Uses `Data/Identify_time.json`
- Trait-based filtering by color, habitat, size, cap shape, gill attachment, and stem/root type

### Mushroom Search
- Route: `/Search_cs`
- Uses `Data/Mushroom_Search.json`
- Client-side filtering by name, region, and season

### Community Forum
- Route: `/Forum`
- Authenticated users can create, edit, and delete their own posts

### Community Comments
- Authenticated users can add, edit, and delete their own comments
- Ownership restrictions are enforced server-side for comment editing/deletion

### User Authentication
- ASP.NET Core Identity with SQL Server persistence
- Register, sign in/out, and lockout-enabled login flow

### Account Management
- Manage profile, personal data, password changes, personal data download, and account deletion

### Explore
- Route: `/Explore`
- GBIF species search integration
- Open-Meteo location/weather integration

## 3. Technology Stack
- .NET 8
- ASP.NET Core Razor Pages
- Entity Framework Core 8 with SQL Server
- ASP.NET Core Identity
- xUnit test project
- GitHub Actions

## 4. System Architecture
- Razor Pages UI (`Pages/*`, `Areas/Identity/*`)
- Minimal API endpoints for public forum reads (`Api/ForumApiEndpoints.cs`)
- Service integrations (`GbifService`, `OpenMeteoService`)
- EF Core data access (`ApplicationDbContext` + migrations)
- JSON datasets under `Data/`

## 5. Database and Data Sources
### SQL Server + EF Core
- Identity, forum posts, and forum comments are persisted in SQL Server through EF Core
- `Mushrooms` table exists in migrations but is not the active source for Identifier/Search pages

### JSON datasets used by implemented features
- `Data/Identify_time.json`
- `Data/Mushroom_Search.json`
- `Data/mushroom_image_credits.json` (present in project; not currently consumed by runtime code)

## 6. External JSON Service Integrations
- GBIF: `https://api.gbif.org/v1/species/search`
- Open-Meteo geocoding: `https://geocoding-api.open-meteo.com/v1/search`
- Open-Meteo weather: `https://api.open-meteo.com/v1/forecast`

**Pending / not verified as complete:** fellow student JSON service integration.

## 7. REST API and OpenAPI Documentation
Implemented endpoints:
- `GET /api/forum/posts`
- `GET /api/forum/posts/{id}`

OpenAPI document:
- `/api/forum-api.openapi.json`
- Source: `Mushroom_Finder/wwwroot/api/forum-api.openapi.json`

## 8. Application Screenshots
- Current README preserves the project logo and original class diagram.
- Additional current UI screenshots can be added by the team if desired.

## 9. Local Installation and Setup
1. Install .NET 8 SDK.
2. Configure `ConnectionStrings__DefaultConnection` for SQL Server.
3. Apply EF Core migrations.
4. Run the app and visit `/Identifier`, `/Search_cs`, `/Forum`, `/Explore`.

## 10. Testing
Existing automated test files in `Mushroom_Finder.Tests`:
- `InMemoryMushroomCatalogTests`
- `SearchPageIntegrationTests`
- `SearchPageModelTests`

## 11. CI/CD and Azure Deployment Status
- GitHub Actions workflow exists: `.github/workflows/master_mushroom.yml`
- Workflow builds, publishes, and deploys to Azure Web App.

**Pending / not verified as complete:**
- Production Azure SQL configuration in deployed environment
- Automated production migration execution
- Public Azure deployment validation

## 12. Mushroom Safety and Data Attribution
- Forum and API include safety disclaimer behavior for identification discussions.
- Community content is informational and not a guarantee of safe edibility.
- Image/data attribution metadata is present in project JSON datasets.

## 13. Original Design Documentation

### Logo
<img src="https://github.com/Annapoorna-Nair/Mushroom_Finder/blob/master/Images/IMG_1233.PNG" alt="Project Logo" width="300">

### Data Feeds
https://www.kaggle.com/datasets/benedictusjason/edible-and-poisonous-mushroom-classification
https://www.kaggle.com/datasets/mdhasanahmad/12-mushroom-species-dataset?resource=download

### Storyboard
https://canva.link/pbi6jcuj2u5rf6o

### Class diagram
<img src="https://github.com/Annapoorna-Nair/Mushroom_Finder/raw/master/Images/Untitled%20(7).png" alt="Project Logo" width="600">

The original functional requirements are preserved below.

### Function Requirements 
#### Requirement 100: Enter Mushroom Information
##### Scenario
As a user interested in mushrooms, I want to enter information about a mushroom I found so that the application can search for possible matching species.
##### Dependencies
A mushroom database is available and accessible.
##### Assumptions
Users can recognize some basic mushroom characteristics. Each initial question has predefined answer options.
###### Example
Given I found an interesting mushroom and the mushroom identification form is available

When I enter the following information:
- Color: Yellow, White
- Location: On wood, Western Ohio
- Top Shape: Rounded
- Width: Medium
- Height: Short
- Special features: Very textured
  
Then the application should accept my information and pull up something like the Fly Agaric Mushroom.

### Requirement 101: Ask Additional Questions To Clarify Species
#### Scenario
As a user, I want to answer additional questions when the application cannot sufficiently narrow down the mushroom type, so that I can receive more relevant results and I'm not forced to choose between two similar pictures of mushrooms.
#### Dependencies
The application has predefined follow-up questions and rules for selecting them.
#### Assumptions
The additional questions are only displayed when the initial answers are insufficient to distinguish between candidate species and bring up multiple results.
###### Example 1.1
Given I have completed the initial questions about an orange flat capped mushroom I found growing on a tree

When the application finds several possible matches, both poisonous and edible, that cannot be distinguished using my answers

Then the application should display additional questions about the mushroom:

###### Example 1.2
Given additional questions regarding gills (accompanied with diagrams), stem shape (accompanied with diagrams), and if its clustering are displayed

When I provide more details about the mushroom's gills, stem, and clustering (has gills, curved stem, and in a large cluster)

Then the application should update the possible matches based on my new answers and let me know its a toxic jack-o-lantern mushroom

Side note: if the identification function is still unable to narrow it down to a single result then it will guide user to avoid touching it and prompt them to take a picture and post it into the community to see if anyone there happens to know

### Requirement 102: Display Mushroom Safety Notices
#### Scenario
As a user, I want to see information about known mushroom toxicity and preparation risks so that I can better understand potential dangers and how to prep wild mushrooms to eat safely.
#### Dependencies
The database contains verified references about mushroom toxicity and documented preparation requirements.
#### Assumptions
Mushroom identification results do not establish that a collected specimen is safe to eat.
##### Example 1.1
Given a possible mushroom match is displayed, in this case its a destroying angel mushroom

When the database identifies that species as poisonous

Then the application should display a bold, prominent warning explaining that the species is highly toxic, should not be eaten, and have a link to call poison control/an ambulance if the user ate it before checking

##### Example 1.2
Given a possible mushroom match has a documented preparation requirement, in this case the user found some chicken in the woods

When user open its details on how to prep

Then the application should display that this specific mushroom must be cooked thoroughly and explain that if it isn't it can cause a lot of distress to the user's stomach.

### Requirement 103: Mushroom Community
#### Scenario
As a user interested in mushrooms, I want to interact with other users by sharing mushroom pictures, asking questions, and discussing mushroom species so that I can learn from their experiences and enjoy them
#### Dependencies
The application has a community discussion system where users can create posts, upload pictures, and respond to other users.
#### Assumptions
Users have an account to participate in the community. Community members can share their knowledge and experiences, but their responses are not guaranteed to be accurate.
###### Example 1.1
Given I am logged into the application and I found a mushroom that the app couldn't figure out what it was

When I create a post with a mushroom picture and a description where I found it (in this case its a white misshapen mushroom that has bright red liquid leaking out of it)

Then other users should be able to view my post and leave comments and hopefully let me know its a Devil's tooth and let me know that while it isn't toxic...it has a completely disgusting taste and isn't worth eating at all.
###### Example 1.2
Given another user has posted a question about a mushroom and I notice that it looks like a Devil's Cigar

When I open the post I should be able to write a comment under it explaining that its a Devil's Cigar which is extremely rare but let them know I'm unsure if its edible

Then my comment should appear under that post for other users to see and hopefully someone will answer if its edible.
###### Example 1.3
Given I am browsing the Mushroom Community and see a post on violet mushroom which I always wanted to see in the wild

When I select that discussion post

Then I should be able to view all its pictures, the description on where the user found it, and comments from other users on how cool it is.

### Requirement 104: Mushroom Database Search
#### Scenario
As a user interested in mushrooms, I want to see what edible mushrooms are available in an area during certain times of the year so I can get an idea of what I can expect to find
#### Dependencies
The application has a thorough database that not only notes its features but what parts of the US they are found in and which season it can be found
#### Assumptions
Its not the middle of winter and users want to see what species are around them instead of just looking at the forum. 
###### Example 1.1
Given I open the database and see all of the edible mushrooms that the app knows of

When I search for mushrooms in fall in the Midwest of the US

Then it should filter out all of the mushrooms and leave info on mushrooms available in that region and season (i.e. wood blewit, lions mane, shaggy mane, velvet foot, and more) and how to prep each of them for safe consumption 

## 14. Team Composition and Project Management

### Team Composition
Annapoorna Nair

Sara Bahojb Ghods

Chau Trinh 

### Project Board
This project board uses to discuss weekly tasks 

https://mailuc-my.sharepoint.com/:f:/r/personal/bahojbsa_mail_uc_edu/Documents/Group_Project_Cloud_Integration?d=w7831c547d2444139b21d755227ce5e09&csf=1&web=1&e=wSZ1PW

### Weekly Meeting 
Once a week and every Thursday at 1:30pm. 




