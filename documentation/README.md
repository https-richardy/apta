# DOCUMENTAÇÃO DA APTA

> Guia de entrada da documentação. Este arquivo explica **onde cada coisa vive** e **em que ordem ler** — ele guia, não repete o conteúdo dos documentos.

---

## O QUE É A APTA

A APTA é uma plataforma B2B (SaaS) para o mercado de consórcios: o copiloto comercial dos escritórios de representação e correspondentes que representam duas ou mais administradoras. Ela transforma as tabelas das administradoras na melhor recomendação para o cliente e na melhor comissão para o escritório — e responde, com dados, quando o cliente tende a ser contemplado.

Para a visão completa — problema, público, posicionamento e pilares do produto — comece por [`product/overview.md`](product/overview.md).

---

## COMO A DOCUMENTAÇÃO ESTÁ ORGANIZADA

```text
documentation/
├── product/     — o que a APTA é e o que ela deve fazer (produto)
└── adr/         — como e por que decidimos construir assim (arquitetura)
```

A regra que separa as duas pastas: **decisão de produto** vive em `product/`; **decisão de arquitetura/técnica** vive em `adr/`. Se a dúvida é "o que o sistema deve fazer?", a resposta está em `product/`. Se é "por que construímos desse jeito?", está em `adr/`.

---

## MAPA DA PASTA `product/`

| Arquivo | O que cobre | Quando consultar |
| :--- | :--- | :--- |
| [`overview.md`](product/overview.md) | Visão do produto: o que é a APTA, para quem, o problema, o posicionamento e os pilares | Primeira leitura de quem chega; antes de propor qualquer feature |
| [`market.md`](product/market.md) | O mercado de consórcios, concorrência e onde a APTA se encaixa | Ao discutir posicionamento, diferenciais e oportunidade |
| [`personas.md`](product/personas.md) | Quem usa e quem é impactado: gestor do escritório, consultor/vendedor e cliente final | Ao desenhar uma tela ou fluxo — para quem aquilo existe |
| [`glossary.md`](product/glossary.md) | Glossário do domínio: grupo, cota, contemplação, lance e os demais termos da operação | Sempre que um termo do consórcio não estiver claro; é a linguagem oficial do produto e do código |
| [`requirements/`](product/requirements/README.md) | Requisitos funcionais por área, rastreáveis por identificador `RF-<ÁREA>-NNN` | Ao implementar ou revisar uma feature — é o contrato do que ela deve fazer |

### Requisitos funcionais

O índice completo, com convenções e status de cada área, está em [`product/requirements/README.md`](product/requirements/README.md). Resumo por pilar:

**Pilares de consórcio**

| Arquivo | O que cobre |
| :--- | :--- |
| [`rf-offer-catalog.md`](product/requirements/rf-offer-catalog.md) | Catálogo de ofertas: tabelas das administradoras, importação e manutenção das ofertas |
| [`rf-simulations.md`](product/requirements/rf-simulations.md) | Simulação multi-administradora: ranking melhor para o cliente × melhor comissão e a proposta que nasce dela |
| [`rf-contemplation.md`](product/requirements/rf-contemplation.md) | Inteligência de contemplação: probabilidade e expectativa de contemplação com dados |
| [`rf-bidding.md`](product/requirements/rf-bidding.md) | Lance: estratégia e otimização de lance livre, fixo e embutido |
| [`rf-comparator.md`](product/requirements/rf-comparator.md) | Comparador consórcio × financiamento para apoiar a decisão do cliente |
| [`rf-portfolio.md`](product/requirements/rf-portfolio.md) | Carteira e pós-venda: cotas, parcelas, acompanhamento e produtividade do escritório |

**Plataforma (SaaS)**

| Arquivo | O que cobre |
| :--- | :--- |
| [`rf-onboarding.md`](product/requirements/rf-onboarding.md) | Cadastro e entrada de um novo escritório na plataforma |
| [`rf-authentication.md`](product/requirements/rf-authentication.md) | Autenticação de quem acessa a APTA |
| [`rf-user-management.md`](product/requirements/rf-user-management.md) | Gestão dos usuários de cada escritório |
| [`rf-authorization.md`](product/requirements/rf-authorization.md) | Autorização: o que cada papel pode fazer |
| [`rf-subscription.md`](product/requirements/rf-subscription.md) | Assinatura do escritório: planos e ciclo de vida |
| [`rf-billing.md`](product/requirements/rf-billing.md) | Cobrança da assinatura |

