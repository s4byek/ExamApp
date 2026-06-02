# ExamApp

Simple ASP.NET Core Web API for Linux administration exam.

## Endpoints

- `GET /health`
- `GET /api/products`
- `GET /api/products/1`
- `GET /api/categories`
- `GET /api/categories/1`

## Local run

```bash
dotnet run --urls=http://localhost:5000
```

## Publish on Linux VM

```bash
dotnet publish -c Release -o /var/www/app
```
