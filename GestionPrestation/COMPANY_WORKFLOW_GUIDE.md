# 🏢 Company Workflow Guide - What to Do Next

## ✅ Current Status
You have:
- ✅ Created a Service
- ✅ Client created a Prestation Request

## 📋 NEXT STEPS:

### **Step 1: View the Prestation Request**
1. Go to **Dashboard** → Click **"View All"** under Active Prestations
   - OR go directly to: `/Company/Prestations`
2. You'll see the client's request with status **"Planifiée"**
3. Click **"View"** on the prestation to see details

### **Step 2: Assign to a Prestataire**
You have **TWO OPTIONS**:

#### **Option A: If you already have Prestataires**
1. Go to `/Company/PrestationDetails/{id}` (click View on the prestation)
2. In the "Assign Prestataire" section, select a prestataire from the dropdown
3. Click **"Assign Prestataire"**
4. Status changes to **"Assignée"** → Prestataire can now see and accept it

#### **Option B: If you need to register Prestataires FIRST**
1. Go to `/Company/Prestataires`
2. Click **"Register New Prestataire"**
3. Fill in the prestataire's information:
   - Name, Phone, Specialty, Hourly Rate
4. **IMPORTANT**: After registration, contact an **Admin** to approve the prestataire
5. Once approved, you can assign prestations to them

### **Step 3: (Optional) Adjust Pricing**
- If the client request requires a different price than the service base price
- Go to Prestation Details → Update Pricing section
- Enter new price → Click "Update Price"

### **Step 4: Monitor Progress**
- After assignment, the Prestataire will:
  - Accept the prestation
  - Start work (status → "En cours")
  - Update progress
  - Complete it (status → "Terminée")
- Client then rates and validates it

---

## 🔍 Quick Navigation:

| Action | Where to Go |
|--------|-------------|
| View All Prestations | `/Company/Prestations` or Dashboard |
| View Prestation Details | Click "View" on any prestation |
| Assign Prestataire | Prestation Details page |
| Register New Prestataire | `/Company/Prestataires` → "Register New" |
| Manage Services | `/Company/Services` |

---

## ⚠️ Important Notes:

1. **Prestataires must be APPROVED by Admin** before they can be assigned
2. **Only available prestataires** can be assigned to new work
3. **You can adjust pricing** per prestation if needed
4. **Monitor prestations** regularly to ensure smooth workflow

---

## 🎯 Summary: What You Should Do RIGHT NOW

1. **Go to `/Company/Prestations`** (or click from Dashboard)
2. **Click "View" on the new prestation request**
3. **If you have approved prestataires**: Assign one
4. **If you don't have prestataires**: Register them first, then get Admin approval

That's it! The prestation will move forward in the workflow automatically.

