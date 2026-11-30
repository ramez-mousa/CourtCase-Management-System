
# CourtCase Management System
## Database Schema Documentation

### 1. Project Information

- Project Name: CourtCase-Management-System
- Database Name: CourtCaseDB
- Database Management System: Microsoft SQL Server
- Database Owner: Muhammad Ward
- Architecture: ASP.NET Core 8 Web API + WPF (.NET 8) + SQL Server

---

### 2. Database Overview

The CourtCaseDB database is responsible for storing and managing:

- Case categories.
- Lawyer accounts.
- Judge accounts.
- Court cases.
- Case committee assignments and judge notes.

The database consists of exactly five main tables:

1. CrimeCategories
2. Lawyers
3. Judges
4. Cases
5. CaseCommittee

---

### 3. Database Tables

#### 3.1 CrimeCategories

Stores the four fixed case categories.

| Column Name | Data Type | Constraints |
|---|---|---|
| CategoryId | INT | PRIMARY KEY, NOT NULL |
| CategoryName | NVARCHAR(100) | NOT NULL |

Fixed category records:

| CategoryId | CategoryName |
|---|---|
| 1 | Felonies |
| 2 | Misdemeanors |
| 3 | CivilCommercial |
| 4 | Administrative |

---

#### 3.2 Lawyers

Stores lawyer account information.

| Column Name | Data Type | Constraints |
|---|---|---|
| LawyerId | INT IDENTITY(1,1) | PRIMARY KEY, NOT NULL |
| LawyerCode | NVARCHAR(50) | UNIQUE, NOT NULL |
| FullName | NVARCHAR(150) | NOT NULL |
| CountryCode | NVARCHAR(10) | NOT NULL |
| PasswordHash | NVARCHAR(256) | NOT NULL |

---

#### 3.3 Judges

Stores general judge and committee judge account information.

| Column Name | Data Type | Constraints |
|---|---|---|
| JudgeId | INT IDENTITY(1,1) | PRIMARY KEY, NOT NULL |
| JudgeCode | NVARCHAR(50) | UNIQUE, NOT NULL |
| FullName | NVARCHAR(150) | NOT NULL |
| IsGeneralJudge | BIT | NOT NULL, DEFAULT 0 |
| PasswordHash | NVARCHAR(256) | NOT NULL |

The IsGeneralJudge column identifies the general judge:

- 1 = General Judge
- 0 = Committee Judge

---

#### 3.4 Cases

Stores the court case information.

| Column Name | Data Type | Constraints |
|---|---|---|
| CaseId | INT IDENTITY(1,1) | PRIMARY KEY, NOT NULL |
| CaseNumber | NVARCHAR(50) | UNIQUE, NOT NULL |
| LawyerId | INT | FOREIGN KEY, NOT NULL |
| CategoryId | INT | FOREIGN KEY, NOT NULL |
| Title | NVARCHAR(200) | NOT NULL |
| Description | NVARCHAR(MAX) | NOT NULL |
| Status | INT | NOT NULL, CHECK (1, 2, 3, 4) |
| CreatedAt | DATETIME2 | NOT NULL, DEFAULT GETUTCDATE() |
| ApprovedAt | DATETIME2 | NULL |
| ClosedAt | DATETIME2 | NULL |
| FinalDecision | NVARCHAR(MAX) | NULL |
| ExportedFilePath | NVARCHAR(500) | NULL |

Foreign Keys:

- LawyerId references Lawyers(LawyerId).
- CategoryId references CrimeCategories(CategoryId).

The ExportedFilePath column stores the reference path of the exported case document inside the CasesFiles directory.

It is nullable because a case may not have an exported document yet.

---

#### 3.5 CaseCommittee

Stores the judges assigned to each case and their notes.

| Column Name | Data Type | Constraints |
|---|---|---|
| CaseId | INT | FOREIGN KEY, NOT NULL |
| JudgeId | INT | FOREIGN KEY, NOT NULL |
| AssignedAt | DATETIME2 | NOT NULL, DEFAULT GETUTCDATE() |
| Notes | NVARCHAR(MAX) | NULL |

