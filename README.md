# Snipe-IT Playwright Automation

## Overview
This project automates the process of creating and verifying assets in Snipe-IT using Playwright with .NET and NUnit. It is designed to:

- Create a new MacBook Pro 13 asset.
- Capture and verify the generated Asset Tag.
- Validate the Model and Status on the Edit page.
- Validate the History tab.

## Tech Stack
- **.NET 10**
- **Playwright**
- **NUnit**

## Prerequisites
Before running the tests, make sure you have the following installed:

1. **.NET SDK**  
   Download and install from [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download)

2. **Playwright CLI and Browsers**  
   Install Playwright as a global tool and download required browsers:
   ```bash
   dotnet tool install --global Microsoft.Playwright.CLI
   playwright install

