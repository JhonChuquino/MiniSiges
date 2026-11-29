#!/usr/bin/env python3
"""Métricas A/B del microexperimento MiniSiges (PI3, modalidad B).

Uso:
  metricas.py descargar OWNER/REPO DIR_API          # vuelca issues, comentarios y PR con `gh api`
  metricas.py calcular  CONFIG.json                 # calcula indicadores y genera el Excel

CONFIG.json:
{
 "repo_local": "ruta/al/clon", "api": "DIR_API", "asignacion": "asignacion.json",
 "ventanas": {"A": ["2026-11-29T16:00:00-05:00", "2026-11-29T18:00:00-05:00"], "B": [...]},
 "qa": {"A": "qa_A.json", "B": "qa_B.json"},          # opcional (salida de correr_qa.sh)
 "salida": "Anexo_PI3_microexperimento.xlsx"
}
"""
import json, os, re, statistics, subprocess, sys
from datetime import datetime, timedelta

CIERRE_RE = re.compile(r"(close[sd]?|fix(e[sd])?|resolve[sd]?)\s+#(\d+)", re.I)


def iso(s):
    return datetime.fromisoformat(s.replace("Z", "+00:00"))


def git(repo, *args):
    return subprocess.run(["git", "-C", repo, *args], capture_output=True, text=True, check=True).stdout


# ------------------------------------------------------------------ descarga
def descargar(repo, d):
    os.makedirs(d, exist_ok=True)

    def api(path):
        out = subprocess.run(["gh", "api", "--paginate", "--slurp", path], capture_output=True, text=True, check=True).stdout
        pages = json.loads(out)
        return [x for p in pages for x in (p if isinstance(p, list) else [p])]

    issues = api(f"repos/{repo}/issues?state=all&per_page=100")
    json.dump(issues, open(f"{d}/issues.json", "w"), indent=1)
    json.dump(api(f"repos/{repo}/issues/comments?per_page=100"), open(f"{d}/issue_comments.json", "w"), indent=1)
    prs = api(f"repos/{repo}/pulls?state=all&per_page=100")
    json.dump(prs, open(f"{d}/pulls.json", "w"), indent=1)
    json.dump(api(f"repos/{repo}/pulls/comments?per_page=100"), open(f"{d}/review_comments.json", "w"), indent=1)
    reviews = {}
    for pr in prs:
        reviews[str(pr["number"])] = api(f"repos/{repo}/pulls/{pr['number']}/reviews?per_page=100")
    json.dump(reviews, open(f"{d}/reviews.json", "w"), indent=1)
    print(f"Descargado en {d}: {len(issues)} issues/PR, {len(prs)} PR")


