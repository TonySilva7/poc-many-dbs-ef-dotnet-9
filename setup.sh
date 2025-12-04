#!/bin/bash

# Script para criar e atualizar as migrações dos 3 bancos de dados
# Execute este script a partir da raiz do projeto

echo "==================================="
echo "Setup do Projeto MyManyDbs"
echo "==================================="
echo ""

echo "1️⃣  Criando migrações do Library (Banco 1)..."
dotnet ef migrations add InitialCreate --project MyManyDbs.Infra --startup-project MyManyDbs.API --context LibraryContext -o Data/Migrations/Library

echo ""
echo "2️⃣  Criando migrações do Bookstore (Banco 2)..."
dotnet ef migrations add InitialCreate --project MyManyDbs.Infra --startup-project MyManyDbs.API --context BookstoreContext -o Data/Migrations/Bookstore

echo ""
echo "3️⃣  Criando migrações do Audit (Banco 3)..."
dotnet ef migrations add InitialCreate --project MyManyDbs.Infra --startup-project MyManyDbs.API --context AuditContext -o Data/Migrations/Audit

echo ""
echo "4️⃣  Atualizando bibliotecas NuGet..."
dotnet restore

echo ""
echo "5️⃣  Compilando a solução..."
dotnet build

echo ""
echo "==================================="
echo "✅ Setup concluído com sucesso!"
echo "==================================="
echo ""
echo "Próximos passos:"
echo "1. Configure as strings de conexão em appsettings.json"
echo "2. Execute 'dotnet ef database update --project MyManyDbs.Infra --startup-project MyManyDbs.API' para cada contexto"
echo "3. Execute 'dotnet run --project MyManyDbs.API' para iniciar a API"
echo "4. Acesse http://localhost:5000/swagger para testar os endpoints"
