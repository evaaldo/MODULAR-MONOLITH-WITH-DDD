# 🏛️ Administration

Este projeto é um **Monolito Modular** seguindo a filosofia do DDD desenvolvido para fins de estudo, com foco em operações básicas de **CRUD** (Create, Read, Update, Delete) utilizando um banco de dados SQLite.

---

### 🔍 Visão Geral

O sistema é estruturado em módulos, facilitando a organização e a separação de responsabilidades. Atualmente, o core do sistema foca no gerenciamento de identidades:

* **Módulo de Usuários:** Único módulo implementado, permitindo o gerenciamento completo de usuários através de uma API robusta.

### ✨ Funcionalidades

* ✅ **Cadastro** de usuários.
* 🔍 **Consulta** de usuários (individual e listagem completa).
* 🔄 **Atualização** de dados cadastrais.
* 🗑️ **Remoção** de registros de usuários.

---

### 🏗️ Estrutura do Projeto

A arquitetura segue princípios de separação de interesses dentro de cada módulo:

* **🚀 src/Administration.API/**: Ponto de entrada (Host) da API e configurações globais.
* **📦 src/Administration.Modules/Users/**: Módulo isolado de usuários, dividido em:
    * **⚡ Application**: Casos de uso e handlers de comandos/queries (CQRS).
    * **🛡️ Domain**: Entidades de negócio e regras fundamentais.
    * **⚙️ Infrastructure**: Implementação de repositórios e persistência de dados.

---

### 🛠️ Tecnologias Utilizadas

* **Framework:** `.NET 10`
* **Web Framework:** `ASP.NET Core`
* **ORM/Data Access:** `Dapper`
* **Database:** `SQLite`

---

### 🚀 Como Executar

Siga os passos abaixo para rodar o projeto localmente:

1.  **Clone o repositório:**
    ```bash
    git clone git@github.com:evaaldo/MODULAR-MONOLITH-WITH-DDD.git
    ```
2.  **Restaure as dependências:**
    ```bash
    dotnet restore
    ```
3.  **Execute a aplicação:**
    ```bash
    dotnet run --project src/Administration.API/Administration.API.csproj
    ```
4.  **Explore a documentação:**
    Acesse: [http://localhost:5034/scalar](http://localhost:5034/scalar)

---

### 📝 Observações

> [!IMPORTANT]
> Este projeto tem fins **didáticos** e serve como base para estudos de arquitetura modular em aplicações monolíticas modernas no ecossistema .NET.

---
💡 *Sinta-se à vontade para contribuir, abrir issues ou adaptar para seus próprios estudos!*