import sys
s = sys.stdin.read().lower()
cnt = {}
for ch in s:
    cnt[ch] = cnt.get(ch, 0) + 1
def tao(tu):
    k = min(cnt.get(c, 0) // tu.count(c) for c in set(tu))
    for c in tu:
        cnt[c] = cnt.get(c, 0) - k
    return k
print(tao("code"))
print(tao("dream"))
