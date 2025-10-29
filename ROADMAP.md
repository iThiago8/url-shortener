# 🗺️ Roadmap - URL Shortener

**Última atualização:** 28 de outubro de 2025

---

## 📊 Visão Geral

| Fase | Progresso | Prioridade | Status |
|------|-----------|------------|--------|
| 1. Funcionalidades Básicas | 33% (2/6) | 🔥 Alta | 🚧 Em Progresso |
| 2. Analytics Básico | 0% (0/6) | 🔥 Alta | ⬜ Pendente |
| 3. Performance & Cache | 0% (0/6) | 🟡 Média | ⬜ Pendente |
| 4. Autenticação & Autorização | 0% (0/6) | 🟡 Média | ⬜ Pendente |
| 5. Features Avançadas | 0% (0/6) | 🔵 Baixa | ⬜ Pendente |
| 6. Testes | 0% (0/5) | 🔥 Alta | ⬜ Pendente |
| 7. DevOps & Deploy | 0% (0/6) | 🟡 Média | ⬜ Pendente |
| 8. Observabilidade | 0% (0/5) | 🔵 Baixa | ⬜ Pendente |
| 9. Documentação | 0% (0/4) | 🟡 Média | ⬜ Pendente |

**Legenda:**
- ✅ Concluído | 🚧 Em Progresso | ⬜ Pendente
- 🔥 Alta | 🟡 Média | 🔵 Baixa

---

## 📅 Fase 1: Funcionalidades Básicas

**Objetivo:** MVP funcional do encurtador de URLs

### ✅ Concluídas
- [x] **1.1** Criar URL encurtada (Command, Handler, Repository, Endpoint)
- [x] **1.2** Redirecionar para URL original (Query, Handler, Redirect)
- [x] **1.3** Registrar cliques (Entity UrlClick, Command, Handler, Fire-and-forget)

### 🚧 Em Progresso

### ⬜ Pendentes
- [ ] **1.4** Listar URLs do usuário (Query com paginação, Endpoint GET /api/urls)
- [ ] **1.5** Desativar/Deletar URL (Command, Soft delete, Endpoint DELETE)
- [ ] **1.6** Validar URLs duplicadas (Verificação no Handler, Erro 400)
- [ ] **1.7** Definir data de expiração (Campo ExpiresAt, Validação, Status 410)

---

## 📈 Fase 2: Analytics Básico

**Objetivo:** Registrar e visualizar estatísticas de cliques

### ⬜ Todas Pendentes
- [ ] **2.1** Capturar dados completos do click (IP, User-Agent, Referrer, Timestamp)
- [ ] **2.2** Endpoint de estatísticas básicas (Total clicks, Unique visitors)
- [ ] **2.3** Clicks por dia (Gráfico, GROUP BY date, Últimos 30 dias)
- [ ] **2.4** Clicks por hora (Heatmap 0-23h, Horários de pico)
- [ ] **2.5** Device detection (UAParser.NET, Mobile/Desktop/Tablet, Browser, OS)
- [ ] **2.6** GeoIP (MaxMind GeoIP2, País/Cidade, Top países)

---

## ⚡ Fase 3: Performance & Cache

**Objetivo:** Otimizar performance para alta escala

### ⬜ Todas Pendentes
- [ ] **3.1** Adicionar Redis (StackExchange.Redis, docker-compose, ICacheService)
- [ ] **3.2** Cachear redirects (Cache lookup, TTL 1h, < 10ms)
- [ ] **3.3** Rate limiting (AspNetCoreRateLimit, Limites por IP/endpoint, 429)
- [ ] **3.4** Processamento assíncrono de analytics (Channel, BackgroundService, Batch)
- [ ] **3.5** Índices no banco de dados (Code unique, ShortUrlId, Compostos)
- [ ] **3.6** Paginação nas listagens (Skip/take, Max 100, Metadados)

---

## 🔐 Fase 4: Autenticação & Autorização

**Objetivo:** Sistema de usuários e controle de acesso

### ⬜ Todas Pendentes
- [ ] **4.1** Criar entidade User (Email, PasswordHash, Relacionamento 1:N)
- [ ] **4.2** Autenticação JWT (Access + Refresh tokens, Claims, Middleware)
- [ ] **4.3** Registro/Login de usuários (BCrypt hash, Endpoints /auth/register e /login)
- [ ] **4.4** URLs privadas vs públicas (Campo UserId nullable, Filtros)
- [ ] **4.5** Apenas dono pode ver analytics ([Authorize], Validação userId, 403)
- [ ] **4.6** Apenas dono pode deletar URL (Validação propriedade, 403)

