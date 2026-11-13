import sys
sys.set_int_max_str_digits(0)
def solve(n):
    if n < 10: return '1' + str(n)
    cnt = [0] * 10
    for d in range(9, 1, -1):
        while n % d == 0:
            n //= d; cnt[d] += 1
    if n != 1: return '-1'
    return ''.join(str(d) * cnt[d] for d in range(2, 10))
out = [solve(int(t)) for t in sys.stdin.buffer.read().split()]
sys.stdout.write('\n'.join(out) + '\n')
