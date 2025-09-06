# 🌤️ Clima Agora (C# + OpenWeather)

Projeto simples em **C# Console App** que consome a API do [OpenWeather](https://openweathermap.org/api) para:

- Exibir o **clima atual** de uma cidade.
- Mostrar a **previsão de até 5 dias (em intervalos de 3h)**.
- Demonstrar o uso de **requisições REST com HttpClient** e **desserialização de JSON**.

---

## 🚀 Funcionalidades

- Consulta do **clima atual** (temperatura, sensação térmica e descrição).
- Consulta da **previsão de 5 dias/3h**.
- Menu interativo no console.
- Tratamento de erros e mensagens amigáveis.

---

## 🛠️ Tecnologias utilizadas

- **.NET 6+**
- **C#**
- **HttpClient**
- **System.Text.Json**

---

## 📦 Como rodar o projeto

### 1. Clonar o repositório
```bash
git clone https://github.com/seu-usuario/clima-agora.git
cd clima-agora

### 2. Restaurar dependências
dotnet restore

### 3 Compilar o projeto
dotnet build

### 4. Executar o programa
dotnet run

### 🔑 Configuração da API

Este projeto utiliza a API OpenWeather
É necessário criar uma conta gratuita e gerar uma API Key.
Acesse https://home.openweathermap.org/users/sign_up
Crie uma conta gratuita.
No painel, vá em API Keys e copie sua chave.
Ao iniciar o programa, insira a chave quando solicitado.

### 📖 Exemplo de uso

=== Clima Agora ===
Digite sua chave da API OpenWeather: SUA_CHAVE

Escolha uma opção:
1 - Clima atual
2 - Previsão de 5 dias
0 - Sair
Opção: 1
Digite o nome da cidade: São Paulo

🌍 Clima em São Paulo:
Descrição: céu limpo
Temperatura: 27.3°C
Sensação Térmica: 28.0°C