# MotoShop Manager

A simple Windows desktop app for a family motorbike repair shop. For my beloved Dad.

## Features

- [x] Create repair invoices with automatic totals, in numbers and Vietnamese words
- [x] Pick common parts and labor from a catalog
- [x] Print preview and A5 PDF invoices
- [x] Search and reprint past invoices
- [x] Revenue dashboard with daily and monthly charts

## Roadmap

- [ ] Settings: edit shop name, address, phone number and thank-you message
- [ ] Settings: add, edit and remove parts and labor in the catalog

## Screenshots

![New invoice](docs/screenshots/new-invoice.png)
![Dashboard](docs/screenshots/dashboard.png)
![Invoice pdf](docs/screenshots/invoice_pdf.png)

## Tech Stack

- C#, .NET 10, WinForms
- SQL Server 2022 Express, Entity Framework Core 10
- QuestPDF, LiveCharts2

## Installation

1. Install SQL Server Express with the instance name `SQLEXPRESS`.
2. Download the zip file from Releases and extract it.
3. Optional: create `shop.txt` next to the app (line 1: shop name, line 2: address and phone).
4. Set your printer as the default printer, paper size A5.
5. Run `MotoShop.GUI.exe`.

## Architecture

- **GUI:** forms and user input
- **BLL:** business rules and calculations
- **DAL:** database access
- **DTO:** shared data classes

## License

[MIT](LICENSE)
