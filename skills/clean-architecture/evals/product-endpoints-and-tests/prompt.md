---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

My solution follows the eShopOnWeb layout: ApplicationCore, Infrastructure (AppDbContext, generic EfRepository<T> on Ardalis.Specification) and API with FastEndpoints. The Product aggregate has Id (int), Name, Price (decimal) and Description, and IProductService returns Ardalis Result<Product> from GetByIdAsync(int id) and CreateAsync(string name, decimal price, string description). Write the FastEndpoints GET-by-id and POST create endpoints for products, plus an integration test base class for repository tests and one test that adds a product and reads it back. Put each class in its own .cs file.
