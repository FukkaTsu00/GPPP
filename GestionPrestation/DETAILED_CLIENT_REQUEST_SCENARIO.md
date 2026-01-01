# 📋 Detailed Scenario: Client Creates Prestation Request - Complete Workflow

This document provides a **step-by-step walkthrough** of what happens from the moment a Client creates a prestation request until completion.

---

## 🎬 SCENARIO START: Client Creates a Service Request

### **Prerequisites (Before Client Creates Request):**
1. ✅ **Company** is registered and approved by Admin
2. ✅ **Company** has created at least one Service
3. ✅ **Prestataire(s)** are registered and approved (optional at this stage)

---

## 🔵 PHASE 1: Client Creates the Request

### **Step 1.1: Client Logs In**
- **URL**: `/Identity/Account/Login`
- **User Action**: Client enters email and password
- **System Action**: 
  - Validates credentials
  - Retrieves user roles
  - Redirects to: `/Client/Dashboard`

### **Step 1.2: Client Views Dashboard**
- **URL**: `/Client/Dashboard`
- **What Client Sees**:
  - Welcome message
  - Statistics (Total Prestations, Active, Completed)
  - Recent Prestations list (if any)
  - Navigation menu
- **Key Button**: "Create New Request" or similar

### **Step 1.3: Client Clicks "Create Request"**
- **URL**: `/Client/CreateRequest` (GET request)
- **What Client Sees**:
  - Form with:
    - **Service Dropdown**: List of all active services from all approved companies
      - Shows: Service Name, Company Name, Base Price, Category
    - **Description Text Area**: Where client describes their needs
  - "Submit" button

### **Step 1.4: Client Fills Out Form**
**Example Data**:
```
Service Selected: "Web Development - E-commerce Website"
Company: "Tech Solutions Inc."
Description: "I need a complete e-commerce website with shopping cart, payment integration, and admin panel. The site should be responsive and support multiple languages."
```

### **Step 1.5: Client Submits Form**
- **URL**: `/Client/CreateRequest` (POST request)
- **HTTP Request**:
  ```
  POST /Client/CreateRequest
  Form Data:
    - serviceId: 5
    - description: "I need a complete e-commerce website..."
  ```

### **Step 1.6: System Processes Request**

#### **Backend Actions (ClientController.cs)**:
```csharp
1. Gets current logged-in user (ApplicationUser)
2. Finds Client record linked to this user
3. Validates that service exists and is active
4. Calls PrestationService.CreatePrestationRequestAsync()
```

#### **Service Layer Actions (PrestationService.cs)**:
```csharp
1. Loads Service from database (Service ID = 5)
2. Creates new Prestation record:
   {
     Id: [Auto-increment],
     IdService: 5,
     IdClient: [Client's ID],
     IdPrestataire: null,  // Not assigned yet
     Description: "I need a complete e-commerce website...",
     Statut: "Planifiée",  // Status = Planned/Scheduled
     PrixFinal: [Service.PrixBase],  // Initial price from service
     DureeEstimeeHeures: [Service.DureeEstimeeHeures],
     DateCreation: DateTime.Now
   }
3. Saves to database (Prestations table)
4. Returns created Prestation object
```

#### **Database Changes**:
- **New Record Created**: `Prestations` table
  ```sql
  INSERT INTO Prestations (IdService, IdClient, Description, Statut, PrixFinal, DureeEstimeeHeures, DateCreation)
  VALUES (5, 12, 'I need a complete e-commerce website...', 'Planifiée', 5000.00, 120, '2024-01-15 14:30:00')
  ```

### **Step 1.7: Client Redirected**
- **Success Message**: "Prestation request created successfully."
- **Redirect To**: `/Client/MyPrestations`
- **What Client Sees**:
  - Success notification (green alert)
  - List of all their prestations
  - New prestation appears at the top with:
    - Status: **"Planifiée"** (badge: gray)
    - Service name
    - Company name
    - Created date
    - "View Details" button

---

## 🟢 PHASE 2: Company Views and Assigns Prestataire

### **Step 2.1: Company Dashboard Updates**
- **URL**: `/Company/Dashboard`
- **What Changes**:
  - **Active Prestations** counter increases by 1
  - **Recent Prestations** section shows new request at top
  - Shows: Prestation #123, Service name, Client name, Status: "Planifiée", "Not assigned" (in red)

