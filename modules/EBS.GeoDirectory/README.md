# EBS GeoDirectory Module

The **EBS.GeoDirectory** is a comprehensive, localized geographical directory module built on the ABP Framework. It manages hierarchical geographical data (from countries down to individual villages) and features a dynamic translation engine for multi-language support.

This module is designed to integrate seamlessly into the `EBS.Gateway` application, sharing the same database infrastructure.

## 🏗 Database Architecture & Relationships

The database schema follows a strict top-down hierarchical relationship. Each geographical level is a separate entity that holds a reference (`Id`) to its direct parent.

### Hierarchical Flow:
`Country` ➔ `Governorate` ➔ `District` ➔ `SubDistrict` *(Uzlah)* ➔ `Village`

### 1. Geographical Entities
Each entity in the hierarchy inherits from ABP's `AuditedAggregateRoot<Guid>` (which automatically tracks `CreationTime`, `CreatorId`, `LastModificationTime`, and `LastModifierId`) and includes the following specific properties:

**Country**
*   `Id` (Guid, Primary Key)
*   `Code` (string)
*   `DefaultName` (string, fallback name)
*   `Nationality` (string)
*   `IsActive` (boolean)
*   `SortOrder` (int)

**Governorate**
*   `Id` (Guid, Primary Key)
*   `CountryId` (Guid, Foreign Key to Country)
*   `Code` (string)
*   `DefaultName` (string)
*   `IsActive` (boolean)
*   `SortOrder` (int)

**District**
*   `Id` (Guid, Primary Key)
*   `GovernorateId` (Guid, Foreign Key to Governorate)
*   `Code` (string)
*   `DefaultName` (string)
*   `IsActive` (boolean)
*   `SortOrder` (int)

**SubDistrict (Uzlah)**
*   `Id` (Guid, Primary Key)
*   `DistrictId` (Guid, Foreign Key to District)
*   `Code` (string)
*   `DefaultName` (string)
*   `IsActive` (boolean)
*   `SortOrder` (int)

**Village**
*   `Id` (Guid, Primary Key)
*   `SubDistrictId` (Guid, Foreign Key to SubDistrict)
*   `Code` (string)
*   `DefaultName` (string)
*   `IsActive` (boolean)
*   `SortOrder` (int)

---

### 2. The Dynamic Translation Engine (`GeoTranslations`)

Instead of hardcoding language columns (like `NameAr`, `NameEn`) into every geographical table, the module utilizes a dynamic **Translation Table** (`GeoDirectoryTranslations`). 

This allows infinite languages to be added without ever migrating or altering the core geographical schema.

**`GeoTranslation` Schema:**
*   `EntityId` (Guid) ➔ Points to the ID of the translated entity (Country, Village, etc.)
*   `EntityType` (Enum) ➔ Identifies the table (`Country`, `Governorate`, `District`, `SubDistrict`, `Village`)
*   `LanguageCode` (string) ➔ Standard language code (e.g., `"ar"`, `"en"`)
*   `FieldName` (string) ➔ The field being translated (e.g., `"Name"`)
*   `Value` (string) ➔ The translated text

When the API retrieves a geographical entity, it looks at the `CurrentUICulture` (determined by the `Accept-Language` header or `?culture=` query parameter) and dynamically injects the correct translation from the `GeoTranslations` table into the `Name` property of the resulting DTO.

## 🚀 Application Seed Data

The module includes a robust data seeder (`GeoDirectoryDataSeedContributor`) that parses `yemen-info.json` upon database migration. 
* It automatically provisions the country of **Yemen**, its 22 Governorates, and cascades down through Districts and SubDistricts, eventually seeding over **41,000 Villages**.
* During seeding, it extracts both Arabic and English names from the JSON and populates the `GeoTranslations` table automatically.

## 🌍 API Usage & Localization

All endpoints are fully localized out-of-the-box. To request data in a specific language, simply pass the culture as a query string or HTTP header.

**Example 1: Query String**
```bash
# Get Arabic results
GET /api/geo-directory/governorates?culture=ar

# Get English results
GET /api/geo-directory/governorates?culture=en
```

**Example 2: HTTP Headers**
```bash
GET /api/geo-directory/governorates
Accept-Language: ar
```

## 🛠 Tech Stack
*   **Framework**: ABP Framework 9.0+ (.NET 9.0)
*   **ORM**: Entity Framework Core
*   **Database**: SQL Server (LocalDb for development)
*   **Mapper**: AutoMapper (Mapping Entities ➔ DTOs ➔ Lookup DTOs)
