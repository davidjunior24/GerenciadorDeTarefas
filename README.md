# 📑 Gerenciador de Tarefas com Gamificação (Ofensiva) 🔥

## 📌 Visão Geral
Esta aplicação é um **sistema de produtividade pessoal** que utiliza **gamificação por ofensiva (streak)** para incentivar a conclusão diária de tarefas.

O principal diferencial do projeto é a **regra de ofensiva**, que recompensa a consistência diária do usuário, aumentando sua motivação para manter hábitos produtivos.

---

## 🏗 Arquitetura Geral
O projeto segue o modelo **Client-Server**, com separação clara de responsabilidades:

- **Frontend**: Interface do usuário e consumo da API
- **Backend**: Regras de negócio, persistência de dados e controle da ofensiva
- Comunicação via **HTTP (REST)**

Essa abordagem garante baixo acoplamento, facilidade de manutenção e evolução futura.

---

## 🧰 Tecnologias Utilizadas

### 🎨 Frontend
- HTML5 & JavaScript (ES6+)
- Tailwind CSS
- Fetch API

### ⚙️ Backend
- C# com .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- MySQL

---

## 🗄 Modelagem do Banco de Dados

Relacionamento **Um-para-Muitos (1:N)** entre **Usuários** e **Tarefas**.

### 📋 Tabela: Usuarios
| Coluna | Tipo | Descrição |
|------|------|----------|
| Id | INT (PK) | Identificador único |
| Nome | VARCHAR | Nome do usuário |
| Ofensiva | INT | Dias consecutivos |
| UltimaDataConclusao | DATETIME | Última conclusão |

---

### 📋 Tabela: Tarefas
| Coluna | Tipo | Descrição |
|------|------|----------|
| Id | INT (PK) | Identificador da tarefa |
| Nome | VARCHAR | Título |
| Status | VARCHAR | Em Aberto / Finalizado |
| UsuarioId | INT (FK) | Relacionamento obrigatório |

---

## 🧠 Regras de Negócio (Ofensiva)

- **Incremento**: Se a última conclusão foi ontem, a ofensiva aumenta em +1.
- **Manutenção**: Múltiplas tarefas no mesmo dia não alteram a ofensiva.
- **Quebra**: Mais de um dia sem concluir tarefas reinicia a ofensiva para 1.
- **Reset visual**: Se não houve tarefa ontem, a UI exibe ofensiva como 0.

> Toda a lógica de datas é validada no **backend**.

---

## 📡 Endpoints da API

### 📌 Tarefas
- `GET /tarefas/listar?usuarioId={id}`
- `POST /tarefas/cadastrar`
- `PUT /tarefas/concluir?id={id}`
- `GET /tarefas/historico`

Exemplo de request:
```json
{
  "nome": "Estudar ASP.NET",
  "descricao": "Revisar controllers",
  "usuarioId": 1
}
