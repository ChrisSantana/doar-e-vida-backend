# Database Schema - Donating Is Life

## Entity Relationship Diagram (Text)

```
┌─────────────────────────┐
│       addresses         │
├─────────────────────────┤
│ id (PK, UUID)           │
│ street                  │
│ number                  │
│ neighborhood            │
│ city                    │
│ state                   │
│ postal_code             │
│ complement              │
│ latitude (decimal 10,7) │
│ longitude (decimal 10,7)│
│ created_at              │
│ updated_at              │
└─────────────────────────┘
            ▲
            │
            │ (1:N)
┌───────────┼──────────────────────────────┐
│           │                              │
│   ┌───────┴────────────────────┐   ┌────┴─────────────────────┐
│   │     blood_centers          │   │        users             │
│   ├────────────────────────────┤   ├──────────────────────────┤
│   │ id (PK, UUID)              │   │ id (PK, UUID)            │
│   │ legal_name                 │   │ name                     │
│   │ trade_name                 │   │ email (indexed)          │
│   │ document                   │   │ phone                    │
│   │ phone                      │   │ birth_date               │
│   │ email                      │   │ gender (enum)            │
│   │ website                    │   │ blood_type (enum)        │
│   │ operating_hours            │   │ rh_factor (enum)         │
│   │ address_id (FK)            │   │ user_type (enum)         │
│   │ created_at                 │   │ address_id (FK)          │
│   │ updated_at                 │   │ created_at               │
│   └────────────────────────────┘   │ updated_at               │
│            │                        └──────────────────────────┘
│            │                                   │
│            │ (1:N)                             │ (1:N)
│   ┌────────┴─────────────────────────┐        │
│   │                                  │        │
│   │  ┌───────────────────────────────▼──┐ ┌──▼─────────────────────────────┐
│   │  │ blood_center_configuration_   │ │      user_auths                │
│   │  │        vacancies                │ ├────────────────────────────────┤
│   │  ├─────────────────────────────────┤ │ id (PK, UUID)                  │
│   │  │ id (PK, UUID)                   │ │ user_id (FK)                   │
│   │  │ blood_center_id (FK)            │ │ provider (enum)                │
│   │  │ name                            │ │ provider_uid                   │
│   │  │ recurrence_type (enum)          │ │ email (indexed)                │
│   │  │ weekdays (JSON)                 │ │ name                           │
│   │  │ slots_per_day                   │ │ photo_url                      │
│   │  │ start_time                      │ │ status (enum)                  │
│   │  │ end_time                        │ │ last_login                     │
│   │  │ start_date                      │ │ email_verified                 │
│   │  │ end_date                        │ │ created_at                     │
│   │  │ active                          │ │ updated_at                     │
│   │  │ address_id (FK, optional)       │ │ UNIQUE(provider, provider_uid) │
│   │  │ created_at                      │ └────────────────────────────────┘
│   │  │ updated_at                      │            │
│   │  └─────────────────────────────────┘            │ (1:N)
│   │           │                                      │
│   │           │ (1:N)              ┌─────────────────┴──────────────────┐
│   │           │                    │                                    │
│   │  ┌────────▼─────────────────┐  │  ┌─────────────────────────────────▼──┐
│   │  │    blood_donations       │  │  │    user_refresh_tokens             │
│   │  ├──────────────────────────┤  │  ├────────────────────────────────────┤
│   │  │ id (PK, UUID)            │  │  │ id (PK, UUID)                      │
│   │  │ user_id (FK)             ├──┘  │ user_auth_id (FK)                  │
│   │  │ slot_configuration_id(FK)│     │ token_hash                         │
│   │  │ scheduled_date           │     │ expires_at                         │
│   │  │ scheduled_time           │     │ is_revoked                         │
│   │  │ status (enum)            │     │ revoked_at                         │
│   │  │ notes                    │     │ ip_address                         │
│   │  │ created_by               │     │ user_agent                         │
│   │  │ updated_by               │     │ created_at                         │
│   │  │ created_at               │     │ updated_at                         │
│   │  │ updated_at               │     └────────────────────────────────────┘
│   │  └──────────────────────────┘
│   │                                   ┌────────────────────────────────────┐
│   └───────────────────────────────────│ email_verification_codes           │
│                                       ├────────────────────────────────────┤
│   ┌───────────────────────────────┐   │ id (PK, UUID)                      │
│   │ blood_center_alternative_     │   │ user_auth_id (FK)                  │
│   │       vacancies               │   │ code_hash                          │
│   ├───────────────────────────────┤   │ expires_at                         │
│   │ id (PK, UUID)                 │   │ is_used                            │
│   │ blood_center_id (FK)          ├───┘ used_at                            │
│   │ date                          │     │ attempt_count                      │
│   │ available_amount              │     │ created_at                         │
│   │ reason                        │     │ updated_at                         │
│   │ blocked                       │     └────────────────────────────────────┘
│   │ created_at                    │
│   │ updated_at                    │
│   └───────────────────────────────┘
└───────────────────────────────────
```

