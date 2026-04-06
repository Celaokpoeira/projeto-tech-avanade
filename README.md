# 🚀 Gerenciador de Tarefas - CelosAPK

Projeto Full Stack desenvolvido para o desafio técnico, utilizando **Angular** no Front-end e **.NET Core (C#)** no Back-end com **SQL Server**.

## 🛠️ Tecnologias Utilizadas

### **Back-end**
* **Linguagem:** C# (.NET 8)
* **Banco de Dados:** SQL Server (LocalDB/SQLEXPRESS)
* **ORM:** Entity Framework Core
* **Documentação:** Swagger UI

### **Front-end**
* **Framework:** Angular 18+
* **Estilização:** CSS3 puro e HTML5
* **Comunicação:** HttpClient (Consumo de API REST)

## 📋 Funcionalidades
- [x] Listagem de tarefas em tempo real.
- [x] Cadastro de novas tarefas.
- [x] Edição de tarefas existentes.
- [x] Exclusão de tarefas com confirmação.

## 🚀 Como rodar o projeto

### 1. Pré-requisitos
* SDK do .NET 8 instalado.
* Node.js e Angular CLI instalados.
* SQL Server Express rodando.

### 2. Rodando o Back-end
1. Acesse a pasta `TarefasApi`.
2. Verifique a `ConnectionString` no arquivo `appsettings.json`.
3. Execute o comando:
   ```bash
   dotnet run