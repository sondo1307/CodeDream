import json,random,subprocess,os
random.seed(7*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=[" ".join(map(str,a))+"\n" for a in [[1,5,1,2,4],[0,8,-2,1,8],[7,7,7,7,7],[-10**9]*5,[10**9]*5,[1,2,3,4,5],[5,4,3,2,1],[-10**9,10**9,0,0,0],[3,-1,4,-1,5],[0,0,0,0,-1],[2,9,1,9,1]]+[[R(-10**9,10**9) for _ in range(5)] for _ in range(4)]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNMIMA2.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNMIMA2.json','w'),indent=1,ensure_ascii=False)
print('PNMIMA2',len(out),[o.strip() for _,o in out])
