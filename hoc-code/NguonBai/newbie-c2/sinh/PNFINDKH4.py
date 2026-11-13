import json,random,subprocess,os
random.seed(130)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=10**18
T=["1 1 1\n","10 10 3\n","10 5 3\n","10 8 3\n","5 3 10\n","5 5 5\n","7 7 2\n","%d %d %d\n"%(M,M,M),"%d %d %d\n"%(M,M-1,M),"%d 1 %d\n"%(M,M),"%d %d 1\n"%(M,M//3),"%d %d %d\n"%(M,M,M-1)]
for _ in range(3):
    n=R(1,M);T.append("%d %d %d\n"%(n,R(1,n),R(1,[10**6,10**12,M][_])))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNFINDKH4.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNFINDKH4.json','w'),indent=1)
print('PNFINDKH4',[o.strip().replace(chr(10),'/') for _,o in out])
