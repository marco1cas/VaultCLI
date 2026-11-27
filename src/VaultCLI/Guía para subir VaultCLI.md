# 🚀 Guía para subir VaultCLI a GitHub con Prompt A

Buena elección. Para un proyecto personal en GitHub, **Prompt A + un buen README** es exactamente el punto óptimo: arreglas lo que un reclutador o evaluador miraría primero, sin meterte en 2 semanas de cifrado que no vas a poder defender línea por línea.

Te doy el plan completo en 5 pasos, con los archivos que necesitas crear.

---

## 📁 Paso 1 — Estructura de carpetas para el repo

Reorganiza tu solución así antes de subir:

```
VaultCLI/
├── .gitignore
├── LICENSE
├── README.md                    ← el archivo más importante
├── LIMITACIONES.md              ← tu autocrítica (te da puntos)
├── src/
│   └── VaultCLI/
│       ├── VaultCLI.csproj
│       ├── Program.cs
│       ├── Cuenta.cs
│       ├── GestorVault.cs
│       └── AnalizadorPassword.cs
└── docs/
    └── screenshots/
        ├── menu.png
        ├── generar.png
        └── evaluar.png
```

**Por qué `src/`:** es el estándar de facto en repos .NET. Un reclutador lo reconoce al instante y sabe dónde mirar.

**Por qué `docs/screenshots/`:** un README con capturas se lee 10× más. Saca 3–4 capturas de la consola en colores (menú, generador, evaluador con contraseña débil y fuerte).

---

## 📄 Paso 2 — `.gitignore` (cópialo tal cual)

```gitignore
# .NET
bin/
obj/
*.user
*.suo
.vs/
.vscode/

# Archivos de vault (¡críticos! no subir bóvedas reales)
*.vault
*.vault.bak

# OS
.DS_Store
Thumbs.db

# Rider / VS
.idea/
*.DotSettings.user
```

> ⚠️ **El `*.vault` es lo más importante de esta lista.** Si algún día tu proyecto genera bóvedas reales y las subes por accidente, quemas tu seguridad. Añadirlo desde el día 1 es criterio de ciberseguridad.

---

## 📄 Paso 3 — `LICENSE`

Para un proyecto de portfolio personal, la elección estándar es **MIT**. Es la más permisiva y la que más se usa en proyectos educativos / de aprendizaje.

Crea un archivo `LICENSE` con el texto de MIT y tu nombre. Puedes generarlo automáticamente en GitHub cuando creas el repo (opción "Choose a license" → MIT). Es un clic y evita el copy-paste manual.

**Alternativas por si las prefieres:**
- **MIT** → permisiva, cualquiera puede usar tu código (recomendada).
- **Apache 2.0** → igual de permisiva pero con cláusula explícita de patentes (útil si algún día metes criptografía real).
- **GPL v3** → copyleft, obliga a que los derivados sean open source. **No recomendada** para portfolio personal: reduce el interés de reclutadores.

---

## 📘 Paso 4 — `README.md` (el archivo que decide si te contactan)

Esta es la pieza que más importa. Un README malo hace que no lean el código. Uno bueno hace que te pregunten en entrevistas. Estructura recomendada:

