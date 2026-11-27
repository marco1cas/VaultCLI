# VaultCLI — Gestor de Contraseñas (C# / .NET)

> Prototipo educativo de un gestor de contraseñas por consola, orientado 
> a ciberseguridad. Implementa análisis de entropía, generación CSPRNG y 
> validación de políticas, sobre una arquitectura POO limpia.

> **Aviso:** este proyecto es **educativo**. No está destinado a 
> proteger contraseñas reales. Ver [LIMITACIONES.md](LIMITACIONES.md) 
> para el análisis completo de gaps de seguridad.

---

## 📸 Capturas

| Menú principal | Generador | Analizador |
|---|---|---|
| ![menu](docs/screenshots/menu.png) | ![gen](docs/screenshots/generar.png) | ![eval](docs/screenshots/evaluar.png) |

---

## Funcionalidades

- **Autenticación** con master password (3 intentos, comparación 
  *constant-time*).
- **Generador de contraseñas** criptográficamente seguras 
  (`RandomNumberGenerator`), con garantía de las 4 categorías y mezcla 
  Fisher–Yates.
- **Análisis de fortaleza** por puntuación y **entropía de Shannon** 
  (`H = L · log₂(N)`).
-  **CRUD de cuentas** (servicio + usuario + contraseña) en memoria.
-  **UI de consola** con semáforo de seguridad por colores.

---

## Conceptos técnicos aplicados

| Concepto | Dónde | Referencia |
|---|---|---|
| Entropía de Shannon | `AnalizadorPassword.CalcularEntropia` | Teoría de la información (Shannon, 1948) |
| CSPRNG | `GenerarContrasenaSegura` | `System.Security.Cryptography.RandomNumberGenerator` |
| Fisher–Yates shuffle | `MezclarString` | Algoritmo de mezcla uniforme (Knuth) |
| Timing-safe comparison | `GestorVault.Autenticar` | `CryptographicOperations.FixedTimeEquals` |
| Rate limiting | `MAX_INTENTOS = 3` | Mitigación básica de fuerza bruta |

---

## Arquitectura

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

## Cómo ejecutarlo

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

## Roadmap (v2)

Ver [LIMITACIONES.md](LIMITACIONES.md) para el detalle. Resumen:

- [ ] Cifrado en reposo con **AES-256-GCM**.
- [ ] Derivación de clave con **PBKDF2** (600k iteraciones, OWASP 2023).
- [ ] Persistencia cifrada en archivo `.vault`.
- [ ] Comprobación de contraseñas filtradas vía **HIBP** (k-anonymity).
- [ ] Alineación completa con **NIST SP 800-63B**.
- [ ] Tests unitarios con xUnit.

---

## Licencia

MIT — ver [LICENSE](LICENSE).
