# VestPro - Requisitos Funcionais e Não Funcionais

## 1. Contexto do sistema

O VestPro é uma aplicação desktop para gestão de vendas e estoque de uma loja de vestuário e perfumaria. A solução foi planejada para funcionar de forma local, com foco em usabilidade, agilidade no ponto de venda e controle de inventário.

Com base no estado atual do projeto, o sistema já apresenta uma base sólida para:

- gestão de produtos;
- cadastro de categorias, marcas, cores, tamanhos e variações;
- controle de vendas;
- cadastro de usuários;
- telas de estoque e configuração.

Ainda assim, alguns módulos e regras de negócio precisam ser formalizados e evoluídos para atender plenamente as expectativas do negócio.

---

## 2. Avaliação do estado atual do sistema

### O que já está presente no projeto

O código e as telas indicam que o sistema já possui estrutura para:

- cadastro e manutenção de produtos;
- diferenciação entre produtos de vestuário e perfume;
- controle de variações com atributos específicos;
- cadastro de vendas e itens de venda;
- cadastro de usuários com perfis;
- tela de configuração e backup.

### Pontos observados que precisam de melhoria

- A funcionalidade de backup ainda aparece como parte inicial da interface, sem fluxo completo implementado.
- A gestão de usuários e permissões precisa ser documentada com regras claras de acesso.
- Relatórios e análise de vendas ainda precisam ser melhor definidos para o negócio.
- Regras fiscais, descontos, formas de pagamento e devoluções precisam ser alinhadas com o fluxo da loja.
- O sistema precisa de uma documentação de regras de negócio mais completa para facilitar a evolução.

---

## 3. Requisitos Funcionais (RF)

### RF01 - Autenticação e acesso ao sistema

O sistema deve permitir que o usuário faça login com nome de usuário e senha.

O sistema deve validar credenciais e bloquear acesso em caso de usuário inválido ou inativo.

### RF02 - Gestão de usuários

O sistema deve permitir o cadastro, edição, ativação/desativação e exclusão lógica de usuários.

Cada usuário deve possuir um perfil, como gestor ou vendedor, para controlar permissões.

### RF03 - Gestão de perfis e permissões

O sistema deve permitir definir permissões por perfil.

Exemplos de permissões:

- cadastrar e alterar produtos;
- acessar vendas;
- visualizar estoque;
- executar backup e restauração;
- gerenciar usuários.

### RF04 - Gestão de categorias

O sistema deve permitir cadastrar, editar, visualizar e excluir categorias de produtos.

### RF05 - Gestão de marcas

O sistema deve permitir cadastrar, editar, visualizar e excluir marcas.

### RF06 - Gestão de produtos

O sistema deve permitir cadastrar produtos com:

- nome;
- categoria;
- marca;
- tipo de produto;
- preço de compra;
- preço de venda;
- descrição;
- foto;
- status ativo/inativo.

O sistema deve suportar variações de produto conforme o tipo:

- vestuário: cor e tamanho;
- perfume: volume e tipo de perfume.

### RF07 - Controle de estoque

O sistema deve permitir controlar a quantidade em estoque de cada variação.

O sistema deve permitir registrar entradas e saídas de estoque.

O sistema deve alertar quando o estoque estiver abaixo do mínimo configurado.

### RF08 - Ponto de venda (PDV)

O sistema deve permitir adicionar produtos ao carrinho de venda.

O sistema deve calcular automaticamente:

- subtotal;
- desconto;
- valor total;
- troco.

O sistema deve permitir finalizar a venda com uma forma de pagamento escolhida.

### RF09 - Formas de pagamento

O sistema deve suportar diferentes formas de pagamento, como:

- dinheiro;
- cartão;
- PIX;
- transferência;
- outras formas configuráveis.

O sistema deve registrar o valor recebido e calcular o troco automaticamente.

### RF10 - Cancelamento e devolução

O sistema deve permitir registrar cancelamento de venda, quando aplicável.

O sistema deve permitir registrar devolução de itens, atualizando o estoque quando necessário.

### RF11 - Histórico de vendas

O sistema deve armazenar o histórico de vendas realizadas.

O sistema deve permitir consultar vendas por data, período, vendedor ou produto.

### RF12 - Relatórios básicos

O sistema deve gerar relatórios de:

- vendas do dia;
- vendas por período;
- produtos mais vendidos;
- estoque baixo;
- receita total.

### RF13 - Backup e restauração

O sistema deve permitir criar backup do banco de dados.

O sistema deve permitir restaurar o backup em caso de falha, perda ou migração.

### RF14 - Configurações da loja

O sistema deve permitir configurar dados básicos da loja, como:

- nome;
- endereço;
- telefone;
- dados de impressão;
- parâmetros de estoque e vendas.

### RF15 - Exportação de dados

O sistema deve permitir exportar dados de produtos, vendas e estoque para arquivos externos, quando necessário.

---

## 4. Requisitos Não Funcionais (RNF)

