# 1. System Overview

## 1.1 Problem Description
Mr. Naas Marais is a retired outboard mechanic from St. Francis Bay who owns a business called **The Seagull Clinic & Sanctuary**, where he repairs and services vintage British Seagull Engines.  

Currently, Mr. Marais uses a **paper-based system** to track customers and service requests. This system is inefficient and risky because:
- No automated backups (loss of papers = loss of crucial business data).
- Sharing documents is slow (requires physical transport).
- Paper is vulnerable to fire, flood, humidity, and pests.
- No way to track who accessed or changed documents.

### Proposed Solution
To overcome these limitations, an **Outboard Workshop Management System (MarineCore)** will be developed. Its objectives:
- Digitize and automate key business processes.
- Efficiently track customers, engines, parts, and service requests.
- Provide a customer self-service portal for real-time visibility into service progress and invoices.

### Key Features
- Customer and engine registration
- Service request management
- Parts and materials tracking
- Automated invoicing and notifications
- Customer self-service portal
- Online booking requests
- Centralized searchable data

**Outcome:** Improved efficiency, better visibility of outstanding work and payments, and enhanced customer experience for the British Seagull community.

---

## 1.2 Business Rules / Assumptions

- Mr. Marais manages all customer information.
- An engine can be registered by Mr. Marais or a customer.
- Only Mr. Marais can create a new service request.
- One customer can have zero or many engines; one engine belongs to only one customer.
- One engine can have one or many services; one service belongs to only one engine.
- One service can have one or many parts/materials; parts can be reused across services.
- One service has only one invoice.
- One booking request can be made by one or many customers; one customer can only have one booking request.
- Viewing details pre-populates information.
- Every part viewed is associated with a picture.
- Customers can self-register and register their engines.
- Usernames = customer email addresses.
- Owner registration triggers a **registration confirmation**.
- Registered customers can submit booking requests.
- VAT percentage is fixed.
- Customers can receive multiple notifications; each notification belongs to one customer.
- Payment reminders sent if invoice unpaid/partially paid after 30 days.
- Services can have multiple service notes.
- Parts management includes adding, updating, deleting, and changing quantities.

---

## 1.3 System Constraints

- Payments are simulated.
- System operates only on desktop computers.
- Current administrator = Mr. Marais.
- System supports only two user roles: **Administrator** and **Customer**.
- Customers cannot make changes to the portal.
- Access limited to administrators and registered customers.
- Only Mr. Marais can enable/disable portal access.
- Only the admin can review booking requests (accept/decline with reason).
- Customer self-service portal accessible only to registered/approved customers.
- Customers cannot change or update their profile on the portal.


