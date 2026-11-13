import sys
N = int(sys.stdin.read().split()[0])
last = 0; k = 1
while True:
    first = (last // k + 1) * k
    if N <= k:
        print(first + (N - 1) * k); break
    N -= k
    last = first + (k - 1) * k
    k += 1