### RNF01 - Desempenho

O sistema deve responder rapidamente às operações principais, como cadastro, busca de produtos e finalização de venda.

O tempo de resposta para operações comuns deve ser percebido como ágil pelo usuário.

### RNF02 - Segurança

As senhas dos usuários devem ser armazenadas de forma segura.

O sistema deve impedir acesso indevido por usuários não autorizados.

As operações sensíveis, como cadastro de usuários e exclusão de produtos, devem exigir permissão adequada.

### RNF03 - Confiabilidade

O sistema deve manter os dados íntegros em operações de cadastro, venda e estoque.

O sistema deve tratar erros de forma clara e evitar perda de dados.

### RNF04 - Integridade dos dados

As informações de produtos, estoque, vendas e usuários devem ser armazenadas de forma consistente.

Não devem existir inconsistências entre estoque e vendas realizadas.

### RNF05 - Disponibilidade offline

O sistema deve funcionar de forma local, sem depender de internet para operações principais.

### RNF06 - Usabilidade

A interface deve ser intuitiva e facilitar o uso por funcionários de loja com pouco treinamento.

As telas devem possuir rótulos claros, ações objetivas e fluxo simples.

### RNF07 - Manutenibilidade

O sistema deve ser estruturado de forma organizada para facilitar futuras melhorias e manutenção.

A arquitetura deve permitir evolução sem quebrar funcionalidades existentes.

### RNF08 - Compatibilidade

O sistema deve funcionar corretamente em ambientes Windows, que é o cenário previsto para a aplicação desktop.

### RNF09 - Backup e recuperação

O sistema deve oferecer mecanismos confiáveis para backup e restauração de dados.

Os backups devem ser fáceis de localizar e restaurar.

---

## 5. Regras de negócio que o cliente/dono da loja precisa informar aos desenvolvedores

Para que o sistema seja realmente alinhado com o negócio, o dono da loja deve fornecer as seguintes informações:

### 5.1. Perfis e permissões

- Quem pode cadastrar produtos?
- Quem pode alterar preços?
- Quem pode acessar relatórios?
- Quem pode excluir ou desativar usuários?

### 5.2. Regras de venda

- Quais formas de pagamento serão usadas?
- Há desconto por quantidade ou promoção?
- Há cobrança de taxa ou juros?
- Deve haver controle de comissão por vendedor?

### 5.3. Regras de estoque

- Como será feita a entrada de produtos?
- Como funciona a saída para venda?
- Existe ajuste de estoque manual?
- O estoque deve bloquear vendas quando estiver zerado?

### 5.4. Regras de devolução

- Qual o prazo para devolução?
- A devolução deve voltar ao estoque automaticamente?
- Deve haver motivo para devolução?

### 5.5. Relatórios desejados

- Quais relatórios são mais importantes para o dono?
- O dono precisa de gráficos ou apenas listas?
- Quais filtros são essenciais?

### 5.6. Backup e segurança

- Com que frequência o backup deve ser criado?
- O backup deve ser automático ou manual?
- Onde o backup deve ser armazenado?
- Há necessidade de criptografia ou proteção adicional?

### 5.7. Futuras integrações

- Impressora térmica?
- Leitor de código de barras?
- Integração com gateways de pagamento?
- Exportação para Excel/PDF?

---

## 6. Priorização sugerida

### Prioridade Alta

- autenticação e permissões;
- cadastro de produtos e variações;
- controle de estoque;
- PDV e finalização de vendas;
- backup e restauração.

### Prioridade Média

- relatórios;
- histórico de vendas;
- devoluções;
- exportação de dados;
- configuração da loja.

### Prioridade Baixa / Futuro

- integração com dispositivos externos;
- análise avançada;
- dashboard mais completo;
- sincronização em nuvem.

---

## 7. O que poderia melhorar para o sistema ficar mais produtivo, eficiente e superior aos demais

Para o VestPro se tornar realmente um sistema de alto desempenho, ele precisa ir além do básico e oferecer recursos que acelerem o trabalho do dia a dia, reduzam erros e tragam mais controle para o dono da loja.

### 7.1. PDV mais rápido e inteligente

O ponto de venda pode ser muito mais eficiente com:

- busca instantânea de produtos por nome, código ou categoria;
- teclas rápidas ou atalhos para produtos mais vendidos;
- carrinho com edição simples de quantidade e desconto;
- confirmação rápida de pagamento;
- abertura de caixa com controle de valores iniciais e finais.

Isso reduz tempo de atendimento e melhora a experiência do vendedor.

### 7.2. Controle de estoque mais avançado

O sistema pode se destacar com:

- alertas automáticos de reposição;
- previsão de estoque com base em vendas anteriores;
- identificação de produtos mais lentos ou mais vendidos;
- sugestão de compra com base em movimentação;
- controle de estoque por filial, setor ou categoria.

Esses recursos transformam o sistema em uma ferramenta de gestão, e não apenas de cadastro.

