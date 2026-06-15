# Consumo rapido de la API

1. Registrar cliente:

```http
POST /api/auth/register
Content-Type: application/json

{
  "fullName": "Maria Lopez",
  "document": "1002003004",
  "email": "maria@example.com",
  "phone": "3001112233",
  "address": "Cra 40 # 20-10",
  "age": 30,
  "password": "Cliente123*"
}
```

2. Iniciar sesion:

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "maria@example.com",
  "password": "Cliente123*"
}
```

3. Usar el token:

```http
Authorization: Bearer TOKEN
```

4. Crear venta:

```http
POST /api/sales
Authorization: Bearer TOKEN
Content-Type: application/json

{
  "customerId": 1,
  "items": [
    { "productId": 1, "quantity": 2 }
  ]
}
```
