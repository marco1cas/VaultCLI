# VaultCLI — Gestor de Contraseñas (C# / .NET)

> Prototipo educativo de un gestor de contraseñas por consola, orientado 
> a ciberseguridad. Implementa análisis de entropía, generación CSPRNG y 
> validación de políticas, sobre una arquitectura POO limpia.

> **Aviso:** este proyecto es **educativo**. No está destinado a 
> proteger contraseñas reales. Ver [LIMITACIONES.md](LIMITACIONES.md) 
> para el análisis completo de gaps de seguridad.

---

## Características Principales

* **Generación Criptográficamente Segura (CSPRNG):** Crea contraseñas aleatorias utilizando `System.Security.Cryptography.RandomNumberGenerator`, evitando la predictibilidad de `System.Random`.
* **Análisis de Entropía y Fortaleza:** Calcula los bits de entropía reales (\(E = L \times \log_2(N)\)) y clasifica la resistencia frente a ataques de fuerza bruta.
* **Validación de Políticas de Seguridad:** Verifica longitud mínima, uso de mayúsculas, minúsculas, números, símbolos y detecta patrones débiles comunes.
* **Gestión de Cuentas en Memoria:** Permite registrar, listar, buscar y eliminar credenciales de forma estructurada aplicando principios de Programación Orientada a Objetos (POO).

---

## 📸 Capturas de Pantalla

### 1. Menú Principal
![Menú Principal](docs/screenshots/menu.png)

### 2. Generador de Contraseñas Seguras (CSPRNG)
![Generar Contraseña](docs/screenshots/generar.png)

### 3. Evaluación de Entropía y Políticas
![Evaluar Contraseña](docs/screenshots/evaluar.png)

---

## Arquitectura del Proyecto

El código fuente sigue el principio de responsabilidad única (SRP), separando la lógica de negocio, el análisis criptográfico y la interfaz de usuario:

```text
VaultCLI/
├── docs/
│   └── screenshots/          # Evidencia visual de ejecución
├── src/
│   └── VaultCLI/
│       ├── Program.cs              # Punto de entrada y menú interactivo CLI
│       ├── Cuenta.cs               # Modelo de datos de cada credencial
│       ├── GestorVault.cs          # Lógica CRUD de administración de cuentas
│       ├── AnalizadorPassword.cs   # Cálculo de entropía, validación y CSPRNG
│       └── VaultCLI.csproj         # Configuración del proyecto .NET
├── LIMITACIONES.md           # Autocrítica técnica y roadmap de seguridad
├── LICENSE                   # Licencia MIT
└── README.md                 # Documentación principal
```

---

## Cómo Ejecutar el Proyecto

### Requisitos Previos
* [.NET SDK 8.0](https://microsoft.com) o superior instalado.
* Git instalado en tu sistema.

### Pasos de Instalación y Uso

1. **Clona el repositorio:**
   ```bash
   git clone https://github.com
   cd VaultCLI
   ```

2. **Ejecuta la aplicación desde la raíz:**
   ```bash
   dotnet run --project src/VaultCLI
   ```

---

## Seguridad y Limitaciones

Este proyecto fue construido para demostrar fundamentos de desarrollo seguro y análisis de contraseñas. Para conocer los vectores de ataque actuales (como falta de persistencia cifrada con AES-256-GCM, derivación de claves con Argon2id y limpieza de memoria `SecureString`), consulta el documento detallado en [LIMITACIONES.md](LIMITACIONES.md).

---

## Licencia

Este proyecto está bajo la **Licencia MIT**. Consulta el archivo [LICENSE](LICENSE) para más detalles.
