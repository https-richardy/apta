# RF — CATÁLOGO DE OFERTAS

> Parte dos [requisitos funcionais](README.md) da Apta. Convenções e status no [índice](README.md). Isolamento por tenant ([ADR-0003](../../adr/0003-multi-tenancy.md)) e auditoria ([ADR-0010](../../adr/0010-audit.md)) valem para todos os RFs.
>
> *Pilar 1. Base lançável: não depende de integração com administradora.*

---

## RF-OFFER-CATALOG-001 — Importar tabela de ofertas via CSV — `MVP`
**Ator:** Gestor (ou back-office)
**Descrição:** o sistema deve permitir subir as tabelas de venda de uma administradora por importação de CSV.
**Critérios de aceite:**
- [ ] Mapear colunas do CSV para os campos de oferta (administradora, tipo de bem, prazo, faixa de carta, taxa de administração, regras de lance, comissão).
- [ ] Ao final, informar quantas ofertas foram criadas/atualizadas/inativadas e quantas linhas foram rejeitadas.
- [ ] Importar **substitui a tabela** daquela administradora: oferta ativa dela que não veio no arquivo é **inativada** (não apagada), para taxa velha não continuar ativa e a simulação não usar preço morto.
**Relacionado:** overview pilar 1; persona Gestor

## RF-OFFER-CATALOG-002 — Validar o CSV importado — `MVP`
**Ator:** sistema
**Descrição:** o sistema deve validar cada linha do CSV e rejeitar as inválidas apontando a causa, sem abortar as válidas.
**Critérios de aceite:**
- [ ] Linha com campo obrigatório ausente, tipo inválido ou valor fora de faixa é rejeitada com mensagem clara (linha + causa).
- [ ] Linhas válidas são importadas mesmo havendo linhas inválidas no mesmo arquivo.
**Relacionado:** RF-OFFER-CATALOG-001

## RF-OFFER-CATALOG-003 — Versionar a tabela de ofertas — `Removido`
**Decisão (2026-12-21):** não haverá versionamento formal de ofertas/tabelas — sem entidade de versão, sem vigência por data, sem preservação de versões anteriores de tabela. Não faz sentido no dia a dia do escritório: ninguém volta para consultar qual era a tabela de um mês passado. A semântica vigente é a do RF-OFFER-CATALOG-001/006: importar substitui a tabela da administradora, inativa o que sumiu preservando o registro, e o estado ativo/inativo da oferta (`IsActive`) marca o que vale hoje. A rastreabilidade do que foi cotado é via **snapshot dos termos na simulação/proposta** (RF-SIMULATIONS-004/006), não via versão de oferta. Versionamento só volta se surgir demanda concreta (comparar tabela nova × antiga antes de aplicar, rollback de importação errada) — como decisão nova, não como requisito pendente. O identificador não é reaproveitado, conforme as convenções do [índice](README.md).

## RF-OFFER-CATALOG-004 — Gerenciar oferta manualmente — `MVP`
**Ator:** Gestor (ou back-office)
**Descrição:** o sistema deve permitir cadastrar e editar uma oferta sem depender de CSV.
**Critérios de aceite:**
- [ ] Criar/editar oferta com todos os campos comerciais (taxa de administração, prazo, faixa de carta, regras de lance, comissão).
- [ ] Ativar/inativar oferta sem apagá-la (inativa não aparece em simulações novas).
**Relacionado:** RF-OFFER-CATALOG-001

## RF-OFFER-CATALOG-005 — Consultar o catálogo — `MVP`
**Ator:** Consultor, Gestor, back-office
**Descrição:** o sistema deve permitir listar, buscar e filtrar as ofertas do escritório.
**Critérios de aceite:**
- [ ] Filtrar por administradora, tipo de bem, prazo e faixa de carta.
- [ ] Só retorna ofertas do próprio escritório.
**Relacionado:** [ADR-0003](../../adr/0003-multi-tenancy.md)

## RF-OFFER-CATALOG-006 — Reimportação idempotente — `MVP`
**Ator:** sistema
**Descrição:** reimportar a mesma tabela não deve duplicar ofertas; deve atualizar as existentes. Sem versionamento: a tabela importada passa a ser a vigente, substituindo a anterior (RF-OFFER-CATALOG-001).
**Critérios de aceite:**
- [ ] Reimportar o mesmo arquivo resulta no mesmo conjunto de ofertas (sem duplicatas).
- [ ] Oferta ativa da administradora que não veio no arquivo é inativada, preservando o registro.
**Relacionado:** RF-OFFER-CATALOG-001
