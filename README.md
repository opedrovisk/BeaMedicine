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
- [Ciclo de Vida da Consulta](#ciclo-de-vida-da-consulta)
- [Serviços](#serviços)
- [Funcionalidades](#funcionalidades)
- [Pré-requisitos](#pré-requisitos)
- [Como Executar](#como-executar)
- [Observações Importantes](#observações-importantes)
- [Próximos Passos](#próximos-passos)
 
---
 
## Apresentação
 
O **BeaMedicine** é uma ferramenta de gestão de consultas para uma clínica médica feminina, cobrindo oito especialidades — Ginecologia, Obstetrícia, Mastologia, Endocrinologia, Nutrição, Psicologia, Dermatologia e Fisioterapia Pélvica. O sistema centraliza tudo o que paciente, médica e recepção precisam: cadastro por papel (`Patient` / `Doctor` / `Recepcionist`), autenticação via token, recuperação de senha por e-mail, solicitação, reagendamento e acompanhamento de consultas, e um painel dedicado para cada papel.
 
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
| ORM | Entity Framework Core 10 (Code First + Migrations) |
| Banco de dados | SQL Server |
| Autenticação | ASP.NET Core Identity + JWT Bearer |
| Validação | FluentValidation |
| Mapeamento | AutoMapper |
| E-mail | `System.Net.Mail` (SMTP), com fallback que registra o e-mail no log |
| Documentação da API | Scalar (OpenAPI) |
| Front-end reativo | Vue.js 3 + Axios |
| UI | Bootstrap 5, Remix Icons, Font Awesome, AOS (Animate On Scroll) |
| Componentes de front | vue-toast-notification (notificações), Flatpickr (datas) |
| Tipografia | Fraunces (títulos), Lora (rótulos), Roboto (corpo) |
| Arquitetura | Clean Architecture (Domain · Application · Infrastructure · API · Web) |
 
---
 
## Estrutura do Projeto
 
```
BeaMedicine/
├── BeaMedicine.Domain/               # Entidades e regras de negócio (núcleo, sem dependências)
│   ├── Entities/                      # Patient, Doctor, Recepcionist, Appointment, User
│   ├── Enums/                          # AppointmentStatus, FemaleSpeciality
│   ├── Exceptions/                     # AppointmentNotFoundException
│   └── Interfaces/                     # IRepository, IAppointmentRepository
├── BeaMedicine.Application/          # Casos de uso e DTOs
│   ├── DTOs/                           # AppointmentDto
│   ├── Interfaces/                     # IAppointmentService, IEmailService
│   ├── Mappings/                       # AppointmentProfile (AutoMapper)
│   └── Services/                       # AppointmentService
├── BeaMedicine.Infrastructure/       # Persistência (EF Core)
│   ├── Data/                           # AppDbContext, AppDbContextFactory, Configurations
│   ├── Migrations/
│   └── Repositories/                    # AppointmentRepository
├── BeaMedicine.API/                  # Endpoints REST + autenticação
│   ├── Controllers/                     # Auth, Patient, Doctor, Recepcionist
│   ├── Models/Auth/                      # Login, Register, ForgotPassword, ResetPassword
│   ├── Services/                         # SmtpEmailService, LogEmailService
│   └── Validators/                       # Register, ForgotPassword, ResetPassword
└── BeaMedicine.Web/                  # Site institucional + área logada
    ├── Controllers/                      # Home, Login, Patient, Doctor, Recepcionist
    ├── Views/
    │   ├── Home/                          # Landing page (hero, especialidades, diferenciais, FAQ)
    │   ├── Login/                         # Login, cadastro, esqueci a senha, nova senha
    │   ├── Patient/                       # Painel, agendamento e perfil da paciente
    │   ├── Doctor/                        # Painel, pendentes e perfil da médica
    │   └── Recepcionist/                  # Painel, pendentes, médicas e perfil da recepção
    └── wwwroot/                          # css (homepage, auth, painel), js, images
```
 
---
 
## Ciclo de Vida da Consulta
 
O status é gravado como texto no banco (`AppointmentStatus`).
 
| Status | Significado |
|--------|-------------|
| `PendingDoctorApproval` | Solicitada pela paciente, aguardando aprovação da médica ou da recepção |
| `Confirmed` | Aprovada |
| `RescheduleRequested` | A paciente propôs uma nova data; a consulta volta para a fila de aprovação |
| `Completed` | Finalizada pela médica, com observações opcionais |
| `Cancelled` | Cancelada por médica ou recepção, sempre com motivo |
| `NoShow` | Falta registrada pela recepção |
 
Fluxo principal: `PendingDoctorApproval → Confirmed → Completed`, com `RescheduleRequested`, `Cancelled` e `NoShow` como desvios.
 
---
 
## Serviços
 
### `AuthController` (API)
Cadastro, login e recuperação de senha unificados para os três papéis do sistema.
- **Registro:** cria o `IdentityUser` (via `UserManager`), associa a role (`Patient`, `Doctor` ou `Recepcionist`) e, a partir dela, instancia a entidade de domínio correspondente (`Patient`, `Doctor` com `FemaleSpeciality`, ou `Recepcionist`).
- **Login:** valida credenciais com `SignInManager` e emite um JWT com as claims do usuário e sua role, com expiração maior quando `rememberMe` é marcado.
- **Recuperação de senha:** `forgot-password` gera um token do Identity (válido por 1 hora) e envia o link por e-mail; `reset-password` valida o token e grava a nova senha. A resposta de `forgot-password` é sempre a mesma, exista o e-mail ou não, para não revelar quais e-mails estão cadastrados.
 
### `IEmailService` (Application) · `SmtpEmailService` / `LogEmailService` (API)
Abstração do envio de e-mail. Com `Email:Host` configurado, usa SMTP; sem ele, registra o e-mail (com o link de redefinição) no console da API, o que permite testar o fluxo sem servidor de e-mail.
 
### `AppointmentService` / `AppointmentRepository`
Camada de aplicação para o ciclo de vida da consulta (`Appointment`): solicitação, confirmação, cancelamento, conclusão e reagendamento, cada uma validando a existência da consulta antes de aplicar a transição de status. As consultas por médica ou por paciente são convertidas para `AppointmentDto`, mantendo o domínio isolado da camada de apresentação.
 
### `PatientController` (API)
Visão da paciente sobre suas próprias consultas: próximas, histórico, solicitação de nova consulta, cancelamento e reagendamento (informando uma nova data futura). Também expõe o perfil (`me`, com foto) e a lista de médicas para o agendamento. Todas as rotas resolvem o `Patient` a partir do `IdentityUserId` do token, sem exigir que o `PatientId` seja informado pelo cliente.
 
### `DoctorController` (API)
Visão da médica sobre sua agenda: todas as consultas, pendentes (novas solicitações e reagendamentos), e as ações de confirmar, cancelar (motivo obrigatório, até 500 caracteres) e concluir (observações opcionais, até 1000 caracteres) uma consulta vinculada a ela. Expõe também a lista das suas pacientes e o perfil (`me`, com foto).
 
### `RecepcionistController` (API)
Visão administrativa, sem escopo por usuário: lista todas as consultas ou apenas as pendentes, confirma, cancela (com motivo) e registra falta (`no-show`) em qualquer consulta da clínica, além de listar as médicas e as pacientes cadastradas e expor o perfil (`me`).
 
### Validadores
Validação via FluentValidation: `RegisterRequestValidator` (usuário, e-mail, senha com mínimo de 6 caracteres e confirmação, nome, telefone, data de nascimento e CEP obrigatórios, além de especialidade obrigatória apenas quando o papel é `Doctor`), `ForgotPasswordRequestValidator` e `ResetPasswordRequestValidator`.
 
---
 
## Funcionalidades
 
**Landing page**
- Hero com dupla chamada (agendar consulta / ver especialidades) e busca por localização
- Cards das 8 especialidades atendidas
- Seção "Agendar é simples" com o passo a passo do agendamento
- Diferenciais do atendimento com mapa de presença no Brasil
- Perguntas frequentes
<!-- <img width="1920" alt="Landing page" src="COLE_O_LINK_DO_PRINT_AQUI" /> -->
 
**Login, cadastro e recuperação de senha**
- Formulário único de cadastro para paciente, médica (com seleção de especialidade) e recepção
- Login com opção "Lembrar de mim", que estende a validade do token
- Redirecionamento automático para o painel correto de acordo com a role retornada pela API
- "Esqueceu sua senha?": envio de link por e-mail e tela para criar a nova senha
<!-- <img width="1920" alt="Login" src="COLE_O_LINK_DO_PRINT_AQUI" /> -->
 
**Painel da paciente**
- Próxima consulta em destaque, com especialidade, médica, data/hora e status
- Reagendamento da próxima consulta direto no painel
- Histórico de consultas anteriores com badge de status e o motivo, quando a consulta foi cancelada
- Agendamento em três passos: especialidade, médica e data
- Perfil com dados pessoais e foto
<!-- <img width="1920" alt="Painel da paciente" src="COLE_O_LINK_DO_PRINT_AQUI" /> -->
 
**Painel da médica**
- Próximas consultas confirmadas, com ação de finalizar e campo de observações
- Fila de pendentes (novas solicitações e pedidos de reagendamento): confirmar ou recusar com motivo
- Histórico com as observações das consultas concluídas e o motivo das canceladas
- Perfil com dados pessoais, especialidade (somente leitura) e foto
<!-- <img width="1920" alt="Painel da médica" src="COLE_O_LINK_DO_PRINT_AQUI" /> -->
 
**Painel da recepção**
- Visão geral das consultas confirmadas da clínica, com paciente e médica
- Registro de falta (disponível quando a data da consulta já passou) e cancelamento com motivo
- Fila de pendentes da clínica inteira e card de resumo com contagem por status
- Lista da equipe médica cadastrada
- Perfil com dados pessoais
<!-- <img width="1920" alt="Painel da recepção" src="COLE_O_LINK_DO_PRINT_AQUI" /> -->
 
**Gestão de consultas (API)**
- Ciclo de vida completo da consulta, descrito em [Ciclo de Vida da Consulta](#ciclo-de-vida-da-consulta)
- Regras de transição aplicadas pela API (ex.: só é possível concluir uma consulta já confirmada)
- Escopos distintos por papel: paciente vê e age só sobre as próprias consultas, médica só sobre as suas, recepção tem visão geral
 
---
 
## Pré-requisitos
 
- **.NET 10 SDK** — [download](https://dotnet.microsoft.com/download/dotnet/10)
- **SQL Server** ou **SQL Server Express** (com ou sem LocalDB)
- **Visual Studio 2022** (17.12+) ou VS Code com a extensão C# Dev Kit
 
---
 
## Como Executar
 
1. **Clone o repositório** e abra a solução `BeaMedicine.slnx`.
2. **Configure o banco** em `BeaMedicine.API/appsettings.json`, na chave `ConnectionStrings:DefaultConnection`. O `BeaMedicine.Web` mantém uma cópia dessas chaves no próprio `appsettings.json`.
3. **Ajuste a string de conexão do design-time** em `BeaMedicine.Infrastructure/Data/AppDbContextFactory.cs`. Ela é usada apenas pelos comandos de migration e vem apontando para `localhost\SQLEXPRESS01`.
4. **Aplique as migrations**, com o **Default project** do Package Manager Console em `BeaMedicine.Infrastructure`:
```
Update-Database
```
   ou, pela CLI, a partir da raiz da solução:
```
dotnet ef database update --project BeaMedicine.Infrastructure
```
5. **Suba os dois projetos**, `BeaMedicine.API` e `BeaMedicine.Web` (a solução tem um perfil de inicialização múltipla):
   - API: `https://localhost:7001`
   - Web: `https://localhost:7200`
6. **Documentação da API:** com a API em ambiente de desenvolvimento, a interface do Scalar fica disponível em `https://localhost:7001/scalar/v1`.
7. **Crie uma conta** pela tela de cadastro (paciente, médica ou recepção) e faça login.
 
**Recuperação de senha:** sem SMTP configurado, o e-mail não é enviado: o link de redefinição aparece no console da API. Para enviar de verdade, configure a seção `Email` (`Host`, `Port`, `User`, `From`, `EnableSsl`) e guarde a senha em `dotnet user-secrets` (`Email:Password`). O endereço usado no link vem de `Web:BaseUrl` e assume `https://localhost:7200` quando não configurado.
 
---
 
## Observações Importantes
 
- **Autenticação:** o token JWT é emitido pela `API` e guardado no `localStorage`/`sessionStorage` do navegador pelo `Web`. A duração do token varia com a opção "Lembrar de mim" (7 dias) versus sessão padrão (2 horas).
- **Chave JWT:** o `appsettings.json` traz uma chave de desenvolvimento. Em qualquer ambiente fora do seu computador, substitua `Jwt:Key` por `dotnet user-secrets` ou variável de ambiente.
- **Banco de dados:** o schema é versionado via EF Core Migrations (`BeaMedicine.Infrastructure/Migrations`), incluindo a migration que integra o `Identity` às entidades de domínio (`LinkIdentityToDomain`). O banco não é migrado automaticamente na inicialização: aplique as migrations manualmente.
- **Papéis:** `Patient`, `Doctor` e `Recepcionist` são roles do ASP.NET Core Identity, criadas automaticamente na inicialização da `API` caso ainda não existam.
- **Especialidades:** o enum `FemaleSpeciality` é a fonte única de verdade tanto para o cadastro de médicas quanto para os cards de especialidades exibidos na landing page.
- **Fotos de perfil:** são gravadas em disco, em `BeaMedicine.API/wwwroot/uploads/profile-pictures`, e servidas pela própria API (JPG, PNG ou WEBP, até 3 MB). A foto está disponível para paciente e médica.
- **Endereço da API no front:** as views do `Web` chamam a API em `https://localhost:7001` (definido em cada `.cshtml`), e o CORS da API só libera as origens `https://localhost:7200` e `http://localhost:5052`. Se mudar as portas, ajuste os dois lados.
- **Documentação da API:** com o projeto `BeaMedicine.API` em execução e em ambiente de desenvolvimento, a documentação interativa (Scalar) fica disponível automaticamente.
 
---
 
## Próximos Passos
 
- Testes automatizados (a solução ainda não tem projeto de testes)
- Foto de perfil para a recepção (hoje o perfil dela cobre apenas os dados pessoais)
- Notificações por e-mail para mudanças de status da consulta (a infraestrutura de e-mail já existe e hoje é usada só na recuperação de senha)
- Aplicar as migrations automaticamente na inicialização em ambiente de desenvolvimento