---

## 🌟 Fase 5: Features Avançadas

**Objetivo:** Funcionalidades extras para destacar o projeto

### ⬜ Todas Pendentes
- [ ] **5.1** URL customizada/vanity (Validação formato, Palavras proibidas)
- [ ] **5.2** QR Code generation (QRCoder, Endpoint /qrcode, PNG, Cache)
- [ ] **5.3** URLs com senha (PasswordHash, Endpoint /unlock, UI, 401)
- [ ] **5.4** Link expiration automático (Hangfire/Quartz, Job diário, Cleanup)
- [ ] **5.5** Bulk creation (Lista de URLs, Paralelo, Limite 100, Sucessos/falhas)
- [ ] **5.6** Export de analytics (CSV/PDF, Stream, Últimos 90 dias)

---

## 🧪 Fase 6: Testes

**Objetivo:** Cobertura de testes mínima de 80%

### ⬜ Todas Pendentes
- [ ] **6.1** Testes unitários Domain (Entities, xUnit, FluentAssertions, >90%)
- [ ] **6.2** Testes unitários Application (Handlers, Moq, Cenários erro, >80%)
- [ ] **6.3** Testes de integração API (WebApplicationFactory, InMemory DB, E2E)
- [ ] **6.4** Testes de performance (k6/JMeter, Load testing, Benchmarks)
- [ ] **6.5** Coverage mínimo 80% (Coverlet, ReportGenerator, CI/CD)

---

## 🚀 Fase 7: DevOps & Deploy

**Objetivo:** Automação e deploy em produção

### ⬜ Todas Pendentes
- [ ] **7.1** Docker Compose completo (Postgres, Redis, API, Networks, Volumes)
- [ ] **7.2** GitHub Actions CI/CD (Build, Test, Publish, Deploy automático)
- [ ] **7.3** Migrations automáticas no deploy (EF Bundle, Startup hook)
- [ ] **7.4** Healthcheck endpoint (GET /health, DB + Redis checks, 200/503)
- [ ] **7.5** Logging estruturado (Serilog, Sinks, Seq/ELK, Correlation IDs)
- [ ] **7.6** Deploy em cloud (Azure App Service / AWS ECS / Railway / Heroku)

---

## 📊 Fase 8: Observabilidade

**Objetivo:** Monitoramento e métricas em produção

### ⬜ Todas Pendentes
- [ ] **8.1** Application Insights / Prometheus (Métricas custom, Counters, Gauges)
- [ ] **8.2** Dashboard de métricas (Grafana, Queries, Alertas visuais)
- [ ] **8.3** Alertas de erro (Slack/Email, Thresholds, On-call)
- [ ] **8.4** Distributed tracing (OpenTelemetry, Jaeger, Request flow)
- [ ] **8.5** Performance monitoring (APM, Slow queries, Bottlenecks)

---

## 📝 Fase 9: Documentação

**Objetivo:** Documentação completa para usuários e desenvolvedores

### ⬜ Todas Pendentes
- [ ] **9.1** Swagger completo (Todos endpoints, Schemas, Examples, Auth)
- [ ] **9.2** README com instruções (Setup, Run, Deploy, Troubleshooting)
- [ ] **9.3** Diagramas de arquitetura (C4 Model, Sequências, ER Diagram)
- [ ] **9.4** Postman collection (Todas requests, Environment vars, Tests)

---

## 📌 Notas

### Decisões Técnicas Tomadas
- Clean Architecture (Domain → Application → Infrastructure → API)
- CQRS com MediatR
- Repository Pattern (sem separação de ClickRepository inicialmente)
- File-scoped namespaces
- Task.Run para fire-and-forget (migrar para Channel depois)
- PostgreSQL + EF Core
- Redis para cache (Fase 3)

### Próximos Passos Imediatos
1. Finalizar registro de cliques (1.3)
2. Criar migration para UrlClick
3. Adicionar testes unitários básicos
4. Implementar listagem de URLs (1.4)

---

## 🎯 Marcos (Milestones)

- **M1:** MVP Funcional (Fase 1 completa)
- **M2:** Analytics Operacional (Fase 2 completa)
- **M3:** Performance Otimizada (Fase 3 completa)
- **M4:** Sistema Completo (Fases 4-5 completas)
- **M5:** Produção (Fases 6-7 completas)