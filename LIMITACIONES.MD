```markdown
# Limitaciones conocidas y roadmap

Este proyecto es un **prototipo educativo**. Documento aquí 
conscientemente sus gaps de seguridad para que el lector sepa qué 
NO esperar de él.

##  Gaps de seguridad (vs. gestor real)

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

## Conceptos correctamente aplicados

- Entropía de Shannon (`H = L · log₂(N)`).
- Keyspace (`N^L = 2^H`).
- Fisher–Yates con distribución uniforme (1/n! por permutación).
- Comparación timing-safe de la master password.
- Rate limiting (3 intentos).

## Limitaciones conceptuales del análisis

- `CalcularEntropia` **asume aleatoriedad uniforme**: sobreestima 
  contraseñas predecibles. `"Password1!"` sale ~65 bits, cuando su 
  entropía real por diccionario es ~15 bits.
- `EsSegura` impone reglas de composición que **NIST SP 800-63B 
  desaconseja** (prioriza longitud sobre complejidad). Pendiente para v2.

## Roadmap priorizado

### Nivel 1 — Correcciones base 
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