### **Step 2.2: Company Views All Prestations**
- **URL**: `/Company/Prestations`
- **What Company Sees**:
  - Table of all prestations for their services
  - New prestation visible with:
    - ID: #123
    - Service: "Web Development - E-commerce Website"
    - Client: "John Doe"
    - Prestataire: **"Not assigned"** (highlighted in red)
    - Status: **"Planifiée"** (gray badge)
    - Price: $5,000.00
    - Date: Today's date
    - Action: **"Assign Now"** button (highlighted in yellow/warning)

### **Step 2.3: Company Clicks "Assign Now" or "View"**
- **URL**: `/Company/PrestationDetails/123` (GET request)
- **What Company Sees**:
  - **Left Panel**: Prestation Details
    - Prestation #123
    - Status: "Planifiée" (gray badge)
    - Service: "Web Development - E-commerce Website"
    - Client: "John Doe" (with email)
    - Description: Full description from client
    - Current Price: $5,000.00
    - Estimated Hours: 120 hours
    - Created: Date and time
  
  - **Right Panel**: Actions
    - **Assign Prestataire Section**:
      - Dropdown: List of approved, available prestataires
        - Example: "Sarah Johnson - Web Development ($75/hour)"
        - Example: "Mike Chen - Full Stack Developer ($80/hour)"
      - "Assign Prestataire" button
    - **Pricing Section**:
      - Current price field (editable)
      - "Update Price" button

### **Step 2.4: Company Assigns Prestataire**

**Option A: Company has Approved Prestataires**
- **Action**: Select "Sarah Johnson" from dropdown
- **Click**: "Assign Prestataire" button

**Option B: Company Needs to Register Prestataire First**
- **Action**: Go to `/Company/Prestataires`
- **Click**: "Register New Prestataire"
- **Fill Form**: Name, Phone, Specialty, Hourly Rate, Availability
- **Submit**: Prestataire registered
- **Note**: Must contact Admin for approval
- **After Approval**: Return to assignment step

### **Step 2.5: System Processes Assignment**
- **URL**: `/Company/AssignPrestation` (POST request)
- **Form Data**:
  ```
  prestationId: 123
  prestataireId: 8
  ```

#### **Backend Actions**:
```csharp
1. Validates company owns this prestation's service
2. Validates prestataire exists and is approved
3. Calls PrestationService.AssignPrestationToPrestataireAsync()
```

#### **Service Layer Actions**:
```csharp
1. Loads Prestation (ID: 123)
2. Updates Prestation:
   {
     IdPrestataire: 8,  // Sarah Johnson's ID
     Statut: "Assignée",  // Changed from "Planifiée"
     DateAssignation: DateTime.Now
   }
3. Saves to database
```

#### **Database Changes**:
```sql
UPDATE Prestations 
SET IdPrestataire = 8, 
    Statut = 'Assignée', 
    DateAssignation = '2024-01-15 15:45:00'
WHERE Id = 123
```

### **Step 2.6: Company Sees Success**
- **Success Message**: "Prestation assigned successfully."
- **Redirect To**: `/Company/PrestationDetails/123`
- **What Changes**:
  - Status badge: **"Assignée"** (blue/info badge)
  - Prestataire section shows: "Sarah Johnson - Web Development"
  - Assign section disappears (already assigned)
  - "Assigned Date" appears with timestamp

---

## 🟡 PHASE 3: Prestataire Accepts and Works

### **Step 3.1: Prestataire Dashboard Updates**
- **URL**: `/Prestataire/Dashboard`
- **What Changes**:
  - **Available Prestations** counter increases
  - Notification appears (if implemented)
  - New assignment visible

### **Step 3.2: Prestataire Views Available Work**
- **URL**: `/Prestataire/AvailablePrestations`
- **What Prestataire Sees**:
  - Table of prestations assigned to them
  - New prestation #123 with:
    - Service: "Web Development - E-commerce Website"
    - Client: "John Doe"
    - Company: "Tech Solutions Inc."
    - Status: **"Assignée"** (blue badge)
    - Price: $5,000.00
    - Estimated Hours: 120 hours
    - Description preview
    - Actions: "View Details" | "Accept" | "Refuse"

### **Step 3.3: Prestataire Views Details**
- **URL**: `/Prestataire/PrestationDetails/123`
- **What Prestataire Sees**:
  - Full prestation details
  - Client information
  - Complete description
  - Service requirements
  - Price and timeline
  - Action buttons: "Accept" or "Refuse"

