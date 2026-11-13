import json,random,subprocess,os
random.seed(77)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d %d\n'%t for t in [(1,1),(1,5),(5,1),(2,2),(2,7),(3,3),(4,6),(6,4),(10,2),(100,100),(100,1),(1,100),(37,58),(73,21),(50,99)]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNDPARALLEL.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNDPARALLEL.json','w'),indent=1)
print(len(out))
