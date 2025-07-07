# unisensing-digital-examples

![Frontend Demo lista](./docs/dt_lista.png)
![Frontend Demo envia](./docs/dt_send.png)
![Frontend Demo start](./docs/dt_start.png)

---

## ℹ️ Sobre
Exemplo de código para um Provedor de Infraestrutura implementar um Digital Twin.

Este repositório contém o código-fonte de 2 (dois) componentes:
- **VBL.DigitalTwin - backend** - Recebe o evento do front e comunica com a plataforma AI2
- **Digital Twin UI - frontend** – Recebe o evento e envia para o backend, e exibe a relação dos eventos e seus hashes.

---

## 🧰 Tecnologias Utilizadas

- [.NET 8](https://dotnet.microsoft.com/)
- [Docker](https://www.docker.com/)
- [MySQL](https://www.mysql.com/)
- [React](https://react.dev/)

---

## 🚀 Como Rodar Localmente

1. Clone o repositório:
   ```bash
   git clone https://github.com/vonbraunlabs/unisensing-lite-examples.git
   cd unisensing-dt-examples
   ```

2. Suba a infraestrutura (banco):
   ```bash
   cd src
   docker compose up -d
   ```

3. Inicie o frontend:
   ```bash
   cd src/frontend/digital-twin-ui
   npm install
   npm run dev
   ```
(Crie um arquivo .env na raiz do projeto do front e coloque a variável VITE_API_URL=https://localhost:5006/api/v1)

---

4. Inicie o backend:
   ```bash
   cd src/backend/digital_twin/VBL.DigitalTwin.Api
   dotnet run
   ```

---

## 👥 Créditos

Desenvolvido pela equipe **Unisensing**.