### 7.3. Relatórios mais úteis para o dono da loja

Em vez de apenas registrar vendas, o sistema pode oferecer:

- dashboard com indicadores diários e mensais;
- gráficos de receita, vendas por produto e desempenho por vendedor;
- análise de margem de lucro;
- comparação entre períodos;
- relatórios fáceis de entender para tomada de decisão.

Isso dá mais valor ao software, porque ajuda o dono a tomar decisões com base em dados.

### 7.4. Automação de tarefas repetitivas

O sistema pode ganhar muito em produtividade com:

- geração automática de backup;
- criação automática de etiquetas ou códigos;
- atualização automática de preços promocionais;
- lembretes para reposição de estoque;
- fluxo automático de devoluções e ajustes de estoque.

A automação reduz esforço manual e diminui erros humanos.

### 7.5. Melhor experiência para o usuário

Para que o sistema seja realmente excelente, a interface deve ser:

- simples e intuitiva;
- rápida para aprender;
- responsiva e estável;
- organizada por função, sem excesso de cliques;
- adaptada ao uso diário de vendas e estoque.

Um software bom não é apenas funcional; ele precisa ser agradável e eficiente de usar.

### 7.6. Segurança e confiabilidade profissionais

Para parecer mais robusto e confiável, o sistema deve ter:

- autenticação forte;
- controle de permissões por função;
- logs de ações importantes;
- backup automático e recuperação simples;
- proteção contra perda de dados.

Isso é essencial para ganhar confiança do cliente e evitar problemas operacionais.

### 7.7. Integrações que aumentam muito o valor

As integrações podem elevar o sistema a outro nível:

- impressora térmica;
- leitor de código de barras;
- integração com gateways de pagamento;
- exportação para Excel e PDF;
- conexão com sistemas de e-commerce ou controle financeiro.

Essas conexões eliminam retrabalho e tornam o processo muito mais profissional.

### 7.8. Recursos que deixam o sistema acima da média

Os diferenciais que mais chamam atenção são:

- painel executivo com indicadores principais;
- busca inteligente e filtros avançados;
- gestão completa de margem e lucro;
- previsão de demanda;
- controle de vendas por horário, categoria e vendedor;
- mobile ou nuvem opcional para acompanhamento remoto.

Esses recursos fazem o sistema parecer mais moderno, estratégico e preparado para crescer.

---

## 8. Estrutura do sistema

O VestPro pode ser entendido como um sistema organizado em camadas, onde cada parte tem uma responsabilidade específica.

### 8.1. Estrutura geral

- Camada de interface: responsável pela interação com o usuário através das telas do sistema.
- Camada de aplicação: concentra a lógica de negócios principal, como cadastro de produtos, vendas e estoque.
- Camada de domínio: define as regras e as entidades principais do negócio, como produtos, vendas, usuários e variações.
- Camada de infraestrutura: cuida do acesso ao banco de dados, persistência de informações e integração com recursos externos.

Essa estrutura facilita manutenção, evolução e organização do software.

### 8.2. Módulos principais

- Módulo de autenticação: controle de acesso e login.
- Módulo de catálogo: cadastro de produtos, categorias, marcas e variações.
- Módulo de estoque: controle de entradas, saídas e alertas.
- Módulo de vendas: ponto de venda, carrinho, pagamento e fechamento de venda.
- Módulo de usuários: gestão de perfis e permissões.
- Módulo de configurações: parâmetros da loja, backup e personalizações.

### 8.3. Fluxo típico de uso

1. O usuário faz login no sistema.
2. O gestor ou vendedor acessa os módulos disponíveis conforme a permissão.
3. Produtos são cadastrados ou consultados no catálogo.
4. O estoque é atualizado conforme entradas e saídas.
5. O vendedor realiza a venda no PDV.
6. O sistema registra a operação e atualiza o estoque automaticamente.
7. O gestor acompanha relatórios e configurações da loja.

### 8.4. Visão simplificada do sistema

```text
Usuário / Funcionário
        │
        ▼
Interface do sistema (WPF)
        │
        ▼
Camada de aplicação
        │
        ▼
Regras de negócio e entidades
        │
        ▼
Banco de dados e persistência
```

Essa organização torna o software mais claro, mais escalável e mais preparado para crescer com a loja.

---

## 9. Resumo executivo para o cliente

O VestPro já possui uma base funcional importante para gestão de loja, com foco em catálogo, estoque e vendas. A proposta atual é transformar esse sistema em uma solução mais completa, confiável e alinhada ao dia a dia do negócio.

O principal objetivo é garantir que o software:

- ajude no controle de estoque;
- facilite o processo de vendas;
- reduza erros manuais;
- melhore a organização da loja;
- forneça dados para decisões do dono.

Esse documento serve como base para o cliente entender o que o sistema faz hoje e para os desenvolvedores entenderem o que precisa ser implementado, refinado e validado.
