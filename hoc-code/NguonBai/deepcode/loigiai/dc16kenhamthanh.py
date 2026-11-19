k, d = map(int, input().split())
n = int(input())
free_at = [0] * k
                         # frame ma moi kenh ranh tro lai
played = 0
dropped = 0
for i in range(n):
    f = int(input())
    channel = -1
    for c in range(k):
        if free_at[c] <= f:
            channel = c
            break
    if channel == -1:
        dropped += 1
    else:
        free_at[channel] = f + d
        played += 1
print("Phat:", played)
print("Bi bo:", dropped)