---

## MAPA DA PASTA `adr/`

Um **ADR** (*Architecture Decision Record*) registra **uma** decisão de arquitetura: o contexto que a motivou, a decisão tomada, as consequências e as alternativas avaliadas. ADRs são imutáveis — quando uma decisão muda, cria-se um novo ADR que substitui o anterior, em vez de reescrever o antigo.

As regras completas e o índice com status estão em [`adr/README.md`](adr/README.md); o formato de um ADR novo segue [`adr/0000-template.md`](adr/0000-template.md).

| ADR | Decisão |
| :--- | :--- |
| [`0001-architecture.md`](adr/0001-architecture.md) | Arquitetura geral: monólito em camadas (DDD/Clean) |
| [`0002-database.md`](adr/0002-database.md) | PostgreSQL como banco de dados primário |
| [`0003-multi-tenancy.md`](adr/0003-multi-tenancy.md) | Multi-tenancy por discriminador em banco compartilhado |
| [`0004-identity.md`](adr/0004-identity.md) | Identidade e acesso com Keycloak |
| [`0005-observability.md`](adr/0005-observability.md) | Observabilidade com Seq e Sentry |
| [`0006-data-protection-lgpd.md`](adr/0006-data-protection-lgpd.md) | Proteção de dados pessoais (LGPD) |
| [`0007-backup.md`](adr/0007-backup.md) | Estratégia de backup e recuperação |
| [`0008-api-contract.md`](adr/0008-api-contract.md) | Contrato e estilo da API REST |
| [`0009-authorization.md`](adr/0009-authorization.md) | Autorização baseada em papéis (RBAC) |
| [`0010-audit.md`](adr/0010-audit.md) | Trilha de auditoria |

---

## ORDEM DE LEITURA

### Para entender o produto

1. [`product/overview.md`](product/overview.md) — o que a APTA é e por que existe.
2. [`product/personas.md`](product/personas.md) — para quem ela existe.
3. [`product/glossary.md`](product/glossary.md) — a linguagem do domínio.
4. [`product/market.md`](product/market.md) — o mercado onde ela compete.

### Para implementar uma feature

1. [`product/overview.md`](product/overview.md) — em qual pilar a feature se encaixa.
2. O `rf-*.md` da área em [`product/requirements/`](product/requirements/README.md) — o que a feature deve fazer, com critérios de aceite.
3. [`product/glossary.md`](product/glossary.md) — os termos certos para nomear entidades, campos e telas.
4. Os ADRs relacionados ao tema em [`adr/`](adr/README.md) — as decisões técnicas que a implementação precisa respeitar.

### Para tomar uma decisão de arquitetura

1. [`adr/README.md`](adr/README.md) — as regras e o índice das decisões já tomadas.
2. Os ADRs vizinhos do tema — uma decisão nova não pode contradizer uma vigente sem substituí-la.
3. [`adr/0000-template.md`](adr/0000-template.md) — o formato para registrar a decisão nova.

---

## COMO CONTRIBUIR

- **Requisito novo ou mudança de comportamento:** entra no `rf-*.md` da área, em [`product/requirements/`](product/requirements/README.md), seguindo as convenções de lá. Área nova ganha arquivo novo e uma linha no índice de requisitos — e neste mapa.
- **Decisão de arquitetura nova:** entra como um ADR novo em [`adr/`](adr/README.md), numerado na sequência e a partir do [`template`](adr/0000-template.md). Decisão que muda não edita o ADR antigo: o novo substitui o anterior.
- **Termo novo do domínio:** entra em [`product/glossary.md`](product/glossary.md) antes de virar nome no código.
- **Estrutura mudou:** este README é atualizado no mesmo PR que muda a estrutura — arquivo ou pasta nova sem linha aqui é documentação que ninguém encontra.