Primary Key:

- Composite Primary Key (CaseId, JudgeId).

Foreign Keys:

- CaseId references Cases(CaseId).
- JudgeId references Judges(JudgeId).

The composite primary key prevents assigning the same judge to the same case more than once.

---

### 4. Relationships

The database contains the following relationships:

1. Lawyers (1) ---- (Many) Cases
2. CrimeCategories (1) ---- (Many) Cases
3. Cases (1) ---- (Many) CaseCommittee
4. Judges (1) ---- (Many) CaseCommittee

A case can be assigned to multiple judges, and a judge can participate in multiple cases.

The CaseCommittee table implements the many-to-many relationship between Cases and Judges.

---

### 5. Case Categories

The system uses four fixed case categories:

| ID | Category | Description |
|---|---|---|
| 1 | Felonies | جنايات |
| 2 | Misdemeanors | جنح |
| 3 | CivilCommercial | مدنية تجارية |
| 4 | Administrative | إدارية |

These category IDs are fixed and shared with the Backend API and WPF application.

---

### 6. Case Statuses

The Cases.Status column uses four fixed values:

| ID | Status | Description |
|---|---|---|
| 1 | Draft | مسودة |
| 2 | SubmittedToCourt | مرسلة للمحكمة |
| 3 | UnderReview | قيد النظر |
| 4 | Closed | مغلقة / محكومة |

The database enforces that Status must be one of these four values.

The application workflow controls the permitted transitions and editing permissions.

---

### 7. User Roles

The unified application contract defines the following roles:

| ID | Role |
|---|---|
| 1 | Lawyer |
| 2 | GeneralJudge |
| 3 | CommitteeJudge |

Judge classification is stored using Judges.IsGeneralJudge.

The database does not contain a separate Users or Roles table.

---

### 8. Password Hashing

According to the Backend programming agreement:

- Hashing Algorithm: SHA-256.
- Storage Format: Hexadecimal lowercase.
- Hash Length: 64 characters.
- Database Column: NVARCHAR(256).

The backend generates and verifies password hashes.

---

### 9. Initial Test Data

The seed script initializes the following data:

| Entity | Count |
|---|---:|
| Crime Categories | 4 |
| Lawyers | 2 |
| General Judges | 1 |
| Committee Judges | 3 |

Test account codes:

**Lawyers**
- 101-SY-LW
- 102-SY-LW

**Judges**
- JDG-01: General Judge
- JDG-02: Committee Judge
- JDG-03: Committee Judge
- JDG-04: Committee Judge

The account names and password hashes are maintained in the seed SQL script.

---

### 10. Database Constraints

The database uses the following constraints:

- Primary Keys to uniquely identify records.
- Foreign Keys to maintain referential integrity.
- UNIQUE constraints for LawyerCode, JudgeCode, and CaseNumber.
- NOT NULL constraints for required fields.
- DEFAULT constraints for timestamps and judge classification.
- CHECK constraint to restrict case status values.
- Composite Primary Key in CaseCommittee to prevent duplicate judge assignments.

---

### 11. SQL Scripts

The database scripts are organized as follows:

```text
database/
│
├── schema/
│   └── 01_create_tables.sql
│
├── seed/
│   └── 02_seed_data.sql
│
└── backups/
    └── court_backup_v1.bak
```

**01_create_tables.sql**

Creates the CourtCaseDB database and its five tables, including primary keys, foreign keys, and constraints.

**02_seed_data.sql**

Inserts the four fixed case categories and initializes the lawyer and judge test accounts.

**court_backup_v1.bak**

Contains the full SQL Server database backup.

---

### 12. Project Responsibility

Database Design and Implementation:

**Muhammad Ward – Database Developer**

Technology:

Microsoft SQL Server

Project:

CourtCase-Management-System
