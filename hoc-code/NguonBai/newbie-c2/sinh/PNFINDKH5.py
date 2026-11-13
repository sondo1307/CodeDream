import json,random,subprocess,os
random.seed(131)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=10**18
T=["1 1 1 0\n","10 1 3 2\n","10 7 3 2\n","10 10 3 2\n","10 4 3 0\n","10 3 3 1\n","5 3 10 7\n","5 5 10 4\n","%d %d %d %d\n"%(M,M,M,0),"%d %d %d %d\n"%(M,1,M,M-1),"%d %d %d %d\n"%(M,M,M,M-1),"%d %d 1 0\n"%(M,M//7)]
for _ in range(3):
    n=R(1,M);m=R(1,[10**6,10**12,M][_]);T.append("%d %d %d %d\n"%(n,R(1,n),m,R(0,m-1)))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNFINDKH5.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNFINDKH5.json','w'),indent=1)
print('PNFINDKH5',[o.strip().replace(chr(10),'/') for _,o in out])
