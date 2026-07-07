# Integração Logística SAP B1 (Recepção e Separação)

Este é um projeto desenvolvido em **C# (Windows Forms)** focado em otimizar e automatizar os processos logísticos, de separação de pedidos e integração com o ERP **SAP Business One (versão HANA)**.

## 🚀 Funcionalidades Principais

*   **Integração Direta com SAP B1:** Utiliza a API nativa da SAP (`SAPbobsCOM` - DI API) para criação de documentos, atualização de status e consultas diretamente na base do ERP.
*   **Gestão de Pedidos e Separação:** Tela dedicada para controle de fluxo de separação de pedidos, controle de bloqueios de vendas e liberação de pacotes.
*   **Geolocalização:** Integração com serviços de GPS (via Nominatim/OpenStreetMap) para rastreio ou validação de rotas logísticas.
*   **Cálculo de Rotas e Pistas:** Definição automatizada de viagens, prioridades logísticas e alocação de "pistas" baseadas nas regras de negócio e CEPs de destino.
*   **Gestão Tributária Básica (ST):** Cálculos dinâmicos de ST (Substituição Tributária) baseados nas compras e regras de negócio da empresa para embutir corretamente os impostos nos pedidos.

## 🛠️ Tecnologias Utilizadas

*   **Linguagem:** C# (.NET Framework)
*   **Interface:** Windows Forms
*   **Bancos de Dados:** 
    *   Microsoft SQL Server (banco da aplicação intermediária)
    *   SAP HANA (banco de dados do ERP)
*   **APIs e Bibliotecas:** SAPbobsCOM (SAP DI API), ADODB.

## ⚙️ Configuração e Instalação

Como o projeto realiza integração direta com a base do SAP B1, é necessário garantir que o ambiente cumpra os seguintes requisitos:

1. **SAP DI API instalada** na máquina local.
2. Alterar as strings de conexão e dados de acesso no arquivo correspondente (os dados atuais estão higienizados para proteger a infraestrutura).
3. Ter o cliente HANA ODBC configurado caso o DSN `meudsn` seja utilizado para consultas diretas.

### Exemplo de Configuração de Acesso (Mock)
```csharp
// Configuração SQL Server
string stringDeConexao = "Server=localhost;Database=MeuBanco;User ID=sa;Password=minha_senha;";

// Configuração SAP HANA
company.Server = "NDB@localhost:30013";
company.DbUserName = "SYSTEM";
company.DbPassword = "minha_senha_hana";
```

## 🔐 Segurança e Tratamento de Dados
Este repositório passou por um processo rigoroso de higienização de dados antes da publicação:
*   As strings de conexão, tokens, e dados sensíveis de infraestrutura foram substituídos por valores de teste (`mock`).
*   Regras de negócio contendo identificações fixas de clientes (`CardCode`), rotas ou grupos de parceiros de negócios (`GroupCode`) foram completamente anonimizados.

## 🤝 Contribuições
Sinta-se à vontade para fazer um fork do projeto e propor melhorias através de Pull Requests. Caso encontre problemas, abra uma *Issue* relatando detalhadamente.