## Tables Overview

### addresses
**Purpose:** Store physical addresses for blood centers and users

| Column       | Type            | Constraints          | Description                    |
|--------------|-----------------|---------------------|--------------------------------|
| id           | UUID            | PRIMARY KEY         | Unique identifier              |
| street       | VARCHAR(255)    | NOT NULL            | Street name                    |
| number       | VARCHAR(20)     | NOT NULL            | Street number                  |
| neighborhood | VARCHAR(100)    | NOT NULL            | Neighborhood/district          |
| city         | VARCHAR(100)    | NOT NULL            | City name                      |
| state        | VARCHAR(2)      | NOT NULL            | State abbreviation             |
| postal_code  | VARCHAR(10)     | NOT NULL            | ZIP/Postal code                |
| complement   | VARCHAR(255)    | NULL                | Additional address info        |
| latitude     | DECIMAL(10,7)   | NULL                | GPS latitude                   |
| longitude    | DECIMAL(10,7)   | NULL                | GPS longitude                  |
| created_at   | TIMESTAMP       | NOT NULL            | Creation timestamp             |
| updated_at   | TIMESTAMP       | NOT NULL            | Last update timestamp          |

### blood_centers
**Purpose:** Store blood donation centers information

| Column          | Type         | Constraints              | Description                    |
|-----------------|--------------|-------------------------|--------------------------------|
| id              | UUID         | PRIMARY KEY             | Unique identifier              |
| legal_name      | VARCHAR(255) | NOT NULL                | Official legal name            |
| trade_name      | VARCHAR(255) | NOT NULL                | Commercial name                |
| document        | VARCHAR(20)  | NOT NULL                | Tax ID/CNPJ                    |
| phone           | VARCHAR(20)  | NOT NULL                | Contact phone                  |
| email           | VARCHAR(255) | NOT NULL                | Contact email                  |
| website         | VARCHAR(255) | NULL                    | Website URL                    |
| operating_hours | VARCHAR(500) | NULL                    | Business hours description     |
| address_id      | UUID         | FOREIGN KEY (addresses) | Physical address reference     |
| created_at      | TIMESTAMP    | NOT NULL                | Creation timestamp             |
| updated_at      | TIMESTAMP    | NOT NULL                | Last update timestamp          |

### blood_center_configuration_vacancies
**Purpose:** Define recurring vacancy configurations for blood centers

| Column            | Type            | Constraints                     | Description                    |
|-------------------|-----------------|---------------------------------|--------------------------------|
| id                | UUID            | PRIMARY KEY                     | Unique identifier              |
| blood_center_id   | UUID            | FOREIGN KEY (blood_centers)     | Blood center reference         |
| name              | VARCHAR(255)    | NOT NULL                        | Configuration name             |
| recurrence_type   | ENUM            | NOT NULL                        | Daily/Weekly/Monthly/None      |
| weekdays          | VARCHAR(50)     | NULL                            | JSON array [0-6], 0=Sunday     |
| slots_per_day     | INT             | NOT NULL                        | Available slots per day        |
| start_time        | TIME            | NOT NULL                        | Start time for donations       |
| end_time          | TIME            | NOT NULL                        | End time for donations         |
| start_date        | DATE            | NULL                            | Configuration start date       |
| end_date          | DATE            | NULL                            | Configuration end date         |
| active            | BOOLEAN         | NOT NULL, DEFAULT TRUE          | Is configuration active        |
| address_id        | UUID            | FOREIGN KEY (addresses), NULL   | Alternative address            |
| created_at        | TIMESTAMP       | NOT NULL                        | Creation timestamp             |
| updated_at        | TIMESTAMP       | NOT NULL                        | Last update timestamp          |

### blood_center_alternative_vacancies
**Purpose:** Store exceptions and overrides for specific dates

| Column           | Type         | Constraints                 | Description                    |
|------------------|--------------|-----------------------------|--------------------------------|
| id               | UUID         | PRIMARY KEY                 | Unique identifier              |
| blood_center_id  | UUID         | FOREIGN KEY (blood_centers) | Blood center reference         |
| date             | DATE         | NOT NULL                    | Specific date                  |
| available_amount | INT          | NOT NULL                    | Slots available on this date   |
| reason           | VARCHAR(500) | NULL                        | Reason for alternative config  |
| blocked          | BOOLEAN      | NOT NULL, DEFAULT FALSE     | Is date blocked for donations  |
| created_at       | TIMESTAMP    | NOT NULL                    | Creation timestamp             |
| updated_at       | TIMESTAMP    | NOT NULL                    | Last update timestamp          |

