# Setup do Front-end Angular com Bootstrap

## 📋 Pré-requisitos

- Node.js 18+ instalado
- Angular CLI instalado: `npm install -g @angular/cli`

## 🚀 Criação do Projeto

### 1. Criar projeto Angular

```bash
cd C:\WorkArea\SistemaGestaoMembros
ng new SistemaGestaoMembros.Web --routing --style=scss
cd SistemaGestaoMembros.Web
```

### 2. Instalar dependências

```bash
npm install bootstrap @popperjs/core
npm install @ng-bootstrap/ng-bootstrap
npm install @fortawesome/fontawesome-free
npm install jwt-decode
```

### 3. Configurar Bootstrap e FontAwesome

Editar `angular.json`:

```json
"styles": [
  "node_modules/bootstrap/dist/css/bootstrap.min.css",
  "node_modules/@fortawesome/fontawesome-free/css/all.min.css",
  "src/styles.scss"
],
"scripts": [
  "node_modules/bootstrap/dist/js/bootstrap.bundle.min.js"
]
```

### 4. Configurar proxy para API

Criar `proxy.conf.json` na raiz:

```json
{
  "/api": {
    "target": "http://localhost:5047",
    "secure": false,
    "changeOrigin": true
  }
}
```

Atualizar `package.json`:

```json
"scripts": {
  "start": "ng serve --proxy-config proxy.conf.json",
  ...
}
```

## 📁 Estrutura do Projeto

```
src/
├── app/
│   ├── core/
│   │   ├── guards/
│   │   │   └── auth.guard.ts
│   │   ├── interceptors/
│   │   │   └── auth.interceptor.ts
│   │   ├── models/
│   │   │   ├── user.model.ts
│   │   │   ├── membro.model.ts
│   │   │   └── audit-log.model.ts
│   │   └── services/
│   │       ├── auth.service.ts
│   │       ├── membro.service.ts
│   │       └── audit.service.ts
│   ├── shared/
│   │   ├── components/
│   │   │   ├── navbar/
│   │   │   └── loading/
│   │   └── pipes/
│   ├── features/
│   │   ├── auth/
│   │   │   ├── login/
│   │   │   ├── register/
│   │   │   └── forgot-password/
│   │   ├── dashboard/
│   │   ├── membros/
│   │   │   ├── list/
│   │   │   ├── create/
│   │   │   └── edit/
│   │   └── audit/
│   └── app.component.ts
└── environments/
    ├── environment.ts
    └── environment.prod.ts
```

## 🎨 Tema Bootstrap Customizado

Criar `src/styles.scss`:

```scss
// Cores customizadas
$primary: #4f46e5;
$secondary: #64748b;
$success: #22c55e;
$danger: #ef4444;
$warning: #f59e0b;
$info: #3b82f6;

// Importar Bootstrap
@import '~bootstrap/scss/bootstrap';

// Estilos globais
body {
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
  background-color: #f8fafc;
}

.card {
  border: none;
  box-shadow: 0 1px 3px 0 rgba(0, 0, 0, 0.1);
  border-radius: 0.5rem;
}

.btn {
  border-radius: 0.375rem;
  padding: 0.5rem 1rem;
  font-weight: 500;
}

.table {
  background-color: white;
}
```

## 🔐 Configuração de Segurança

### Environment

`src/environments/environment.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5047/api'
};
```

## 🏃 Executar o Projeto

```bash
# Desenvolvimento (com proxy)
npm start

# Build para produção
ng build --prod
```

O front-end rodará em: `http://localhost:4200`

## 📝 Próximos Passos

1. Criar estrutura de pastas
2. Implementar serviços de autenticação
3. Criar componentes de UI
4. Configurar rotas e guards
5. Implementar formulários e validações

Todos os arquivos necessários serão fornecidos a seguir!
