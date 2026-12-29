# DOCUMENTAÇÃO DA APTA

Guia de entrada da documentação. Este arquivo explica onde cada coisa vive e em que ordem ler. Ele guia, não repete o conteúdo dos documentos.

## O QUE É A APTA

A APTA é uma plataforma B2B (SaaS) para o mercado de consórcios. Ela é o copiloto comercial dos escritórios de representação e correspondentes que representam duas ou mais administradoras: transforma as tabelas das administradoras na melhor recomendação para o cliente e na melhor comissão para o escritório, e responde com dados quando o cliente tende a ser contemplado.

A visão completa, com problema, público, posicionamento e pilares do produto, está em [`product/overview.md`](product/overview.md).

## COMO A DOCUMENTAÇÃO ESTÁ ORGANIZADA

```text
documentation/
├── product/   o que a APTA é e o que ela deve fazer
└── adr/       como e por que decidimos construir assim
```

A regra que separa as duas pastas é simples: decisão de produto vive em `product/`, decisão de arquitetura vive em `adr/`. Se a dúvida é "o que o sistema deve fazer?", a resposta está em `product/`. Se a dúvida é "por que construímos desse jeito?", a resposta está em `adr/`.

### `product/`

Aqui fica tudo sobre o produto: a visão geral, o mercado, as personas, o glossário do domínio e os requisitos funcionais de cada área. Os requisitos são o contrato do que cada feature deve fazer, rastreáveis por identificador no formato `RF-<ÁREA>-NNN`. O índice completo deles, com as convenções e o status de cada área, está em [`product/requirements/README.md`](product/requirements/README.md).

### `adr/`

Aqui ficam os ADRs (Architecture Decision Records). Cada ADR registra uma decisão de arquitetura: o contexto que a motivou, a decisão tomada, as consequências e as alternativas avaliadas. ADRs são imutáveis. Quando uma decisão muda, cria-se um novo ADR que substitui o anterior, em vez de reescrever o antigo. As regras completas e o índice com o status de cada decisão estão em [`adr/README.md`](adr/README.md), e o formato de um ADR novo segue [`adr/0000-template.md`](adr/0000-template.md).

## ORDEM DE LEITURA

**Para entender o produto:** comece por [`product/overview.md`](product/overview.md), depois [`product/personas.md`](product/personas.md) para saber para quem a APTA existe, [`product/glossary.md`](product/glossary.md) para a linguagem do domínio e [`product/market.md`](product/market.md) para o mercado onde ela compete.

**Para implementar uma feature:** comece pelo [`overview`](product/overview.md) para saber em qual pilar a feature se encaixa, leia o requisito da área pelo índice em [`product/requirements/`](product/requirements/README.md), confira os termos no [`glossary`](product/glossary.md) antes de nomear entidades, campos e telas, e veja os ADRs relacionados ao tema pelo índice em [`adr/`](adr/README.md).

**Para tomar uma decisão de arquitetura:** leia as regras e o índice em [`adr/README.md`](adr/README.md), confira as decisões vizinhas do tema, porque uma decisão nova não pode contradizer uma vigente sem substituí-la, e registre a decisão nova a partir do [`template`](adr/0000-template.md).

## COMO CONTRIBUIR

- **Requisito novo ou mudança de comportamento:** entra no arquivo da área em [`product/requirements/`](product/requirements/README.md), seguindo as convenções de lá. Área nova ganha arquivo novo e uma linha no índice de requisitos.
- **Decisão de arquitetura nova:** entra como um ADR novo em [`adr/`](adr/README.md), numerado na sequência e a partir do [`template`](adr/0000-template.md).
- **Termo novo do domínio:** entra em [`product/glossary.md`](product/glossary.md) antes de virar nome no código.
- **Estrutura mudou:** se uma pasta nova nascer ou a organização mudar, este README é atualizado no mesmo PR.