### users
**Purpose:** Store donor/user information

| Column      | Type         | Constraints              | Description                    |
|-------------|--------------|-------------------------|--------------------------------|
| id          | UUID         | PRIMARY KEY             | Unique identifier              |
| name        | VARCHAR(255) | NOT NULL                | Full name                      |
| email       | VARCHAR(255) | NOT NULL, INDEXED       | Email address                  |
| phone       | VARCHAR(20)  | NULL                    | Phone number                   |
| birth_date  | DATE         | NULL                    | Date of birth                  |
| gender      | ENUM         | NULL                    | Male/Female/Other/PreferNot    |
| blood_type  | ENUM         | NULL                    | A/B/AB/O                       |
| rh_factor   | ENUM         | NULL                    | Positive/Negative              |
| user_type   | ENUM         | NOT NULL                | Donor/Admin/System             |
| address_id  | UUID         | FOREIGN KEY (addresses) | Address reference              |
| created_at  | TIMESTAMP    | NOT NULL                | Creation timestamp             |
| updated_at  | TIMESTAMP    | NOT NULL                | Last update timestamp          |

### user_auths
**Purpose:** Store authentication information (supports multiple auth methods per user)

| Column         | Type         | Constraints                              | Description                    |
|----------------|--------------|------------------------------------------|--------------------------------|
| id             | UUID         | PRIMARY KEY                              | Unique identifier              |
| user_id        | UUID         | FOREIGN KEY (users)                      | User reference                 |
| provider       | ENUM         | NOT NULL                                 | google/apple/email             |
| provider_uid   | VARCHAR(255) | NOT NULL                                 | Provider's user ID             |
| email          | VARCHAR(255) | NOT NULL, INDEXED                        | Email from provider            |
| name           | VARCHAR(255) | NOT NULL                                 | Name from provider             |
| photo_url      | VARCHAR(500) | NULL                                     | Profile picture URL            |
| status         | ENUM         | NOT NULL, DEFAULT Active                 | Active/Inactive/Blocked/Deleted|
| last_login     | TIMESTAMP    | NULL                                     | Last login timestamp           |
| email_verified | BOOLEAN      | NOT NULL, DEFAULT FALSE                  | Is email verified              |
| created_at     | TIMESTAMP    | NOT NULL                                 | Creation timestamp             |
| updated_at     | TIMESTAMP    | NOT NULL                                 | Last update timestamp          |
| UNIQUE         | -            | (provider, provider_uid)                 | Composite unique constraint    |

### user_refresh_tokens
**Purpose:** Store refresh tokens for authentication (hashed)

| Column        | Type         | Constraints             | Description                    |
|---------------|--------------|------------------------|--------------------------------|
| id            | UUID         | PRIMARY KEY            | Unique identifier              |
| user_auth_id  | UUID         | FOREIGN KEY (user_auths)| User auth reference           |
| token_hash    | VARCHAR(500) | NOT NULL               | BCrypt hashed token            |
| expires_at    | TIMESTAMP    | NOT NULL               | Expiration timestamp           |
| is_revoked    | BOOLEAN      | NOT NULL, DEFAULT FALSE| Is token revoked               |
| revoked_at    | TIMESTAMP    | NULL                   | Revocation timestamp           |
| ip_address    | VARCHAR(50)  | NULL                   | IP address of token creation   |
| user_agent    | VARCHAR(500) | NULL                   | User agent string              |
| created_at    | TIMESTAMP    | NOT NULL               | Creation timestamp             |
| updated_at    | TIMESTAMP    | NOT NULL               | Last update timestamp          |

### email_verification_codes
**Purpose:** Store email verification codes (hashed)

| Column        | Type         | Constraints              | Description                    |
|---------------|--------------|-------------------------|--------------------------------|
| id            | UUID         | PRIMARY KEY             | Unique identifier              |
| user_auth_id  | UUID         | FOREIGN KEY (user_auths)| User auth reference            |
| code_hash     | VARCHAR(500) | NOT NULL                | BCrypt hashed code             |
| expires_at    | TIMESTAMP    | NOT NULL                | Expiration (15 minutes)        |
| is_used       | BOOLEAN      | NOT NULL, DEFAULT FALSE | Has code been used             |
| used_at       | TIMESTAMP    | NULL                    | Usage timestamp                |
| attempt_count | INT          | NOT NULL, DEFAULT 0     | Number of failed attempts      |
| created_at    | TIMESTAMP    | NOT NULL                | Creation timestamp             |
| updated_at    | TIMESTAMP    | NOT NULL                | Last update timestamp          |

