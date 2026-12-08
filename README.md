# 📒 personal-fin-tracker

Controle financeiro pessoal: contas, cartões de crédito, despesas fixas, orçamentos e empréstimos, tudo em um só lugar.

> 🚧 Em desenvolvimento.

## Sobre

Projeto de portfólio que mostra uma **arquitetura 3-tier** com .NET, EF Core, PostgreSQL e React. É de uso pessoal, para um único usuário e sem login.

## Arquitetura

### 3 tiers (camadas físicas)

```
Apresentação         Aplicação                Dados
React SPA      →     ASP.NET Core Web API  →  PostgreSQL
(navegador)          (servidor)               (servidor de banco)
```

| Tier | Responsabilidade |
|---|---|
| **Apresentação** | Telas e interação com o usuário (React + TypeScript) |
| **Aplicação** | Expõe a API HTTP e executa as regras de negócio (.NET) |
| **Dados** | Armazena as informações (PostgreSQL) |

### Layers do tier de aplicação (camadas lógicas)

Dentro da API, o código é dividido em três projetos, e cada um depende apenas do que está logo abaixo:

| Layer | Responsabilidade |
|---|---|
| **Api** | Porta de entrada HTTP: endpoints, DTOs e validação de entrada |
| **Business** | Regras de negócio e cálculos |
| **DataAccess** | Acesso ao banco: EF Core, entidades, migrations e repositórios |

## Principais funções

- **Contas e lançamentos**: receitas, despesas e transferências por categoria, com saldo e extrato.
- **Cartões de crédito**: faturas por dia de fechamento, compras parceladas e controle de limite.
- **Receitas e despesas fixas**: lançadas automaticamente a cada mês.
- **Orçamentos**: limite mensal por categoria, com alertas.
- **Empréstimos e projeção**: acompanhamento das parcelas e projeção do saldo nos próximos meses, inclusive para simular o impacto de um empréstimo antes de contratar.
- **Painel**: resumo do mês com gráficos.

## Stack

.NET 10 · EF Core · PostgreSQL · React + TypeScript · xUnit · GitHub Actions
