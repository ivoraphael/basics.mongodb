# 📘 Basics - MongoDB + .NET  

Exemplo de projeto **.NET 8 Console App** que realiza operações de **CRUD** em um banco **MongoDB**, utilizando o driver oficial.  

---

## 🚀 Tecnologias  

- [.NET 8](https://dotnet.microsoft.com/)  
- [MongoDB](https://www.mongodb.com/) → Banco NoSQL orientado a documentos  
- [MongoDB.Driver](https://github.com/mongodb/mongo-csharp-driver) → Driver oficial para .NET  

---

## 🗄️ Estrutura do Projeto  

- `Models/Person.cs` → Modelo de dados  
- `Services/MongoService.cs` → Camada de acesso ao MongoDB (CRUD)  
- `Program.cs` → Execução do fluxo CRUD (Create, Read, Update, Delete)  

---

## 🔗 Conexão  

A aplicação utiliza a seguinte connection string padrão para autenticação:  

```csharp
var client = new MongoClient("mongodb://root:rootpassword@localhost:27017");
