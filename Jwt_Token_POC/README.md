### Refresh Token
- **O que é**: Token aleatório de longa duração usado para obter novos Access Tokens
- **Duração**: 7 dias (configurável)
- **Conteúdo**: String aleatória criptograficamente segura
- **Uso**: Enviado para endpoint `/api/auth/refresh` quando Access Token expira

### Fluxo de Autenticação

1. **Login**: POST `/api/auth/login` → Recebe Access Token + Refresh Token
2. **Requisições**: Usar Access Token no header `Authorization: Bearer <token>`
3. **Renovação**: Quando Access Token expirar, usar Refresh Token em `/api/auth/refresh`
4. **Logout**: POST `/api/auth/logout` → Revoga Refresh Token

## 🚀 Como Executar
bash dotnet run

Acesse: http://localhost:5000

## 🧪 Testando a API

### 1. Login

bash POST /api/auth/login Content-Type: application/json
{ "username": "admin", "password": "admin123" }

**Resposta**:
json { "accessToken": "eyJhbGc...", "refreshToken": "abc123...", "tokenType": "Bearer", "expiresIn": 900, "accessTokenExpiresAt": "2025-10-17T15:30:00Z", "refreshTokenExpiresAt": "2025-10-24T15:15:00Z" }

### 2. Acessar Endpoint Protegido

```bash 
GET /api/secure/profile Authorization: Bearer
````

### 3. Renovar Token

```bash
POST /api/auth/refresh
Content-Type: application/json

{
  "accessToken": "<accessToken-expirado>",
  "refreshToken": "<refreshToken-valido>"
}
```

### 4. Logout
POST /api/auth/logout
Authorization: Bearer <accessToken>
Content-Type: application/json

{
"refreshToken": "<refreshToken>"
}~~~~

👥 Usuários de Teste
Username~~~~
Password
Roles
admin~~~~
admin123
Admin, User
user
user123
User

⚙️ Configurações
Edite appsettings.json:

{
"JwtSettings": {
"AccessTokenExpirationMinutes": 15,
"RefreshTokenExpirationDays": 7
}
}

## 🔒 Segurança em Produção~~~~
**⚠️ IMPORTANTE**: Este é um POC didático. Para produção:
1. **Secret Key**: Usar variáveis de ambiente ou Azure Key Vault
2. **Senhas**: Usar BCrypt, Argon2 ou ASP.NET Core Identity
3. **Refresh Tokens**: Armazenar em Redis ou banco de dados
4. **HTTPS**: Sempre usar HTTPS em produção
5. **Rate Limiting**: Implementar limite de tentativas de login
6. **Logging**: Implementar auditoria completa
7. **Token Rotation**: Implementado (Refresh Token é renovado)

## 📖 Endpoints

| Método | Endpoint | Autenticação | Descrição |
| --- | --- | --- | --- |
| POST | /api/auth/login | Não | Login |
| POST | /api/auth/refresh | Não | Renovar token |
| POST | /api/auth/logout | Sim | Logout |
| POST | /api/auth/logout-all | Sim | Logout de todos dispositivos |
| GET | /api/secure/profile | Sim | Perfil do usuário |
| GET | /api/secure/admin-only | Sim (Admin) | Área administrativa |
| GET | /api/secure/user-area | Sim (User/Admin) | Área de usuários |

## ✅ Resultado Final

Este projeto implementa:

1. ✅ **Access Token** - Token de curta duração com claims do usuário
2. ✅ **Refresh Token** - Token de longa duração para renovação
3. ✅ **Token Rotation** - Refresh Tokens são renovados após uso
4. ✅ **Token Revocation** - Logout individual e em todos dispositivos
5. ✅ **Role-Based Authorization** - Controle de acesso por roles
6. ✅ **Configuração Flexível** - Validades configuráveis via appsettings
7. ✅ **Logging Completo** - Logs detalhados de todas operações
8. ✅ **Código Didático** - Comentários explicativos em português
9. ✅ **Swagger Integrado** - Interface para testar todos endpoints
10. ✅ **Boas Práticas** - Estrutura preparada para produção

Execute o projeto e acesse http://localhost:5000 para testar via Swagger!