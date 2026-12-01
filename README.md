<div align="center">
  <img src="Images/IMG_1233.PNG" alt="Mushroom Finder logo" width="125">
  <h1>Mushroom Finder</h1>
  <p>Discover mushroom species, explore outdoor conditions, and connect with a community of nature enthusiasts.</p>
</div>

<div align="center">

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)
![C#](https://img.shields.io/badge/C%23-ASP.NET_Core-239120)
![SQL Server](https://img.shields.io/badge/Database-SQL_Server-CC2927)
![REST API](https://img.shields.io/badge/API-REST%20%2F%20JSON-795B43)

</div>

## About the Project

Mushroom Finder is a web application for people who want to learn about mushrooms, explore possible species matches, and share discoveries with others. It brings together a searchable mushroom catalog, characteristic-based identification, community discussions, and live information from public data services.

> **Safety Notice:** Mushroom Finder is an educational resource, not a definitive identification or edibility tool. Never consume a wild mushroom based on application results, online information, or community suggestions.

---

## Core Features

| Feature | Functionality | Access |
| --- | --- | --- |
| Identify | Narrow down possible species using observable mushroom characteristics | Public |
| Search | Browse mushrooms by name, region, and season | Public |
| Forum | Ask questions, share discoveries, and participate in discussions | Public viewing; account required to contribute |
| Explore | Discover fungal taxonomy and current outdoor weather conditions | Public |
| Account | Register, sign in, and manage personal account settings | Authentication required for account management |

### Mushroom Identification

The Identify feature guides users through a characteristic-based identification process. Instead of requiring users to know a scientific name, the application allows them to describe observable mushroom characteristics and explore possible matching species.

**Key functionality:**

- Select characteristics such as color, habitat, size, cap shape, gill attachment, and stem or root type.
- Narrow down possible mushroom species based on selected characteristics.
- Review matching results from the application's structured mushroom dataset.
- View available mushroom images, species information, and safety guidance.

The identification process is designed to support learning and exploration rather than provide definitive species identification.

**Page:** `/Identifier`

### Mushroom Search

The Search feature provides a browsable mushroom catalog for users who want to discover different species and learn about mushrooms associated with particular regions and seasons.

**Key functionality:**

- Search mushrooms by name.
- Filter mushrooms by geographic region and season.
- Browse mushroom images and available species information.
- Dynamically refine displayed results based on selected filters.
- Explore mushroom species without completing the identification questionnaire.

**Page:** `/Search_cs`

### Community Forum

The Community Forum provides a space for mushroom enthusiasts to share discoveries, ask questions, and exchange knowledge.

Visitors can browse public discussions without creating an account, while registered users can contribute and manage their own content.

**Key functionality:**

- Browse public community posts.
- Create posts under two categories:
  - **Help Me Identify:** Ask the community about an unfamiliar mushroom.
  - **Share a Discovery:** Share mushroom-related observations and experiences.
- Filter discussions by category.
- Access personal contributions through **My Posts**.
- Edit or delete posts owned by the authenticated user.
- View public community usernames and post creation dates.

Forum posts are stored persistently in SQL Server using Entity Framework Core. Server-side ownership checks prevent users from modifying posts that belong to other accounts.

Identification-related discussions include mushroom safety guidance.

Photo uploads are reserved for future development.

**Page:** `/Forum`

### Community Discussions

The commenting system allows users to participate in conversations directly within Forum posts.

**Key functionality:**

- View comments associated with each Forum post.
- Expand or collapse discussion sections.
- View the number of comments on each post.
- Add comments when signed in.
- Edit or delete personal comments.
- View discussions in chronological order.

### Explore

The Explore feature extends the application's local mushroom information through publicly available JSON services. It allows users to discover additional fungal species information and check outdoor weather conditions.

The two sections operate independently and retrieve information from external APIs in real time.

#### Discover Mushroom Species — GBIF

The Global Biodiversity Information Facility (GBIF) integration allows users to search for fungal species and explore their scientific classification.

**Key functionality:**

- Search using scientific names or taxonomy keywords.
- Retrieve species information directly from the GBIF API.
- Restrict results to the Fungi kingdom.
- Display available scientific names, common names, family, genus, and kingdom.
- Provide appropriate messages when no matching information is available.

#### Outdoor Conditions — Open-Meteo

The Open-Meteo integration provides current weather information to help users understand outdoor conditions before exploring nature.

**Key functionality:**

- Search for a city or town.
- Select the correct geographic location when multiple matches are available.
- Retrieve current weather information, including:
  - Temperature
  - Relative humidity
  - Precipitation
  - Weather conditions
  - Observation time and timezone
- Display weather information in a human-readable format.

Both integrations use HTTP requests and typed JSON response models. External data is displayed directly without being stored in the application's SQL Server database.

#### Community Resources – Cincy Events

The Cincy Events integration connects to another student group's JSON service, allowing users to discover local community events.

**Key functionality:**

- Retrieve event information directly from the Cincy Events API.
- Display available community events in a human-readable format.
- Provide access to local community activities within the Explore feature.

**API:** [Cincy Events](https://cincyevents-e3ekc3a9azggc3f2.eastus-01.azurewebsites.net/api/events)

**Page:** `/Explore`

### User Authentication

The application uses ASP.NET Core Identity to provide user registration, authentication, and secure access to community functionality.

**Key functionality:**

- Register using a community username, email address, and password.
- Sign in using an email address and password.
- Maintain a login session through the Remember Me option.
- Sign out securely.
- Restrict post and comment management to authorized users.
- Protect private account information from public community displays.

User accounts and authentication information are persisted in SQL Server.

### Account Management

Registered users can manage their personal account through a dedicated account settings interface.

**Key functionality:**

- View personal profile information.
- View community username and email information.
- Change account passwords.
- Access personal data and privacy settings.
- Delete their account.

Personal data download is available in the account management interface but has not yet been fully verified.

---

## Technology Stack

| Layer | Technologies |
| --- | --- |
| Frontend | HTML, CSS, JavaScript, Razor Pages |
| Backend | C#, .NET 8, ASP.NET Core |
| Database | Microsoft SQL Server |
| Data Access | Entity Framework Core 8 |
| Authentication | ASP.NET Core Identity |
| External Integrations | GBIF API, Open-Meteo APIs, HttpClient |
| Web Services | REST, JSON, Minimal APIs, OpenAPI |
| Testing | xUnit |
| Version Control | Git, GitHub |
| CI/CD | GitHub Actions |
| Cloud Hosting | Microsoft Azure App Service (configuration in progress) |

---

## System Architecture

### Application Structure

| Component | Responsibility |
| --- | --- |
| `Pages/` | Application pages and Razor PageModels |
| `Areas/Identity/` | Authentication and account management |
| `Models/` | Application entities and response models |
| `Models/External/` | External JSON response models |
| `Services/` | External API communication and application services |
| `Api/` | Community Forum REST API endpoints and DTOs |
| `Data/` | Database context, migrations, and JSON datasets |
| `wwwroot/` | CSS, JavaScript, images, and static API documentation |
| `Mushroom_Finder.Tests/` | Automated application tests |
| `.github/workflows/` | CI/CD deployment configuration |

---

## Mushroom Safety

Mushroom Finder is designed for educational and informational purposes.

The application does not guarantee the identity, toxicity, or edibility of a collected mushroom specimen.

- Identification results represent possible species matches rather than confirmed identification.
- Community discussions reflect individual experiences and opinions.
- External taxonomy information does not establish whether a mushroom is safe to consume.
- Weather information does not guarantee safe outdoor conditions.

Users should never consume wild mushrooms based solely on application results or community suggestions.

---

## Data Sources and Attribution

The project uses publicly available mushroom datasets and external information services.

### Original Datasets

- [Edible and Poisonous Mushroom Classification](https://www.kaggle.com/datasets/benedictusjason/edible-and-poisonous-mushroom-classification)
- [12 Mushroom Species Dataset](https://www.kaggle.com/datasets/mdhasanahmad/12-mushroom-species-dataset?resource=download)
- [Cincy Events (Fellow Student Group)](https://cincyevents-e3ekc3a9azggc3f2.eastus-01.azurewebsites.net/api/events)

### External Services

- [Global Biodiversity Information Facility (GBIF)](https://www.gbif.org/)
- [Open-Meteo](https://open-meteo.com/)

### Image Attribution

Mushroom image attribution metadata is maintained in:

[Data/mushroom_image_credits.json](Mushroom_Finder/Data/mushroom_image_credits.json)

Image ownership and licensing should be respected according to the original source requirements.

---

## Project Documentation

The original project documentation is preserved to demonstrate the application's development from initial design requirements to its current implementation.

<details>
<summary><strong>Original Storyboard and Class Diagram</strong></summary>

### Storyboard

[View the original project storyboard](https://canva.link/pbi6jcuj2u5rf6o)

### Original Class Diagram

<img src="Images/Untitled%20%287%29.png" alt="Original Mushroom Finder database design diagram" width="700">

This diagram represents the original proposed system design. The current application uses ASP.NET Core Identity, Entity Framework Core, SQL Server, and local JSON datasets.

</details>

<details>
<summary><strong>Original Functional Requirements 100–104</strong></summary>

The following requirements summarize the original academic project design. They describe the intended functionality and should not be interpreted as confirmation that every original scenario has been fully implemented.

### Requirement 100: Enter Mushroom Information

**Objective**

Allow users to enter observable mushroom characteristics so the application can search for possible matching species.

**Original design scope**

- Color
- Habitat and location
- Cap shape
- Width and height
- Additional observable characteristics

**Current implementation**

The Identify feature supports characteristic-based filtering using the structured mushroom identification dataset.

### Requirement 101: Ask Additional Questions to Clarify Species

**Objective**

Allow users to provide additional mushroom characteristics when initial information is insufficient to distinguish between possible species.

**Original design scope**

- Additional questions about mushroom characteristics
- Refinement of possible species matches
- Guidance when identification remains uncertain

**Current implementation**

The application supports characteristic-based identification. Full conditional follow-up behavior from the original design has not been independently verified.

### Requirement 102: Display Mushroom Safety Notices

**Objective**

Provide users with information about potential mushroom toxicity and safety risks.

**Original design scope**

- Display relevant mushroom safety warnings.
- Communicate uncertainty in identification results.
- Help users understand the potential risks of unfamiliar mushrooms.

**Current implementation**

The application provides safety guidance and disclaimers. Identification results and community information do not establish whether a mushroom is safe to consume.

### Requirement 103: Mushroom Community

**Objective**

Allow mushroom enthusiasts to share discoveries, ask questions, and participate in community discussions.

**Original design scope**

- Community posts
- Mushroom-related questions
- Photo sharing
- Comments and discussions

**Current implementation**

The Community Forum supports authenticated post and comment creation, editing, and deletion, along with public viewing and category filtering.

Photo uploads remain a future enhancement.

### Requirement 104: Mushroom Database Search

**Objective**

Allow users to discover mushrooms associated with different geographic regions and seasons.

**Original design scope**

- Search by mushroom name
- Filter by region
- Filter by season
- Display available mushroom information

**Current implementation**

The Search feature provides a searchable mushroom catalog using structured JSON data with name, region, and season filters.

### Original Requirements History

The complete original scenarios, dependencies, assumptions, and examples remain available in the repository's README revision history.

[View README Revision History](https://github.com/Annapoorna-Nair/Mushroom_Finder/commits/master/README.md)

</details>

---

## Team and Project Management

### Team Members

- Annapoorna Nair
- Sara Bahojb Ghods
- Chau Trinh

**Weekly Meeting:** Thursday at 1:30 PM.
