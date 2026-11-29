# MiniSiges · Microexperimento de la PI3 (modalidad B)

Experimento del curso **Calidad de Procesos de Software (FIIS-UNAS)**. Se prueba, en pequeño, la mejora PIP-01
propuesta para TSOL: **integrar a `main` solo mediante Pull Request, con un revisor distinto del autor y el work item vinculado**.

- **Tanda A (sin la mejora):** se trabaja como hoy en TSOL: push directo a `main`, sin PR ni reglas.
- **Tanda B (con la mejora):** `main` protegida; cada cambio entra por PR revisada y vinculada a su issue.

Las dos tandas usan **tareas comparables** (10 pares de igual tipo y tamaño, sorteados) y **la misma duración (2 horas)**.
Los datos son del equipo del curso, **no de TSOL**.

> Tarjetas y asignación: [`docs/TAREAS.md`](docs/TAREAS.md). Cada integrante tiene 2 tareas en A y 2 en B.

---

## 0. Preparación (coordinador · ~30 min, antes de la tanda A)

1. Crear en GitHub un repositorio **público** vacío llamado `MiniSiges` (público, porque la protección de ramas es gratis en repos públicos).
2. Subir esta carpeta:
   ```bash
   git init -b main
   git add .
   git commit -m "Proyecto base del experimento"
   git remote add origin https://github.com/USUARIO/MiniSiges.git
   git push -u origin main
   ```
3. Crear los 20 issues (uno por tarea) **antes de cualquier PR**, para que T01 = #1 … T20 = #20:
   `powershell -ExecutionPolicy Bypass -File experimento/crear_issues.ps1` (requiere GitHub CLI con `gh auth login`).
   Si no tienen GitHub CLI, el asistente puede crearlos si se le da acceso al repositorio.
4. *Settings → Collaborators*: invitar a los otros 4 integrantes con permiso **Write**.
5. Cada integrante clona el repo y comprueba que compila: `dotnet run --project pruebas/MiniSiges.Pruebas` (todo debe salir `PEND`).
   Requiere .NET SDK 8 o superior.
6. **No activar ninguna protección de rama todavía.**

## Regla de medición para las dos tandas

- Al **empezar** cada tarea, comenta **`/inicio`** en su issue. Es la única marca manual y es obligatoria.
- Trabaja solo dentro de la ventana de 2 horas que anuncie el coordinador.
- Modifica solo el archivo de tu tarea (`src/MiniSiges/Tareas/Txx_*.cs`). No toques `Modelos.cs` ni las pruebas.
- Antes de integrar, corre las pruebas visibles de tu tarea: `dotnet run --project pruebas/MiniSiges.Pruebas -- Txx`.
  Ojo: solo prueban el caso básico. **Al cierre, QA correrá una batería más completa con todas las reglas de la tarjeta.**

## 1. Tanda A · sin la mejora (2 h)

Trabajen como hoy en TSOL:

```bash
git pull
# ... implementar la tarea ...
dotnet run --project pruebas/MiniSiges.Pruebas -- T02
git add . && git commit -m "lo que quieras"
git push            # directo a main; si te rechaza: git pull --rebase && git push
```

- Sin PR, sin revisión, sin reglas de mensaje de commit.
- Cada uno trabaja solo. No se revisan entre ustedes.
- Al cumplirse las 2 h, el coordinador anota la **hora exacta de cierre**. Nadie hace push después.

## 2. Activar la mejora (coordinador · ~15 min, entre A y B)

*Settings → Branches → Add branch protection rule* · Branch name pattern: `main`

- [x] Require a pull request before merging → Require approvals: **1** → Dismiss stale approvals when new commits are pushed
- [x] Require status checks to pass before merging → buscar y marcar **`work-item`**
  (aparece después de que corra una vez: abre una PR de prueba desde una rama `config` con el texto `Closes #1`, espera el check y **ciérrala sin hacer merge**)
- [x] Require conversation resolution before merging
- [x] **Do not allow bypassing the above settings**

**Toma captura de la regla activada (evidencia de la intervención para el informe).**
Prueba que funciona: un `git push` directo a `main` debe ser rechazado.

## 3. Tanda B · con la mejora (2 h)

```bash
git checkout main && git pull
git checkout -b t01-ruc
# comenta /inicio en el issue, implementa, corre las pruebas visibles
git add . && git commit -m "T01 validar RUC"
git push -u origin t01-ruc
```

1. Abre la PR hacia `main`. La plantilla se carga sola: completa **`Closes #N`** (N = número del issue de tu tarea).
2. Asigna como *Reviewer* a tu revisor (columna "Revisor" en `docs/TAREAS.md`).
3. **Revisor:** revisa en **≤ 15 min** regla por regla de la tarjeta. Por cada regla que no se cumple, deja un comentario que empiece con
   **`DEFECTO:`** (por ejemplo, `DEFECTO: con " 20123456789 " devuelve false; la regla pide ignorar espacios`) y marca *Request changes*.
4. **Autor:** corrige, sube el cambio a la misma rama y responde los comentarios.
5. **Revisor:** cuando todo se cumple, *Approve*.
6. **Autor:** *Squash and merge*.

Al cumplirse las 2 h, el coordinador anota la hora de cierre. Las PR sin merge a esa hora cuentan como no terminadas.

## 4. Al terminar

El coordinador envía al asistente: la URL del repositorio, las horas exactas de inicio y cierre de A y B, y la captura de la regla de protección.
Con eso se calculan los indicadores y se corre la batería QA oculta sobre `main` al cierre de cada tanda.

## Qué se mide

| Indicador | Definición en este experimento |
|---|---|
| Cycle time | `/inicio` en el issue → cambio integrado en `main` (minutos) |
| Lead time | inicio de la tanda (tareas comprometidas) → cambio integrado en `main` |
| Throughput | tareas terminadas / horas de la tanda |
| WIP medio | promedio de tareas iniciadas y no integradas (fotos cada 10 min) |
| Tasa de escape | defectos que llegan a `main` / (defectos detectados en revisión + defectos que llegan a `main`) |
| Predictibilidad | tareas terminadas / tareas comprometidas (10) |
| IND01 | integraciones a `main` mediante PR / integraciones a `main` |
| IND02 | integraciones vinculadas a su issue / integraciones a `main` |
| G1 | mediana del tiempo de ciclo de las PR (creación → merge) |

Una tarea está **terminada** si al cierre su método ya no lanza `NotImplementedException` en `main`.
Un **defecto que llega a main** es un caso de la batería QA oculta que falla en `main` al cierre de la tanda (solo tareas terminadas).
