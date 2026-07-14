# BeaMedicine

Plataforma **web** para uma clínica médica feminina, desenvolvida com **ASP.NET Core (.NET 10)** em **Clean Architecture**, com foco em agendamento de consultas, acompanhamento de pacientes e gestão de médicas e recepção, sempre com um atendimento humanizado do primeiro acesso à consulta.
<img width="1903" height="945" alt="image" src="https://github.com/user-attachments/assets/344d8fa4-90f9-4a4c-a6ab-a4a4ffd1ca87" />
> 🌐 **Duas frentes na mesma solução:** uma **API REST** (autenticação, regras de negócio, persistência) e um **site Web** (landing page institucional + área logada), que consome a API via HTTP.
> As camadas `Domain`, `Application` e `Infrastructure` são compartilhadas entre as duas — nenhuma regra de negócio é duplicada.

---

## Sumário

- [Apresentação](#apresentação)
- [Frentes do Projeto](#frentes-do-projeto)
- [Tecnologias](#tecnologias)
- [Estrutura do Projeto](#estrutura-do-projeto)
- [Serviços](#serviços)
- [Funcionalidades](#funcionalidades)
- [Pré-requisitos](#pré-requisitos)
- [Observações Importantes](#observações-importantes)

---

## Apresentação

O **BeaMedicine** é uma ferramenta de gestão de consultas para uma clínica médica feminina, cobrindo oito especialidades — Ginecologia, Obstetrícia, Mastologia, Endocrinologia, Nutrição, Psicologia, Dermatologia e Fisioterapia Pélvica. O sistema centraliza tudo o que paciente, médica e recepção precisam: cadastro por papel (`Patient` / `Doctor` / `Recepcionist`), autenticação via token, solicitação e acompanhamento de consultas, e um painel com o histórico e a próxima consulta agendada.

A interface web é construída em **Razor Views** com **Vue 3** consumindo a API via `axios`, mantendo o front-end reativo sem sair do ecossistema .NET no back-end.

---

## Frentes do Projeto

| Frente | Responsabilidade | Status | Stack principal |
|--------|-------------------|--------|-----------------|
| `BeaMedicine.API` | Autenticação, regras de negócio, persistência | ✅ Em desenvolvimento | ASP.NET Core Web API + JWT + EF Core |
| `BeaMedicine.Web` | Landing page + área logada (paciente, médica, recepção) | ✅ Em desenvolvimento | ASP.NET Core MVC + Razor + Vue.js 3 |

As camadas `Domain`, `Application` e `Infrastructure` são compartilhadas entre `API` e `Web`, garantindo que entidades e regras de negócio não sejam duplicadas.

---

## Tecnologias

| Camada | Tecnologia |
|--------|-----------|
| Framework | .NET 10 |
| API | ASP.NET Core Web API |
| Web | ASP.NET Core MVC + Razor Views |
| ORM | Entity Framework Core (Code First + Migrations) |
| Banco de dados | SQL Server |
| Autenticação | ASP.NET Core Identity + JWT Bearer |
| Validação | FluentValidation |
| Mapeamento | AutoMapper |
| Documentação da API | Scalar (OpenAPI) |
| Front-end reativo | Vue.js 3 + Axios |
| UI | Bootstrap 5, Remix Icons, AOS (Animate On Scroll) |
| Arquitetura | Clean Architecture (Domain · Application · Infrastructure · API · Web) |

---

## Estrutura do Projeto

```
BeaMedicine/
├── BeaMedicine.Domain/               # Entidades e regras de negócio (núcleo, sem dependências)
│   ├── Entities/                      # Patient, Doctor, Recepcionist, Appointment, User
│   ├── Enums/                          # FemaleSpeciality
│   ├── Exceptions/                     # AppointmentNotFoundException
│   └── Interfaces/                     # IRepository, IAppointmentRepository
├── BeaMedicine.Application/          # Casos de uso e DTOs
│   ├── DTOs/                           # AppointmentDto
│   ├── Interfaces/                     # IAppointmentService
│   ├── Mappings/                       # AppointmentProfile (AutoMapper)
│   └── Services/                       # AppointmentService
├── BeaMedicine.Infrastructure/       # Persistência (EF Core)
│   ├── Data/                           # AppDbContext, Configurations
│   ├── Migrations/
│   └── Repositories/                    # AppointmentRepository
├── BeaMedicine.API/                  # Endpoints REST + autenticação
│   ├── Controllers/                     # Auth, Patient, Doctor, Recepcionist
│   ├── Models/Auth/                      # LoginRequest, RegisterRequest
│   └── Validators/                       # RegisterRequestValidator
└── BeaMedicine.Web/                  # Site institucional + área logada
    ├── Controllers/                      # Home, Login, Patient, Doctor, Recepcionist, Account
    ├── Views/
    │   ├── Home/                          # Landing page (hero, especialidades, diferenciais)
    │   ├── Login/                         # Login e cadastro (Vue + axios)
    │   └── Patient/                       # Painel da paciente
    └── wwwroot/                          # css, js, images
```

---

## Serviços

### `AuthController` (API)
Cadastro e login unificados para os três papéis do sistema. No registro, cria o `IdentityUser` (via `UserManager`), associa a role (`Patient`, `Doctor` ou `Recepcionist`) e, a partir dela, instancia a entidade de domínio correspondente (`Patient`, `Doctor` com `FemaleSpeciality`, ou `Recepcionist`). No login, valida credenciais com `SignInManager` e emite um JWT com as claims do usuário e sua role, com expiração maior quando `rememberMe` é marcado.

### `AppointmentService` / `AppointmentRepository`
Camada de aplicação para o ciclo de vida da consulta (`Appointment`): solicitação (`RequestAppointmentAsync`), confirmação, cancelamento e conclusão, cada uma validando a existência da consulta antes de aplicar a transição de status. As consultas por médica ou por paciente são convertidas para `AppointmentDto`, mantendo o domínio isolado da camada de apresentação.

### `PatientController` (API)
Expõe a visão da paciente sobre suas próprias consultas: próximas (`/appointments/upcoming`), histórico (`/appointments/history`), solicitação de nova consulta e cancelamento. Todas as rotas resolvem o `Patient` a partir do `IdentityUserId` do token, sem exigir que o `PatientId` seja informado pelo cliente.

### `DoctorController` (API)
Visão da médica sobre sua agenda: todas as consultas, pendentes de confirmação, e as ações de confirmar, cancelar (com motivo) e concluir (com observações) uma consulta vinculada a ela.

### `RecepcionistController` (API)
Visão administrativa, sem escopo por usuário: lista todas as consultas ou apenas as pendentes, confirma, cancela e registra falta (`no-show`) em qualquer consulta da clínica, além de listar as médicas disponíveis por especialidade.

### `RegisterRequestValidator`
Validação do cadastro via FluentValidation: usuário, e-mail, senha (mínimo 6 caracteres, confirmação), nome, telefone, data de nascimento e CEP obrigatórios, além de especialidade obrigatória apenas quando o papel selecionado é `Doctor`.

---

## Funcionalidades

**Landing page**
- Hero com dupla chamada (agendar consulta / ver especialidades) e busca por localização
- Cards das 8 especialidades atendidas
- Seção "Como funciona" com o passo a passo do agendamento
- Diferenciais do atendimento com mapa de presença no Brasil
<!-- <img width="1920" alt="Landing page" src="COLE_O_LINK_DO_PRINT_AQUI" /> -->

**Login e cadastro**
- Formulário único de cadastro para paciente, médica (com seleção de especialidade) e recepção
- Login com opção "Lembrar de mim", que estende a validade do token
- Redirecionamento automático pro painel correto de acordo com a role retornada pela API
<!-- <img width="1920" alt="Login" src="COLE_O_LINK_DO_PRINT_AQUI" /> -->

**Painel da paciente**
- Próxima consulta em destaque, com especialidade, médica, data/hora e status
- Histórico de consultas anteriores com badge de status (confirmada, concluída, cancelada, falta)
- Atalhos rápidos para agendar consulta e ver especialidades
<!-- <img width="1920" alt="Painel da paciente" src="COLE_O_LINK_DO_PRINT_AQUI" /> -->

**Gestão de consultas (API)**
- Ciclo de vida completo da consulta: `Requested → Confirmed → Completed`, com `Cancelled` e `NoShow` como desvios
- Regras de transição validadas no domínio (ex.: só é possível concluir uma consulta já confirmada)
- Escopos distintos por papel: paciente vê e age só sobre as próprias consultas, médica só sobre as suas, recepção tem visão geral

---

## Pré-requisitos

- **.NET 10 SDK** — [download](https://dotnet.microsoft.com/download/dotnet/10)
- **SQL Server** ou **SQL Server Express** (com ou sem LocalDB)
- **Visual Studio 2022** (17.12+) ou VS Code com a extensão C# Dev Kit

---

## Observações Importantes

- **Autenticação:** o token JWT é emitido pela `API` e guardado no `localStorage`/`sessionStorage` do navegador pelo `Web`. A duração do token varia com a opção "Lembrar de mim" (7 dias) versus sessão padrão (2 horas).
- **Banco de dados:** o schema é versionado via EF Core Migrations (`BeaMedicine.Infrastructure/Migrations`), incluindo a migration que integra o `Identity` às entidades de domínio (`LinkIdentityToDomain`).
- **Papéis:** `Patient`, `Doctor` e `Recepcionist` são roles do ASP.NET Core Identity, criadas automaticamente na inicialização da `API` caso ainda não existam.
- **Especialidades:** o enum `FemaleSpeciality` é a fonte única de verdade tanto para o cadastro de médicas quanto para os cards de especialidades exibidos na landing page.
- **Documentação da API:** com o projeto `BeaMedicine.API` em execução e em ambiente de desenvolvimento, a documentação interativa (Scalar) fica disponível automaticamente.
- **EM DESENVOLVIMENTO, O PROJETO ESTÁ EM CONSTRUÇÃO ATIVA E AINDA RECEBERÁ NOVAS IMPLEMENTAÇÕES, COMO O FLUXO DE AGENDAMENTO E OS PAINÉIS DE MÉDICA E RECEPÇÃO.**
