import sys
lines = sys.stdin.read().split('\n')
while len(lines) < 3:
    lines.append('')
a, b, c = (s.strip() for s in lines[:3])
print(f"La mot {a}, em muon {b} de {c}.")
