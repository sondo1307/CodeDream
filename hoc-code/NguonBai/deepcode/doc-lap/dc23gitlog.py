n = int(input())
rows = []
for _ in range(n):
    line = input().strip()
    parts = line.split(" ", 1)
    h = parts[0]
    msg = parts[1].strip() if len(parts) > 1 else ""
    rows.append(h[:7] + " " + msg)
for r in reversed(rows):
    print(r)