# ------------------------------------------------------------------ cálculo
def calcular(cfg_path):
    cfg = json.load(open(cfg_path))
    base = os.path.dirname(os.path.abspath(cfg_path))
    P = lambda p: p if os.path.isabs(p) else os.path.join(base, p)
    repo, d = P(cfg["repo_local"]), P(cfg["api"])
    asign = json.load(open(P(cfg["asignacion"])))
    ventanas = {k: (iso(v[0]), iso(v[1])) for k, v in cfg["ventanas"].items()}
    L = lambda f: json.load(open(f"{d}/{f}"))
    issues, icom, prs, rcom, reviews = L("issues.json"), L("issue_comments.json"), L("pulls.json"), L("review_comments.json"), L("reviews.json")

    # issue ↔ tarea
    issue_de = {}
    for it in issues:
        if "pull_request" in it:
            continue
        m = re.match(r"(T\d\d)\b", it["title"])
        if m:
            issue_de[m.group(1)] = it["number"]
    tarea_de_issue = {v: k for k, v in issue_de.items()}

    # /inicio por issue
    inicio_issue = {}
    for c in sorted(icom, key=lambda c: c["created_at"]):
        num = int(c["issue_url"].rsplit("/", 1)[1])
        if c["body"].strip().lower().startswith("/inicio") and num not in inicio_issue:
            inicio_issue[num] = iso(c["created_at"])

    pr_por_sha = {p["merge_commit_sha"]: p for p in prs if p.get("merged_at")}

    # commits first-parent de main: sha, fecha committer, autor, mensaje
    log = git(repo, "log", "--first-parent", "main", "--format=%H%x1f%cI%x1f%an%x1f%ae%x1f%s%x1f%b%x1e")
    commits = []
    for rec in log.strip("\x1e\n").split("\x1e"):
        if not rec.strip():
            continue
        sha, fecha, an, ae, s, b = rec.strip("\n").split("\x1f")
        archivos = [f for f in git(repo, "show", "--format=", "--name-only", sha).split("\n") if f]
        commits.append(dict(sha=sha, fecha=iso(fecha), autor=an, email=ae, msg=s + "\n" + b, archivos=archivos))
    commits.sort(key=lambda c: c["fecha"])

    filas_tareas, filas_integ, filas_wip, ind = [], [], [], {}
    for tanda, (t0, t1) in ventanas.items():
        tareas = sorted([t for t, a in asign.items() if a["tanda"] == tanda])
        en_ventana = [c for c in commits if t0 <= c["fecha"] <= t1]
        previos = [c for c in commits if c["fecha"] <= t1]
        snap = previos[-1]["sha"] if previos else None

        # integraciones (commits de main que tocan algún archivo de tarea)
        integ = []
        for c in en_ventana:
            tocadas = [t for t in asign if any(f.endswith(asign[t]["archivo"]) for f in c["archivos"])]
            if not tocadas:
                continue
            pr = pr_por_sha.get(c["sha"])
            texto = (pr["title"] + "\n" + (pr["body"] or "")) if pr else c["msg"]
            refs = {int(m.group(3)) for m in CIERRE_RE.finditer(texto)} if pr else {int(n) for n in re.findall(r"#(\d+)", texto)}
            vinculada = any(n in tarea_de_issue for n in refs)
            quien = (pr["merged_by"]["login"] if pr and pr.get("merged_by") else (pr["user"]["login"] if pr else c["autor"]))
            integ.append(dict(tanda=tanda, sha=c["sha"][:8], fecha=c["fecha"], tareas=",".join(tocadas), via_pr=bool(pr),
                              pr=(pr["number"] if pr else None), vinculada=vinculada, integrador=quien))
        filas_integ += integ

        # tareas
        fin_tarea, ini_tarea = {}, {}
        for t in tareas:
            archivo = "src/MiniSiges/Tareas/" + asign[t]["archivo"]
            toques = [c for c in en_ventana if archivo in c["archivos"]]
            terminada = False
            if snap:
                try:
                    terminada = "NotImplementedException" not in git(repo, "show", f"{snap}:{archivo}")
                except subprocess.CalledProcessError:
                    pass
            fin = toques[-1]["fecha"] if (toques and terminada) else None
            num = issue_de.get(t)
            ini, fuente = inicio_issue.get(num), "/inicio"
            if ini is None:
                # respaldo: primer commit (en cualquier rama/PR) que toca el archivo dentro de la ventana
                fechas = git(repo, "log", "--all", "--format=%aI", f"--since={t0.isoformat()}", f"--until={t1.isoformat()}", "--", archivo).split()
                ini = min(map(iso, fechas)) if fechas else None
                fuente = "1er commit" if ini else "sin dato"
            ini_tarea[t], fin_tarea[t] = ini, fin
            ciclo = (fin - ini).total_seconds() / 60 if (fin and ini) else None
            lead = (fin - t0).total_seconds() / 60 if fin else None
            filas_tareas.append(dict(tanda=tanda, tarea=t, persona=f"P{asign[t]['persona']}", par=asign[t]["par"], issue=num,
                                     inicio=ini, fuente_inicio=fuente, fin=fin, ciclo_min=ciclo, lead_min=lead,
                                     terminada="Sí" if terminada and fin else "No"))

        # WIP: fotos cada 10 min
        t = t0
        while t <= t1:
            wip = sum(1 for x in tareas if ini_tarea[x] and ini_tarea[x] <= t and (fin_tarea[x] is None or fin_tarea[x] > t))
            filas_wip.append(dict(tanda=tanda, hora=t, wip=wip))
            t += timedelta(minutes=10)

        # defectos
        prs_v = [p for p in prs if t0 <= iso(p["created_at"]) <= t1]
        nums_v = {p["number"] for p in prs_v}
        es_def = lambda txt: (txt or "").strip().upper().startswith("DEFECTO")
        internos = sum(es_def(c["body"]) for c in rcom if c.get("pull_request_url") and int(c["pull_request_url"].rsplit("/", 1)[1]) in nums_v)
        internos += sum(es_def(c["body"]) for c in icom if int(c["issue_url"].rsplit("/", 1)[1]) in nums_v)
        internos += sum(es_def(r.get("body")) for n in nums_v for r in reviews.get(str(n), []))
        escapados = None
        qa_path = cfg.get("qa", {}).get(tanda)
        if qa_path and os.path.exists(P(qa_path)):
            qa = json.load(open(P(qa_path)))
            term = {f["tarea"] for f in filas_tareas if f["tanda"] == tanda and f["terminada"] == "Sí"}
            escapados = sum(1 for r in qa if r["tarea"] in term and r["estado"] == "FALLA")
            for f in filas_tareas:
                if f["tanda"] == tanda:
                    f["defectos_escapados"] = sum(1 for r in qa if r["tarea"] == f["tarea"] and r["estado"] == "FALLA") if f["terminada"] == "Sí" else None

        horas = (t1 - t0).total_seconds() / 3600
        ft = [f for f in filas_tareas if f["tanda"] == tanda]
        term = [f for f in ft if f["terminada"] == "Sí"]
        ciclos = [f["ciclo_min"] for f in term if f["ciclo_min"] is not None]
        merged = [p for p in prs if p.get("merged_at") and t0 <= iso(p["merged_at"]) <= t1]
        g1 = [(iso(p["merged_at"]) - iso(p["created_at"])).total_seconds() / 60 for p in merged]
        efectiva = sum(1 for p in merged if any(r["state"] == "APPROVED" and r["user"]["login"] != p["user"]["login"] for r in reviews.get(str(p["number"]), [])))
        wips = [w["wip"] for w in filas_wip if w["tanda"] == tanda]
        conc = None
        if integ:
            cnt = {}
            for i in integ:
                cnt[i["integrador"]] = cnt.get(i["integrador"], 0) + 1
            conc = max(cnt.values()) / len(integ) * 100
        ind[tanda] = dict(
            comprometidas=len(tareas), terminadas=len(term), horas=horas,
            cycle_time_min=statistics.mean(ciclos) if ciclos else None,
            cycle_time_mediana=statistics.median(ciclos) if ciclos else None,
            lead_time_min=statistics.mean([f["lead_min"] for f in term]) if term else None,
            throughput_h=len(term) / horas, wip_medio=statistics.mean(wips) if wips else None,
            defectos_internos=internos, defectos_escapados=escapados,
            tasa_escape=(escapados / (internos + escapados) * 100 if escapados is not None and internos + escapados > 0 else (0.0 if escapados == 0 else None)),
            predictibilidad=len(term) / len(tareas) * 100,
            integraciones=len(integ), ind01=(sum(i["via_pr"] for i in integ) / len(integ) * 100 if integ else None),
            ind02=(sum(i["vinculada"] for i in integ) / len(integ) * 100 if integ else None),
            ind03_concentracion=conc, prs_merged=len(merged),
            g1_mediana_pr_min=statistics.median(g1) if g1 else None,
            revision_efectiva=(efectiva / len(merged) * 100 if merged else None),
            push_directos=sum(1 for i in integ if not i["via_pr"]))

    json.dump(ind, open(P(cfg.get("resumen", "resumen_indicadores.json")), "w"), indent=1, default=str)
    exportar_excel(P(cfg.get("salida", "Anexo_PI3_microexperimento.xlsx")), filas_tareas, filas_integ, filas_wip, ind, ventanas)
    for k, v in ind.items():
        print(k, json.dumps({a: (round(b, 2) if isinstance(b, float) else b) for a, b in v.items()}, ensure_ascii=False))


