# Alt Text Auditor — Shopify App

Alt Text Auditor is a specialized Shopify application designed to help merchants audit and optimize image accessibility across their online storefronts. The application is built using a modern decoupled architecture, combining a highly responsive frontend embedded directly within the Shopify Admin and a high-performance backend API capable of handling heavy data processing.

---

## 🏗️ Architecture Overview

The application is split into two primary decoupled layers:

### 1. Web App (Frontend)
* **Framework:** Shopify React Router Template (Node.js & TypeScript)
* **UI Components:** Shopify Polaris & Shopify App Bridge
* **Responsibility:** Serves the primary user interface seamlessly embedded inside the Shopify Admin panel. It handles direct merchant interactions, renders data visualizations, and communicates with our backend API layer.

### 2. Backend API
* **Framework:** ASP.NET Core (.NET 10 & C#)
* **Integration:** Shopify GraphQL Admin API (via native `HttpClient`)
* **Responsibility:** Orchestrates secure Shopify data synchronization, manages robust authentication routines, and executes resource-intensive background processing jobs for product and collection image audits.

---

## 📱 App Features & Scope

This initial version focuses on delivering a streamlined, highly functional experience localized to a single core interface:

* **Alt Text Audit Page:** A centralized dashboard where merchants can view all store products, track the compliance status of their product media, identify missing alternative text, and trigger targeted updates.

---

## 🛠️ Technology Stack

| Layer | Technology / Tooling | Purpose |
| :--- | :--- | :--- |
| **Frontend** | Node.js (v20+) | Runtime environment for the app server |
| | React Router (v7) | Routing framework and server/client data synchronization |
| | TypeScript | Type safety and enhanced developer tooling |
| | Shopify Polaris | Design system ensuring native Shopify UI/UX continuity |
| | App Bridge | Deep integration with the host Shopify Admin context |
| **Backend** | .NET 10 | High-performance, scalable runtime for API logic |
| | ASP.NET Core | Web API framework for handling client and webhook payloads |
| | C# 14 | Strongly-typed backend programming language |
| | GraphQL Admin API | Fine-grained data access to Shopify's underlying product structures |
