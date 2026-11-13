import json,random,subprocess,os
random.seed(114)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=10**9
T=["1 1 1 1\n","%d %d %d %d\n"%(M,M,M,M),"1 5 9 1\n","5 1 1 9\n","5 1 9 1\n","1 5 2 3\n","2 3 4 5\n","%d 1 %d 7\n"%(M,M),"%d 1 2 %d\n"%(M,M-1),"7 8 8 9\n","7 8 9 10\n","3 3 3 4\n"]
for _ in range(3):
    a=R(1,M);T.append("%d %d %d %d\n"%(a,R(1,M),R(1,M),R(1,M)))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNGHEZ.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNGHEZ.json','w'),indent=1)
print('PNGHEZ',[o.strip().replace(chr(10),'/') for _,o in out])
