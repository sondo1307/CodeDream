import sys
d = sys.stdin.read().split()
s = d[1] if len(d) > 1 else ""
words = []
i = 0
while i < len(s):
    c = s[i]; j = i + 1
    while j < len(s) and s[j] not in "12": j += 1
    w = s[i+1:j]
    words.append(w[::-1] if c == '2' else w)
    i = j
res = " ".join(words)
res = res[:1].upper() + res[1:]
print(res)
