# FinanceTracker

A finacial tracker app with budget limitation in each category, record of transaction.

## 1. Background & Purpose (Why I Built It)
*   **The Problem:** Financially stable is one of problems for international students. There are several finacial record app in the market. However, I could not find the app which can set a budget for each category. 
*   **The Approach:** Creating category first, such as "Grocery", "Clothes", or "Rent". Then, setting a budget for each category. Thereafter, user can record their income and expense in each category. After all, the app will return the weekly report.
*   **Target User:** People who want to spend money effectively.

## 2. Core Features (What It Does)
*   [ ] **Budget for categories:** Creating category and set weekly budget for each category.
*   [ ] **Recording:** Recording income and expense.
*   [ ] **Weekly report:** Outputing report which compares budget and actual report.

## 3. Tech Stack & Rationale (Why These Technologies?)


*   **Language:** C#
*   **Framework:** ASP.NET Core Web API (.NET 10 LTS). ASP.NET Core is the standard framework for building web APIs in C#, and .NET 10 is an LTS release (supported until November 2028).
*   **Database:** PostgreSQL. It is closer to production than SQLite, and the same database runs locally and in CI(Planned).
*   **Key Libraries:** EF core, Npgsql, xUnit

## 4. Architecture & Directory Structure


```text
📁 FinanceTracker             
├── 📁 FinanceTracker.Api                 
│   ├── 📁 Controllers/           
│   ├── 📁 Properties/              
│   └── Program.cs            
├── 📁 FinanceTracker.Tests/               
├── .gitignore
├── FinanceTracker.slnx
└── README.md
```

## 5. Technical Challenges & Key Learnings (Interview Talking Points)
Keep a running log of blockers you encountered and how you systematically resolved them (update this dynamically as you build).

*   **The Issue:** [e.g., "The UI would freeze and lag whenever a web scraping task was triggered."]
*   **The Root Cause:** [e.g., "The network request was running on the main UI thread, blocking user interactions."]
*   **The Solution:** [e.g., "Implemented Python's `threading` module to offload network operations to a background thread, keeping the UI completely responsive."]

## 6. Setup & Installation (Mac Guide)
Ensures recruiters or developers looking at your GitHub repository can spin up and test your application locally in under 3 minutes.

```bash
# Clone the repository
git clone [YOUR_REPOSITORY_URL]
cd [PROJECT_DIRECTORY_NAME]

# Create and activate the virtual environment
python3 -m venv .venv
source .venv/bin/activate

# Install dependencies
pip install -r requirements.txt

# Run the application
python3 src/main.py
```