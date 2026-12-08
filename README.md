# 📒 personal-fin-tracker

Controle financeiro pessoal: contas, cartões de crédito, despesas fixas, orçamentos e empréstimos, tudo em um só lugar.

> 🚧 Em desenvolvimento.

## Sobre

Projeto de portfólio que mostra uma **arquitetura 3-tier** com .NET, EF Core, PostgreSQL e React. É de uso pessoal, para um único usuário e sem login.

## Arquitetura

O sistema roda em **3 tiers** (lugares físicos) e o código é organizado em **4 layers** (camadas lógicas). Cada layer depende apenas da que está logo abaixo.

```
┌─ Tier de apresentação (navegador) ──────────┐
│  Presentation   React + TypeScript          │
└───────────────────────┬─────────────────────┘
                        │ HTTP / JSON
┌─ Tier de aplicação (servidor) ──────────────┐
│  Api            ASP.NET Core Web API        │
│  Business       regras de negócio           │
│  DataAccess     EF Core                     │
└───────────────────────┬─────────────────────┘
                        │
┌─ Tier de dados ─────────────────────────────┐
│  PostgreSQL                                 │
└─────────────────────────────────────────────┘
```

| Layer | Tier | Responsabilidade |
|---|---|---|
| **Presentation** | Apresentação | Telas e interação com o usuário |
| **Api** | Aplicação | Porta de entrada HTTP: endpoints, DTOs e validação de entrada |
| **Business** | Aplicação | Regras de negócio e cálculos |
| **DataAccess** | Aplicação | Acesso ao banco: entidades, migrations e repositórios |

## Principais funções

- **Contas e lançamentos**: receitas, despesas e transferências por categoria, com saldo e extrato.
- **Cartões de crédito**: faturas por dia de fechamento, compras parceladas e controle de limite.
- **Receitas e despesas fixas**: lançadas automaticamente a cada mês.
- **Orçamentos**: limite mensal por categoria, com alertas.
- **Empréstimos e projeção**: acompanhamento das parcelas e projeção do saldo nos próximos meses, inclusive para simular o impacto de um empréstimo antes de contratar.
- **Painel**: resumo do mês com gráficos.

## Stack

.NET 10 · EF Core · PostgreSQL · React + TypeScript · xUnit · GitHub Actions
