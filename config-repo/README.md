# Spring Cloud Config Server - Repositório de Configurações

Este diretório contém as configurações centralizadas da aplicação MyManyDbs.

## 📂 Estrutura:

- `mymanydb-api.yml` - Configuração base (Local)
- `mymanydb-api-development.yml` - Configuração de desenvolvimento
- `mymanydb-api-production.yml` - Configuração de produção

## 🔄 Como funciona:

1. Config Server lê estes arquivos
2. Aplicação .NET (via Steeltoe) consulta o Config Server
3. Config Server retorna as configs baseado no profile ativo

## 🌐 URLs do Config Server:

- **Base**: http://localhost:8888/mymanydb-api/default
- **Development**: http://localhost:8888/mymanydb-api/development
- **Production**: http://localhost:8888/mymanydb-api/production

## 🔐 Variáveis de Ambiente:

Use `${VAR_NAME}` para referenciar variáveis de ambiente (ex: senha de produção).

## 📝 Formato:

Arquivos em YAML (também suporta .properties e .json).

Padrão de nomenclatura: `{application-name}-{profile}.yml`
