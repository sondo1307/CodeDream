import random, json
random.seed(19)
E = 10**18
T = ['2 -3 -2 100','0 0 0 1','1 2 3 1','1 2 3 1000000000000000000','%d %d %d %d' % (E, E, E, E),'%d %d %d %d' % (-E, -E, E, 999999999999999989),'%d %d 0 %d' % (-E, E, 10**18-1),'-1 -2 -3 7','5 -7 0 3','-5 7 0 1000','1 1 1 2']
while len(T) < 15:
    a, b, c = [random.randint(-E, E) for _ in range(3)]
    T.append('%d %d %d %d' % (a, b, c, random.randint(1, E)))
print(json.dumps([t+'\n' for t in T]))
