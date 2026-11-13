import random, sys
sys.set_int_max_str_digits(0)
random.seed(int(sys.argv[1]) * 7919 + 13)
k = int(sys.argv[1])
D = '0123456789ABCDEF'
fixed = [('0', 2, 16), ('1', 16, 2), ('F' * 50, 16, 2), ('1' * 50, 2, 16), ('Z', 10, 10)]
if k < 4: s, a, b = fixed[k]
else:
    a = random.randint(2, 16); b = random.randint(2, 16)
    if k == 4: a = b = 10
    L = random.randint(1, 10) if k < 10 else 50
    s = D[random.randint(1, a - 1)] + ''.join(random.choice(D[:a]) for _ in range(L - 1))
print(s); print(a, b)
