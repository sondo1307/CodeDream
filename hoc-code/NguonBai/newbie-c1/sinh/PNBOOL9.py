import json,random,subprocess,os
random.seed(9)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
grids=[[1,2,2,2,1,1,1,1,1],[1]*9,[10**9]*9,[1,1,1,1,10**9,1,1,1,1],[10**9,10**9,10**9,10**9,1,10**9,10**9,10**9,10**9],
       [1,2,3,4,5,6,7,8,9],[9,8,7,6,5,4,3,2,1],[5,1,5,1,5,1,5,1,5],[1,10**9,1,10**9,1,10**9,1,10**9,1]]
grids+=[[random.randint(1,10) for _ in range(9)] for _ in range(3)]
grids+=[[random.randint(1,10**9) for _ in range(9)] for _ in range(3)]
out=[]
for g in grids:
    i="%d %d %d\n%d %d %d\n%d %d %d\n"%tuple(g)
    o=subprocess.run(['python3',D+'/loigiai/PNBOOL9.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNBOOL9.json','w'),indent=1)
print(len(out),[o for _,o in out])