```markdown
# 🔐 VaultCLI — Gestor de Contraseñas (C# / .NET)

> Prototipo educativo de un gestor de contraseñas por consola, orientado 
> a ciberseguridad. Implementa análisis de entropía, generación CSPRNG y 
> validación de políticas, sobre una arquitectura POO limpia.

> ⚠️ **Aviso:** este proyecto es **educativo**. No está destinado a 
> proteger contraseñas reales. Ver [LIMITACIONES.md](LIMITACIONES.md) 
> para el análisis completo de gaps de seguridad.

---

## 📸 Capturas

| Menú principal | Generador | Analizador |
|---|---|---|
| ![menu](docs/screenshots/menu.png) | ![gen](docs/screenshots/generar.png) | ![eval](docs/screenshots/evaluar.png) |

---

## ✨ Funcionalidades

- 🔑 **Autenticación** con master password (3 intentos, comparación 
  *constant-time*).
- 🎲 **Generador de contraseñas** criptográficamente seguras 
  (`RandomNumberGenerator`), con garantía de las 4 categorías y mezcla 
  Fisher–Yates.
- 📊 **Análisis de fortaleza** por puntuación y **entropía de Shannon** 
  (`H = L · log₂(N)`).
- 🗂️ **CRUD de cuentas** (servicio + usuario + contraseña) en memoria.
- 🎨 **UI de consola** con semáforo de seguridad por colores.

---

## 🧠 Conceptos técnicos aplicados

| Concepto | Dónde | Referencia |
|---|---|---|
| Entropía de Shannon | `AnalizadorPassword.CalcularEntropia` | Teoría de la información (Shannon, 1948) |
| CSPRNG | `GenerarContrasenaSegura` | `System.Security.Cryptography.RandomNumberGenerator` |
| Fisher–Yates shuffle | `MezclarString` | Algoritmo de mezcla uniforme (Knuth) |
| Timing-safe comparison | `GestorVault.Autenticar` | `CryptographicOperations.FixedTimeEquals` |
| Rate limiting | `MAX_INTENTOS = 3` | Mitigación básica de fuerza bruta |

---

## 🏗️ Arquitectura

```
Program.cs              → Vista / UI de consola
GestorVault.cs          → Lógica de negocio (auth + CRUD)
Cuenta.cs               → Modelo / Entidad
AnalizadorPassword.cs   → Utilidad estática (entropía, generación, validación)
```

Principios POO aplicados:
- **Encapsulamiento** — `Cuenta` con atributos privados y propiedades.
- **Abstracción** — `AnalizadorPassword` oculta los algoritmos.
- **Polimorfismo** — `Cuenta.ToString()` sobrescrito.
- **Composición** — `GestorVault` contiene `List<Cuenta>`.
- **Encapsulamiento defensivo** — `ObtenerTodasLasCuentas()` devuelve copia.

---

## 🚀 Cómo ejecutarlo

### Requisitos
- .NET 6 SDK o superior ([descargar](https://dotnet.microsoft.com/download))

### Pasos
```bash
git clone https://github.com/TU_USUARIO/VaultCLI.git
cd VaultCLI/src/VaultCLI
dotnet run
```

Master password por defecto: `Admin123!` (cámbiala en `GestorVault.cs`).

---

## 🗺️ Roadmap (v2)

Ver [LIMITACIONES.md](LIMITACIONES.md) para el detalle. Resumen:

- [ ] Cifrado en reposo con **AES-256-GCM**.
- [ ] Derivación de clave con **PBKDF2** (600k iteraciones, OWASP 2023).
- [ ] Persistencia cifrada en archivo `.vault`.
- [ ] Comprobación de contraseñas filtradas vía **HIBP** (k-anonymity).
- [ ] Alineación completa con **NIST SP 800-63B**.
- [ ] Tests unitarios con xUnit.

---

## 📄 Licencia

MIT — ver [LICENSE](LICENSE).
```

Ese README ya te posiciona como alguien que entiende el proyecto, no solo que lo programó.

---

## 📕 Paso 5 — `LIMITACIONES.md` (el diferenciador)

Este archivo es lo que separa un proyecto de clase de un proyecto de portfolio serio. Un reclutador que ve autocrítica estructurada **te contacta**; uno que ve "TODO perfecto" desconfía.

Estructura sugerida:

```markdown
# Limitaciones conocidas y roadmap

Este proyecto es un **prototipo educativo**. Documento aquí 
conscientemente sus gaps de seguridad para que el lector sepa qué 
NO esperar de él.

## 🔴 Gaps de seguridad (vs. gestor real)

| Área | VaultCLI | Gestor real |
|---|---|---|
| Cifrado en reposo | ❌ En memoria, texto plano | AES-256-GCM |
| Derivación de clave | ❌ No aplica | PBKDF2 / Argon2id |
| Almacenamiento | ❌ Se pierde al cerrar | SQLite cifrado |
| CSPRNG | ✅ `RandomNumberGenerator` | CSPRNG del SO |
| Comparación master | ✅ `FixedTimeEquals` | Hash + constant-time |
| Comprobación filtraciones | ❌ No implementada | HIBP / k-anonymity |
| Alineación NIST 800-63B | ⚠️ Parcial | Completa |
| 2FA | ❌ No | FIDO2 / TOTP |
| Auditoría de contraseñas | ❌ No | Reutilización, antigüedad, HIBP |

## 🟢 Conceptos correctamente aplicados

- Entropía de Shannon (`H = L · log₂(N)`).
- Keyspace (`N^L = 2^H`).
- Fisher–Yates con distribución uniforme (1/n! por permutación).
- Comparación timing-safe de la master password.
- Rate limiting (3 intentos).

## ⚠️ Limitaciones conceptuales del análisis

- `CalcularEntropia` **asume aleatoriedad uniforme**: sobreestima 
  contraseñas predecibles. `"Password1!"` sale ~65 bits, cuando su 
  entropía real por diccionario es ~15 bits.
- `EsSegura` impone reglas de composición que **NIST SP 800-63B 
  desaconseja** (prioriza longitud sobre complejidad). Pendiente para v2.

## 🗺️ Roadmap priorizado

### Nivel 1 — Correcciones base ✅
- [x] Enum `Fortaleza` en vez de strings mágicos.
- [x] `RandomNumberGenerator` en vez de `System.Random`.
- [x] `FixedTimeEquals` en autenticación.
- [x] Política de contraseñas unificada.

### Nivel 2 — Alineación con estándares
- [ ] Comprobación HIBP vía k-anonymity.
- [ ] Política NIST SP 800-63B (longitud ≥ 12, sin composición).
- [ ] Tests unitarios (xUnit).

### Nivel 3 — Criptografía real (fuera de alcance educativo)
- [ ] PBKDF2 600k iteraciones.
- [ ] AES-256-GCM + persistencia cifrada.
- [ ] Gestión de clave en memoria (`SecureString`, `ZeroMemory`).
- [ ] 2FA (TOTP).
```