def exportar_excel(path, tareas, integ, wip, ind, ventanas):
    from openpyxl import Workbook
    from openpyxl.styles import Font, PatternFill, Alignment
    from openpyxl.utils import get_column_letter
    wb = Workbook()
    H = Font(bold=True, color="FFFFFF"); F = PatternFill("solid", fgColor="1F4E78")
    fmt = lambda x: x.astimezone().replace(tzinfo=None) if isinstance(x, datetime) else x

    def hoja(ws, cols, filas, anchos=None):
        ws.append(cols)
        for c in ws[1]:
            c.font, c.fill, c.alignment = H, F, Alignment(horizontal="center", wrap_text=True)
        for f in filas:
            ws.append([fmt(f.get(c)) for c in cols])
        for i, c in enumerate(cols, 1):
            ws.column_dimensions[get_column_letter(i)].width = (anchos or {}).get(c, 14)
            for cell in ws[get_column_letter(i)][1:]:
                if isinstance(cell.value, datetime):
                    cell.number_format = "dd/mm/yyyy hh:mm"
                elif isinstance(cell.value, float):
                    cell.number_format = "0.0"
        ws.freeze_panes = "A2"

    ws = wb.active; ws.title = "Tareas"
    ct = ["tanda", "tarea", "persona", "par", "issue", "inicio", "fuente_inicio", "fin", "ciclo_min", "lead_min", "terminada", "defectos_escapados"]
    hoja(ws, ct, sorted(tareas, key=lambda f: (f["tanda"], f["tarea"])), {"inicio": 17, "fin": 17})
    hoja(wb.create_sheet("Integraciones"), ["tanda", "sha", "fecha", "tareas", "via_pr", "pr", "vinculada", "integrador"], integ, {"fecha": 17})
    hoja(wb.create_sheet("WIP"), ["tanda", "hora", "wip"], wip, {"hora": 17})

    # Indicadores con fórmulas sobre las hojas (reproducibles)
    wi = wb.create_sheet("Indicadores", 0)
    n = len(tareas) + 1; ni = len(integ) + 1; nw = len(wip) + 1
    rT = lambda col: f"Tareas!${col}$2:${col}${n}"
    rI = lambda col: f"Integraciones!${col}$2:${col}${ni}"
    rW = lambda col: f"WIP!${col}$2:${col}${nw}"
    wi.append(["Indicador", "Tanda A", "Tanda B", "Cambio relativo", "Diferencia (pp)", "Fórmula"])
    for c in wi[1]:
        c.font, c.fill = H, F
    def fila(nombre, fA, fB, rel=True, pp=False, formula=""):
        r = wi.max_row + 1
        wi.append([nombre, fA("A"), fB("B") if fB else fA("B"),
                   f"=IFERROR((C{r}-B{r})/B{r},\"—\")" if rel else None,
                   f"=C{r}-B{r}" if pp else None, formula])
    hrs = {k: (v[1] - v[0]).total_seconds() / 3600 for k, v in ventanas.items()}
    fila("Tareas comprometidas", lambda t: f'=COUNTIF({rT("A")},"{t}")', None, rel=False)
    fila("Tareas terminadas", lambda t: f'=COUNTIFS({rT("A")},"{t}",{rT("K")},"Sí")', None, rel=False)
    fila("Cycle time medio (min)", lambda t: f'=IFERROR(AVERAGEIFS({rT("I")},{rT("A")},"{t}",{rT("K")},"Sí"),"—")', None, formula="Σ(/inicio → integración) / terminadas")
    fila("Lead time medio (min)", lambda t: f'=IFERROR(AVERAGEIFS({rT("J")},{rT("A")},"{t}",{rT("K")},"Sí"),"—")', None, formula="Σ(inicio de tanda → integración) / terminadas")
    fila("Throughput (tareas/hora)", lambda t: f'=COUNTIFS({rT("A")},"{t}",{rT("K")},"Sí")/{hrs[t]}', None, formula="Terminadas / horas de la tanda")
    fila("WIP medio", lambda t: f'=IFERROR(AVERAGEIF({rW("A")},"{t}",{rW("C")}),"—")', None, formula="Σ fotos cada 10 min / nº de fotos")
    fila("Defectos detectados en revisión", lambda t: ind[t]["defectos_internos"], None, rel=False, formula="Comentarios 'DEFECTO:' en las PR")
    fila("Defectos escapados a main", lambda t: f'=SUMIFS({rT("L")},{rT("A")},"{t}")', None, rel=False, formula="Casos QA oculta que fallan en main al cierre")
    r = wi.max_row + 1
    wi.append(["Tasa de escape (%)", f"=IFERROR(B{r-1}/(B{r-2}+B{r-1})*100,\"—\")", f"=IFERROR(C{r-1}/(C{r-2}+C{r-1})*100,\"—\")",
               f"=IFERROR((C{r}-B{r})/B{r},\"—\")", f"=IFERROR(C{r}-B{r},\"—\")", "Escapados / (revisión + escapados) × 100"])
    r = wi.max_row + 1
    wi.append(["Predictibilidad (%)", "=B3/B2*100", "=C3/C2*100", f"=(C{r}-B{r})/B{r}", f"=C{r}-B{r}", "Terminadas / comprometidas × 100"])
    fila("IND01 Integraciones vía PR (%)", lambda t: f'=IFERROR(COUNTIFS({rI("A")},"{t}",{rI("E")},TRUE)/COUNTIF({rI("A")},"{t}")*100,"—")', None, rel=False, pp=True, formula="PR mergeadas / integraciones a main")
    fila("IND02 Integraciones con issue (%)", lambda t: f'=IFERROR(COUNTIFS({rI("A")},"{t}",{rI("G")},TRUE)/COUNTIF({rI("A")},"{t}")*100,"—")', None, rel=False, pp=True, formula="Integraciones vinculadas a su issue / integraciones")
    fila("IND03 Concentración de la integración (%)", lambda t: ind[t]["ind03_concentracion"], None, rel=False, pp=True, formula="Integraciones del integrador más frecuente / total")
    fila("G1 Mediana tiempo de PR (min)", lambda t: ind[t]["g1_mediana_pr_min"], None, rel=False, formula="Mediana(merge − creación)")
    fila("Revisión efectiva (%)", lambda t: ind[t]["revision_efectiva"], None, rel=False, formula="PR aprobadas por alguien distinto del autor / PR mergeadas")
    for row in wi.iter_rows(min_row=2):
        for c in row[1:5]:
            c.number_format = "0.0"
        row[3].number_format = "0.0%"
    for col, w in zip("ABCDEF", (36, 12, 12, 15, 15, 46)):
        wi.column_dimensions[col].width = w
    wi.append([])
    wi.append(["Ventanas: " + " · ".join(f"{k}: {v[0]:%d/%m %H:%M}–{v[1]:%H:%M}" for k, v in ventanas.items()) + ". Datos del microexperimento del curso (modalidad B), no de TSOL."])
    wb.save(path)
    print("Excel:", path)


if __name__ == "__main__":
    if len(sys.argv) >= 2 and sys.argv[1] == "descargar":
        descargar(sys.argv[2], sys.argv[3])
    elif len(sys.argv) >= 2 and sys.argv[1] == "calcular":
        calcular(sys.argv[2])
    else:
        print(__doc__)
