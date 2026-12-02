#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
resolver_cena_unity.py

Resolve conflitos de `git stash pop` (ou pull) em cenas .unity (YAML) MANTENDO OS DOIS LADOS:
  - tudo o que veio do upstream ("Updated upstream") fica;
  - tudo o que e seu ("Stashed changes") fica;
  - listas (m_Children / m_Component) sao unidas;
  - IDs repetidos para objetos diferentes sao renumerados;
  - objetos "orfaos" ou quebrados do SEU lado sao descartados (e listados no relatorio).

Uso:
    python resolver_cena_unity.py caminho/da/Cena.unity
    python resolver_cena_unity.py caminho/da/Cena.unity --meu-lado-primeiro   # git merge/pull normal
    python resolver_cena_unity.py caminho/da/Cena.unity --dry-run             # so mostra o relatorio

O arquivo original e copiado para a pasta temporaria do sistema antes de ser sobrescrito.
"""
import os
import re
import shutil
import sys
import tempfile

HDR = re.compile(r'^--- !u!(\d+) &(-?\d+)( stripped)?$')
REF = re.compile(r'\{fileID: (-?\d+)\}')
CHILD = re.compile(r'^  - \{fileID: (-?\d+)\}$')
COMP = re.compile(r'^  - component: \{fileID: (-?\d+)\}$')
GOREF = re.compile(r'^  m_GameObject: \{fileID: (-?\d+)\}$')
FATHER = re.compile(r'^  m_Father: \{fileID: (-?\d+)\}$')
SCRIPT = re.compile(r'^  m_Script: \{fileID: \d+, guid: ([0-9a-f]+), type: 3\}$')
NAME = re.compile(r'^  m_Name: (.*)$')

LIST_RX = {'m_Children:': CHILD, 'm_Component:': COMP}
LIST_FMT = {'m_Children:': '  - {fileID: %d}', 'm_Component:': '  - component: {fileID: %d}'}
TRANSFORMS = (4, 224)


# ----------------------------------------------------------------------------
# 1) separar os lados do conflito
# ----------------------------------------------------------------------------
def split_conflicts(lines):
    segs, common, i, n = [], [], 0, len(lines)
    first_label = None
    while i < n:
        line = lines[i]
        if line.startswith('<<<<<<< '):
            if first_label is None:
                first_label = line[8:].strip()
            if common:
                segs.append(('c', common))
                common = []
            a, b = [], []
            i += 1
            while i < n and not lines[i].startswith('=======') and not lines[i].startswith('|||||||'):
                a.append(lines[i])
                i += 1
            if i < n and lines[i].startswith('|||||||'):          # estilo diff3: ignora a base
                while i < n and not lines[i].startswith('======='):
                    i += 1
            if i >= n:
                raise ValueError('marcador "=======" nao encontrado (arquivo cortado?)')
            i += 1
            while i < n and not lines[i].startswith('>>>>>>> '):
                b.append(lines[i])
                i += 1
            if i >= n:
                raise ValueError('marcador ">>>>>>>" nao encontrado (arquivo cortado?)')
            i += 1
            segs.append(('x', a, b))
        else:
            common.append(line)
            i += 1
    if common:
        segs.append(('c', common))
    return segs, first_label


def build_side(segs, pick):
    out = []
    for s in segs:
        if s[0] == 'c':
            out.extend(s[1])
        else:
            out.extend(s[1] if pick == 0 else s[2])
    return out


# ----------------------------------------------------------------------------
# 2) objetos
# ----------------------------------------------------------------------------
def parse(lines):
    pre, found, cur = [], [], None
    for line in lines:
        m = HDR.match(line)
        if m:
            cur = {'id': int(m.group(2)), 'type': int(m.group(1)), 'stripped': bool(m.group(3)), 'lines': [line]}
            found.append(cur)
        elif cur is None:
            pre.append(line)
        else:
            cur['lines'].append(line)
    objs = {}
    for o in found:                                   # ID repetido dentro do mesmo lado: fica o trecho maior
        oid = o['id']
        if oid in objs:
            print('AVISO: ID %d aparece duas vezes no mesmo lado; mantendo o trecho mais completo.' % oid)
            if len(o['lines']) <= len(objs[oid]['lines']):
                continue
        objs[oid] = {'type': o['type'], 'stripped': o['stripped'], 'lines': o['lines']}
    return pre, objs


def wellformed(o):
    if o['stripped']:
        return True
    txt = '\n'.join(o['lines'])
    t = o['type']
    if t == 1:
        return all(k in txt for k in ('m_Component:', 'm_Name:', 'm_IsActive:'))
    if t == 224:
        return 'm_Pivot:' in txt
    if t == 222:
        return 'm_CullTransparentMesh:' in txt
    if t == 114:
        return 'm_Script:' in txt
    return True


def first_match(o, rx):
    for l in o['lines']:
        m = rx.match(l)
        if m:
            return m.group(1)
    return None


def go_name(o):
    for l in o['lines']:
        m = NAME.match(l)
        if m:
            return m.group(1).strip().strip('"')
    return '?'


def split_lists(o):
    keys = {}
    if o['type'] in TRANSFORMS:
        keys['m_Children:'] = CHILD
    if o['type'] == 1:
        keys['m_Component:'] = COMP
    lines, out, lists, i = o['lines'], [], {}, 0
    while i < len(lines):
        l = lines[i]
        done = False
        for k, rx in keys.items():
            if l == '  ' + k + ' []':
                lists[k] = []
                out.append('@@' + k + '@@')
                i += 1
                done = True
                break
            if l == '  ' + k:
                items, j = [], i + 1
                while j < len(lines):
                    m = rx.match(lines[j])
                    if not m:
                        break
                    items.append(int(m.group(1)))
                    j += 1
                lists[k] = items
                out.append('@@' + k + '@@')
                i = j
                done = True
                break
        if not done:
            out.append(l)
            i += 1
    return out, lists


def join_lists(skel, lists):
    out = []
    for l in skel:
        if l.startswith('@@') and l.endswith('@@'):
            k = l[2:-2]
            items = lists.get(k, [])
            if not items:
                out.append('  ' + k + ' []')
            else:
                out.append('  ' + k)
                out.extend(LIST_FMT[k] % x for x in items)
        else:
            out.append(l)
    return out


def is_subseq(a, b):
    it = iter(b)
    return all(x in it for x in a)


def collides(a, b):
    if a['type'] != b['type']:
        return True
    if a['type'] == 114:
        ga, gb = first_match(a, SCRIPT), first_match(b, SCRIPT)
        if ga and gb and ga != gb:
            return True
    return False


def merge_obj(oid, a, b, notes):
    """a = lado upstream, b = lado seu. Devolve o objeto unido."""
    if a['lines'] == b['lines']:
        return a
    wa, wb = wellformed(a), wellformed(b)
    if wa and not wb:
        return a
    if wb and not wa:
        return b
    sa, la = split_lists(a)
    sb, lb = split_lists(b)
    merged = {}
    for k in list(la) + [k for k in lb if k not in la]:
        x = list(la.get(k, []))
        seen = set(x)
        for y in lb.get(k, []):
            if y not in seen:
                x.append(y)
                seen.add(y)
        merged[k] = x
    if sa == sb:
        skel = sa
    elif is_subseq(sa, sb):
        skel = sb            # o seu lado so tem linhas a mais (campos novos)
    elif is_subseq(sb, sa):
        skel = sa            # o upstream tem linhas a mais (ou o seu lado veio cortado)
    else:
        notes.append('ATENCAO: objeto %d mudou nos dois lados de formas incompativeis; '
                     'mantive a versao do upstream. Revise na Unity.' % oid)
        skel = sa
    return {'type': a['type'], 'stripped': a['stripped'], 'lines': join_lists(skel, merged)}


# ----------------------------------------------------------------------------
# 3) uniao
# ----------------------------------------------------------------------------
def resolve(lines, mine_first=False):
    segs, label = split_conflicts(lines)
    if not any(s[0] == 'x' for s in segs):
        return None, ['Nenhum marcador de conflito encontrado.'], []
    notes0 = []
    if not mine_first and label and 'Updated upstream' not in label:
        notes0.append('O primeiro bloco de conflito se chama "%s" (nao "Updated upstream"). Se ele for o SEU lado, '
                      'rode de novo com --meu-lado-primeiro.' % label)
    up_pick, me_pick = (1, 0) if mine_first else (0, 1)
    pre_u, U = parse(build_side(segs, up_pick))
    _, S = parse(build_side(segs, me_pick))
    notes, report = list(notes0), []

    all_ids = {k for k in list(U) + list(S) if isinstance(k, int)}
    M, renames = {}, []

    for oid in U:
        M[oid] = U[oid]
    for oid, s in S.items():
        if oid not in M:
            if not wellformed(s):
                report.append('descartado (objeto quebrado/sem corpo no seu lado): %s' % (oid,))
                continue
            M[oid] = s
            continue
        u = M[oid]
        if collides(u, s):
            new = oid + 1
            while new in all_ids:
                new += 1
            all_ids.add(new)
            header = s['lines'][0].replace('&%d' % oid, '&%d' % new)
            renamed = {'type': s['type'], 'stripped': s['stripped'], 'lines': [header] + s['lines'][1:]}
            renames.append((oid, new, renamed))
            notes.append('ID repetido %d (upstream: tipo %d, seu: tipo %d) -> seu objeto virou %d'
                         % (oid, u['type'], s['type'], new))
            continue
        M[oid] = merge_obj(oid, u, s, notes)

    for old, new, obj in renames:
        M[new] = obj
        go = first_match(obj, GOREF)
        if go is not None and int(go) in M:
            g = M[int(go)]
            skel, lists = split_lists(g)
            items = lists.get('m_Component:', [])
            if items.count(old) >= 2:
                items[items.index(old)] = new
            else:
                items.append(new)
            lists['m_Component:'] = items
            M[int(go)] = {'type': g['type'], 'stripped': g['stripped'], 'lines': join_lists(skel, lists)}
        for oid, o in M.items():                                    # referencias soltas ao ID antigo
            if oid == new:
                continue
            for l in o['lines']:
                if '{fileID: %d}' % old in l and not COMP.match(l) and not GOREF.match(l):
                    notes.append('ATENCAO: objeto %d referencia o ID %d (linha: %s). '
                                 'Confira se deveria apontar para %d.' % (oid, old, l.strip(), new))

    # ---- orfaos do SEU lado (upstream tirou da lista de filhos do pai) ----
    s_only = {k for k in S if k in M and k not in U}

    def children_of(o):
        return split_lists(o)[1].get('m_Children:', [])

    def drop_go(go_id):
        g = M.get(go_id)
        if g is None:
            return
        name = go_name(g)
        comps = split_lists(g)[1].get('m_Component:', [])
        kids = []
        for c in comps:
            co = M.get(c)
            if co is not None and co['type'] in TRANSFORMS:
                kids.extend(children_of(co))
        for c in comps:
            M.pop(c, None)
        M.pop(go_id, None)
        report.append('descartado (orfao): GameObject "%s" (%d) e seus componentes' % (name, go_id))
        for k in kids:
            ko = M.get(k)
            if ko is not None and k in s_only and ko['type'] in TRANSFORMS:
                drop_go(int(first_match(ko, GOREF)))

    changed = True
    while changed:
        changed = False
        for oid in sorted(k for k in s_only if k in M):
            o = M.get(oid)
            if o is None or o['stripped'] or o['type'] not in TRANSFORMS:
                continue
            f = first_match(o, FATHER)
            if f is None or int(f) == 0 or int(f) not in M:
                continue
            if oid not in children_of(M[int(f)]):
                drop_go(int(first_match(o, GOREF)))
                changed = True
                break

    # ---- validacao ----
    for oid, o in M.items():
        for l in o['lines']:
            for m in REF.finditer(l):
                n = int(m.group(1))
                if n != 0 and n not in M:
                    notes.append('REFERENCIA QUEBRADA: objeto %d aponta para %d, que nao existe (%s)'
                                 % (oid, n, l.strip()))
        if o['stripped'] or o['type'] not in TRANSFORMS:
            continue
        f = first_match(o, FATHER)
        if f is not None and int(f) != 0:
            if int(f) not in M:
                notes.append('ATENCAO: %d tem pai %s que nao existe' % (oid, f))
            elif oid not in children_of(M[int(f)]):
                notes.append('ATENCAO: %d nao esta na lista de filhos do pai %s' % (oid, f))
        for c in children_of(o):
            co = M.get(c)
            if co is None:
                notes.append('ATENCAO: %d lista o filho %d, que nao existe' % (oid, c))
            elif not co['stripped'] and first_match(co, FATHER) not in (None, str(oid)):
                notes.append('ATENCAO: filho %d tem m_Father diferente de %d' % (c, oid))

    # ---- resumo legivel ----
    only_up = [k for k in U if k not in S and k in M and M[k]['type'] == 1]
    only_me = [k for k in S if k not in U and k in M and M[k]['type'] == 1]
    report.insert(0, 'GameObjects que so existiam no upstream (mantidos): ' +
                  (', '.join('"%s"' % go_name(M[k]) for k in only_up) or '-'))
    report.insert(1, 'GameObjects que so existiam no seu lado (mantidos): ' +
                  (', '.join('"%s"' % go_name(M[k]) for k in only_me) or '-'))

    out = list(pre_u)
    for oid in sorted(M):
        out.extend(M[oid]['lines'])
    return out, notes, report


def main(argv):
    args = [a for a in argv[1:] if not a.startswith('--')]
    flags = {a for a in argv[1:] if a.startswith('--')}
    if len(args) != 1:
        print(__doc__)
        return 2
    path = args[0]
    with open(path, 'r', encoding='utf-8', newline='') as f:
        content = f.read()
    eol = '\r\n' if '\r\n' in content else '\n'
    lines = content.replace('\r\n', '\n').split('\n')
    if lines and lines[-1] == '':
        lines.pop()

    out, notes, report = resolve(lines, mine_first='--meu-lado-primeiro' in flags)
    if out is None:
        print(notes[0])
        return 1

    print('=== RELATORIO ===')
    for r in report:
        print(' -', r)
    if notes:
        print('=== AVISOS (leia!) ===')
        for n in notes:
            print(' !', n)
    leftover = [l for l in out if l.startswith(('<<<<<<< ', '>>>>>>> ')) or l == '=======']
    if leftover:
        print('ERRO: ainda sobraram marcadores de conflito; nada foi gravado.')
        return 1

    if '--dry-run' in flags:
        print('(dry-run: nada foi gravado)')
        return 0
    backup = os.path.join(tempfile.gettempdir(), os.path.basename(path) + '.com-conflito.bak')
    shutil.copyfile(path, backup)
    with open(path, 'w', encoding='utf-8', newline='') as f:
        f.write(eol.join(out) + eol)
    print('Pronto. Backup do arquivo com conflito: %s' % backup)
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv))
