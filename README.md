# 📘 Desafio Técnico – Solução em C# (.NET 9)

Este repositório contém a solução completa para o desafio técnico, desenvolvida em C# com .NET 8, seguindo boas práticas de organização, clareza e legibilidade.

---

## 📂 Estrutura

```
DesafioTecnico/
    │
    ├── Vendas/   → Cálculo de comissão por vendedor
    │   ├── Entities/         
    │   │    ├── Root.cs
    │   │    └── Venda.cs
    │   ├── Extensions/         
    │   │    └── Comissao.cs
    │   ├── vendas.json      
    │   ├── Program.cs   
    │   └── Vendas.csproj         
    │
    ├── Estoque/   → Sistema de movimentação de estoque
    │   ├── Entities/         
    │   │    ├── Enums/
    │   │    ├── Movimentacao.cs
    │   │    ├── Produto.cs
    │   │    └── Root.cs
    │   ├── estoque.json      
    │   ├── Program.cs   
    │   └── Estoque.csproj         
    │
    ├── Juros/   → Cálculo de juros por atraso
    │   ├── Extensions/         
    │   │    └── Calculo.cs
    │   ├── Program.cs   
    │   └── Juros.csproj         
    │        
    ├── .gitignore     
    ├── DesafioTecnico.sln       
    └── README.md       
    
```

Cada módulo é um Console Application independente.

## 🧩 1. Cálculo de Comissão

📁 Local: /Vendas

> Lê um arquivo JSON de vendas e calcula:
>
> - Total vendido por cada vendedor
>
> - Comissão total
>
> - Regras:
>
>  - < R$100 → 0%
>
>  - < R$500 → 1%
>
>  - ≥ R$500 → 5%

Executar:

```bash
  cd Vendas
```
```bash
  dotnet run
```

## 📦 2. Movimentação de Estoque

📁 Local: /Estoque

> Funcionalidades:
>
> - Registrar entrada e saída
>
> - Validar estoque insuficiente
>
> - Gerar ID único (GUID)
>
> - Retornar o estoque final

Executar:

```bash
  cd Estoque
```
```bash
  dotnet run
```

## 💰 3. Cálculo de Juros

📁 Local: /Juros

> Regras:
> 
> - Juros de 2,5% ao dia após o vencimento
>
> - Baseado na data atual

Executar:

```bash
  cd Juros
```
```bash
  dotnet run
```

## 🛠 Tecnologias Utilizadas

- C#

- .NET 9

- System.Text.Json

- LINQ

- GUID (Movimentações)

***

## 👨‍💻 Autor

**André Alves Pereira**

*Desenvolvedor Fullstack (.NET • Angular • React)*

⛓️‍💥 *[Porfolio](https://portfolio-andallves-projects.vercel.app/)*.

💻 *[GitHub](https://github.com/andallves)*.

🌐  *[LinkedIn](https://linkedin.com/in/andre-alves-pereira)*.