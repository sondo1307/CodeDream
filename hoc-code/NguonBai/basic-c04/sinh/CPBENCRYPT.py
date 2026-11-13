import sys,random
t=int(sys.argv[1]); R=random.Random(8500+t)
L='abcdefghijklmnopqrstuvwxyz'
fixed=[["a"],["z"],["ab","az","bc","yz"],["abcde","vwxyz","aa","zz","ba"],["abcd","wxyz","xyz","b","aab","cat","abc","aep","gwz"]]
if t<=5: W=fixed[t-1]
else:
    m=[10,20,50,100,300,1000,3000,10000,20000,20000][t-6]
    W=[]
    for _ in range(m):
        k=R.randint(1,5)
        if R.random()<0.6: W.append(''.join(sorted(R.sample(L,k))))
        else: W.append(''.join(R.choice(L) for _ in range(k)))
print('\n'.join(W))
