# API de Blog com C#, ASP.NET Core e Entity Framework

![Status](https://img.shields.io/badge/status-conclu%C3%ADdo-brightgreen)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=for-the-badge&logo=.net&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity_Framework-4E257C?style=for-the-badge)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)

## 📖 Sobre o Projeto

Esta é uma API RESTful robusta para uma plataforma de blog, desenvolvida com C# e ASP.NET Core. O projeto demonstra a construção de um backend profissional, com persistência de dados em um banco de dados relacional (SQLite) gerenciado pelo **Entity Framework Core**.

A API utiliza a abordagem "Code-First", onde as classes C# (Modelos) são usadas para gerar e atualizar o schema do banco de dados através de "Migrations".

---

## ✨ Funcionalidades

- Endpoints CRUD (Criar, Ler) para `Posts`.
- Modelagem de relacionamento um-para-muitos entre `Posts` e `Comentários`.
- Persistência de dados em um banco de dados SQLite (`blog.db`).
- Documentação interativa e automática da API com Swagger (OpenAPI).

---

## 🛠️ Tecnologias e Conceitos Praticados

- **C#** e **ASP.NET Core Web API**.
- **Entity Framework Core**: ORM para interação com o banco de dados.
- **Abordagem Code-First**: Definição do banco de dados através de classes C#.
- **Database Migrations**: Gerenciamento versionado do schema do banco de dados com a ferramenta `dotnet-ef`.
- **SQLite**: Banco de dados leve e baseado em arquivo.
- **LINQ (Language-Integrated Query)**: Para escrever consultas ao banco de dados de forma segura.
- **Injeção de Dependência**: Para fornecer o `DbContext` aos controllers.
- **Programação Assíncrona (`async`/`await`)**: Para operações de banco de dados não-bloqueantes.

---

## 🚀 Como Rodar o Projeto

### **Pré-requisitos**

- **.NET SDK** (versão 6.0 ou superior).
- **Ferramenta `dotnet-ef`**: Se não tiver, instale globalmente com `dotnet tool install --global dotnet-ef`.

### **Instalação e Execução**

1.  **Clone o repositório**:
    ```bash
    git clone [https://github.com/seu-usuario/seu-repositorio.git](https://github.com/seu-usuario/seu-repositorio.git)
    ```

2.  **Navegue até a pasta do projeto**:
    ```bash
    cd BlogApi
    ```

3.  **Restaure as dependências do projeto**:
    ```bash
    dotnet restore
    ```

4.  **Aplique as migrations para criar o banco de dados**:
    ```bash
    dotnet ef database update
    ```

5.  **Execute a API**:
    ```bash
    dotnet run
    ```

### Exemplo de Teste

Com o servidor rodando, acesse a documentação interativa no seu navegador para testar todos os endpoints. A URL será informada no terminal ao iniciar a aplicação (ex: `http://localhost:5293/swagger`).

---

## ✒️ Autor

**Guilherme**
