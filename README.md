<div align="center">

# 🎬 CineVerse

### Plataforma de Filmes e Séries — Full Stack

[![React](https://img.shields.io/badge/React_18-61DAFB?style=flat-square&logo=react&logoColor=black)](https://reactjs.org/)
[![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=flat-square&logo=typescript&logoColor=white)](https://www.typescriptlang.org/)
[![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-06B6D4?style=flat-square&logo=tailwindcss&logoColor=white)](https://tailwindcss.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)

</div>

---

## 📌 Sobre o Projeto

O **CineVerse** é uma plataforma Full Stack para descoberta e catálogo de filmes e séries. O projeto foi construído com separação clara entre front-end e back-end, comunicando via API REST.

O front-end utiliza **React 18 + TypeScript + Vite** para uma experiência de usuário moderna e performática, enquanto o back-end é uma **ASP.NET Core Web API** responsável por toda a lógica de negócio e persistência de dados.

> *"Arquitetura desacoplada — front e back independentes, prontos para escalar."*

---

## 🏗️ Arquitetura

```
Cineverse/
├── MovieHubApi/               # Back-end: ASP.NET Core Web API
│   ├── Controllers/           # Endpoints REST
│   ├── Services/              # Lógica de negócio
│   ├── Models/                # Entidades
│   └── Data/                  # Contexto do banco
│
└── MovieHubFrontend/          # Front-end: React + Vite
    ├── src/
    │   ├── components/        # Componentes reutilizáveis
    │   ├── pages/             # Páginas da aplicação
    │   ├── hooks/             # Custom hooks
    │   ├── services/          # Chamadas à API
    │   └── types/             # Tipagens TypeScript
    └── vite.config.ts
```

---

## ⚙️ Stack Tecnológica

### Front-end (branch: frontend)
| Tecnologia | Uso |
|---|---|
| React 18 | Biblioteca de UI |
| TypeScript | Tipagem estática |
| Vite | Build tool e dev server |
| Tailwind CSS | Estilização utilitária |
| Lucide React | Biblioteca de ícones |

### Back-end (branch: master)
| Tecnologia | Uso |
|---|---|
| C# | Linguagem principal |
| ASP.NET Core Web API | Framework REST |
| Entity Framework Core | ORM |
| SQL Server | Banco de dados |

---

## 🚀 Como Rodar o Projeto

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)
- [SQL Server](https://www.microsoft.com/sql-server)

### Back-end

```bash
# Clone e entre na pasta da API
git clone https://github.com/Endossin/Cineverse.git
cd Cineverse/MovieHubApi

# Configure a connection string no appsettings.json
dotnet ef database update

# Inicie a API
dotnet run
```

### Front-end

```bash
# Mude para a branch do front
git checkout frontend
cd MovieHubFrontend

# Instale dependências e rode
npm install
npm run dev
```

Acesse em `http://localhost:5173`

---

## ✨ Funcionalidades

- [x] Listagem de filmes e séries
- [x] Busca por título
- [x] Detalhes completos de cada título
- [x] API REST documentada
- [x] Interface responsiva com Tailwind CSS
- [ ] Sistema de avaliações e reviews *(em desenvolvimento)*
- [ ] Autenticação de usuários *(em desenvolvimento)*
- [ ] Lista de favoritos *(em desenvolvimento)*

---

## 🤝 Contribuições

Contribuições são bem-vindas! Abra uma issue ou pull request.

---

<div align="center">

Desenvolvido por [João Victor Batista](https://github.com/Endossin) • [LinkedIn](https://www.linkedin.com/in/joão-victor-costa-batista-8b59b1210/)

</div>