### **Step 3.4: Prestataire Accepts**
- **Action**: Click "Accept" button
- **URL**: `/Prestataire/AcceptPrestation/123` (POST)
- **System Action**:
  ```csharp
  Prestation.Statut remains "Assignée" 
  (Status stays "Assignée" - already assigned by company)
  DateAssignation confirmed
  ```
- **What Happens**:
  - Prestataire commits to the work
  - Status remains "Assignée" (can now transition to "En cours")
  - Success message: "Prestation accepted"

### **Step 3.5: Prestataire Starts Work**
- **URL**: `/Prestataire/MyPrestations`
- **Action**: Click on prestation #123 → "Start Work"
- **System Action**:
  ```csharp
  Updates Prestation:
    Statut: "En cours"  // Changed from "Assignée"
    DateDebut: DateTime.Now
  ```
- **Database Change**:
  ```sql
  UPDATE Prestations 
  SET Statut = 'En cours', 
      DateDebut = '2024-01-16 09:00:00'
  WHERE Id = 123
  ```

### **Step 3.6: Prestataire Updates Progress**
- **URL**: `/Prestataire/PrestationDetails/123`
- **Action**: Add progress updates
- **Example Updates**:
  ```
  "2024-01-16 10:00: Design mockups completed"
  "2024-01-17 14:30: Database schema designed"
  "2024-01-18 11:00: Frontend components implemented"
  "2024-01-19 16:00: Payment integration in progress"
  ```
- **System Action**:
  ```csharp
  Appends to Prestation.ProgressUpdates field:
  "2024-01-19 16:00: Payment integration in progress"
  ```
- **What Client Sees**: Progress updates visible in real-time in their PrestationDetails view

### **Step 3.7: Prestataire Completes Work**
- **Action**: Click "Mark as Complete" button
- **System Action**:
  ```csharp
  Updates Prestation:
    Statut: "Terminée"  // Changed from "En cours"
    DateFin: DateTime.Now
    RapportFinal: [Optional final report]
  ```
- **Database Change**:
  ```sql
  UPDATE Prestations 
  SET Statut = 'Terminée', 
      DateFin = '2024-01-25 17:30:00',
      DureeReelleHeures = 110  // Actual hours worked
  WHERE Id = 123
  ```
- **Status Flow**: "Assignée" → "En cours" → "Terminée"

---

## 🟣 PHASE 4: Client Reviews and Validates

### **Step 4.1: Client Sees Completion**
- **URL**: `/Client/MyPrestations`
- **What Client Sees**:
  - Prestation #123 status changed to **"Terminée"** (green badge)
  - "Rate & Review" button appears
  - Completion date displayed

### **Step 4.2: Client Reviews Work**
- **URL**: `/Client/PrestationDetails/123`
- **What Client Sees**:
  - All progress updates from prestataire
  - Final report (if provided)
  - Deliverables information
  - Timeline: Start date, Completion date
  - Status: **"Terminée"** (ready for validation)
  - **Action**: "Rate & Review" button

### **Step 4.3: Client Rates Prestation**
- **URL**: `/Client/RatePrestation/123`
- **What Client Sees**:
  - Rating form:
    - Star rating (1-5 stars)
    - Feedback text area
    - Submit button
- **Client Action**:
  ```
  Rating: ★★★★★ (5 stars)
  Feedback: "Excellent work! The website exceeded my expectations. 
             Sarah was professional, communicative, and delivered on time."
  ```

### **Step 4.4: Client Submits Rating**
- **URL**: `/Client/RatePrestation/123` (POST)
- **System Action**:
  ```csharp
  Updates Prestation:
    Statut: "Validée"  // Changed from "Terminée"
    ClientRating: 5
    ClientFeedback: "Excellent work!..."
    DateValidation: DateTime.Now
  ```
- **Database Change**:
  ```sql
  UPDATE Prestations 
  SET Statut = 'Validée',
      ClientRating = 5,
      ClientFeedback = 'Excellent work!...',
      DateValidation = '2024-01-26 10:15:00'
  WHERE Id = 123
  ```

### **Step 4.5: Final Status**
- **Prestation Status**: **"Validée"** (green badge)
- **Complete Workflow**: "Planifiée" → "Assignée" → "En cours" → "Terminée" → "Validée"
- **All Parties Notified**:
  - ✅ Client: Can see validated prestation in history
  - ✅ Prestataire: Receives rating and feedback
  - ✅ Company: Prestation marked as completed and validated
  - ✅ Admin: Prestation appears in statistics as completed

