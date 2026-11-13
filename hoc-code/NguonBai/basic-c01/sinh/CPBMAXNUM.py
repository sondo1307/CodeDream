import random, json
random.seed(18)
T = ['7 3','2 2','30000 2','30000 29989','29989 29989','10 4','10 12','30000 30000','100 64','1000 27000','25000 2310','30000 16384','5 5','29999 29989']
while len(T) < 15:
    n = random.randint(2, 30000); p = random.randint(2, n); T.append('%d %d' % (n, p))
print(json.dumps([t+'\n' for t in T]))
