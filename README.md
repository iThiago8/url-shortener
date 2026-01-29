# URL Shortener API

API RESTful para encurtamento de URLs desenvolvida em **.NET 8**, com foco em **arquitetura de software**, aplicando **Clean Architecture, DDD e CQRS**.

O projeto vai além da funcionalidade básica de encurtamento, servindo como estudo prático de separação de responsabilidades, isolamento de domínio e boas práticas de backend.

---

## Stack Tecnológica

### Backend
![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=flat&logo=dotnet&logoColor=white)
![ASP.NET](https://img.shields.io/badge/ASP.NET_Core_Web_API-512BD4?style=flat&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-512BD4?style=flat)

### Banco de Dados
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=flat&logo=postgresql&logoColor=white)

---

## Arquitetura

A solução foi estruturada seguindo os princípios da **Clean Architecture**, garantindo que as regras de negócio não dependam de frameworks ou infraestrutura.

### Abordagens Utilizadas

**CQRS (Command Query Responsibility Segregation)**  
Separação clara entre leitura e escrita. Cada operação possui seu próprio *Handler*, promovendo alta coesão e aderência ao **SRP**.

**Domain-Driven Design (DDD)**  
O domínio concentra a lógica de negócio. Entidades como `ShortUrl` e `UrlClick` possuem comportamento próprio, evitando o modelo anêmico.

**Repository Pattern**  
Abstração da persistência de dados. Métodos de leitura retornam `IEnumerable`, permitindo flexibilidade e controle sobre a materialização.

**Mapeamento via Extension Methods**  
Conversão entre Entidades e DTOs realizada através de *Extension Methods*, evitando bibliotecas externas, melhorando performance e depuração.

**Injeção de Dependência**  
Uso extensivo de DI para desacoplamento. Serviços de infraestrutura são definidos por interfaces na camada de Application e implementados na Infrastructure.

---

## Funcionalidades

- Encurtamento de URLs com geração de código único
- Redirecionamento para a URL original
- Registro de cliques e métricas de acesso
- Exclusão de URLs para gerenciamento
- Separação clara entre endpoints de leitura e escrita
