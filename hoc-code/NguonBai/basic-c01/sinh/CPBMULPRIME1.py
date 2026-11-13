import random, json
random.seed(14)
T = []
T.append('1\n1\n'); T.append('1\n29\n'); T.append('1\n30\n'); T.append('3\n104\n105\n106\n')
T.append('1\n1000000000000000000\n'); T.append('15\n' + ''.join('%d\n' % x for x in [1,2,29,30,31,1001,1155,1154,385,999999999999999999,10**17,10**12,123456789,987654321987654321,10**18]))
for i in range(9):
    t = random.randint(1, 15)
    xs = [random.randint(1, 10 ** random.randint(1, 18)) for _ in range(t)]
    T.append('%d\n' % t + ''.join('%d\n' % x for x in xs))
print(json.dumps(T))
