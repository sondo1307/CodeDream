import json,random,subprocess,os
random.seed(9*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=[" ".join(map(str,a))+"\n" for a in [[4,2,1,3],[7,2,6,5],[1,2,3,4],[4,3,2,1],[1,10**9,2,10**9-1],[10**9,1,999999999,2],[5,1,9,3],[100,200,300,400],[2,1,4,3]]+[random.sample(range(1,10**9+1),4) for _ in range(6)]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNSECOND1.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNSECOND1.json','w'),indent=1,ensure_ascii=False)
print('PNSECOND1',len(out),[o.strip() for _,o in out])