---

## 📊 STATUS FLOW SUMMARY

```
1. Planifiée (Planned)
   └─ Created by Client
   
2. Assignée (Assigned)
   └─ Company assigns Prestataire
   
3. En cours (In Progress)
   └─ Prestataire starts work
   
4. Terminée (Completed)
   └─ Prestataire marks as complete
   
5. Validée (Validated)
   └─ Client rates and reviews
```

---

## 🗄️ DATABASE STATE AT EACH PHASE

### **After Client Creates Request (Phase 1)**
```sql
Prestations Table:
Id: 123
IdService: 5
IdClient: 12
IdPrestataire: NULL
Statut: 'Planifiée'
PrixFinal: 5000.00
DateCreation: '2024-01-15 14:30:00'
DateAssignation: NULL
DateDebut: NULL
DateFin: NULL
DateValidation: NULL
```

### **After Company Assigns (Phase 2)**
```sql
Prestations Table:
Id: 123
IdPrestataire: 8  ← Changed
Statut: 'Assignée'  ← Changed
DateAssignation: '2024-01-15 15:45:00'  ← Added
```

### **After Prestataire Starts (Phase 3)**
```sql
Prestations Table:
Id: 123
Statut: 'En cours'  ← Changed
DateDebut: '2024-01-16 09:00:00'  ← Added
ProgressUpdates: '2024-01-16 10:00: Design mockups completed...'
```

### **After Prestataire Completes (Phase 3.7)**
```sql
Prestations Table:
Id: 123
Statut: 'Terminée'  ← Changed
DateFin: '2024-01-25 17:30:00'  ← Added
DureeReelleHeures: 110  ← Updated
```

### **After Client Validates (Phase 4)**
```sql
Prestations Table:
Id: 123
Statut: 'Validée'  ← Changed
ClientRating: 5  ← Added
ClientFeedback: 'Excellent work!...'  ← Added
DateValidation: '2024-01-26 10:15:00'  ← Added
```

---

## 🔗 KEY URLS FOR EACH ROLE

### **Client URLs**
- Dashboard: `/Client/Dashboard`
- Create Request: `/Client/CreateRequest`
- My Prestations: `/Client/MyPrestations`
- Prestation Details: `/Client/PrestationDetails/{id}`
- Rate Prestation: `/Client/RatePrestation/{id}`

### **Company URLs**
- Dashboard: `/Company/Dashboard`
- All Prestations: `/Company/Prestations`
- Prestation Details: `/Company/PrestationDetails/{id}`
- Assign Prestataire: `/Company/AssignPrestation` (POST)
- Manage Prestataires: `/Company/Prestataires`

### **Prestataire URLs**
- Dashboard: `/Prestataire/Dashboard`
- Available Prestations: `/Prestataire/AvailablePrestations`
- My Prestations: `/Prestataire/MyPrestations`
- Prestation Details: `/Prestataire/PrestationDetails/{id}`
- Accept: `/Prestataire/AcceptPrestation/{id}` (POST)
- Start Work: `/Prestataire/StartPrestation/{id}` (POST)

### **Admin URLs**
- Dashboard: `/Admin/Dashboard`
- All Prestations: `/Admin/AllPrestations`
- Statistics: `/Admin/Statistics`

---

## ⚠️ ERROR SCENARIOS & HANDLING

### **Error 1: Client tries to create request with inactive service**
- **Result**: Error message, service not shown in dropdown

### **Error 2: Company tries to assign unapproved prestataire**
- **Result**: Only approved prestataires shown in dropdown

### **Error 3: Prestataire tries to refuse already started prestation**
- **Result**: Can only refuse in "Assignée" status

### **Error 4: Client tries to rate incomplete prestation**
- **Result**: Rating only allowed when status is "Terminée"

---

## ✅ VALIDATION RULES

1. **Prestation Creation**: Service must be active, Client must be authenticated
2. **Assignment**: Prestataire must be approved and available
3. **Status Transitions**: Must follow workflow (cannot skip steps)
4. **Rating**: Can only rate "Terminée" prestations
5. **Pricing**: Company can adjust price at any time before completion

---

This completes the full lifecycle from client request to validation! 🎉