### blood_donations
**Purpose:** Store scheduled and completed blood donations

| Column                | Type      | Constraints                                  | Description                    |
|-----------------------|-----------|---------------------------------------------|--------------------------------|
| id                    | UUID      | PRIMARY KEY                                 | Unique identifier              |
| user_id               | UUID      | FOREIGN KEY (users)                         | Donor reference                |
| slot_configuration_id | UUID      | FOREIGN KEY (blood_center_config_vacancies) | Configuration reference        |
| scheduled_date        | DATE      | NOT NULL                                    | Donation date                  |
| scheduled_time        | TIME      | NOT NULL                                    | Donation time                  |
| status                | ENUM      | NOT NULL                                    | Scheduled/Completed/Canceled...|
| notes                 | VARCHAR(1000)| NULL                                     | Additional notes               |
| created_by            | UUID      | NULL                                        | Who created the donation       |
| updated_by            | UUID      | NULL                                        | Who last updated               |
| created_at            | TIMESTAMP | NOT NULL                                    | Creation timestamp             |
| updated_at            | TIMESTAMP | NOT NULL                                    | Last update timestamp          |

## Enums

### AuthProvider
- Google
- Apple
- Email

### UserAuthStatus
- Active
- Inactive
- Blocked
- Deleted

### BloodDonationStatus
- Scheduled
- Completed
- Ineligible
- NoShow
- Canceled
- Rescheduled
- Other

### RecurrenceType
- Daily
- Weekly
- Monthly
- None

### UserType
- Donor
- Admin
- System

### Gender
- Male
- Female
- Other
- PreferNotToSay

### BloodType
- A
- B
- AB
- O

### RhFactor
- Positive
- Negative

## Indexes

1. **user_auths**: `(provider, provider_uid)` - UNIQUE
2. **user_auths**: `email` - Non-unique index for lookups
3. **users**: `email` - Non-unique index for lookups

## Foreign Key Relationships

```
addresses (1) ──────< (N) blood_centers
addresses (1) ──────< (N) users
addresses (1) ──────< (N) blood_center_configuration_vacancies (optional)

blood_centers (1) ──────< (N) blood_center_configuration_vacancies
blood_centers (1) ──────< (N) blood_center_alternative_vacancies

users (1) ──────< (N) user_auths
users (1) ──────< (N) blood_donations

user_auths (1) ──────< (N) user_refresh_tokens
user_auths (1) ──────< (N) email_verification_codes

blood_center_configuration_vacancies (1) ──────< (N) blood_donations
```

## Sample Queries

### Find available slots for next 7 days
```sql
WITH RECURSIVE dates AS (
  SELECT CURRENT_DATE as date
  UNION ALL
  SELECT date + INTERVAL '1 day'
  FROM dates
  WHERE date < CURRENT_DATE + INTERVAL '6 days'
)
SELECT
  d.date,
  bc.trade_name,
  bcv.slots_per_day,
  COUNT(bd.id) as scheduled_count,
  bcv.slots_per_day - COUNT(bd.id) as available_slots
FROM dates d
CROSS JOIN blood_centers bc
INNER JOIN blood_center_configuration_vacancies bcv ON bcv.blood_center_id = bc.id
LEFT JOIN blood_donations bd ON bd.scheduled_date = d.date
  AND bd.slot_configuration_id = bcv.id
  AND bd.status = 'Scheduled'
WHERE bcv.active = true
GROUP BY d.date, bc.trade_name, bcv.slots_per_day
HAVING bcv.slots_per_day - COUNT(bd.id) > 0
ORDER BY d.date, bc.trade_name;
```

### User donation history
```sql
SELECT
  bd.scheduled_date,
  bd.scheduled_time,
  bd.status,
  bc.trade_name as blood_center,
  a.city
FROM blood_donations bd
INNER JOIN blood_center_configuration_vacancies bcv ON bd.slot_configuration_id = bcv.id
INNER JOIN blood_centers bc ON bcv.blood_center_id = bc.id
INNER JOIN addresses a ON bc.address_id = a.id
WHERE bd.user_id = 'user-uuid-here'
ORDER BY bd.scheduled_date DESC;
```

---

**Database:** PostgreSQL 15+
**ORM:** Entity Framework Core 9
**Migrations:** Code-First approach