---

## 🎯 Paso 6 — Flujo de Git limpio

Para que el historial de commits **se vea profesional** (importante: un reclutador mira `git log`):

```bash
cd VaultCLI

# Inicialización
git init
git add .gitignore LICENSE README.md
git commit -m "chore: inicializar repositorio con estructura base"

# Código actual (con bugs)
git add src/
git commit -m "feat: versión inicial del gestor (v1, en memoria)"

# Aplicas el Prompt A (con IA o a mano)
# ... editas los 4 archivos ...

# Verificas
dotnet build
dotnet run   # prueba rápida

git add src/
git commit -m "fix(security): correcciones Nivel 1

- Enum Fortaleza sustituye strings mágicos (bug de color rojo)
- RandomNumberGenerator sustituye System.Random (CSPRNG)
- FixedTimeEquals en comparación de master password
- Política de contraseñas unificada en CumplePolitica"

# Añades documentación
git add README.md LIMITACIONES.md
git commit -m "docs: añadir README, LIMITACIONES y roadmap v2"

# Subes
git remote add origin https://github.com/TU_USUARIO/VaultCLI.git
git branch -M main
git push -u origin main
```

**Convención de commits** que verás en proyectos serios: `feat:`, `fix:`, `docs:`, `refactor:`, `test:`, `chore:`. Aprendértela es gratis y suma.

---

## ✅ Checklist antes del push

- [ ] **`dotnet build` compila sin warnings** (o con warnings justificados).
- [ ] **`dotnet run` funciona** end-to-end: autenticas, generas, evalúas, listas, sales.
- [ ] El bug del color rojo está arreglado (contraseña débil → **rojo** + recomendación).
- [ ] `GenerarContrasenaSegura` usa `RandomNumberGenerator` (verificable en código).
- [ ] **Buscas `new Random()` en todo el repo** → no debe aparecer.
- [ ] No hay **contraseñas reales** en el código, commits o screenshots.
- [ ] `.gitignore` incluye `*.vault`.
- [ ] README tiene capturas que **se ven bien** (no pixeladas, fondo oscuro legible).
- [ ] `LIMITACIONES.md` no miente: lo que dice que está, está; lo que dice que falta, falta.
- [ ] El repo tiene **descripción y topics** en GitHub (Settings → Topics): `csharp`, `dotnet`, `security`, `password-manager`, `cybersecurity`, `console-app`, `educational`.

---

## 💡 Dos consejos finales para el repo

### 1. Fija el repo, no lo abandones
Un repo personal con un último commit de hace 8 meses dice "abandoné". Añade un issue abierto tú mismo tipo *"v2: añadir cifrado AES-GCM"* con el detalle del roadmap. Un repo con **issues abiertos propios** transmite que el proyecto está vivo y que sabes usar GitHub como herramienta, no solo como backup.

### 2. Enlaza desde tu perfil y CV
Añade al `README` de tu perfil de GitHub (el especial, `github.com/TU_USUARIO/TU_USUARIO`) una sección "Proyectos destacados" con una línea tipo:

> **[VaultCLI](https://github.com/TU_USUARIO/VaultCLI)** — Gestor de contraseñas educativo en C#. Entropía de Shannon, CSPRNG, arquitectura POO. [Ver limitaciones conocidas](https://github.com/TU_USUARIO/VaultCLI/blob/main/LIMITACIONES.md).

El enlace a `LIMITACIONES.md` en la descripción del proyecto es **el detalle que hace que un reclutador de ciberseguridad pare y lea**. Es una señal de madurez profesional que muy pocos juniors muestran.

---

## 🎁 ¿Quieres que te lo deje todo listo?

Puedo prepararte en el siguiente mensaje, copiado y listo para pegar:

1. **El `README.md` completo** con tu nombre y estructura real.
2. **El `LIMITACIONES.md` completo**, ya con los ticks de Nivel 1 marcados (asumiendo que aplicas el Prompt A).
3. **El `.gitignore`** exacto para tu caso.
4. **Los comandos de git** adaptados a tu flujo, en orden.

Dime **tu nombre de usuario de GitHub** (o un placeholder tipo `TU_USUARIO`) y **el nombre final del repo** (¿`VaultCLI`? ¿`vault-cli`? ¿`GestorContrasenas`?) y te lo dejo listo para copiar-pegar.
